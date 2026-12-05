<!-- GENERATED from api/<버전>/release-notes.json + ssot/release-map.yaml — 직접 수정 금지 -->
# 부록 A. 버전 역사와 마이그레이션

## 4.x → 5.0 마이그레이션

| 항목 | 종류 | 내용 | 다루는 장 |
|---|---|---|---|
| rel:5.0.0#37 | breaking | Now targets net10.0 and net11.0, version 4.9.1 was the last to target net8.0. | C00 |
| rel:5.0.0#38 | removed | Removed Gen.UInt4 to Gen.UInt2048, Gen.UInt[0, N-1] gives the same values. Gen.UInt128 now generates UInt128. | C05 |
| rel:5.0.0#39 | breaking | OneOfConst and FrequencyConst are now OneOf and Frequency overloads. | C07 |
| rel:5.0.0#40 | removed | Removed Check.ModelEqual; models default to Check.Equal, so bags count duplicates. | C14 |
| rel:5.0.0#41 | removed | Removed Dbg, IRegression and RegressionExtensions; Hash.Add takes collections. | C18 |
| rel:5.0.0#42 | removed | Removed GenOperationAsync<T>. Gen.Operation with an async lambda is a compile error. | C17 |
| rel:5.0.0#43 | removed | Removed Logging.LogProcessor and Logging.CreateLogger. | C13 |
| rel:5.0.0#44 | breaking | Renamed ILogger to ISampleLogger. | C13 |
| rel:5.0.0#45 | breaking | Spec checks return SpecReport<S>, Exhaustive takes writeLine first, and AtMost<T> takes times after over. | C22, C23 |
| rel:5.0.0#46 | breaking | SampleFaults reports FaultOutcome.NotFound, not NotDetected, for a fault it misses. | C24 |
| rel:5.0.0#47 | breaking | Generator fields such as Gen.Int.Uniform are readonly. | C05 |
| rel:5.0.0#48 | breaking | Gen.Short, .Int, .UInt, .Long, .ULong, .Int128, .UInt128, .Int.Positive and .Int.NonNegative range. | C05 |
| rel:5.0.0#49 | breaking | Array, Array2D, List, HashSet and ArrayUnique are extension properties for AOT. | C06 |
| rel:5.0.0#50 | breaking | Invalid Check settings and CsCheck_ environment variables throw, where they used to be clamped or ignored. | C13 |
| rel:5.0.0#51 | breaking | Now internal: Classifier, MedianEstimator, ThrowHelper, HashHelper, Timer types, Zigzag, Hash, MedianEstimate. | C21 |
| rel:5.0.0#52 | breaking | CsCheckException.Message no longer includes the inner exception's message. | C03 |
| rel:5.0.0#53 | breaking | Seeds and Check.Hash expected values change for Gen.Decimal, Gen.Double, Gen.Float. | C03, C18 |

## 버전별 릴리스 노트

NuGet 패키지의 nuspec releaseNotes에서 수집했습니다. 매핑된 항목에는 다루는 장을 적었습니다.

### 5.0.2 (2026-11-29)

- Fixed Check.Equal to compare FrozenSet, FrozenDictionary and subclasses of the known set and dictionary types as unordered collections. (다루는 장: C14)
- Fixed Check.Equality to still run when time is set below three. (다루는 장: C19)

### 5.0.1 (2026-11-03)

- Fixed type initializers for WebAssembly.
- Improved Spec.ConformExhaustive now fully parallel. (다루는 장: C25)

### 5.0.0 (2026-10-24)

