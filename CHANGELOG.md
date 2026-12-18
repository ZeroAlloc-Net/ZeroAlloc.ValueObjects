# Changelog

## [4.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v3.0.2...v4.0.0) (2026-12-18)


### ⚠ BREAKING CHANGES

* **efcore:** ZeroAlloc.ValueObjects.EfCore requires Microsoft.EntityFrameworkCore 10.0.16 or later. An app that pins a lower version directly gets NU1605 on restore and has to raise the pin. The migration guide has the step.

### Bug Fixes

* **efcore:** depend on EF Core 10.0.16 on both targets ([d16d4de](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/d16d4de8f5636c890b5b91e01d63caabed0279df)), refs [#327](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/327)

## [3.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v3.0.1...v3.0.2) (2026-12-12)


### Bug Fixes

* **deps:** split .NET runtime packages per target framework ([58b99ad](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/58b99adf36bb47b5f0789d2912ecf6a61511070e))

## [3.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v3.0.0...v3.0.1) (2026-11-23)


### Bug Fixes

* depend on ZeroAlloc.Serialisation 2.4.8, whose generator loads on every .NET 10 SDK ([#307](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/307)) ([507d81d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/507d81d668bc6e8d5815e7ffd6fae6d38c306e05))

## [3.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.4.1...v3.0.0) (2026-11-22)


### ⚠ BREAKING CHANGES

* netstandard2.0, netstandard2.1, net8.0 and net9.0 assets are no longer shipped by ZeroAlloc.ValueObjects, ZeroAlloc.ValueObjects.EfCore and ZeroAlloc.ValueObjects.Hosting; ZAVO001 and ZATI006 are now errors; the generated TypedIdSerializer writes Guid-backed IDs in RFC 9562 big-endian byte order, so bytes stored by 2.x decode to different IDs. See the Behaviour change section of the pull request for the migration steps.

### Features

* target net10.0 and net11.0, drop netstandard2.0, netstandard2.1, net8.0 and net9.0 ([4761858](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/47618584ddd14679bb793f70afc5749182851e07))


### Bug Fixes

* build the generator against Roslyn 5.0 so .NET 10 SDK bands before 10.0.4xx load it ([4761858](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/47618584ddd14679bb793f70afc5749182851e07))
* report ZATI006 as an error when a TypedId struct's containing type is not partial ([4761858](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/47618584ddd14679bb793f70afc5749182851e07))
* report ZAVO001 as an error when a value object's containing type is not partial ([4761858](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/47618584ddd14679bb793f70afc5749182851e07))
* write Guid-backed TypedIds in RFC 9562 big-endian byte order ([4761858](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/47618584ddd14679bb793f70afc5749182851e07))


### Performance Improvements

* fill ULID and UUIDv7 randomness without a per-thread scratch array, and without a lock for UUIDv7 ([4761858](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/47618584ddd14679bb793f70afc5749182851e07))

## [2.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.4.0...v2.4.1) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#286](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/286)) ([084e738](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/084e7387d3d6522cf37ca399ad3094c64b24ff94))

## [2.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.3.1...v2.4.0) (2026-11-14)


### Features

* add net11.0 target ([#270](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/270)) ([22762fa](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/22762fab7069be7e4ffba9d462dfdd9fe59de855))


### Documentation

* add context7.json to claim the library on Context7 ([#266](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/266)) ([f5b0dca](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/f5b0dcae488590e6c151d0b343170ceb40dbb2bf))

## [2.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.3.0...v2.3.1) (2026-10-29)


### Tests

* move snapshots to where TestHelpers 1.8 looks for them ([#255](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/255)) ([8388da2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/8388da26d80a6bf2a876fbc19fb4e9bd7bdb6e02))

## [2.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.2.5...v2.3.0) (2026-10-28)


### Features

* add ValueObjectFactoryAttribute ([#250](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/250)) ([4bcf634](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/4bcf634cce751e7cf53f91ad6946eead73a6336c))

## [2.2.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.2.4...v2.2.5) (2026-10-21)


### Bug Fixes

* compile single-member value objects over Guid and TimeSpan ([#242](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/242)) ([7934c80](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/7934c8092a29c56f4fb3f29235a80c5f9294a48b)), closes [#236](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/236)

## [2.2.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.2.3...v2.2.4) (2026-10-21)


### Documentation

* re-measure benchmarks with three pinned launches and publish same-run ratios ([#240](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/240)) ([2ea9f1a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/2ea9f1aa0f21cf0989c07a662d2e80898eae0d41))

## [2.2.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.2.2...v2.2.3) (2026-10-21)


### Bug Fixes

* snowflake generation no longer sleeps a timer tick when the sequence runs out ([#238](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/238)) ([4a7d8f7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/4a7d8f7cf6621a916027179890a1f721402eb09c))

## [2.2.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.2.1...v2.2.2) (2026-10-16)


### Documentation

* rewrite the readme as a product page ([#222](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/222)) ([dbef2f5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/dbef2f52f69eceda4efc0af41a3050770522691c))

## [2.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.2.0...v2.2.1) (2026-10-15)


### Documentation

* back the equality zero-allocation claim with a test and fix the TypedId text ([#217](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/217)) ([edc0a5d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/edc0a5d6b6811318d238b39effb6b0783f455389))

## [2.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.1.1...v2.2.0) (2026-10-12)


### Features

* generate the typed-ID EF Core converter registration ([#213](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/213)) ([39ad399](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/39ad39936591cf5d2ad014223b702477bea8821f)), closes [#205](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/205)

## [2.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.1.0...v2.1.1) (2026-10-11)


### Performance

* write and read TypedId JSON without strings, cache the Snowflake env worker id ([#209](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/209)) ([b9d33a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/b9d33a0a32cc5174b4c8a9aeb69a3750b438962c)), closes [#208](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/208)

## [2.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.12...v2.1.0) (2026-10-10)


### Features

* mark ZeroAlloc.ValueObjects.EfCore AOT-compatible with an annotated scanning entry point ([#206](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/206)) ([02ec222](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/02ec2226d9b26fe200147da4e10722c4c81dbe76))

## [2.0.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.11...v2.0.12) (2026-09-30)


### Bug Fixes

* generate nested and generic value objects and typed IDs into the real type ([#199](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/199)) ([7b7a7a1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/7b7a7a1d7b271d4b8746bdd050635704f50fbe76)), closes [#196](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/196)
* name generated files after the type's namespace and containing types ([#197](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/197)) ([8c8a010](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/8c8a010a3f515a4f935a36164d65a0e4a30e3380)), closes [#195](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/195)

## [2.0.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.10...v2.0.11) (2026-09-28)


### Bug Fixes

* emit a separate Parse overload instead of an optional provider parameter ([#192](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/192)) ([c928f9a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/c928f9a06bf8231adc91049fac5644fb5934df3b)), closes [#191](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/191)
* report ZATI diagnostics at a source location that #pragma can suppress ([#194](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/194)) ([d35106e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/d35106e5c0ad28f2afbcc8a930af12dc568f5715))

## [2.0.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.9...v2.0.10) (2026-09-26)


### Bug Fixes

* mark released analyzer rules and public api as shipped and automate the move ([#182](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/182)) ([fc8fe0c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/fc8fe0c4f1fac5ec93975e8a259678a4caeda970))

## [2.0.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.8...v2.0.9) (2026-09-21)


### Bug Fixes

* honour [EqualityMember] on non-public members ([#170](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/170)) ([51bcc78](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/51bcc78909f768c6c9d5817cd4cf3ff93665a2a8))

## [2.0.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.7...v2.0.8) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#165](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/165)) ([ee5a200](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/ee5a2006938658d3683246bd7c41dad5fbb7ed57))

## [2.0.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.6...v2.0.7) (2026-09-20)


### Bug Fixes

* declare current sibling package versions ([#163](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/163)) ([76ab3f7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/76ab3f7f01f81cbce2c9ba98d4f5b2d8c88c2aa7))

## [2.0.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.5...v2.0.6) (2026-09-19)


### Bug Fixes

* **ci:** stamp the assembly version when publishing from a manifest ([#158](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/158)) ([63ae64d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/63ae64dec8b6b900e63918ce732ca29dd1d3f765))

## [2.0.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.4...v2.0.5) (2026-08-10)


### Bug Fixes

* **benchmarks:** return TryParse's result, as MA0060 asks ([#91](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/91)) ([d086b75](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/d086b7537916935571dc8bd76e6eec8a59385f71))

## [2.0.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.3...v2.0.4) (2026-08-09)


### Bug Fixes

* **sdk:** pin the .NET 10 SDK so the Roslyn 5.6 generator can load ([#88](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/88)) ([c3bfb31](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/c3bfb31768fb35e958f1df9ba868aaa0b1189093))

## [2.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.2...v2.0.3) (2026-08-07)


### Bug Fixes

* **generator:** suppress EPS06 for Roslyn 4.14's larger pipeline struct ([#79](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/79)) ([592d255](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/592d25577faf9750ab68169b665b60d4c4c1f59a))

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.1...v2.0.2) (2026-08-07)


### Tests

* merge the two Snowflake xUnit collections into one ([#63](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/63)) ([5de66d3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/5de66d361ea0996b6cf8c189cfb133c539262322))

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v2.0.0...v2.0.1) (2026-08-07)


### Tests

* serialise all mutators of TypedIdRuntime.SnowflakeProvider ([#61](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/61)) ([652cd7f](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/652cd7fd151df3422b3e452d8375398bc21ee9ec))

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.7.2...v2.0.0) (2026-08-07)


### ⚠ BREAKING CHANGES

* AddSnowflakeWorkerId(Func<IServiceProvider, int>) has moved to the new ZeroAlloc.ValueObjects.Hosting package. Callers of that overload must add a PackageReference to ZeroAlloc.ValueObjects.Hosting; no code change is needed because the namespace is unchanged. The other overloads are unaffected at the call site, but now publish the worker id when called rather than at host start, so an out-of-range id throws from AddSnowflakeWorkerId instead of StartAsync.

### Features

* drop Microsoft.Extensions.Hosting.Abstractions from the core package ([#59](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/59)) ([f5acf56](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/f5acf56a014db5418a0e9841353bc69623f96036))

## [1.7.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.7.1...v1.7.2) (2026-08-06)


### Bug Fixes

* **gen:** suppress CS1591 in generated code ([#56](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/56)) ([f9a3ca0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/f9a3ca000ce2bc2e8cc49c6cf577cc3e4455cfb0))

## [1.7.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.7.0...v1.7.1) (2026-06-11)


### Bug Fixes

* **gen:** emit public JsonConverter for [TypedId] + honest STJ source-gen docs ([#53](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/53)) ([611c8a7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/611c8a7816d237b2f5884eaa87d6a0f892457381))

## [1.7.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.6.0...v1.7.0) (2026-05-18)


### Features

* **gen:** emit bare ToString + Value.GetHashCode for single-property [ValueObject] ([#50](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/50)) ([be2c02b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/be2c02baea8c90df88d1d86c4703ffc999cc26a9))

## [1.6.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.5.1...v1.6.0) (2026-05-13)


### Features

* **benchmarks:** add Vogen as competitor for single-int wrapped IDs ([#48](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/48)) ([1f7928a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/1f7928abcce98ee9374ddac4f5c06e2ee20e2b95))

## [1.5.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.5.0...v1.5.1) (2026-05-12)


### Bug Fixes

* **readme:** absolute GitHub URLs so nuget.org links resolve ([#46](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/46)) ([d86c909](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/d86c9094b03217e0b9e1bb212bbdd911323adf77))

## [1.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.4.1...v1.5.0) (2026-05-03)


### Features

* emit ISerializer&lt;T&gt; alongside JsonConverter&lt;T&gt; for [TypedId] types ([#42](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/42)) ([02c7e70](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/02c7e70ef034982180a4add8cd91b729e6e928c1))

## [1.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.4.0...v1.4.1) (2026-05-03)


### Bug Fixes

* **release-please:** drop pre-major flags (package is post-1.0) ([#39](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/39)) ([9d08117](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/9d0811726ffc80a28956aa120b68f2f294b180ee))

## [1.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.3.3...v1.4.0) (2026-05-01)


### Features

* lock public API surface (PublicApiAnalyzers + api-compat gate) ([#38](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/38)) ([c8a5064](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/c8a5064e32449d3dc1093863d08a39785416e818))


### Bug Fixes

* restore generator package publishing (revert IsPackable=false) ([4c6f3f5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/4c6f3f54a4eb23cc0de98e319ab85a1b3699850d))
* restore generator package publishing with correct packaging ([d6f413a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/d6f413a1eed821225aaed0949f68f32ad651a3a6))

## [1.3.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.3.2...v1.3.3) (2026-04-30)


### Bug Fixes

* stop publishing broken stand-alone generator nupkg ([ce8c1fd](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/ce8c1fdd96db2c115841c033c1a34b554bd421b1))
* stop publishing broken stand-alone generator nupkg ([9bc0c4d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/9bc0c4d15038129546fde967f0842765bc63f34c))

## [1.3.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.3.1...v1.3.2) (2026-04-29)


### Documentation

* **readme:** standardize 5-badge set ([7ea81ca](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/7ea81ca8e53b37dfa8a1b06f27fa3255503b1f65))
* **readme:** standardize 5-badge set (NuGet/Build/License/AOT/Sponsors) ([c5ee0e3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/c5ee0e34472145310926e05e19c1dfffd06fa86a))

## [1.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.3.0...v1.3.1) (2026-04-28)


### Documentation

* add GitHub Sponsors badge to README ([f1a4c95](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/f1a4c95e04ff12afed0999880ae13559b4aa08dc))


### Miscellaneous

* **release:** trigger v1.3.1 to ship the EfCore companion package ([#29](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/29)) ([9089a76](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/9089a766348d4af53a3775ee0f4ae8187c148fbb))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.2.0...v1.3.0) (2026-04-28)


### Features

* **efcore:** publish ZeroAlloc.ValueObjects.EfCore companion package ([#26](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/26)) ([79612b1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/79612b1b5daeb0433769764d254421cbf280d56b))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.1.6...v1.2.0) (2026-04-22)


### Features

* [TypedId] — strongly-typed ID structs with ULID/UUID7/Snowflake/Sequential strategies ([#20](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/issues/20)) ([703cec7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/703cec7deddabc5f6606fc202c3a29f44eecf0e7))

## [1.1.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.1.5...v1.1.6) (2026-03-19)


### Bug Fixes

* update PackageProjectUrl and trigger CI on release-please branches ([2cdb135](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/2cdb135b2cbe9411e561fb01135d14f8586391fb))

## [1.1.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.1.4...v1.1.5) (2026-03-19)


### Bug Fixes

* update PackageProjectUrl to docs site ([aa659da](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/aa659da4a3839d0e00c8dedae810366605f1001b))
* update PackageProjectUrl to docs site ([afd205a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/afd205a9904a2cecd20490698697074d944d8490))

## [1.1.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.1.3...v1.1.4) (2026-03-17)


### Documentation

* add testing.md to index TOC and fix migration description ([466796d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/466796d1f6dcf95783b6a8dbbb5e764edb7103cc))
* uniformize documentation structure and frontmatter ([c3243db](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/c3243db0484d3b4e6584bb25efb40eff4bd783bd))
* uniformize documentation structure and frontmatter ([745de6d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/745de6ddd0854b8aa118ecc6d1c9945c2ca50905))

## [1.1.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.1.2...v1.1.3) (2026-03-16)


### Documentation

* add slug: / to index.md for Docusaurus routeBasePath ([e1a400a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/e1a400a1401085e38df7ad630ff7e7f758cffb84))
* make index.md the root page ([616a110](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/616a110c1700d347d0643bee34298e4129979714))

## [1.1.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.1.1...v1.1.2) (2026-03-16)


### Documentation

* add comprehensive user documentation with real-world examples ([e30e967](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/e30e96722fa397d3b636a55445ad09539840d1c4))
* comprehensive user documentation with real-world examples ([d4ac7c6](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/d4ac7c6769b8cb92ed2275ac0cfbf68211c0a014))

## [1.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.1.0...v1.1.1) (2026-03-16)


### Bug Fixes

* resolve NETSDK1085 on .NET 10 SDK during dotnet pack --no-build ([37f615c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/37f615ca73828e9965357367b4dc1b75a64417c4))
* resolve NETSDK1085 on .NET 10 SDK during dotnet pack --no-build ([2ec5888](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/2ec58885f1fbe181804200ea19e4edc9101897d8))

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/compare/v1.0.0...v1.1.0) (2026-03-16)


### Features

* add incremental generator detection pipeline and ValueObjectModel ([acaf3e6](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/acaf3e6bc081b6a14e5edf7a4b9e0b52f2fcaddd))
* add ValueObject, EqualityMember, IgnoreEqualityMember attributes ([aa833c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/aa833c28205ca38f48eddeba72bf151c4ca5e422))
* implement source emission - Equals, GetHashCode, operators, ToString ([d7fa24b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/d7fa24b5d0c095e9946cbca20c327dd61f35c169))


### Documentation

* add README with usage, benchmarks, and attribute reference ([6366c25](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/6366c257f78bb73a3639771fa77d63fdd71a25b5))
* rewrite README to lead with record comparison and design rationale ([1d18a1c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/1d18a1c125b9893afcec33036f2c705867939bef))


### Tests

* add first snapshot test for multi-property class generation ([626635e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/626635ea5bd69f56737c72a2002e72f616259d93))
* add functional correctness tests for generated ValueObject ([bd6c511](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/bd6c511d2a7f1f5947165b9a48a2056d047c562a))
* add snapshot tests for struct, EqualityMember, nullable scenarios ([ce92ff7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/ce92ff7277bbbc1b72f98f7980beec6a52783fa2))
* fill coverage gaps - ForceClass, edge cases, struct/attribute functional tests ([1f4808b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ValueObjects/commit/1f4808bb551b200a88e46933c11ad39d816aec63))
