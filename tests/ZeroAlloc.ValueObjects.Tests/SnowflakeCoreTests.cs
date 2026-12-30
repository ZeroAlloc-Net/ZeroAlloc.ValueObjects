using System.Reflection;

namespace ZeroAlloc.ValueObjects.Tests;

// Tests that mutate SnowflakeCore._state or MaxSpinWaitMs must not run in parallel with other
// tests touching SnowflakeCore. That includes every class that generates a Snowflake id, not
// just those calling SnowflakeCore directly — so they all share the one "SnowflakeStatics"
// collection. This class previously had a collection of its own, which serialized it against
// nothing: xUnit only orders classes within a single collection name, so two named collections
// still run concurrently.
[Collection("SnowflakeStatics")]
public sealed class SnowflakeCoreTests
{
    private static readonly FieldInfo s_stateField = typeof(SnowflakeCore)
        .GetField("_state", BindingFlags.NonPublic | BindingFlags.Static)!;

    private static long NowSinceEpoch() =>
        DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - 1577836800000L;

    [Fact]
    public void Next_WithWorkerId_PacksWorkerIntoBits()
    {
        var id = SnowflakeCore.Next(workerId: 5);
        Assert.Equal(5, SnowflakeCore.ExtractWorkerId(id));
    }

    [Fact]
    public void Next_MultipleCalls_AreStrictlyIncreasing()
    {
        long prev = SnowflakeCore.Next(1);
        for (int i = 0; i < 1000; i++)
        {
            long next = SnowflakeCore.Next(1);
            Assert.True(next > prev, $"Not increasing at i={i}: {prev} -> {next}");
            prev = next;
        }
    }

    [Fact]
    public void Next_WithNegativeWorkerId_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SnowflakeCore.Next(workerId: -1));

    [Fact]
    public void Next_WithWorkerIdOutOfRange_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SnowflakeCore.Next(workerId: 1024));

    [Fact]
    public void Next_IdIsPositive()
    {
        for (int i = 0; i < 100; i++) Assert.True(SnowflakeCore.Next(0) > 0);
    }

    [Fact]
    public void Next_SequenceExhausted_ResumesInTheNextMillisecond()
    {
        var originalState = (long)s_stateField.GetValue(null)!;
        try
        {
            // A full sequence slightly ahead of the clock, so Next has to wait for the clock.
            long lastMs = NowSinceEpoch() + 20;
            s_stateField.SetValue(null, (lastMs << 12) | 4095L);

            var id = SnowflakeCore.Next(1);

            Assert.True(id >> 22 > lastMs, $"Id stayed in millisecond {id >> 22}, exhausted {lastMs}");
            Assert.Equal(0L, id & 4095L);
        }
        finally
        {
            s_stateField.SetValue(null, originalState);
        }
    }

    [Fact]
    public void Next_SequenceExhausted_WaitsWithoutSleeping()
    {
        // The wait used to end in Thread.Sleep(1), which lasts a whole 15.6 ms timer tick on
        // Windows. A sleeping thread reports WaitSleepJoin, one that spins or yields does not,
        // however little CPU it gets. So sample the waiting thread's state instead of timing
        // the wait.
        var originalState = (long)s_stateField.GetValue(null)!;
        var originalBudget = SnowflakeCore.MaxSpinWaitMs;
        try
        {
            // An hour ahead with a full sequence: Next waits until the budget runs out.
            s_stateField.SetValue(null, ((NowSinceEpoch() + 3_600_000L) << 12) | 4095L);

            // Run the path once first, so class loading and JIT are not sampled.
            SnowflakeCore.MaxSpinWaitMs = 1;
            Assert.Throws<TypedIdException>(() => SnowflakeCore.Next(1));

            SnowflakeCore.MaxSpinWaitMs = 500;
            int samples = 0;
            int sleeping = 0;

            // A starved runner can leave this thread unscheduled for a whole wait, so wait again
            // until there are enough samples to judge.
            while (samples < 20)
            {
                Exception? thrown = null;
                var waiter = new Thread(() => thrown = Record.Exception(() => SnowflakeCore.Next(1)));
                waiter.Start();

                while (waiter.IsAlive)
                {
                    var state = waiter.ThreadState;
                    if (state.HasFlag(System.Threading.ThreadState.Stopped))
                        break;

                    samples++;
                    if (state.HasFlag(System.Threading.ThreadState.WaitSleepJoin))
                        sleeping++;
                    Thread.Sleep(1);
                }

                waiter.Join();
                Assert.IsType<TypedIdException>(thrown);
            }

            // A sleeping wait is asleep in nearly every sample. Half leaves room for a stray
            // runtime lock.
            Assert.True(sleeping * 2 <= samples, $"Asleep in {sleeping} of {samples} samples");
        }
        finally
        {
            SnowflakeCore.MaxSpinWaitMs = originalBudget;
            s_stateField.SetValue(null, originalState);
        }
    }

    [Fact]
    public void Next_SpinWaitExceedsBudget_ThrowsTypedIdException()
    {
        // Simulate the sequence-exhaustion branch by seeding _state with a far-future
        // timestamp and a full sequence counter, so every call takes the bounded-spin
        // branch and exceeds a tiny budget.
        var originalState = (long)s_stateField.GetValue(null)!;
        var originalBudget = SnowflakeCore.MaxSpinWaitMs;
        try
        {
            // lastMs one hour in the future (relative to epoch), lastSeq = MaxSequence (4095).
            long futureMs = NowSinceEpoch() + 3_600_000L;
            long packed = (futureMs << 12) | 4095L;
            s_stateField.SetValue(null, packed);
            SnowflakeCore.MaxSpinWaitMs = 25;

            var ex = Assert.Throws<TypedIdException>(() => SnowflakeCore.Next(1));
            Assert.Contains("stalled", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            SnowflakeCore.MaxSpinWaitMs = originalBudget;
            s_stateField.SetValue(null, originalState);
        }
    }
}