- Added Native AOT support. (다루는 장: C00)
- Added Spec.ConformExhaustive: checks an implementation on every transition of the proof. (다루는 장: C25)
- Added a Self-loops column and SpecReport.Deadlock to Spec reports. (다루는 장: C22)
- Added Faster warmUp, Check.WarmUp and CsCheck_WarmUp: wait for tiered compilation to finish before measuring. (다루는 장: C20)
- Added net11 FrameworkTarget and Check.Equality support for C# union types. (다루는 장: C19)
- Added Gen.Select overloads for 9 to 16 generators. (다루는 장: C07)
- Added Gen.Int128, Gen.UInt128 and PCG.Next128. (다루는 장: C05, C11)
- Added range indexers to Gen.DateTime.Utc and Gen.DateTime.Local. (다루는 장: C05)
- Added Check.SingleLimit: Single stops after 1,000,000 tries instead of hanging. (다루는 장: C18)
- Improved Spec Sample, Conform and parallel Exhaustive speed. (다루는 장: C23, C25)
- Improved SampleModelBased speed: its classify table is counts only. (다루는 장: C14)
- Improved Check.Equal and Check.EqualUnordered speed for sets and bags. (다루는 장: C14)
- Improved SampleParallel speed with a model: replaying the model no longer starts a thread each time. (다루는 장: C16)
- Improved CsCheckException: InnerException is set, and the stack trace points at the test. (다루는 장: C03)
- Improved SelectMany: selectors can return IGen<R>. (다루는 장: C08)
- Improved Faster output: it shows the JIT mode, and warns when the code may be unoptimised tier 0. (다루는 장: C20)
- Improved Check.ChiSquared with Wilson-Hilferty correction. (다루는 장: C10)
- Improved settings validation. (다루는 장: C13)
- Fixed Gen.Decimal, Gen.Double and Gen.Float returning NaN or infinity, and varying by OS or .NET. (다루는 장: C05)
- Fixed Check.Equal for dictionaries, ImmutableArray, rank 3+ arrays, ReadOnlySet and strings. (다루는 장: C14)
- Fixed Sample hiding failures and printing the wrong value when the generator throws. (다루는 장: C03)
- Fixed SampleParallel false failures and seed replay. (다루는 장: C16)
- Fixed SampleModelBased writing timed operation tables when only writeLine is set. (다루는 장: C14)
- Fixed classify tables: Op1 counting Op10, a throwing writeLine, and overflow on long runs. (다루는 장: C10, C14)
- Fixed Gen.Frequency with negative weights or totals over int.MaxValue. (다루는 장: C07)
- Fixed Check.Hash with null strings, repeated HashStream.GetHashCode, and parallel test hosts. (다루는 장: C18)
- Fixed Check.Equality accepting an assignment setter that binds as a functional one. (다루는 장: C19)
- Fixed an action-scoped Spec.Fault applying to every action in sampled traces. (다루는 장: C24)
- Fixed Sample, Faster and Single threads losing AsyncLocal values and culture. (다루는 장: C13)
- Fixed Causal.Profile errors being far too small, and overflow on long runs. (다루는 장: C21)
- Fixed threads: 0 hanging; below 1 now means the default. (다루는 장: C13)
- Fixed Gen Faster favouring slower on large inputs: each function now gets its own freshly generated copy. (다루는 장: C20)
- Fixed FasterAsync for 8-tuple Gens having no writeLine. (다루는 장: C20)
- Fixed Faster returning before its threads stopped, and holding thread-pool threads for the whole run. (다루는 장: C20)
- Fixed Faster with a seed replaying the same inputs on every thread. (다루는 장: C20)
- BREAKING CHANGES:
- Now targets net10.0 and net11.0, version 4.9.1 was the last to target net8.0. (다루는 장: C00)
- Removed Gen.UInt4 to Gen.UInt2048, Gen.UInt[0, N-1] gives the same values. Gen.UInt128 now generates UInt128. (다루는 장: C05)
- OneOfConst and FrequencyConst are now OneOf and Frequency overloads. (다루는 장: C07)
- Removed Check.ModelEqual; models default to Check.Equal, so bags count duplicates. (다루는 장: C14)
- Removed Dbg, IRegression and RegressionExtensions; Hash.Add takes collections. (다루는 장: C18)
- Removed GenOperationAsync<T>. Gen.Operation with an async lambda is a compile error. (다루는 장: C17)
- Removed Logging.LogProcessor and Logging.CreateLogger. (다루는 장: C13)
- Renamed ILogger to ISampleLogger. (다루는 장: C13)
- Spec checks return SpecReport<S>, Exhaustive takes writeLine first, and AtMost<T> takes times after over. (다루는 장: C22, C23)
- SampleFaults reports FaultOutcome.NotFound, not NotDetected, for a fault it misses. (다루는 장: C24)
- Generator fields such as Gen.Int.Uniform are readonly. (다루는 장: C05)
- Gen.Short, .Int, .UInt, .Long, .ULong, .Int128, .UInt128, .Int.Positive and .Int.NonNegative range. (다루는 장: C05)
- Array, Array2D, List, HashSet and ArrayUnique are extension properties for AOT. (다루는 장: C06)
- Invalid Check settings and CsCheck_ environment variables throw, where they used to be clamped or ignored. (다루는 장: C13)
- Now internal: Classifier, MedianEstimator, ThrowHelper, HashHelper, Timer types, Zigzag, Hash, MedianEstimate. (다루는 장: C21)
- CsCheckException.Message no longer includes the inner exception's message. (다루는 장: C03)
- Seeds and Check.Hash expected values change for Gen.Decimal, Gen.Double, Gen.Float. (다루는 장: C03, C18)

