# Changelog

## [3.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v3.0.2...v3.0.3) (2026-12-30)


### Performance Improvements

* size unsized lists from the last call and cache bulk insert tail sql ([#536](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/536)) ([036da12](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/036da128e749ca5f38346ee841abffca2471b5ee))

## [3.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v3.0.1...v3.0.2) (2026-11-28)


### Bug Fixes

* require AdoNet.Async 1.6.2 so no transitive generator needs Roslyn above 5.0 ([#520](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/520)) ([cd82a7f](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/cd82a7f02d2d4cc117a2dd214e9fc261d1c38627))

## [3.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v3.0.0...v3.0.1) (2026-11-22)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#508](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/508)) ([63e0229](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/63e0229ef2d2c323a2aed6ddfb699434c0296e5e))

## [3.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.17.1...v3.0.0) (2026-11-22)


### ⚠ BREAKING CHANGES

* a non-nullable int, long, bool, double or decimal [Query] or [StoredProcedure] now throws ZeroAllocOrmMaterializationException for no row, including a procedure that returns no result set, instead of returning 0 or false, and for a NULL value instead of throwing InvalidCastException; the no-row and NULL messages of a non-nullable [StoredProcedure] scalar and scalar list now name the procedure instead of starting with Query. See the Behaviour change section of the PR and docs/migrating-to-v3.md for the migration steps.

### Features

* ship net11.0 assets on nuget.org, added in 2.17.0, which never reached nuget.org ([e79ece2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e79ece28d6c2b0688bf8d48930e8cec22b238cd1))
* throw ZeroAllocOrmMaterializationException when a non-nullable int, long, bool, double or decimal query or stored procedure returns no row ([e79ece2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e79ece28d6c2b0688bf8d48930e8cec22b238cd1))


### Bug Fixes

* embed PDBs so Go to Definition shows the package source, added in 2.17.1, which never reached nuget.org ([e79ece2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e79ece28d6c2b0688bf8d48930e8cec22b238cd1))
* name the stored procedure and the calling method in a non-nullable stored procedure scalar's and scalar list's no-row and NULL messages ([e79ece2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e79ece28d6c2b0688bf8d48930e8cec22b238cd1))
* report a NULL value from a non-nullable int, long, bool, double or decimal query or stored procedure as ZeroAllocOrmMaterializationException naming the method instead of a bare InvalidCastException ([e79ece2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e79ece28d6c2b0688bf8d48930e8cec22b238cd1))

## [2.17.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.17.0...v2.17.1) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#497](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/497)) ([9d99cb7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/9d99cb72c3c436b1f08de124ae7bd05854794a40))

## [2.17.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.16.1...v2.17.0) (2026-11-11)


### Features

* add net11.0 target and pin SDK 11 ([#474](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/474)) ([03933db](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/03933dbe4feb29c65d817e5c99a8266ff16afe25))


### Documentation

* add context7.json to claim the library on Context7 ([#473](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/473)) ([783fd02](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/783fd02abb158dc9067ee51a7cda1a485663dfa0))

## [2.16.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.16.0...v2.16.1) (2026-11-11)


### Performance Improvements

* keep placeholder SQL in a static memo, not per instance ([#471](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/471)) ([3acb98a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/3acb98a38ed39f9432d83d76f07421c9b175d9a2))

## [2.16.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.15.0...v2.16.0) (2026-11-10)


### Features

* add table and column placeholders to Command and Query SQL ([774d531](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/774d531afd5989891dfa0591d44fba1dc26052bc))

## [2.15.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.14.0...v2.15.0) (2026-11-10)


### Features

* accept StringComparer.Ordinal in Contains on an array column ([#467](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/467)) ([8f5da2b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/8f5da2bfa1f9176aa0651cf84ea7a7661af2502f)), closes [#466](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/466)

## [2.14.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.13.0...v2.14.0) (2026-11-06)


### Features

* size a list result with Query ExpectedRows ([#458](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/458)) ([50f06ea](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/50f06ea6848c45733520b2af7f880be73eb1ac0a)), closes [#427](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/427)
* translate array column Contains, nullable Contains, Length and setter coalesce ([#457](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/457)) ([c196545](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c1965451e8c6a986456ff46be4eb44b6a2a77eac)), closes [#450](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/450) [#451](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/451) [#452](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/452) [#453](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/453) [#454](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/454)


### Bug Fixes

* report the compiler error of a [LinqQuery] companion that does not compile ([#455](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/455)) ([d849090](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/d849090fe6c5d9f767a0e35168bcc08d300db51b)), closes [#449](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/449)

## [2.13.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.12.0...v2.13.0) (2026-10-30)


### Features

* class value objects without a row shape read as one-column scalars ([#442](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/442)) ([792fe69](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/792fe6915b0cfbe2945eedb0bec620f009100939))
* value-type ids and value objects read as one-column scalars ([#441](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/441)) ([274cd32](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/274cd326219240d861367db51439f032eda8ca06)), closes [#429](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/429)


### Performance Improvements

* run BatchMode.Auto as one joined command on PostgreSQL ([f024317](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f0243171eacb885f749d98ae0243a413e67f7ee8))
* size a LINQ list by its literal Take ([f024317](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f0243171eacb885f749d98ae0243a413e67f7ee8))

## [2.12.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.11.2...v2.12.0) (2026-10-30)


### Features

* LINQ Select of one value into a list, and non-null date Min and Max ([#440](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/440)) ([e916d0b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e916d0b97daa01e401c8e591cfc030938f2336a7)), closes [#426](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/426)


### Tests

* measure the PostgreSQL allocation gates on the path most calls take ([#437](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/437)) ([e303887](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e3038870f39f7adc2e8e1ca34e245a49e2a932ad)), closes [#434](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/434)

## [2.11.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.11.1...v2.11.2) (2026-10-30)


### Performance Improvements

* require AdoNet.Async 1.5.6, which pools the reader wrapper's state machine ([#435](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/435)) ([4dad5b3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/4dad5b33a6f9e3586f802b584b72ba5e0baba157))

## [2.11.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.11.0...v2.11.1) (2026-10-30)


### Bug Fixes

* require AdoNet.Async 1.5.5 so generated code disposes provider readers ([#432](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/432)) ([205f41b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/205f41beb29b3d34314c9c6004a145f92fe97234))

## [2.11.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.10.2...v2.11.0) (2026-10-30)


### Features

* bind LINQ DateTime parameters as the column's declared storage ([#430](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/430)) ([6b95bce](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6b95bce99292ed33b2e555876e6a9428d6acd498)), closes [#403](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/403)
* read enums at query scalar position and scalar lists in tuples ([#428](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/428)) ([2d206ab](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/2d206ab90acbf9bcc814d90ab60b9d8a72d9747b)), closes [#410](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/410)


### Bug Fixes

* bind a string parameter compared with a jsonb column as jsonb in LINQ ([#424](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/424)) ([34093ec](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/34093ecb6eed83a281b65739eec9609859fd9114))


### Performance Improvements

* spell generated parameter names per dialect ([#431](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/431)) ([b380152](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/b3801520ffe9fc58ef6ac478567601236c713cb4)), closes [#351](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/351)

## [2.10.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.10.1...v2.10.2) (2026-10-29)


### Bug Fixes

* assert empty generator runs directly so the release publishes ([#422](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/422)) ([9bc16b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/9bc16b8d855fd8c44d2d950bd657b5a5b9aaa81e))

## [2.10.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.10.0...v2.10.1) (2026-10-29)


### Tests

* assert the empty-source run directly instead of through a snapshot ([#419](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/419)) ([ba3d6b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/ba3d6b83ea5a93d4e3d6e042a25f26b004aaa9f7))

## [2.10.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.9.0...v2.10.0) (2026-10-23)


### Features

* return non-nullable scalars and lists of a scalar from [Query] ([e73a639](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e73a639319b17f184673de64a7813f566673a5d1))


### Bug Fixes

* report unsupported [Query] return shapes as ZAO022 errors ([e73a639](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e73a639319b17f184673de64a7813f566673a5d1))

## [2.9.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.8.0...v2.9.0) (2026-10-23)


### Features

* delete rows with a LinqCommand ExecuteDelete chain ([40e5b28](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/40e5b28cb0254f173fb480d7217cc4fe2e4919d6))
* guard LINQ writes with xmin and row-version columns ([40e5b28](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/40e5b28cb0254f173fb480d7217cc4fe2e4919d6))
* let the entity map declare jsonb columns for LinqCommand setters ([40e5b28](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/40e5b28cb0254f173fb480d7217cc4fe2e4919d6))
* lock LINQ query rows with ForUpdate, SkipLocked and NoWait ([40e5b28](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/40e5b28cb0254f173fb480d7217cc4fe2e4919d6))
* update rows with LinqCommand ExecuteUpdate setters ([40e5b28](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/40e5b28cb0254f173fb480d7217cc4fe2e4919d6))

## [2.8.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.7.0...v2.8.0) (2026-10-22)


### Features

* load a parent with its children from a tuple LINQ companion ([39122b9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/39122b995bdbc612f20899f9b6d611e6aff069fd))
* map EF owned types as columns for LINQ queries ([39122b9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/39122b995bdbc612f20899f9b6d611e6aff069fd))
* translate IQuery Contains to an IN subquery ([39122b9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/39122b995bdbc612f20899f9b6d611e6aff069fd))

## [2.7.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.6.0...v2.7.0) (2026-10-22)


### Features

* bind float and double PostgreSQL arrays ([#397](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/397)) ([3becd6c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/3becd6c7f00a205d91eb3c86e33ebb7cd8b37036))

## [2.6.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.5.0...v2.6.0) (2026-10-22)


### Features

* let entity maps declare DateTime storage for exact LINQ Date ([#395](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/395)) ([d4e1717](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/d4e1717eda3fc554d3b6875fe517939e6a4065ec))
* report PostgreSQL-only types on repositories of another dialect ([#388](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/388)) ([69f147a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/69f147ae3b3fe3805697e15ff90f53fe5517ced3)), closes [#376](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/376)
* support Task&lt;double&gt; and Task&lt;decimal&gt; scalar results for Query methods ([6200398](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/620039889838bb0e2e71e845d59d06d3a8cf860c))
* tell computed properties from columns on referenced entities ([#389](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/389)) ([09d6500](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/09d65006df04358e6e01a50703afb879e87813b5))
* translate LINQ GroupBy, aggregates, Date and inner joins ([6200398](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/620039889838bb0e2e71e845d59d06d3a8cf860c))


### Bug Fixes

* order nulls as LINQ does in LINQ queries ([6200398](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/620039889838bb0e2e71e845d59d06d3a8cf860c))

## [2.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.4.1...v2.5.0) (2026-10-21)


### Features

* add compile-time LINQ queries with the ZeroAlloc.ORM.Linq package ([a32eac9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/a32eac968b5bfedef564c606e345ef0ffaf6568b))
* support Task&lt;bool&gt; and Task&lt;long&gt; scalar results for Query methods ([a32eac9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/a32eac968b5bfedef564c606e345ef0ffaf6568b))


### Bug Fixes

* bind null nullable enums as NULL instead of throwing or writing an empty string ([a32eac9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/a32eac968b5bfedef564c606e345ef0ffaf6568b))

## [2.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.4.0...v2.4.1) (2026-10-21)


### Documentation

* re-capture the 2.x benchmarks at 2.4.0 on an idle machine ([#382](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/382)) ([b61146a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/b61146a522e12fc1e991a0a18b436af6b4c7fb52))

## [2.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.3.4...v2.4.0) (2026-10-18)


### Features

* adopt an existing EF Core database with a migration baseline ([#373](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/373)) ([19ac828](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/19ac828b66cd4135cf1aa9995dfdc483f46198f0))
* bind [Json] strings as jsonb ([#380](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/380)) ([c8151f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c8151f2742e05da73a73d2b7c3c176241b389b6e))
* bind PostgreSQL arrays as parameters and columns ([#377](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/377)) ([f454cb9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f454cb9d28ae704b2efcc7efb256d4ab466c3335))


### Documentation

* add ZeroAlloc.ORM.Linq and ORM gaps designs ([#374](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/374)) ([a6e76e4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/a6e76e4523ebaabc2c1f11c8224bd0b95a89839f))

## [2.3.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.3.3...v2.3.4) (2026-10-16)


### Documentation

* link the live orm.zeroalloc.net docs site ([#363](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/363)) ([8bcd7a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/8bcd7a0ff7e68d4d721778d7a363c71a9940bcec))

## [2.3.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.3.2...v2.3.3) (2026-10-16)


### Documentation

* point the docs-site note at the open website issue ([#358](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/358)) ([6774f54](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6774f540764aacc2f45c69998b6ff512ba489ace))
* rewrite the readme as a product page ([#356](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/356)) ([6700530](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/670053038bf32caa1bf32e8e64bdf9fc64805575))

## [2.3.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.3.1...v2.3.2) (2026-10-15)


### Documentation

* re-capture the benchmarks on 2.x and capture postgres ([#352](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/352)) ([ea3a6eb](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/ea3a6eb13580ae1bae1db656196e8774a680d156)), closes [#344](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/344)
* rewrite the README for 2.x ([#345](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/345)) ([4bf12ce](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/4bf12ce16c1720ad0cd1a51d03fc58c0266631e6))


### Tests

* pin patched system.security.cryptography.pkcs for cve-2026-84008 ([#347](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/347)) ([cb5d674](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/cb5d674eb53a19c7be7dd6d63d0d5551ccded36c))

## [2.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.3.0...v2.3.1) (2026-10-12)


### Tests

* stop running NetFabric.Hyperlinq.Analyzer over emitted code ([#339](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/339)) ([01bc86b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/01bc86b72163b48cda9f2eebcc2cbeec27ccdec8))

## [2.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.2.1...v2.3.0) (2026-10-11)


### Features

* accept ValueTask&lt;T&gt; on [Query] and BulkInsert methods ([#334](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/334)) ([c391010](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c39101039b513976f2b79342cd77f2863b4b884d)), closes [#331](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/331)


### Bug Fixes

* emit every overload of a [Query] or [Command] method ([#333](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/333)) ([0d34219](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/0d342191ce956e4cad6bb45cd59110fe425efe03)), closes [#328](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/328)
* emit the streaming null-column finder as a class member ([#332](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/332)) ([dedf31b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/dedf31b38d8e955054f6c3f4900ba3e26f402df1)), closes [#327](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/327)

## [2.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.2.0...v2.2.1) (2026-10-11)


### Performance Improvements

* cache bulk insert chunk sql and hoist GetOrdinal out of row loops ([#329](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/329)) ([9c1a35c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/9c1a35c3cc8a62dc5d19c32594686b001853e5df))

## [2.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.1.1...v2.2.0) (2026-09-30)


### Features

* declare a repository's SQL dialect so ZAO015 checks [Param(DbType)] per provider ([#308](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/308)) ([f3cade1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f3cade129217b5db9de96330388197fb6e376fef)), closes [#248](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/248)
* scope migration versions by source so several sources migrate one database ([#310](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/310)) ([c0afab1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c0afab1cfd3b84561b024f61abf36440a114f1b4)), closes [#306](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/306)
* use the declared dialect for ZAO065 and report return values off SQL Server ([#309](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/309)) ([5742eb2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/5742eb225b661cc8ca230ecf05527b1a32103033)), closes [#307](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/307)


### Bug Fixes

* write generic arity and nesting into generated file names ([#304](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/304)) ([33836c7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/33836c78919ab5623f172c718107f7a10c069137)), closes [#303](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/303)

## [2.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.1.0...v2.1.1) (2026-09-28)


### Bug Fixes

* bind nullable value-object parameters through their inner value ([#299](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/299)) ([cb75e32](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/cb75e32d61b2f06b8634484bb920c4bb9ac8b381))
* report ZAO diagnostics at source locations #pragma can suppress ([#301](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/301)) ([676060c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/676060ca65e5faf9c4344d847d4cf9dc11f71186))

## [2.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.0.1...v2.1.0) (2026-09-27)


### Features

* support DateOnly and TimeOnly in parameters and materialization ([#281](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/281)) ([c3d5d75](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c3d5d7597cbb240b98f862dc17ba54bae45fb618)), closes [#256](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/256)


### Bug Fixes

* keep the rollback failure when a failed migration's rollback also throws ([#295](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/295)) ([addee45](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/addee4596275b88cf3e977628e6399ac4bf92e7b)), closes [#294](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/294)
* leave DbType unset for InputOutput TimeSpan against Postgres interval ([#282](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/282)) ([e19d4ac](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e19d4acddbd2fc494f99255e2084e99300b7602c)), closes [#255](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/255)
* ZAO002 now names the real defect for Scalar/Identity commands ([#288](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/288)) ([f924437](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f924437a2d465f14b46d04f17f9e75320caa8a09))


### Code Refactoring

* remove ErrorProne.NET, enforce readonly structs with IDE0250/IDE0251 ([#293](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/293)) ([41aec37](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/41aec376890d2ae84450ab82102b35854c73b8b3)), closes [#287](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/287)


### Tests

* replace FluentAssertions with AwesomeAssertions ([#286](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/286)) ([2fc6421](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/2fc6421803679baba2fd30ec97201bec94e07f36))
* run MultiResultSetBench.Dapper_AOT through Dapper.AOT ([#292](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/292)) ([e5dc887](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e5dc887875db7167a682ed5c2b80ae1bc5dc2535)), closes [#289](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/289)

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v2.0.0...v2.0.1) (2026-09-26)


### Bug Fixes

* bind the stored-procedure RETURN value as ParameterDirection.ReturnValue ([#259](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/259)) ([f86fcec](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f86fcecd5984e911ff4dc9699a3ad89b4aa761da))
* convert temporal stored-procedure outputs from provider default types ([#258](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/258)) ([92b2e5f](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/92b2e5f9ff47db45b0e7e22f83715797ff8c7bf2))
* dispatch nullable nested composites through their materialize factory ([#268](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/268)) ([d8ae370](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/d8ae370132b7a1098b7ad8d324f4b38f1995d041)), closes [#264](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/264)
* guard the bulkinsert identity readback against a null value ([#273](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/273)) ([6ce275f](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6ce275ff93380b0bdd2178bd8d96d9fc91959ece)), closes [#263](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/263)
* mark released analyzer rules and public api as shipped and automate the move ([#267](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/267)) ([fdc7173](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/fdc7173167395e2adf342d71226155241a715e33)), closes [#252](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/252)
* read sqlite numeric dates and time spans on the scalar path ([#269](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/269)) ([081574d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/081574d46cc7dbc3924640b68caf8de1ab5d1a12)), closes [#261](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/261)
* throw materialization exception for no-row scalars and match sqlite 10 time zones ([#271](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/271)) ([a5f8af7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/a5f8af76f1fadfa16af1a94f0bf21dcb884335e1)), closes [#260](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/260) [#265](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/265)
* throw on a null scalar result and parse sqlite text scalars ([#262](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/262)) ([0aa0b4a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/0aa0b4a19caae00cbdea4f628ff6ea596043288c))
* throw on a null stored-procedure output for a non-nullable tuple element ([#253](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/253)) ([047af6a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/047af6af65aca926904b5d0f1f682dc81ffd54bd))
* throw the documented exception for NULL in a non-nullable column ([#266](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/266)) ([3f249be](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/3f249bea60ac1f0912e5c4dff8e79d55418bb0a6)), closes [#249](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/249)


### Tests

* guard the diagnostics docs index against drift ([#251](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/251)) ([66052e1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/66052e189488d2f2f7c61198fdce965907cbc416)), closes [#242](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/242)

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.7.1...v2.0.0) (2026-09-25)


### ⚠ BREAKING CHANGES

* [Param(DbType)] now applies to input parameters, where it was previously ignored. A stale or wrong value now takes effect: AnsiString changes how SQL Server converts and seeks, and a DbType that does not fit the value throws at run time. ZAO066 also fails the build for a [Param] Name on a CancellationToken, transaction or BulkInsert collection parameter and for a [Param] DbType on a composite parameter, both silently ignored before.
* generated code sets DbParameter.ParameterName to the bare name, "id" rather than "@id", and MigrationRunner binds "version", "name" and "applied_at". SQL written with `@` placeholders needs no change on SQLite, PostgreSQL or SQL Server. Code that reads the name back is affected: interceptors, logging or tracing that expect "@id", and lookups such as Parameters["@id"], which Microsoft.Data.Sqlite does not normalise. See docs/migrating-to-v2.md.
* custom IMigrationDialect implementations must return version, name from SelectAppliedVersionsSql. The history table already stores name, since InsertAppliedVersionSql writes it. A migration source that yields two migrations with the same version is now rejected.

### Features

* emit parameter names without a provider prefix ([#234](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/234)) ([b3b3047](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/b3b3047bcc577dd5ba79c8bca1bb0f4411ff4447)), closes [#219](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/219)


### Bug Fixes

* build unique generator hint names from the full type name ([#237](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/237)) ([28ee29d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/28ee29d561343a2f378821d8511b329a2712829f))
* declare DbType and Size on stored-procedure output parameters ([#246](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/246)) ([7eeea1b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/7eeea1b783551351f1c2d98c40b1c89fd49ea9b1)), closes [#235](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/235)
* throw on a migration version collision instead of skipping it ([#231](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/231)) ([98d90c5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/98d90c53f757d1da8d3bbf83d1c49d272492460e)), closes [#230](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/230)
* wrap generated repositories in their containing partial types ([#240](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/240)) ([425c958](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/425c9582aa59e4ec5705f92387bd60a626dcd8c1)), closes [#238](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/238)

## [1.7.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.7.0...v1.7.1) (2026-09-22)


### Bug Fixes

* prefer a PAT for release-please, falling back to GITHUB_TOKEN ([#224](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/224)) ([0995f28](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/0995f2887659f91920469f48b99d09b795b1d4a1))

## [1.7.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.6.6...v1.7.0) (2026-09-22)


### Features

* add SqlServerMigrationDialect ([#220](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/220)) ([7787e53](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/7787e538d8b21c27354c6e53d4d6531af7f063db))

## [1.6.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.6.5...v1.6.6) (2026-09-20)


### Bug Fixes

* require AdoNet.Async 1.4.0 for the typed sync reader ([#211](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/211)) ([be8efee](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/be8efee8494158f2f56e4d2491a54722813edd5b))


### Tests

* make CompileSmokeTests actually bind before asserting ([#213](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/213)) ([bb72321](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/bb72321284995f969c83f1c06c7bd70cfef6a09e))

## [1.6.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.6.4...v1.6.5) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#207](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/207)) ([412941f](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/412941f4d427b0af24fc0371995330a4f7d09446))

## [1.6.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.6.3...v1.6.4) (2026-09-14)


### Bug Fixes

* **ci:** run the tests again on the .NET 10 SDK ([#190](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/190)) ([5076a16](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/5076a16f5a14ec688f8370e87774c848b238f77f))

## [1.6.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.6.2...v1.6.3) (2026-08-07)


### Bug Fixes

* **ci:** publish from release-please instead of a release event ([#166](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/166)) ([130844e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/130844e387b9b59599c7badb5e68d4bb7f9247c2))

## [1.6.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.6.1...v1.6.2) (2026-08-07)


### Tests

* **aot:** restore the ZA.Telemetry collision smoke (v0.6-CLN1) ([#161](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/161)) ([f655b11](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f655b110c0a76e9c3f6a39b386ecac5435b1e788))

## [1.6.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.6.0...v1.6.1) (2026-06-24)


### Bug Fixes

* **deps:** pin SQLitePCLRaw.lib.e_sqlite3 to 3.50.3 (CVE-2025-6965) ([#125](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/125)) ([8386b8d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/8386b8d522e8a3e5945f785f0345f614a48483dd))

## [1.6.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.5.0...v1.6.0) (2026-06-03)


### Features

* **generator:** recurse into composite InnerColumns for list result sets ([#115](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/115)) ([e1240bb](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e1240bb40b5188dd8aaabdca0a19e3f2a2ebc06d))

## [1.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.4.0...v1.5.0) (2026-06-03)


### Features

* IAsyncDbTransaction parameter support on [Command]/[Query] partial methods (v1.5) ([#111](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/111)) ([a42f784](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/a42f784af3330f1d5e28e549acff2639cdcecfe7))

## [1.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.3.0...v1.4.0) (2026-06-02)


### Features

* accept Task&lt;List&lt;T&gt;&gt; and Task&lt;IList&lt;T&gt;&gt; as top-level partial return shapes ([#109](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/109)) ([2952d6e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/2952d6ea07ea2e9e98f49d7536caf95598e6bb89))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.2.0...v1.3.0) (2026-06-02)


### Features

* CommandKind.BulkInsert -- chunked multi-row INSERT for v1.3 ([#106](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/106)) ([16e7dad](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/16e7dadadbfca0535f2dfc6a62753b9c95c0b9f4))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.1.0...v1.2.0) (2026-06-02)


### Features

* **generator:** support Task&lt;IReadOnlyList&lt;T&gt;&gt; as top-level partial return (closes [#102](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/102)) ([#104](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/104)) ([1d5fc2e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1d5fc2e25a8126f307bc2ba39f1e26ef56e29943))


### Bug Fixes

* **generator:** match partial-method declared accessibility on emit ([#101](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/101)) ([#103](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/103)) ([9a783a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/9a783a5ace6df5b2b1a25cf30626974ca6b7bcde))


### Documentation

* README CommandKind.Identity wording + cookbook test-fixture lifetime trap ([#100](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/100)) ([f04a171](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f04a1718a62d2daa5898f34ac0d08e5a9570cf95))

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v1.0.0...v1.1.0) (2026-06-01)


### Features

* v1.1 Phase A - MigrationRunner core + Sqlite ([#95](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/95)) ([732f145](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/732f1453f22586e752284727327921ba345f2527))
* v1.1 Phase B - PostgresMigrationDialect with pg_advisory_lock ([#96](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/96)) ([fe0556e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/fe0556eda3c0b93d00e8d033d624dd7d102d281f))
* v1.1 Phase C - cookbook migrations recipe ([#97](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/97)) ([4728a9c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/4728a9c2e87e7f84f7a77b8c4198254b771e257c))
* v1.1 Phase D - README + Shipped.txt promotion + backlog reconciliation ([#98](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/98)) ([37a06e7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/37a06e770768762460ed4d500d7c27593732c27d))


### Documentation

* **plan:** v1.1 implementation plan (MigrationRunner) ([#93](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/93)) ([91fb885](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/91fb885aff751e085ac5388c3dbe3db53f3fa532))

## [1.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v0.7.0...v1.0.0) (2026-06-01)


### ⚠ BREAKING CHANGES

* **release-please:** footers. The override is removed in the post-1.0 release-please reset (file as v1.0-CLN3 if it ships).

### Features

* v1.0 Phase A - cookbook polish + flat-row.md + provider-quirks.md ([#87](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/87)) ([459d7cd](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/459d7cd93f985f9376df502645c39db2607a776f))
* v1.0 Phase C - selected polish CLNs (bench async + ZAO050/062 tightening + ZAO064) ([#90](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/90)) ([486d886](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/486d886d9148d75e7676aac5f30348e06f9d1d0d))
* v1.0 Phase E - README + backlog reconciliation (release prep) ([#91](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/91)) ([b2e376f](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/b2e376f6636bd7eabc9e5c5382ae97a4fcd38464))


### Documentation

* **backlog:** file v0.7-CLN2 (bench async-parity) and annotate Sqlite results ([#85](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/85)) ([8690b53](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/8690b533b977cdaa480475ab1a8e45630ed0cfe2))
* **benchmarks:** capture first Sqlite BDN run + update README ([#83](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/83)) ([140b8a1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/140b8a1a608b16262db8f3dd3b4abb9b1e31bb1a))
* **plan:** correct v1.0 Phase B to wire into ZeroAlloc.Website monorepo ([#88](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/88)) ([c7e4935](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c7e4935e895a63beada2c4e8288f3bb6a867545d))
* **plan:** v1.0 implementation plan (polish + docs site + selected CLNs) ([#86](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/86)) ([785bd48](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/785bd489b31030f5719e43aab61e10f71a2fc880))
* prepare docs/ tree for rendering at orm.zeroalloc.net ([#89](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/89)) ([0fd9fd5](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/0fd9fd57229e8be8e4024d2bc961aeea0519ca5f))


### Miscellaneous

* **release-please:** force 1.0.0 for the API-freeze release ([#92](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/92)) ([711d0a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/711d0a0426ecbac1c198d53f6587d53beba17f55))

## [0.7.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v0.6.0...v0.7.0) (2026-06-01)


### Features

* v0.7 Phase A - BenchmarkDotNet suite (workloads + baselines) ([#76](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/76)) ([b8833ab](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/b8833ab6e835a293312cf485d0906818ef292888))
* v0.7 Phase B - ZA.Rest collision smoke (v1.0 gate) ([#77](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/77)) ([dc8d857](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/dc8d857c0df0ee6f3c4c554d5f2763f276c4a741))
* v0.7 Phase C - README + Quick Start polish ([#78](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/78)) ([464c9a4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/464c9a4a709f7d4bb64449e5e460a32aae9f3009))
* v0.7 Phase D - API review + PublicApiAnalyzers + v1.0 surface lock ([#81](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/81)) ([5f8bf51](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/5f8bf51c35fe18e167101d3882df08782d7fae1a))
* v0.7 Phase E - README + backlog reconciliation (release prep) ([#82](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/82)) ([7263fd6](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/7263fd681a60eb3cff87e8ae6f36948906b518ee))


### Documentation

* **plan:** v0.7 implementation plan (benchmarks + collision + API review) ([#74](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/74)) ([76a404e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/76a404e84f72985115608c4e03719fada984c32e))

## [0.6.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v0.5.0...v0.6.0) (2026-06-01)


### Features

* v0.6 Phase A — Postgres integration fixture via Testcontainers ([#68](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/68)) ([1d45801](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1d45801b8640b8091de5e4cb4c935ee3ed6a1761))
* v0.6 Phase B — diagnostics catalog audit (docs + tests + README table) ([#69](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/69)) ([c4ae424](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c4ae4242b808b0d7bf411f747d04ea14e35a973f))
* v0.6 Phase C - ZA.Telemetry observability cookbook recipe ([#70](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/70)) ([be1bdaf](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/be1bdafaec8168066deec740af7f00689791a4e0))
* v0.6 Phase D - backlog cleanup (GetOrdinal hoist + PR-title lint) ([#71](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/71)) ([fa9747a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/fa9747a38a55db5ddb362804babfff5516a0467a))
* v0.6 Phase E - README + backlog reconciliation (release prep) ([#72](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/72)) ([701aed4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/701aed4031428007a86998c0fd543c1cf105db34))


### Documentation

* **plan:** v0.6 implementation plan (Postgres fixture + diagnostics audit + observability) ([#66](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/66)) ([97f3e63](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/97f3e63c1afa550e5a5edd4c651946d99ec70e20))

## [0.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v0.4.0...v0.5.0) (2026-05-31)


### Features

* v0.5 Phase A — composite materialization (Money pattern) ([#60](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/60)) ([315e715](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/315e7159eab30f47ba2a61e1473d6c3f36145edd))
* v0.5 Phase C — nullable composite materialization + binding + ZAO050 ([#62](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/62)) ([6336e92](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6336e926fbc842f9f9466ca7b0443261cde7cf28))


### Documentation

* **plan:** v0.5 implementation plan (composites + Materialize factory) ([#58](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/58)) ([55c52c4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/55c52c4c3b32df8edae8a662a1bb16afb18bb372))

## [0.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v0.3.0...v0.4.0) (2026-05-31)


### Features

* v0.4 Phase A — [Command] foundation + NonQuery emit ([#50](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/50)) ([4b9f0e0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/4b9f0e02352ed85f49db6fbc76b5c899c3972ce0))
* v0.4 Phase B — [Command] Scalar emit ([#51](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/51)) ([3edd3cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/3edd3cb8ebefc3a92749060c1f278e07b2a84892))
* v0.4 Phase C — [Command] Identity emit ([#52](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/52)) ([20a5e1d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/20a5e1d00092eb4aba58daf00f51f402f9cdf065))
* v0.4 Phase D — [StoredProcedure] basic + multi-result-set ([#53](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/53)) ([63e080a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/63e080a9670b1cd833222ad4d24b5bf8046ceea9))
* v0.4 Phase E — named-tuple output parameters on [StoredProcedure] ([#54](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/54)) ([c8dcb7d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c8dcb7d43a4403b20844550b45a45eb2f9244587))
* v0.4 Phase F — final diagnostics (ZAO060 reserved + ZAO062) ([#55](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/55)) ([76a3f99](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/76a3f99df01602fb09c23eeafc562f6c3d69d152))
* v0.4 Phase H.1-H.2 — README + backlog reconciliation ([#57](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/57)) ([1c05303](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1c0530321d220a45eac39d73191d26deae86bb15))


### Documentation

* **cookbook:** add commands + stored-procedures recipes ([#56](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/56)) ([fc11988](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/fc11988198dafd0ada280810fc5d5acbdf4ede37))
* **plan:** v0.4 implementation plan (commands + sprocs) ([#49](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/49)) ([7bf379a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/7bf379a1b37a0e241fded5426d5687d0b3c233dd))

## [0.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v0.2.0...v0.3.0) (2026-05-31)


### Features

* **generator:** Phase B MultiResultSet emit (5 commits) ([#41](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/41)) ([f6fcf5b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/f6fcf5b8f826c781b082b4b13e55209a8934ef0c))
* v0.3 Phase C — IAsyncEnumerable&lt;T&gt; streaming emit ([#42](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/42)) ([1476a21](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1476a21888e98299193b232fe719db6eed0681a2))
* v0.3 Phase D — ZAO032/033 multi-result-set arity diagnostics ([#43](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/43)) ([4fa9fe1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/4fa9fe1c709da78f1ea58d678c6021e4370ee186))
* v0.3 Phase E + F.1-F.2 — multi-result tests, cookbook, README, backlog ([#44](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/44)) ([cfbff1d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/cfbff1dbe84946a946faaf334d12301ffb1e04d5))


### Bug Fixes

* **release-please:** force 0.3.0 across all four packages for v0.3 release ([#46](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/46)) ([e350bb0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e350bb063300a1b01687ad42acc4d5df2f78de1a))
* **release-please:** sync manifest with shipped NuGet versions ([#45](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/45)) ([1ea0f34](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1ea0f34525de1ed8bfc7aa9a37d64303e1af4dd3))


### Documentation

* **backlog:** file v0.3-CLN3 — IAsyncDbConnection.CanCreateBatch not forwarded for Sqlite ([6691fd3](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6691fd3fb78abc7fc36d61bb33276deaca78927c))
* **plan:** v0.3 implementation plan (multi-result + streaming) ([#38](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/38)) ([fa27787](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/fa27787a8927deedf6e5b568a0e8cdc27cd7d9cf))

## [0.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/compare/v0.1.0...v0.2.0) (2026-05-30)


### Features

* **abstractions:** re-add StoreAsStringAttribute for v0.2 enum support ([#27](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/27)) ([292dcb1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/292dcb1774a273b316aeaf1e04db93a108a727c3))
* **generator:** Phase E (DomainEntity) + F.1 (ZAO040) ([#33](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/33)) ([1030862](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/10308621591245f17a0af543d5a0f4bc4aaca07c))


### Documentation

* **design:** v0.6 uses ZA.Telemetry composition (no built-in ActivitySource) ([#25](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/25)) ([5ffe86b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/5ffe86be9150aec0f3461558b3ede1594f146e88))
* **plan:** v0.2 implementation plan (value-objects + enums + domain entities) ([#26](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/26)) ([72e110a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/72e110aa12b61a6b9b4a942a39ddd12b58f7bf3b))

## 0.1.0 (2026-05-30)


### ⚠ BREAKING CHANGES

* removed CommandAttribute, CommandKind, StoredProcedureAttribute, MaterializeAttribute, MaterializeStrategy, StoreAsStringAttribute from ZeroAlloc.ORM.Abstractions. Consumers using these types in v0.1.0-preview.x must remove the usages; they had no functional codegen anyway.

### R1

* Trim public API to v0.1 surface; add ZAO020/ZAO021 info diagnostics ([#10](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/10)) ([2dc6025](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/2dc6025ef277a8fd3f851bd90958044bb5d29c33))


### Features

* **abstractions:** add CommandAttribute + CommandKind enum ([2c1ac20](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/2c1ac20766e133f2ee67a417baebfb39ddfbdbcd))
* **abstractions:** add MaterializeAttribute + MaterializeStrategy enum ([9c46069](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/9c4606983fb9459a2322299e5b1c30d409653fe7))
* **abstractions:** add ParamAttribute ([12b8b00](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/12b8b00e3554d00f46be9364317fa29c3a30df53))
* **abstractions:** add QueryAttribute + BatchMode enum ([ba4c6f9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/ba4c6f9c8141b9c019a6f4e30352e41169554f46))
* **abstractions:** add StoreAsStringAttribute ([6235481](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/62354814715485d5b9ed170b0630102ba2b8f26c))
* **abstractions:** add StoredProcedureAttribute ([3c7543b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/3c7543bc5beb2b77f899a5c71e7844593488f851))
* **generator:** add diagnostic descriptor catalog ZAO001-ZAO009 ([a6b5340](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/a6b53402eb0beacd3a2fdcb666c57a314b7f3cd7))
* **generator:** add OrmGenerator skeleton (empty Initialize) ([7e2db26](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/7e2db26252869d43e8305a26dd9f33ca8c4dca16))
* **generator:** bind nullable primitive parameters with DBNull guard ([ca457a8](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/ca457a81b77ad226d2caebc2df93c913df4d23ce))
* **generator:** emit FlatRow materialization for positional records ([1074cc4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1074cc41d37a81286bd0ba4494158b37ac0e093a))
* **generator:** emit primitive parameter binding (int/string/decimal/Guid/DateTime/...) ([04a59dc](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/04a59dc9a2fe26a9953cffcfeddf1adc14ac4162))
* **generator:** emit Task&lt;int&gt; scalar materialization ([d5aaad1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/d5aaad1d53e6b66423f4b796622fd62a207e595f))
* **generator:** emit Task&lt;T?&gt; single-row scalar with null guards ([df6a024](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/df6a024caa7e6fc0e87c2b40fab3075ee10c7ef5))
* **generator:** emit ZAO001 when annotated method is not partial ([3281d5d](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/3281d5d5aeb87cd9330f838d76aa87d92d14d530))
* **generator:** emit ZAO002 when return type is unsupported ([39bd934](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/39bd934fce39f684efd7398f66b96c1a496435a2))
* **generator:** emit ZAO003 when containing type has no IAsyncDbConnection source ([1dd3086](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1dd30864749f8839e58e91c28897d04dd27ed2f8))
* **generator:** emit ZAO004 when containing type is not partial ([61e4e25](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/61e4e259df03efa23092bbd28e78a85f54fb046d))
* **generator:** emit ZAO005 when method has multiple ORM attributes ([35d6a06](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/35d6a061c6f998235fb86ef39606d907ab72d7b9))
* **generator:** emit ZAO006 when method has multiple CancellationToken parameters ([d8e7be1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/d8e7be1ea7ac4705c060cbdbf5cc93c0697d2f2a))
* **generator:** emit ZAO007 when IAsyncEnumerable return lacks [EnumeratorCancellation] ([afbdd74](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/afbdd74e41e87a9400e4eb17f8283c3521d4a828))
* **generator:** emit ZAO008 when multi-statement SQL has single-result return type ([83344f1](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/83344f18efaf727378b5fd9c59cc1062badb7df6))
* **generator:** emit ZAO009 when partial method declaration has redundant async keyword ([9e2d620](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/9e2d620c2d38eb2999005cc31d331dede1dbcf9f))
* **generator:** extend PrimitiveCatalog with DateTimeOffset, TimeSpan, byte[] ([855e4da](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/855e4da89c4b0b53144d8b609a8d64ef8da086dc))
* **generator:** honor [Param(Name)] for SQL-side parameter override ([c276914](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c276914e27e252dc7cdf740a2495338799059640))
* **generator:** resolve IAsyncDbConnection from primary-ctor/field/property ([fd36890](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/fd368909e64527e22c27b79dd82569873428b117))
* **generator:** scan [Query]-annotated methods, emit stub partial per containing type ([6e66c0a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6e66c0a39e8b2a28bfc3dc5c43464bbcaba02cfd))
* **orm:** add runtime exception types ([c3cff0c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c3cff0c93078fa5c76f8f774b1a51e8c57aaa66e))


### Bug Fixes

* **abstractions:** add IsExternalInit polyfill for netstandard2.0 target ([4cb5551](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/4cb55518632914a0b3e25c9bf419be5e770ccd4c))
* **generator:** drop this. prefix on connection access (primary ctor params not field-accessible) ([996d6e8](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/996d6e8e10e46c9739499347c0911eb5d3d9b694))
* **generator:** escape C# keyword parameter names with @ prefix in emit ([e2aa3d4](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/e2aa3d470b10012e25c93a42fddd154b760b9aed))
* **generator:** escape CancellationToken parameter name with @ when it's a keyword ([619f55a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/619f55ae1fd7603429c839076f7fe02ae6752f44))
* **generator:** preserve user parameter order and CancellationToken name in emit ([8f34d53](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/8f34d531d7508c13c4d0b959b99374652b24f302))
* **generator:** require System.Data.Async namespace for simple-name IAsyncDbConnection match ([3fc3b12](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/3fc3b1244d73185ae37f091b516cd82aaa0ca8ee))
* **generator:** tighten diagnostic checks (ZAO007 message + missing CT case, ZAO008 tuple detection) ([ff4072a](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/ff4072ac1beb30b83bf626e1e30f8964864ca9ac))
* **integration:** add ConfigureAwait(false) to async ops ([7541566](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/754156690ee52c7a0d9ed5a4c1915073766be1f0))


### Code Refactoring

* **abstractions:** drop unused GenericParameter target from MaterializeAttribute ([65ed2f9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/65ed2f91676575cb66590d63e91e976c6ef6b8c3))
* **generator-tests:** disambiguate PrimaryCtor snapshot to prove the branch fires ([377d474](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/377d474f8cb49fe58cb79d5ff71c7410dca68f74))
* **generator-tests:** simplify ModuleInitializer to use using directive ([2e9a676](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/2e9a676f62699780a9f38fb83ca4aa8935cec928))
* **generator:** add defensive Debug.Assert against empty repo methods ([43a1223](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/43a12236b63182ddf89c32c14d795768847f2a36))
* **generator:** clean up diagnostic plumbing post-3.2 ([4e5de76](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/4e5de767b754c25d993fcf074c81b710dc721955))
* **generator:** drop unused TypeDisplay field from primitive reader info ([d824781](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/d824781169a911e125f67e9f497daa0f83292101))
* **generator:** hoist ContainingTypeName + Namespace to QueryRepositoryModel ([83f45e6](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/83f45e66493bf72f939e3c15ae68fd5329498ac1))
* **generator:** wrap ImmutableArray in EquatableArray for cache correctness ([01d1ee7](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/01d1ee783a6dad4593739b319ada139535dc24a3))
* **packaging:** drop ORM.Analyzers from v0.1, hoist PrimitiveCatalog into TypeConversions ([#11](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/11)) ([7bfd7f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/7bfd7f2d230e9cd4fa67a5d47bdef6c634476fa7))


### Documentation

* **backlog:** mark v0.1 milestone complete ([105a004](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/105a00425dc1a0dedfbeaecf4b1b0a4da44f943f))
* **backlog:** record v0.1 implementation progress ([70e2f21](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/70e2f21de7b2a35c3be1e869cb871c8191babf48))
* **generator:** document first-match semantics in ResolveConnectionAccess ([bf78073](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/bf780733145abc30878b72512d9290999ebf7e8e))
* **generator:** document type-scoped emit and ZAO005 Query-only limitation ([023600e](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/023600eeaf9e3641dc8e04f29f01326f65849657))
* **plan:** apply corrections from review (versions, paths, polyfill, harness) ([6a3aef8](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6a3aef88bfb210b6cc2d852e9e5e4e6ca0b776bf))
* **plan:** forward plan post-v0.1-review (R1-R12 + milestone adjustments) ([#9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/issues/9)) ([37e6d18](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/37e6d180f78501d96493bd759260bd2558c2510d))
* **plan:** v0.1 milestone implementation plan ([d35a835](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/d35a83539288e1d38a342780d80d7879cedf3158))


### Tests

* **abstractions:** bootstrap xUnit test project ([fb3c089](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/fb3c089254b66b32c2b1b4212fd1961087a7b2a5))
* **aot:** add AOT smoke test consumer + activate CI gate ([1fdeedc](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/1fdeedc15997283ee0cc78f4e029c5cf21258dee))
* **generator:** add compile-smoke coverage for Param(Name) + nullable param emit ([6acebbf](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/6acebbffdca59c75f0f88efa9b8794e6c93e34a6))
* **generator:** add compile-smoke harness to catch emit semantic regressions ([406f4be](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/406f4bebbe578f40e7f9c811b7f632b71522359a))
* **generator:** bootstrap Verify.NET snapshot rig (build will fail until generator skeleton lands) ([9eded7b](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/9eded7b9b7b345b1741b7edf4e8f31be22ef2549))
* **generator:** lock Task&lt;int?&gt; nullable scalar snapshot ([30db555](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/30db555dc35dd6870fea77d7ae657fb8a09e5df7))
* **integration:** bootstrap Sqlite fixture for integration tests ([ad5e79c](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/ad5e79ce0b63e7b32f1e2ef6122097354d77c44d))
* **integration:** FlatRow round-trip against Sqlite (parameterless) ([73c5b77](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/73c5b7774880c858ca40a80e45e5ec45556b5f18))
* **integration:** primitive parameter round-trip suite ([c0ac5b9](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/c0ac5b90a9eac6b2b5410143df6aa069e7d8b3d1))
* **integration:** SELECT 42 returns 42 via Task&lt;int&gt; emit ([7007cc0](https://github.com/ZeroAlloc-Net/ZeroAlloc.ORM/commit/7007cc093b312cbddbe911a9756992d146ca27dc))