### 5.0.0-rc2 (2026-10-14)

- Added Gen.Int128, Gen.UInt128 and PCG.Next128.
- Added Gen.Select overloads for 9 to 16 generators.
- Added range indexers to Gen.DateTime.Utc and Gen.DateTime.Local.
- Added Spec.ConformExhaustive: checks an implementation on every transition of the proof.
- Added Check.Equality support for C# union types on net11.
- Added a Self-loops column and SpecReport.Deadlock to Spec reports.
- Added Check.SingleLimit: Single stops after 1,000,000 tries instead of hanging.
- Added Faster warmUp, Check.WarmUp and CsCheck_WarmUp: wait for tiered compilation to finish before measuring.
- Added Native AOT support.
- Improved Spec Sample, Conform and parallel Exhaustive speed.
- Improved SampleModelBased speed: its classify table is counts only.
- Improved Check.Equal and Check.EqualUnordered speed for sets and bags.
- Improved SampleParallel speed with a model: replaying the model no longer starts a thread each time.
- Improved CsCheckException: InnerException is set, and the stack trace points at the test.
- Improved SelectMany: selectors can return IGen<R>.
- Improved Faster output: it shows the JIT mode, and warns when the code may be unoptimised tier 0.
- Improved Check.ChiSquared with Wilson-Hilferty correction.
- Improved settings validation.
- Fixed Gen.Decimal, Gen.Double and Gen.Float returning NaN or infinity, and varying by OS or .NET.
- Fixed Check.Equal for dictionaries, ImmutableArray, rank 3+ arrays, ReadOnlySet and strings.
- Fixed Sample hiding failures and printing the wrong value when the generator throws.
- Fixed SampleParallel false failures and seed replay.
- Fixed SampleModelBased writing timed operation tables when only writeLine is set.
- Fixed classify tables: Op1 counting Op10, a throwing writeLine, and overflow on long runs.
- Fixed Gen.Frequency with negative weights or totals over int.MaxValue.
- Fixed Check.Hash with null strings, repeated HashStream.GetHashCode, and parallel test hosts.
- Fixed Check.Equality accepting an assignment setter that binds as a functional one.
- Fixed an action-scoped Spec.Fault applying to every action in sampled traces.
- Fixed Sample, Faster and Single threads losing AsyncLocal values and culture.
- Fixed Causal.Profile errors being far too small, and overflow on long runs.
- Fixed threads: 0 hanging; below 1 now means the default.
- Fixed Gen Faster favouring slower on large inputs: each function now gets its own freshly generated copy.
- Fixed FasterAsync for 8-tuple Gens having no writeLine.
- Fixed Faster returning before its threads stopped, and holding thread-pool threads for the whole run.
- Fixed Faster with a seed replaying the same inputs on every thread.
- BREAKING CHANGES:
- Now targets net10.0 and net11.0, version 4.9.1 was the last to target net8.0.
- Removed Gen.UInt4 to Gen.UInt2048, Gen.UInt[0, N - 1] gives the same values. Gen.UInt128 now generates UInt128.
- OneOfConst and FrequencyConst are now OneOf and Frequency overloads.
- Removed Check.ModelEqual; models default to Check.Equal, so bags count duplicates.
- Removed Dbg, IRegression and RegressionExtensions; Hash.Add takes collections.
- Removed GenOperationAsync<T>; Gen.Operation with an async lambda is a compile error.
- Removed Logging.LogProcessor and Logging.CreateLogger.
- Renamed ILogger to ISampleLogger.
- Spec checks return SpecReport<S>, Exhaustive takes writeLine first, and AtMost<T> takes times after over.
- SampleFaults reports FaultOutcome.NotFound, not NotDetected, for a fault it misses.
- Generator fields such as Gen.Int.Uniform are readonly.
- Gen.Short, .Int, .UInt, .Long, .ULong, .Int128, .UInt128, .Int.Positive and .Int.NonNegative range.
- Array, Array2D, List, HashSet and ArrayUnique are extension properties for AOT.
- Invalid Check settings and CsCheck_ environment variables throw, where they used to be clamped or ignored.
- No longer public: Classifier, MedianEstimator, ThrowHelper, HashHelper, Timer types, Zigzag, Hash and MedianEstimate.
- CsCheckException.Message no longer includes the inner exception's message.
- Seeds and Check.Hash expected values change for Gen.Decimal, Gen.Double, Gen.Float.

### 5.0.0-rc1 (2026-10-11)

- Added Gen.Int128, Gen.UInt128 and PCG.Next128.
- Added Gen.Select overloads for 9 to 16 generators.
- Added range indexers to Gen.DateTime.Utc and Gen.DateTime.Local.
- Added Spec.ConformExhaustive: checks an implementation on every transition of the proof.
- Added a Self-loops column and SpecReport.Deadlock to Spec reports.
- Added Check.SingleLimit: Single stops after 1,000,000 tries instead of hanging.
- Added Faster warmUp, Check.WarmUp and CsCheck_WarmUp: wait for tiered compilation to finish before measuring.
- Added Native AOT support.
- Improved Spec Sample, Conform and parallel Exhaustive speed.
- Improved SampleModelBased speed: its classify table is counts only.
- Improved Check.Equal and Check.EqualUnordered speed for sets and bags: items are matched by hash code instead of pairwise.
- Improved SampleParallel speed with a model: replaying the model no longer starts a thread each time.
- Improved CsCheckException: InnerException is set, and the stack trace points at the test.
- Improved SelectMany: selectors can return IGen<R>.
- Improved Faster output: it shows the JIT mode, and warns when the code may be unoptimised tier 0.
- Fixed Gen.Decimal, Gen.Double and Gen.Float ranges throwing at 0, returning NaN or infinity, and varying by OS or .NET version.
- Fixed Check.Equal for dictionaries, ImmutableArray, rank 3+ arrays, ReadOnlySet and strings.
- Fixed Sample hiding failures and printing the wrong value when the generator throws.
- Fixed SampleParallel false failures and seed replay.
- Fixed SampleModelBased writing timed operation tables when only writeLine is set.
- Fixed classify tables: Op1 counting Op10, a throwing writeLine, and overflow on long runs.
- Fixed Gen.Frequency with negative weights or totals over int.MaxValue.
- Fixed Check.ChiSquared failing correct distributions.
- Fixed Check.Hash with null strings, repeated HashStream.GetHashCode, and parallel test hosts.
- Fixed Check.Equality accepting an assignment setter that binds as a functional one.
- Fixed an action-scoped Spec.Fault applying to every action in sampled traces.
- Fixed Sample, Faster and Single threads losing AsyncLocal values and culture.
- Fixed Causal.Profile errors being far too small, and overflow on long runs.
- Fixed threads: 0 hanging; below 1 now means the default.
- Fixed settings that ran nothing or hung, such as CsCheck_Iter=0 or Check.Threads = 0: they now throw, environment variables are read with the invariant culture, and booleans accept yes/no, y/n and 1/0 as well as true/false.
- Fixed Gen Faster favouring slower on large inputs: each function now gets its own freshly generated copy.
- Fixed FasterAsync for 8-tuple Gens having no writeLine.
- Fixed Faster returning before its threads stopped, and holding thread-pool threads for the whole run.
- Fixed Faster with a seed replaying the same inputs on every thread, which overstated sigma: the seed is now only the first input, as in Sample.
- BREAKING CHANGES:
- Now targets net10.0, version 4.9.1 was the last to target net8.0.
- Removed Gen.UInt4 to Gen.UInt2048, Gen.UInt[0, N - 1] gives the same values. Gen.UInt128 now generates UInt128.
- OneOfConst and FrequencyConst are now OneOf and Frequency overloads.
- Removed Check.ModelEqual; models default to Check.Equal, so bags count duplicates.
- Removed Dbg, IRegression and RegressionExtensions; Hash.Add takes collections.
- Removed GenOperationAsync<T>; Gen.Operation with an async lambda is a compile error.
- Removed Logging.LogProcessor and Logging.CreateLogger.
- Renamed ILogger to ISampleLogger.
- Spec checks return SpecReport<S>, Exhaustive takes writeLine first, and AtMost<T> takes times after over.
- SampleFaults reports FaultOutcome.NotFound, not NotDetected, for a fault it misses.
- Generator fields such as Gen.Int.Uniform are readonly.
- Gen.Short, Gen.Int, Gen.UInt, Gen.Long, Gen.ULong, Gen.Int128, Gen.UInt128, Gen.Int.Positive and Gen.Int.NonNegative return their extremes on about 1 draw in 64, to find boundary bugs: MinValue or MaxValue when signed, MaxValue otherwise. Exclude them with Where, or use a range.
- Array, Array2D, List, HashSet and ArrayUnique are extension properties, so they need using CsCheck, the Check settings such as Check.Iter are properties, and Faster and FasterAsync take a warmUp parameter: code built against 4.x needs rebuilding.
- Invalid Check settings and CsCheck_ environment variables throw, where they used to be clamped or ignored.
- No longer public: Classifier, MedianEstimator, ThrowHelper, HashHelper, the Timer types, Zigzag, and the Hash and MedianEstimate constructors.
- CsCheckException.Message no longer includes the inner exception's message.
- Seeds and Check.Hash expected values change for Gen.Decimal, Gen.Double, Gen.Float, about half of Gen.Seed values and about 1 in 64 default integer draws.

### 4.9.1 (2026-09-17)

- Fixed Spec mermaid { } encoding.
- Added Spec.Fault on action name parameters overload.
- Added Spec.Conform apply string? reason return instead of bool.

### 4.9.0 (2026-09-13)

- Added NEW Spec specification testing.
- Added allocation comparison to Faster.
- Added operation coverage and classify output to SampleModelBased.

### 4.8.0 (2026-08-03)

- Added Check.Equality IEqualityComparer, field checking, completeness and union support.

### 4.7.0 (2026-05-17)

- Added SampleModelBasedAsync.

### 4.6.2 (2026-03-09)

- Fixed classify sort stability.

### 4.6.1 (2026-03-01)

- Fixed Faster statistics locking.

### 4.6.0 (2026-02-18)

- Fixed numeric generator for max/min values.

### 4.5.0 (2025-12-12)

- Added minimum time to Faster output as an idea of timing and for additional diagnostics.
- Added Check.EqualUnordered.

### 4.4.1 (2025-08-26)

- Added Big O regression, may change a little and no documentation yet.

### 4.4.0 (2025-08-25)

- Added Big O regression, may change a little and no documentation yet.

### 4.3.0 (2025-05-27)

- Add Gen.DateTime.Utc and Gen.DateTime.Local.

### 4.2.1 (2025-05-06)

- Fix bad check initialization in ArrayUnique.

### 4.2.0 (2024-12-08)

- Added Uniform for Gen.UInt, Gen.Long and Gen.ULong.
- Added Gen.Seed.
- Added ShuffleSelect to transform List<Gen<T>> to Gen<List<T>>.

### 4.1.0 (2024-11-09)

- Added ILogger logging Sample parameter with Tyche logging implementation. Thanks @pppls
- Added Debug check to Faster.
- Improved PCG performance.

### 4.0.0 (2024-08-28)

- Added SampleParallel overloads using a sequencially run model for linearization.
- Added running operations sequentially before parallel to SampleParallel.
- Added maxSequentialOperations and maxParallelOperations parameters to SampleParallel.
- BREAKING CHANGES:
- Now targets net8.0, version 3.2.2 was the last to target net6.0.
- SampleConcurrent renamed to SampleParallel.
- GenOperation<Actual,Model> takes separate actions for actual and model.

### 3.2.2 (2024-05-11)

- Added option to Dbg.Time stats for completed and running.

### 3.2.1 (2024-05-11)

- Added Dbg.Time stats for completed and running.

### 3.2.0 (2024-04-27)

- Added SampleConcurrent Task Operation overloads.

### 3.1.0 (2023-12-09)

- More obvious stack trace for exceptions in user code.
- Added Faster IInvoke overload and 100 unrolling for IInvokes.
- Increased Faster % to two decimal places and added times ratios.

### 3.0.0 (2023-11-12)

- Improved generation for double, float and decimal. Mix of integer, fraction, exponential and evenly distributed.
- Improved Print for double, float and decimal. Displays small rounded fraction and exponential representation.
- Improved min size passing and shrinking.
- Improved validation.
- Improved XML documentation.
- Large performance improvements for Sample and Faster.
- Added optimised Timer functionality and funcless IInvoke.
- Added Gen<T>.Single() that generates a single random value.
- Added Gen.DateOnly and Gen.TimeOnly.
- BREAKING CHANGES:
- Example(predicate) renamed to Single(predicate).
- Removed SampleOne, use Sample(..., iter: 1, time: -2) instead.
- Removed Cast, use Select instead (better performance).
- Removed Create, create a : Gen<T> class instead.
- Removed SelectTuple.
- Removed Gen.Enumerable.
- Removed Gen.Int.Skew, Gen.UInt.Skew.
- Removed Gen.Double.Positive, Gen.Double.Normal etc.
- Tuples now have normal Item1, Item2 etc instead of V0, V1.
- Added max count to Where.
- WriteLine parameter consist across Sample and Faster.
- Now targets net6.0, 2.14.1 was the last to target netstandard2.0.

### 3.0.0-rc4 (2023-11-06)

- Improved generation for double, float and decimal. Mix of integer, fraction, exponential and evenly distributed.
- Improved Print for double, float and decimal. Displays small rounded fraction and exponential representation.
- Improved min size passing and shrinking.
- Large performance improvements for Sample and Faster.
- Added optimised Timer functionality and funcless IInvoke.
- Added Gen<T>.Single() that generates a single random value.
- BREAKING CHANGES:
- Example(predicate) renamed to Single(predicate).
- Removed SampleOne, use Sample(..., iter: 1, time: -2) instead.
- Removed Cast, use Select instead (better performance).
- Removed Create, create a : Gen<T> class instead.
- Removed SelectTuple.
- Removed Gen.Enumerable.
- Removed Gen.Double.Positive, Gen.Double.Normal etc.
- Added max count to Where.
- WriteLine parameter consist across Sample and Faster.
- Now targets net6.0, 2.14.1 was the last to target netstandard2.0.

### 3.0.0-rc3 (2023-11-02)

- Improved generation for double, float and decimal. Mix of integer, fraction, exponential and evenly distributed.
- Improved Print for double, float and decimal. Displays small rounded fraction and exponential representation.
- Improved min size passing and shrinking.
- Large performance improvements for Sample and Faster.
- Added optimised Timer functionality and funcless IInvoke.
- Added Gen<T>.Single() that generates a single random value.
- BREAKING CHANGES:
- Example(predicate) renamed to Single(predicate).
- Removed SampleOne, use Sample(..., iter: 1, time: -2) instead.
- Removed Cast, use Select instead (better performance).
- Removed Create, create a : Gen<T> class instead.
- Removed SelectTuple.
- Removed Gen.Enumerable.
- Removed Gen.Double.Positive, Gen.Double.Normal etc
- Added max count to Where.
- Now targets net6.0, 2.14.1 was the last to target netstandard2.0

### 3.0.0-rc2 (2023-10-29)

- Improved generation for double, float and decimal. Mix of integer, fraction, exponential and evenly distributed.
- Improved Print for double, float and decimal. Displays small rounded fraction and exponential representation.
- Improved min size passing and shrinking.
- Large performance improvements for Sample and Faster.
- Added optimised Timer functionality and funcless IInvoke.
- Added Gen<T>.Single() that generates a single random value.
- BREAKING CHANGES:
- Example(predicate) renamed to Single(predicate).
- Removed SampleOne, use Sample(..., iter: 1, time: -2) instead.
- Removed Cast, use Select instead (better performance).
- Removed Create, create a : Gen<T> class instead.
- Removed SelectTuple.
- Removed Gen.Enumerable.
- Removed Gen.Double.Positive, Gen.Double.Normal etc
- Added max count to Where.
- Now targets net6.0, 2.14.1 was the last to target netstandard2.0

### 3.0.0-rc1 (2023-10-23)

- Improved generation for double, float and decimal. Mix of integer, fraction, exponential and evenly distributed.
- Improved Print for double, float and decimal. Displays small rounded fraction and exponential representation.
- Improved min size passing and shrinking.
- Added optimised Timer functionality and funcless IInvoke.
- Performance improvements for Sample and Faster.
- Added Gen<T>.Single() that generates a single random value.
- BREAKING CHANGES:
- Example(predicate) renamed to Single(predicate).
- Removed SampleOne, use Sample(..., iter: 1, time: -2) instead.
- Removed Cast, use Select instead (better performance).
- Removed Create, create a : Gen<T> class instead.
- Removed SelectTuple.
- Removed Gen.Enumerable.
- Added max count to Where.

### 2.14.1 (2023-09-27)

- Fixed classify table bug, more precision for times, and added minimum and maximum.

### 2.14.0 (2023-09-24)

- Added classify table format output with timing.

### 2.13.1 (2023-09-18)

- Minor format bug fix in the classify overloads.

### 2.13.0 (2023-09-17)

- Added Sample classify overloads.
- Added Gen.Double.WithInt, Gen.Double.WithRational, Gen.Float.WithInt, Gen.Float.WithRational.

### 2.12.0 (2023-08-12)

- Run one thread using calling thread for sync Sample.

### 2.11.0 (2023-06-12)

- Added Null and Nullable Gens.

### 2.10.1 (2022-11-30)

- Improve Dbg.RegressionStream write performance.

### 2.10.0 (2022-07-12)

- Added SelectMany overloads to deconstruct tuples.
- Added rational Gen.Double[int, int, int].
- Sealed classes where possible.

### 2.9.2 (2022-07-08)

- Skipped needs to be a long.

### 2.9.1 (2022-06-28)

- FasterAsync timeout fix.

### 2.9.0 (2022-06-24)

- Added Gen.Recursive with depth parameter overload.

### 2.8.1 (2022-04-23)

- Below minimum size null collection fix.
- Sample reset exception on shrink fix.

### 2.8.0 (2022-03-20)

- Added up to 16 Gen.Select Gen parameters.
- Added up to 8 Sample and Faster tuple type parameters.

### 2.7.1 (2022-03-13)

- Added global default environment variable for Faster timeout.

### 2.7.0 (2022-02-27)

- Updated async Sample and Faster function now are SampleAsync and FasterAsync to avoid resolution conflicts.

### 2.6.0 (2022-02-26)

- Added async Faster functions.

### 2.5.0 (2022-02-12)

- Added async Sample methods.

### 2.4.2 (2022-01-22)

- Added AutoOutput to Dbg.

### 2.4.1 (2021-10-29)

- Added MedianEstimator PCHIP interpolation improvements.

### 2.4.0 (2021-10-16)

- Added Nonempty for collections.
- Added PCG performance improvements.
- Added MedianEstimator performance improvements.

### 2.3.2 (2021-06-30)

- Added Positive, Negative, NormalPositive, NormalNegative to Gen.Double and Gen.Single.

### 2.3.1 (2021-05-28)

- Added more Sample, Faster and Where tuple overloads.
- Added Dbg inline functions.

### 2.3.0 (2021-05-21)

- Added null support in regression testing.
- Added Dbg.Tee to perform an action inline.

### 2.2.4 (2021-05-04)

- Added Dbg.Time.Line.

### 2.2.3 (2021-05-04)

- Bug fix Dbg.Time.

### 2.2.2 (2021-05-03)

- Dbg.Time rework.

### 2.2.1 (2021-05-02)

- Bug fix Dbg.Time output and make multi-threaded as well as multi-level.

### 2.2.0 (2021-04-30)

- Added Check.Equality - check Equity, IEquatable and GetHashCode are consistent.
- Added Dbg.Time - simple multi level timer.
- Check.Hash IO performance improvement - only open hash file if hash code check fails.

### 2.1.0 (2021-04-22)

- Added Sample and Faster tuple to Action/Func overloads.
- Added DebugClassify to classify generator output.
- Added Dbg module to collect info, share data and functions and regression test code while debugging.
- Bug fix add Check.Faster hints for all Faster functions.
- Bug fix for Hash file same process multiple runs.

### 2.0.0 (2021-04-02)

- Added Check.SampleModelBased - simple model-based random testing.
- Added Check.SampleMetamorphic - simple two path random testing.
- Added Check.SampleConcurrent - concurrency testing with full shrinking.
- Added Causal.Profile - causal profiling.
- Added Gen.Select overloads.
- Added Gen.Int.Positive and Gen.Int.NonNegative.
- Added Gen.Recursive.
- Added Gen.Clone.
- Added Check.Faster hints for time resolution and inconsistent results.
- Added Check.Hash support for multiple per method.
- Added documentation xml file.
- Changed Size to an out parameter instead of tuple return value.
- Changed Check.Hash cache file to UTF8 strings.
- Changed Check.Hash d.p. and s.f. to top level.
- Replaced IGen interface with covariant IGen<out T>.
- Split Gen.OneOf into OneOf and OneOfConst.
- Split Gen.Frequency into Frequency and FrequencyConst.
- Removed Check.Sample older multithreading functions.

### 2.0.0-rc2 (2021-03-28)

- Added Check.SampleModelBased.
- Added Check.SampleMetamorphic.
- Added Check.SampleConcurrent.
- Added Gen.Select overloads.
- Added Gen.Int.Positive and Gen.Int.NonNegative.
- Added Gen.Recursive.
- Added Gen.Clone.
- Added Check.Faster hints for time resolution and inconsistent results.
- Added Check.Hash support for multiple per method.
- Added documentation xml file.
- Changed Size to an out parameter instead of tuple return value.
- Changed Check.Hash cache file to UTF8 strings.
- Changed Check.Hash d.p. and s.f. to top level.
- Replaced IGen interface with covariant IGen<out T>.
- Split Gen.OneOf into OneOf and OneOfConst.
- Split Gen.Frequency into Frequency and FrequencyConst.
- Removed Check.Sample older multithreading functions.

### 2.0.0-rc1 (2021-03-18)

- Added Check.SampleModelBased and Check.SampleConcurrent.
- Added more Gen.Select overloads.
- Added Gen.Int.Positive and Gen.Int.NonNegative.
- Added Gen.Deferred.
- Added documentation xml file.
- Changed Size to an out parameter instead of tuple return value.
- Replaced IGen interface with covariant IGen<out T>.
- Split Gen.OneOf into OneOf and OneOfConst.
- Split Gen.Frequency into OneOf and FrequencyConst.
- Removed older Check.Sample multithreading functions.

### 1.1.3 (2021-02-27)

- Decimal invalid values bug fix.
- Strong name the assembly.

### 1.1.2 (2020-12-17)

- Median estimator bug fix and clear interquartile range.

### 1.1.1 (2020-11-26)

- Shift size up 32 for collections. Gives priority to smaller collections.

### 1.1.0 (2020-11-20)

- Added Date, ArrayUnique and Shuffle including picking r from n permutations.
- Added clearer seed use message in exception.
- Added shrunk sample exception message for simple types and print optional parameter to write your own.
- Bug fix for total run count when using a seed.

### 1.0.0 (2020-10-21)

- Added CsCheck_Threads environment configuration.
- Hash change of function signature for consistency and clarity. No change to the hash algorithm.
- Performance improvements.

### 0.9.8 (2020-10-01)

- Bug fix for Hash. Breaking change for the hash code.

### 0.9.7 (1900-01-01)

- Bug fix for Hash when there are no roundings.

### 0.9.6 (2020-09-29)

- Refactor of Hash to auto optimise rounding offset.
- Added to Hash rounding to significant figures as well as decimal places.
- Added OneTwo to Single and Double.

### 0.9.5 (2020-09-25)

- Added NonNegative and NormalNonNegative to Single, Double and Decimal.
- Make Hash file caching thread safe for parallel running.

### 0.9.4 (2020-09-17)

- MedianEstimator float bug fix.

### 0.9.3 (2020-09-14)

- Added best round offset to Hash.

### 0.9.2 (2020-09-12)

- Added raiseexception to Faster.
- Added round offset to Hash.

### 0.9.1 (2020-08-24)

- Added Skew to UInt, Int and Double.
- Added repeat to Faster.

### 0.9.0 (2020-08-11)

- Added TimeSpan, DateTimeOffset and Guid.
- Shortened seed string.
- Added Regression Testing - Example and Hash.

### 0.8.2 (2020-07-17)

- Added Enumerable and SortedDictionary

### 0.8.1 (2020-07-16)

- Added HashSet and Dictionary

### 0.8.0 (2020-07-16)

- Added DateTime, Enum and Cast

### 0.7.0 (2020-07-15)

- Multithreading testing

### 0.6.1 (2020-07-14)

- Environment variables rename

### 0.6.0 (2020-07-13)

- Added Array2D.

### 0.5.0 (2020-07-11)

- Faster assertEqual and output.
- Array and List to classes [s, e] range.
- Added where and more selects.

### 0.4.0 (2020-07-10)

- Gen, Sample and Faster are all about complete.
- More tests and docs to come.
- API up for discussion.

### 0.3.0-preview (2020-07-09)

- Gen and Sample are close to complete.
- Faster next.
- API up for discussion.

### 0.2.3-preview (2020-07-08)

- Try icon

### 0.2.2-preview (2020-07-07)

- Try icon

### 0.2.1-preview (2020-07-07)

- Try icon

### 0.2.0-preview (2020-07-06)

- Starting to take shape with some tests

### 0.1.0-preview (2020-07-02)

- Coming Soon...
