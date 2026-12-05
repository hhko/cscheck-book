<!-- GENERATED from api/<버전>/manifest.json + coverage.json + ssot/curriculum.yaml — 직접 수정 금지 -->
# 부록 B. 공개 API 레퍼런스, 커버리지

CsCheck 5.0.2 (net10.0, net11.0), 타입 73개, 패밀리 458개, 멤버 761개

범위 안 패밀리 273개, 계획 매핑 273개, 코드 사용 273개 (100.0%)

## causal

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `Causal` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Causal profiling functionality. |
| `Causal.Profile` | method | 2 | C21 | ✓ | Run causal profiling on a the code in action for a number of iterations or time. |
| `Causal.Region` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `Causal.Region.Name` | field | 1 | C21 | ✓ |  |
| `Causal.Region.OnSince` | field | 1 | 제외: internal-detail: Causal 영역 구현용 멤버입니다. | — |  |
| `Causal.Region.Start` | field | 1 | 제외: internal-detail: Causal 영역 구현용 멤버입니다. | — |  |
| `Causal.Region.TotalDelay` | field | 1 | 제외: internal-detail: Causal 영역 구현용 멤버입니다. | — |  |
| `Causal.RegionEnd` | method | 1 | C21 | ✓ | Marks the end of causal profiling region. |
| `Causal.RegionStart` | method | 1 | C21 | ✓ | Marks the start of causal profiling region. |
| `Causal.Result` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `Causal.Result..ctor` | constructor | 1 | 제외: compiler-generated: Profile이 만들어 돌려주는 결과 타입입니다. | — |  |
| `Causal.Result.Output` | method | 1 | C21 | ✓ |  |
| `Causal.Result.Row` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `Causal.Result.Row..ctor` | constructor | 1 | 제외: compiler-generated: Profile이 만들어 돌려주는 결과 타입입니다. | — |  |
| `Causal.Result.Row.Count` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.N10` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.N15` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.N20` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.N5` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.P10` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.P5` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.Region` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Row.Time` | field | 1 | C21 | ✓ |  |
| `Causal.Result.Rows` | field | 1 | C21 | ✓ |  |
| `Causal.Result.ToString` | method | 1 | C21 | ✓ |  |

## check

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `Check` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Main random testing Check functions. |
| `Check.AllocAll` | property | 1 | C20 | ✓ | Measure Faster allocations across all threads rather than just the measuring thread (default false). |
| `Check.AreClose` | method | 3 | C04 | ✓ | Check if two doubles are within the given absolute and relative tolerance. |
| `Check.BigO` | method | 2 | C21, C34 | ✓ |  |
| `Check.ChiSquared` | method | 1 | C10 | ✓ | Assert actual is in line with expected using a chi-squared test to sigma. |
| `Check.Conform` | method | 2 | C25 | ✓ | Check a real implementation conforms to the specification on sampled traces. The same random walk drives both; after every step performs the action on the implementation and returns whether what it did agrees with the model state the specification reached. Any disagreement shrinks to the shortest trace. This is testing, not refinement: compares whichever fields you choose, over the traces generated, so a clean run means no counterexample was found rather than none exists. |
| `Check.ConformExhaustive` | method | 2 | C25, C33 | ✓ | Check a real implementation conforms to the specification on every transition of its reachable state space, rather than on sampled traces. The space is enumerated as CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) enumerates it, proving the requirements on the way, and then for every state in breadth first order a fresh implementation is driven down a shortest path to it and one step further on each action enabled there, with comparing it to the model after every step. So a clean run means the implementation took every transition the model has and agreed on each, and a divergence is reported on a shortest path to it, with no shrinking needed. |
| `Check.Equal` | method | 1 | C14 | ✓ | Default equal implementation. Handles most collections ordered unless the type is well known Set or Dictionary or elements are KeyValuePairs. |
| `Check.EqualSkip` | method | 1 | C20 | ✓ | Don't check equality just return true. |
| `Check.EqualUnordered` | method | 1 | C14 | ✓ | Equal check unordered. |
| `Check.Equality` | method | 3 | C19, C31 | ✓ | Check an System.Collections.Generic.IEqualityComparer`1 Equals and GetHashCode are consistent. |
| `Check.Exhaustive` | method | 2 | C22, C26, C33 | ✓ | Enumerate the whole reachable state space breadth first, returning any violation with a shortest path to it instead of throwing. Use this to assert that a requirement is genuinely falsifiable. |
| `Check.Faster` | method | 20 | C20, C27, C34 | ✓ | Assert the first function is faster than the second to a given sigma. |
| `Check.FasterAsync` | method | 18 | C20 | ✓ | Assert the first function is faster than the second to a given sigma. |
| `Check.Faults` | method | 1 | C24, C33 | ✓ | Mutation testing for the specification itself. Each declared CsCheck.Spec`1.Fault(System.String,System.Func{`0,`0,System.Boolean},System.Func{`0,`0,`0}) is injected in turn and the state space re-explored. A fault that no requirement catches means a requirement is missing; a requirement that catches no fault is a candidate for being too weak. |
| `Check.Hash` | method | 1 | C18, C31 | ✓ | Check a hash of a series of values. Cache values on a correct run and fail with stack trace at first difference. |
| `Check.Iter` | property | 1 | C13 | ✓ | The number of iterations to run in the sample (default 100). |
| `Check.Mermaid` | method | 1 | C22, C33 | ✓ | The reachable state graph in Mermaid flowchart syntax, for a model small enough to look at. Terminal states, dead ends and truncated states are styled differently, so they are visible without reading a table. |
| `Check.Print` | method | 4 | C03, C14 | ✓ | Small decimal string representation. |
| `Check.Replay` | property | 1 | C16 | ✓ | The number of times to retry the seed to reproduce a SampleParallel fail (default 100). |
| `Check.Sample` | method | 25 | C00, C01, C02, C03, C10, C12, C15, C19, C28, C31 | ✓ | Sample the gen calling the assert each time across multiple threads. Shrink any exceptions if necessary. |
| `Check.SampleAsync` | method | 24 | C17, C32, C34 | ✓ | Sample the gen calling the predicate each time across multiple threads. Shrink any exceptions if necessary. |
| `Check.SampleFaults` | method | 1 | C24 | ✓ | Mutation testing for a specification whose state space is too large to close. Each declared CsCheck.Spec`1.Fault(System.String,System.Func{`0,`0,System.Boolean},System.Func{`0,`0,`0}) is injected in turn and the specification walked randomly, and the shallowest violation found is reported. CsCheck.Check.Faults``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) is strictly better where it can run, it proves a fault is undetectable rather than failing to find it, so reach for this only when CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) gives up. |
| `Check.SampleMetamorphic` | method | 1 | C15 | ✓ | Sample metamorphic (two path) operations on a random initial state checking that both paths are equal. If not the failing initial state and sequence will be shrunk down to the shortest and simplest. |
| `Check.SampleModelBased` | method | 7 | C14, C32 | ✓ | Sample model-based operations on a random initial state checking that actual and model are equal. If not the failing initial state and sequence will be shrunk down to the shortest and simplest. |
| `Check.SampleModelBasedAsync` | method | 7 | C17 | ✓ | Sample model-based operations on a random initial state checking that actual and model are equal. If not the failing initial state and sequence will be shrunk down to the shortest and simplest. |
| `Check.SampleParallel` | method | 14 | C16, C32 | ✓ | Sample operations on a random initial state in parallel. The result is compared against the result of the possible sequential permutations. At least one of these permutations result must be equal for the parallel execution to have been linearized successfully. If not the failing initial state and sequence will be shrunk down to the shortest and simplest. |
| `Check.Seed` | property | 1 | C03, C12 | ✓ | The initial seed to use for the first iteration. |
| `Check.Sigma` | property | 1 | C20 | ✓ | The sigma to use for Faster (default 6). |
| `Check.Single` | method | 3 | C18, C31 | ✓ | Generate a single random example. |
| `Check.SingleLimit` | property | 1 | C18 | ✓ | The number of Single Gen iterations before throwing an exception. |
| `Check.Threads` | property | 1 | C13 | ✓ | The number of threads to run the sample on (default number logical CPUs). |
| `Check.Time` | property | 1 | C13 | ✓ | The number of seconds to run the sample, or -1 to run Iter iterations (default -1). |
| `Check.Timeout` | property | 1 | C20 | ✓ | The timeout in seconds to use for Faster (default 60 seconds). |
| `Check.Ulps` | property | 1 | C04 | ✓ | The number of ulps to approximate to when printing doubles and floats. |
| `Check.UlpsBetween` | method | 1 | C04 | ✓ | Absolute difference between two doubles in ulps. |
| `Check.WarmUp` | property | 1 | C20 | ✓ | Warm up Faster code until the JIT has finished optimising it before measuring (default false). |
| `Check.WhereLimit` | property | 1 | C07 | ✓ | The number of Where Gen iterations before throwing an exception. |

## engine

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `PCG` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | PCG is a family of simple fast space-efficient statistically good algorithms for random number generation. |
| `PCG..ctor` | constructor | 2 | C11 | ✓ |  |
| `PCG.Next` | method | 2 | C11 | ✓ |  |
| `PCG.Next128` | method | 2 | C11 | ✓ |  |
| `PCG.Next64` | method | 2 | C11 | ✓ |  |
| `PCG.Parse` | method | 1 | C11 | ✓ |  |
| `PCG.Seed` | property | 1 | C11 | ✓ |  |
| `PCG.State` | field | 1 | C11 | ✓ |  |
| `PCG.Stream` | property | 1 | C11 | ✓ |  |
| `PCG.ThreadPCG` | property | 1 | C11 | ✓ |  |
| `PCG.ToString` | method | 2 | C11 | ✓ |  |
| `Size` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Size representation of Gen generated data. |
| `Size..ctor` | constructor | 2 | C11 | ✓ |  |
| `Size.Add` | method | 1 | C11 | ✓ |  |
| `Size.Append` | method | 1 | C11 | ✓ |  |
| `Size.Below` | method | 1 | C11 | ✓ |  |
| `Size.I` | field | 1 | C11 | ✓ |  |
| `Size.IsLessThan` | method | 1 | C11 | ✓ |  |
| `Size.Next` | field | 1 | C11 | ✓ |  |

## equality

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `EqualityFields<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | A builder for the compared and ignored fields tested by CsCheck.Check.Equality``1(CsCheck.Gen{``0},System.Func{CsCheck.EqualityFields{``0},CsCheck.EqualityFields{``0}},System.String,System.Int64,System.Int32,System.Int32,System.Func{System.ValueTuple{``0,``0},System.String}). Each field takes a setter (a functional setter or an in-place System.Action`2) and a value generator. To test a compared field the generator must be able to produce two meaningfully-different values for it; for a field with normalized equality (rounding, tolerance, case) either generate values that stay distinct once set or pass a matching comparer. |
| `EqualityFields<T>..ctor` | constructor | 1 | 제외: compiler-generated: Check.Equality가 만들어 넘겨주는 빌더입니다. | — |  |
| `EqualityFields<T>.Case` | method | 2 | C19 | ✓ | Add a case (arm) of a sum type whose arm payload type is a subtype of (e.g. an abstract record hierarchy, class hierarchy, or subtype-based One-of). The case predicate and the down/up projections are derived automatically, so only the arm's fields need to be declared. Use the four-argument overload for sum types whose arms are not subtypes of . For a C# type, whose arms are not subtypes, declare the arms with the union Case that takes the arm-to-union conversion (reached through the union Equality or Union overload). |
| `EqualityFields<T>.Compared` | method | 2 | C19 | ✓ | Add a field that is expected to be included in equality. Changing it must make two equal instances unequal. |
| `EqualityFields<T>.Ignored` | method | 2 | C19 | ✓ | Add a field that is expected to be excluded from equality. Changing it must keep two equal instances equal. |
| `EqualityFields<T>.Union` | method | 3 | C19 | ✓ | Descend into a sum-typed field of and return a builder whose CsCheck.UnionFields`2.Case``1(System.Func{CsCheck.EqualityFields{``0},CsCheck.EqualityFields{``0}}) declares each arm. The arm type is constrained to be a subtype of the field type , giving compile-time safety that only real arms are declared. For a field that is a C# (arms not subtypes) use the union Union overload, whose arm builder derives the projections from the union. |

## generators

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `Gen` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Provides a set of static methods for composing generators. |
| `Gen.Bool` | field | 1 | C05 | ✓ | Generator for bool. |
| `Gen.Byte` | field | 1 | C04, C05 | ✓ | Generator for byte. |
| `Gen.Char` | field | 1 | C02, C05 | ✓ | Generator for char. |
| `Gen.Clone` | method | 1 | C08 | ✓ | Create a second exact clone by running the generator again with the same seed. |
| `Gen.Const` | method | 2 | C07 | ✓ | Create a constant generator. |
| `Gen.Date` | field | 1 | C05 | ✓ | Generator for Date. |
| `Gen.DateOnly` | field | 1 | C05 | ✓ | Generator for DateOnly. |
| `Gen.DateTime` | field | 1 | C05 | ✓ | Generator for DateTime. |
| `Gen.DateTimeOffset` | field | 1 | C05 | ✓ | Generator for DateTimeOffset. |
| `Gen.Decimal` | field | 1 | C05 | ✓ | Generator for decimal. |
| `Gen.Dictionary` | method | 1 | C06 | ✓ |  |
| `Gen.Double` | field | 1 | C04, C05 | ✓ | Generator for double. |
| `Gen.Enum` | method | 1 | C05 | ✓ | Create a generator for an enum. |
| `Gen.Float` | field | 1 | C05 | ✓ | Generator for float. |
| `Gen.Frequency` | method | 2 | C07, C30 | ✓ | Create a generator where the element is generated by one of the generators weighted by the frequency. |
| `Gen.Guid` | field | 1 | C05 | ✓ | Generator for Guid. |
| `Gen.Int` | field | 1 | C00, C01, C02, C05 | ✓ | Generator for int, with MinValue or MaxValue on about 1 draw in 64. |
| `Gen.Int128` | field | 1 | C05 | ✓ | Generator for Int128, with MinValue or MaxValue on about 1 draw in 64. |
| `Gen.Long` | field | 1 | C04, C05 | ✓ | Generator for long, with MinValue or MaxValue on about 1 draw in 64. |
| `Gen.Null` | method | 1 | C07 | ✓ | Create a generator making the class element nullable. |
| `Gen.Nullable` | method | 1 | C07 | ✓ | Create a generator making the struct element nullable. |
| `Gen.OneOf` | method | 2 | C07, C09 | ✓ | Create a generator where the element is generated from one of the generators. |
| `Gen.Operation` | method | 8 | C14, C16 | ✓ |  |
| `Gen.Recursive` | method | 4 | C09 | ✓ | Recursively generate a type. |
| `Gen.SByte` | field | 1 | C05 | ✓ | Generator for sbyte. |
| `Gen.Seed` | field | 1 | C11 | ✓ | Generator for a PCG seed. |
| `Gen.Select` | method | 30 | C04, C07, C08, C09, C30 | ✓ | Projects each element of a generator into a new form. |
| `Gen.SelectMany` | method | 17 | C08 | ✓ | Projects each element of a generator to a new generator and flattens into one generator. |
| `Gen.Short` | field | 1 | C05 | ✓ | Generator for short, with MinValue or MaxValue on about 1 draw in 64. |
| `Gen.Shuffle` | method | 10 | C08 | ✓ | Create a generator by shuffling the generated elements. |
| `Gen.ShuffleSelect` | method | 6 | C08 | ✓ | Create a generator by shuffling the generator elements and generating each. |
| `Gen.Single` | field | 1 | C05, C10 | ✓ | Generator for float. |
| `Gen.SortedDictionary` | method | 1 | C06 | ✓ |  |
| `Gen.String` | field | 1 | C01, C02, C05 | ✓ | Generator for string. |
| `Gen.TimeOnly` | field | 1 | C05 | ✓ | Generator for TimeOnly. |
| `Gen.TimeSpan` | field | 1 | C05 | ✓ | Generator for TimeSpan. |
| `Gen.UInt` | field | 1 | C05 | ✓ | Generator for uint, with MaxValue on about 1 draw in 64. |
| `Gen.UInt128` | field | 1 | C05 | ✓ | Generator for UInt128, with MaxValue on about 1 draw in 64. |
| `Gen.ULong` | field | 1 | C05 | ✓ | Generator for ulong, with MaxValue on about 1 draw in 64. |
| `Gen.UShort` | field | 1 | C05 | ✓ | Generator for ushort. |
| `Gen.Where` | method | 8 | C03, C07 | ✓ | Filters the elements of a generator based on a predicate. |
| `Gen<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Data and Size generator from a PCG random number generator. |
| `Gen<T>..ctor` | constructor | 1 | 제외: mechanical: 추상 클래스의 생성자이며 상속할 때 암묵적으로 호출됩니다. | — |  |
| `Gen<T>.Generate` | method | 1 | C11 | ✓ |  |
| `Gen<T>.Metamorphic` | method | 2 | C15 | ✓ |  |
| `Gen<T>.Operation` | method | 8 | C14 | ✓ |  |
| `GenArray2D<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenArray2D<T>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenArray2D<T>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenArray2D<T>.Nonempty` | property | 1 | C06 | ✓ | Generate a non-empty 2d array of lengths in the range 1 to 128 inclusive. |
| `GenArray2D<T>.this[]` | indexer | 2 | C06 | ✓ |  |
| `GenArray<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenArray<T>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenArray<T>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenArray<T>.Nonempty` | property | 1 | C06 | ✓ | Generate a non-empty array of length in the range 1 to 128 inclusive. |
| `GenArray<T>.this[]` | indexer | 3 | C06 | ✓ | Generate an array of fixed length. |
| `GenArrayUnique<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenArrayUnique<T>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenArrayUnique<T>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenArrayUnique<T>.Nonempty` | property | 1 | C06 | ✓ | Generate a unique non-empty array of length in the range 1 to 128 inclusive. |
| `GenArrayUnique<T>.this[]` | indexer | 3 | C06 | ✓ | Generate a unique array of fixed length. |
| `GenBool` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | — |  |
| `GenBool..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenBool.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenByte` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenByte..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenByte.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenByte.this[]` | indexer | 1 | C05 | ✓ | Generate byte uniformly distributed in the range to both inclusive. |
| `GenChar` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenChar..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenChar.AlphaNumeric` | field | 1 | C05 | ✓ |  |
| `GenChar.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenChar.this[]` | indexer | 2 | C05 | ✓ | Generate char uniformly distributed in the range to both inclusive. |
| `GenDate` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenDate..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDate.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDate.this[]` | indexer | 1 | C05 | ✓ | Generate Date uniformly distributed in the range to both inclusive. |
| `GenDateOnly` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenDateOnly..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateOnly.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateOnly.this[]` | indexer | 1 | C05 | ✓ | Generate DateOnly uniformly distributed in the range to both inclusive. |
| `GenDateTime` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Generate DateTime with DateTimeKind.Unspecified. |
| `GenDateTime..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTime.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTime.Local` | field | 1 | C05 | ✓ | Generate DateTime with DateTimeKind.Local. |
| `GenDateTime.Utc` | field | 1 | C05 | ✓ | Generate DateTime with DateTimeKind.Utc. |
| `GenDateTime.this[]` | indexer | 1 | C05 | ✓ | Generate DateTime uniformly distributed in the range to both inclusive. |
| `GenDateTimeLocal` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Generate DateTime with DateTimeKind.Local. |
| `GenDateTimeLocal..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTimeLocal.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTimeLocal.this[]` | indexer | 1 | C05 | ✓ | Generate DateTime uniformly distributed in the range to both inclusive. |
| `GenDateTimeOffset` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | — |  |
| `GenDateTimeOffset..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTimeOffset.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTimeUtc` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Generate DateTime with DateTimeKind.Utc. |
| `GenDateTimeUtc..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTimeUtc.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDateTimeUtc.this[]` | indexer | 1 | C05 | ✓ | Generate DateTime uniformly distributed in the range to both inclusive. |
| `GenDecimal` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenDecimal..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDecimal.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDecimal.Unit` | field | 1 | C05 | ✓ |  |
| `GenDecimal.this[]` | indexer | 1 | C05 | ✓ | Generate decimal in the range to . |
| `GenDictionary<K, V>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenDictionary<K, V>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDictionary<K, V>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDictionary<K, V>.Nonempty` | property | 1 | C06 | ✓ | Generate a non-empty Dictionary of length in the range 1 to 128 inclusive. |
| `GenDictionary<K, V>.this[]` | indexer | 3 | C06 | ✓ | Generate a Dictionary of fixed length. |
| `GenDouble` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenDouble..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDouble.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenDouble.OneTwo` | field | 1 | C05 | ✓ | In the range 1.0 &lt;= x &lt; 2.0. |
| `GenDouble.Special` | field | 1 | C05 | ✓ | With more special values like nan, inf, max, epsilon, -2, -1, 0, 1, 2. |
| `GenDouble.Unit` | field | 1 | C05 | ✓ | In the range 0.0 &lt;= x &lt; 1.0. |
| `GenDouble.this[]` | indexer | 1 | C05 | ✓ | Generate double in the range to . |
| `GenExtensions` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenExtensions.Array` | property | 1 | C04, C06 | ✓ | Generator for an array of |
| `GenExtensions.Array2D` | property | 1 | C06 | ✓ | Generator for a two dimensional array of |
| `GenExtensions.ArrayUnique` | property | 1 | C06 | ✓ | Generator for a unique array of |
| `GenExtensions.HashSet` | property | 1 | C06 | ✓ | Generator for a HashSet of |
| `GenExtensions.List` | property | 1 | C06 | ✓ | Generator for a List of |
| `GenFloat` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenFloat..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenFloat.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenFloat.OneTwo` | field | 1 | C05 | ✓ | In the range 1.0f &lt;= x &lt; 2.0f. |
| `GenFloat.Special` | field | 1 | C05 | ✓ | With more special values like nan, inf, max, epsilon, -2, -1, 0, 1, 2. |
| `GenFloat.Unit` | field | 1 | C05 | ✓ | In the range 0.0f &lt;= x &lt; 1.0f. |
| `GenFloat.this[]` | indexer | 1 | C05 | ✓ | Generate float in the range to . |
| `GenGuid` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | — |  |
| `GenGuid..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenGuid.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenHashSet<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenHashSet<T>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenHashSet<T>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenHashSet<T>.Nonempty` | property | 1 | C06 | ✓ | Generate a non-empty HashSet of length in the range 1 to 128 inclusive. |
| `GenHashSet<T>.this[]` | indexer | 3 | C06 | ✓ | Generate a HashSet of fixed length. |
| `GenInt` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenInt..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenInt.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenInt.NonNegative` | field | 1 | C05 | ✓ | Generate a non-negative int in the range 0 to int.MaxValue inclusive, with MaxValue on about 1 draw in 64. |
| `GenInt.Positive` | field | 1 | C05 | ✓ | Generate a positive int in the range 1 to int.MaxValue inclusive, with MaxValue on about 1 draw in 64. |
| `GenInt.Uniform` | field | 1 | C05 | ✓ | Generate an int uniformly distributed with all values. |
| `GenInt.this[]` | indexer | 1 | C00, C05 | ✓ | Generate int uniformly distributed in the range to both inclusive. |
| `GenInt128` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenInt128..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenInt128.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenInt128.Uniform` | field | 1 | C05 | ✓ | Generate an Int128 uniformly distributed with all values. |
| `GenInt128.this[]` | indexer | 1 | C05 | ✓ | Generate Int128 uniformly distributed in the range to both inclusive. |
| `GenList<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenList<T>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenList<T>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenList<T>.Nonempty` | property | 1 | C06 | ✓ | Generate a non-empty List of length in the range 1 to 128 inclusive. |
| `GenList<T>.this[]` | indexer | 3 | C06 | ✓ | Generate a List of fixed length. |
| `GenLong` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenLong..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenLong.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenLong.Uniform` | field | 1 | C05 | ✓ | Generate a long uniformly distributed with all values. |
| `GenLong.this[]` | indexer | 1 | C05 | ✓ | Generate long uniformly distributed in the range to both inclusive. |
| `GenMap<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenMap<T>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenMap<T>.BeginInvoke` | method | 1 | 제외: compiler-generated: 대리자 타입에 컴파일러가 만드는 멤버입니다. | — |  |
| `GenMap<T>.EndInvoke` | method | 1 | 제외: compiler-generated: 대리자 타입에 컴파일러가 만드는 멤버입니다. | — |  |
| `GenMap<T>.Invoke` | method | 1 | 제외: compiler-generated: 대리자 타입에 컴파일러가 만드는 멤버입니다. | — |  |
| `GenMetamorphic` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenMetamorphic.Create` | method | 1 | C15 | ✓ |  |
| `GenMetamorphic<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenMetamorphic<T>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenOperation` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenOperation.Create` | method | 8 | C14 | ✓ |  |
| `GenOperation<Actual, Model>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenOperation<Actual, Model>.AddOpNumber` | field | 1 | 제외: internal-detail: 연산 이름에 번호를 붙일지 정하는 내부 설정입니다. | — |  |
| `GenOperation<Actual, Model>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenOperation<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenOperation<T>.AddOpNumber` | field | 1 | 제외: internal-detail: 연산 이름에 번호를 붙일지 정하는 내부 설정입니다. | — |  |
| `GenOperation<T>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenOperationAsync` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenOperationAsync.Create` | method | 4 | C17 | ✓ |  |
| `GenOperationAsync<Actual, Model>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenOperationAsync<Actual, Model>.AddOpNumber` | field | 1 | 제외: internal-detail: 연산 이름에 번호를 붙일지 정하는 내부 설정입니다. | — |  |
| `GenOperationAsync<Actual, Model>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenSByte` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenSByte..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenSByte.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenSByte.this[]` | indexer | 1 | C05 | ✓ | Generate sbyte uniformly distributed in the range to both inclusive. |
| `GenSeed` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | — |  |
| `GenSeed..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenSeed.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenShort` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenShort..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenShort.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenShort.this[]` | indexer | 1 | C05 | ✓ | Generate short uniformly distributed in the range to both inclusive. |
| `GenSortedDictionary<K, V>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenSortedDictionary<K, V>..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenSortedDictionary<K, V>.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenSortedDictionary<K, V>.Nonempty` | property | 1 | C06 | ✓ | Generate a non-empty SortedDictionary of length in the range 1 to 128 inclusive. |
| `GenSortedDictionary<K, V>.this[]` | indexer | 3 | C06 | ✓ | Generate a SortedDictionary of fixed length. |
| `GenString` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenString..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenString.AlphaNumeric` | field | 1 | C05 | ✓ |  |
| `GenString.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenString.this[]` | indexer | 4 | C02, C05 | ✓ | Generate string with length in the range to both inclusive. |
| `GenTimeOnly` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenTimeOnly..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenTimeOnly.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenTimeOnly.this[]` | indexer | 1 | C05 | ✓ | Generate TimeOnly uniformly distributed in the range to both inclusive. |
| `GenTimeSpan` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenTimeSpan..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenTimeSpan.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenTimeSpan.this[]` | indexer | 1 | C05 | ✓ | Generate TimeSpan uniformly distributed in the range to both inclusive. |
| `GenUInt` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenUInt..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenUInt.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenUInt.Uniform` | field | 1 | C05 | ✓ | Generate a uint uniformly distributed with all values. |
| `GenUInt.this[]` | indexer | 1 | C05 | ✓ | Generate uint uniformly distributed in the range to both inclusive. |
| `GenUInt128` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenUInt128..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenUInt128.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenUInt128.Uniform` | field | 1 | C05 | ✓ | Generate a UInt128 uniformly distributed with all values. |
| `GenUInt128.this[]` | indexer | 1 | C05 | ✓ | Generate UInt128 uniformly distributed in the range to both inclusive. |
| `GenULong` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenULong..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenULong.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenULong.Uniform` | field | 1 | C05 | ✓ | Generate a ulong uniformly distributed with all values. |
| `GenULong.this[]` | indexer | 1 | C05 | ✓ |  |
| `GenUShort` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `GenUShort..ctor` | constructor | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenUShort.Generate` | method | 1 | 제외: mechanical: Gen.* 프로퍼티가 돌려주는 생성기 타입의 생성자와 Generate 재정의입니다. 사용자는 Gen.Int 같은 진입점을 씁니다. | — |  |
| `GenUShort.this[]` | indexer | 1 | C05 | ✓ | Generate ushort uniformly distributed in the range to both inclusive. |

## logging

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `ISampleLogger` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `ISampleLogger.WrapAssert` | method | 4 | C13 | ✓ |  |
| `Logging` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `Logging.CreateTycheLogger` | method | 1 | C13 | ✓ |  |

## misc

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `BigO` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `BigO.Constant` | field | 1 | C21 | ✓ |  |
| `BigO.Cubic` | field | 1 | C21 | ✓ |  |
| `BigO.Exponential` | field | 1 | C21 | ✓ |  |
| `BigO.Linear` | field | 1 | C21 | ✓ |  |
| `BigO.Linearithmic` | field | 1 | C21 | ✓ |  |
| `BigO.Logarithmic` | field | 1 | C21 | ✓ |  |
| `BigO.Quadratic` | field | 1 | C21 | ✓ |  |
| `BigO.Quartic` | field | 1 | C21 | ✓ |  |
| `CsCheckException` | type | 1 | C01, C03 | ✓ |  |
| `CsCheckException..ctor` | constructor | 2 | 제외: internal-detail: 라이브러리가 던지는 예외이며 사용자가 만들지 않습니다. | — |  |
| `IGen<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `IGen<T>.Generate` | method | 1 | C08, C11 | ✓ |  |
| `UnionFields<T, TField>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | A builder returned by CsCheck.EqualityFields`1.Union``1(System.Func{`0,``0},System.Func{`0,``0,`0}) that declares the arms of a sum-typed field. Implicitly converts back to the parent CsCheck.EqualityFields`1. |
| `UnionFields<T, TField>.Case` | method | 1 | C19 | ✓ | Declare an arm of the sum-typed field. must be a subtype of the field type. |
| `UnionFields<T, TField>.op_Implicit` | operator | 1 | C19 | ✓ | Return the parent builder to continue declaring fields. |
| `UnionFields<T>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | A builder that scopes case declarations for a C# type , handed to the fields callback of the union Equality and Union overloads. Because the union type is fixed on the builder, CsCheck.UnionFields`1.Case``1(System.Func{``0,`0},System.Func{CsCheck.EqualityFields{``0},CsCheck.EqualityFields{``0}}) needs only the arm type and its arm-to-union conversion; the arm predicate and down-projection are derived from the union's stored value. Implicitly converts back to the parent CsCheck.EqualityFields`1. |
| `UnionFields<T>.Case` | method | 1 | C19 | ✓ | Declare an arm of the union. The arm's compared/ignored fields are declared against the arm payload type and are only exercised on instances of this arm. |
| `UnionFields<T>.op_Implicit` | operator | 1 | C19 | ✓ | Return the parent builder to continue declaring arms. |

## performance

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `IInvoke` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `IInvoke.Invoke` | method | 1 | C20 | ✓ |  |
| `IInvoke<T, R>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ |  |
| `IInvoke<T, R>.Invoke` | method | 1 | C20 | ✓ |  |
| `MedianEstimate` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Median estimate with error. Supports mathematical operators. |
| `MedianEstimate.Error` | field | 1 | C21 | ✓ |  |
| `MedianEstimate.Median` | field | 1 | C21 | ✓ |  |
| `MedianEstimate.ToString` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `MedianEstimate.op_Division` | operator | 1 | C21 | ✓ |  |
| `MedianEstimate.op_Multiply` | operator | 1 | C21 | ✓ |  |
| `MedianEstimate.op_Subtraction` | operator | 1 | C21 | ✓ |  |

## regression

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `Hash` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Functionality for hash testing data with detailed information of any changes. |
| `Hash.Add` | method | 36 | C18 | ✓ |  |
| `Hash.GetHashCode` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `Hash.OFFSET_SIZE` | field | 1 | 제외: internal-detail: Hash 파일 형식의 내부 상수입니다. | — |  |
| `HashStream` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | A stream for hash testing. |
| `HashStream..ctor` | constructor | 1 | C18 | ✓ |  |
| `HashStream.CanRead` | property | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.CanSeek` | property | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.CanWrite` | property | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.Flush` | method | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.GetHashCode` | method | 1 | C18 | ✓ |  |
| `HashStream.Length` | property | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.Position` | property | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.Read` | method | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.Seek` | method | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.SetLength` | method | 1 | 제외: mechanical: Stream 추상 멤버의 필수 재정의입니다(쓰기 전용 스트림). | — |  |
| `HashStream.Write` | method | 1 | C18 | ✓ |  |

## spec

| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |
|---|---|---|---|---|---|
| `FaultOutcome` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | The possible outcomes of one fault injection run. |
| `FaultOutcome.Caught` | field | 1 | C24 | ✓ | A requirement detected the fault. CsCheck.SpecFaultResult.CaughtBy names it. |
| `FaultOutcome.Inconclusive` | field | 1 | C24 | ✓ | The exhaustive search gave up before closing the state space, so it is unknown whether the fault is detectable. The fault appears in CsCheck.SpecFaultsReport.Inconclusive. Declare a CsCheck.Spec`1.Boundary(System.Func{`0,System.Boolean}) or reduce the model to make the search conclusive. |
| `FaultOutcome.NotDetected` | field | 1 | C24 | ✓ | The exhaustive search closed without finding a violation: the fault is proved undetectable in the model. CsCheck.SpecFaultResult.CaughtBy is null. |
| `FaultOutcome.NotFound` | field | 1 | C24 | ✓ | The walks CsCheck.Check.SampleFaults``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32,System.Boolean) sampled found no violation. Unlike CsCheck.FaultOutcome.NotDetected this proves nothing: a requirement may still detect the fault on a walk that was not sampled. CsCheck.SpecFaultResult.CaughtBy is null. |
| `Spec` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | Entry point for building a CsCheck.Spec`1. |
| `Spec.From` | method | 1 | C22 | ✓ | Start a specification from an initial model state. |
| `Spec<S>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | An executable specification: a pure transition system plus named requirements quoted from a document. The same spec can be explored exhaustively (CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean)) or randomly (CsCheck.Check.Sample``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32)), mutated (CsCheck.Check.Faults``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean)), or run against a real implementation on sampled traces (CsCheck.Check.Conform``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32)) or on every transition (CsCheck.Check.ConformExhaustive``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Func{``1,``1})). |
| `Spec<S>..ctor` | constructor | 1 | 제외: mechanical: Spec.From으로 만듭니다. | — | An executable specification: a pure transition system plus named requirements quoted from a document. The same spec can be explored exhaustively (CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean)) or randomly (CsCheck.Check.Sample``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32)), mutated (CsCheck.Check.Faults``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean)), or run against a real implementation on sampled traces (CsCheck.Check.Conform``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32)) or on every transition (CsCheck.Check.ConformExhaustive``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Func{``1,``1})). |
| `Spec<S>.Action` | method | 4 | C22 | ✓ | An action with no argument, enabled only when holds. is the relative probability of being picked by CsCheck.Check.Sample``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32) among the enabled actions; CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) ignores it. Raise it for actions that open up the state space and lower it for ones that end a trace, or a cheap always-enabled terminator will eat most of the sampling budget. |
| `Spec<S>.AtMost` | method | 2 | C23 | ✓ | May hold on at most steps of any one execution: "at most three retries", "the resource is created at most once". CsCheck.Spec`1.Never(System.String,System.String,System.Func{`0,`0,System.Boolean}) is the of zero case, expressed separately because it needs no counter. |
| `Spec<S>.Boundary` | method | 1 | C23 | ✓ | The region of the state space to explore. States reached from inside it are still checked, so a requirement violated by the step that leaves the boundary is still found; those states are just not expanded. Use this when a model has no sound abstraction that makes it finite: CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) then still closes, and the result is the scoped claim "no violation is reachable without leaving the boundary" rather than the nothing you get from hitting maxStates. Prefer saturating a counter where you can - that makes higher values the same state, which generalises the proof instead of scoping it. |
| `Spec<S>.Fault` | method | 3 | C24 | ✓ | A deliberate defect used by CsCheck.Check.Faults``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) to check the requirements are strong enough. When holds over a step the resulting state is replaced by . |
| `Spec<S>.GenTrace` | method | 1 | C25 | ✓ | Generator for random walks of the specification, for composing into other tests. |
| `Spec<S>.Invariant` | method | 1 | C22 | ✓ | Must hold in the initial state and after every step. |
| `Spec<S>.Never` | method | 2 | C22 | ✓ | Must never hold over any step. Coverage is “every step”, so this form cannot tell you the interesting case was missed. Use the on: overload when you want a "NEVER" if that action never ran. |
| `Spec<S>.NeverAfter` | method | 2 | C23 | ✓ | Once has held, must not hold on any later step. The mirror of CsCheck.Spec`1.Precedes(System.String,System.String,System.Func{`0,`0,System.Boolean},System.Func{`0,`0,System.Boolean}), for the many specifications that say a state is reached and then never left: once initialised never uninitialised, once committed never rolled back, once a value is cached never a miss. Holding on the same step is not a violation. |
| `Spec<S>.Precedes` | method | 2 | C23 | ✓ | must never hold over a step unless held at or before it. |
| `Spec<S>.Print` | method | 1 | C22 | ✓ | How to render a model state in reports and counterexamples. |
| `Spec<S>.Reachable` | method | 1 | C22 | ✓ | Must hold in at least one reachable state. The dual of CsCheck.Spec`1.Invariant(System.String,System.String,System.Func{`0,System.Boolean}), and the guard against a model so over-constrained that it cannot reach the case you care about - which is the failure mode that makes every other requirement pass for the wrong reason. CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) fails when the state space closes without this ever holding, which is a proof of unreachability; CsCheck.Check.Sample``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32) can only report it as never seen. |
| `Spec<S>.Response` | method | 2 | C23 | ✓ | Bounded response. Once holds, must hold on one of the next steps, unless discharges the obligation first. The outstanding deadline becomes part of the search state so CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) proves this too. The next steps, not this one: a response holding on the trigger step itself does not discharge the obligation. That is stricter than the usual reading of leads-to, and the opposite of Precedes, which is satisfied by its two predicates holding on one step. So a property whose consequence happens in the triggering step, like answering a TestRequest with a Heartbeat, is a Rule; Response is for the ones that take time. |
| `Spec<S>.Rule` | method | 4 | C22 | ✓ | Must hold over every step. Shown as `every step` in the coverage table: there is no when: / on: that can be missed. Prefer this to when: true, which prints a step count that looks like “how often the interesting case happened” and is only how many steps were evaluated. |
| `Spec<S>.Terminal` | method | 1 | C22 | ✓ | States where having no enabled action is the intended end of the trace, so they are reported separately from deadlocks. Without this every legitimately final state counts as a deadlock and the count is useless; with it, a non-zero deadlock count means the model can get stuck somewhere it should not. |
| `SpecFaultResult` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | What became of one declared CsCheck.Spec`1.Fault(System.String,System.Func{`0,`0,System.Boolean},System.Func{`0,`0,`0}): the outcome of the search, the requirement whose counterexample was shortest when caught, and how many steps that took. |
| `SpecFaultResult..ctor` | constructor | 1 | 제외: compiler-generated: record의 위치 생성자는 라이브러리가 만들어 돌려줍니다. | — | What became of one declared CsCheck.Spec`1.Fault(System.String,System.Func{`0,`0,System.Boolean},System.Func{`0,`0,`0}): the outcome of the search, the requirement whose counterexample was shortest when caught, and how many steps that took. |
| `SpecFaultResult.CaughtBy` | property | 1 | C24 | ✓ |  |
| `SpecFaultResult.Deconstruct` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `SpecFaultResult.Equals` | method | 2 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `SpecFaultResult.Fault` | property | 1 | C24 | ✓ |  |
| `SpecFaultResult.GetHashCode` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `SpecFaultResult.Outcome` | property | 1 | C24 | ✓ |  |
| `SpecFaultResult.Steps` | property | 1 | C24 | ✓ |  |
| `SpecFaultResult.ToString` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `SpecFaultResult.op_Equality` | operator | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `SpecFaultResult.op_Inequality` | operator | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `SpecFaultsReport` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | The result of CsCheck.Check.Faults``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean). Its System.Object.ToString is the table, so a caller that only wants to read it can pass no writeLine and print this instead. |
| `SpecFaultsReport.CaughtBy` | method | 1 | C24 | ✓ | The requirement that caught , or null when the outcome is anything other than CsCheck.FaultOutcome.Caught. Throws when no fault of that name was declared, so a renamed or mistyped fault fails loudly rather than looking uncaught. |
| `SpecFaultsReport.Inconclusive` | property | 1 | C24 | ✓ | Faults whose exhaustive search gave up before the state space closed, so it is not known whether the fault is detectable. These are not thrown on, because the search was incomplete; they show as NOT CLOSED in the table. Declare a CsCheck.Spec`1.Boundary(System.Func{`0,System.Boolean}) or reduce the model to make the search conclusive. |
| `SpecFaultsReport.Results` | property | 1 | C24 | ✓ | One entry per declared fault, in declaration order. |
| `SpecFaultsReport.ToString` | method | 1 | C24 | ✓ | The fault table: one row per declared fault, and the requirements no fault exercised. |
| `SpecFaultsReport.Uncaught` | property | 1 | C24 | ✓ | Faults with outcome CsCheck.FaultOutcome.NotDetected, where the exhaustive search closed without finding a violation, so each one means a requirement is missing, or CsCheck.FaultOutcome.NotFound, where the sampled walks found none, so one may be. Both engines throw on these unless throwOnUncaught is false. |
| `SpecFaultsReport.Unexercised` | property | 1 | C24 | ✓ | Requirements not targeted by any declared fault: a list of faults worth writing rather than a failure. CsCheck.Spec`1.Reachable(System.String,System.String,System.Func{`0,System.Boolean}) requirements are excluded, and not because a fault cannot break one. Perturbing the model away from the state does exactly that, and CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) then reports the CsCheck.Spec`1.Reachable(System.String,System.String,System.Func{`0,System.Boolean}) as the violation. They are excluded because a fault written to do that says nothing about whether a requirement is strong enough, which is the only question this list is asking. |
| `SpecReport<S>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | The result of exploring a CsCheck.Spec`1: coverage of actions and requirements, and for CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) whether the reachable state space was closed. |
| `SpecReport<S>..ctor` | constructor | 1 | 제외: compiler-generated: Exhaustive가 만들어 돌려주는 결과 타입입니다. | — |  |
| `SpecReport<S>.Closed` | property | 1 | C22 | ✓ | when the whole reachable state space was enumerated, so safety and bounded response requirements are proved for the model rather than merely tested. |
| `SpecReport<S>.ConformedStates` | property | 1 | C25 | ✓ | States whose every enabled transition CsCheck.Check.ConformExhaustive``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Func{``1,``1}) drove the implementation along and saw conform. Equal to CsCheck.SpecReport`1.States when the space closed and nothing diverged, and zero for the other engines. |
| `SpecReport<S>.ConformedTransitions` | property | 1 | C25 | ✓ | Transitions CsCheck.Check.ConformExhaustive``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Func{``1,``1}) drove the implementation along, each from a fresh instance taken down a shortest path to the state it leaves, or on a clone of the one that reached it, and saw conform. Equal to CsCheck.SpecReport`1.Transitions when the space closed and nothing diverged, and zero for the other engines. |
| `SpecReport<S>.Deadlock` | property | 1 | C22 | ✓ | The path CsCheck.SpecReport`1.DeadlockTrace renders, as the trace itself, so a test can assert on its states or replay its steps against an implementation. Null when there were none. |
| `SpecReport<S>.DeadlockStates` | property | 1 | C22 | ✓ | States with no enabled action that were not declared CsCheck.Spec`1.Terminal(System.Func{`0,System.Boolean}). A model of a protocol should have none: anywhere else with nothing to do is a state the design cannot leave. Zero for CsCheck.Check.Sample``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32), which cannot count distinct states and reports CsCheck.SpecReport`1.DeadlockTraces instead. |
| `SpecReport<S>.DeadlockTrace` | property | 1 | C22 | ✓ | A path to a state that had nothing enabled and was not declared CsCheck.Spec`1.Terminal(System.Func{`0,System.Boolean}), rendered with the spec's printer, or null when there were none. The count says a dead end exists; this says which, which is the difference between knowing the design can get stuck and knowing where. CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean) gives a shortest one, CsCheck.Check.Sample``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32) the shortest it happened to walk. |
| `SpecReport<S>.DeadlockTraces` | property | 1 | C23 | ✓ | Random walks that ended in a state with nothing enabled. Zero for CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean), which reports CsCheck.SpecReport`1.DeadlockStates instead. A count of walks rather than of states, since a sampled walk keeps no visited set and so cannot tell one dead end from the same one reached twice. |
| `SpecReport<S>.Depth` | property | 1 | C22 | ✓ | Steps in the longest shortest-path from the initial state, so the depth at which the search finished. This bounds how long a counterexample can be, since the walk is breadth first. |
| `SpecReport<S>.NeverFired` | property | 1 | C22 | ✓ | Actions that were never enabled, so part of the specification is dead. |
| `SpecReport<S>.NeverTriggered` | property | 1 | C22 | ✓ | Requirements whose when / on trigger never happened, so the interesting case never happened and a pass proves nothing. Requirements that apply to every step are omitted. |
| `SpecReport<S>.Note` | property | 1 | C22 | ✓ | A diagnostic when the exploration could not finish or the model looks wrong. |
| `SpecReport<S>.Pruned` | property | 1 | C23 | ✓ | States reached but not expanded because they fell outside the declared CsCheck.Spec`1.Boundary(System.Func{`0,System.Boolean}). When this is not zero, closure means "no violation is reachable without leaving the boundary", which is weaker than closure over the whole space, and an unheld CsCheck.Spec`1.Reachable(System.String,System.String,System.Func{`0,System.Boolean}) requirement can no longer be called unreachable. |
| `SpecReport<S>.Revisits` | property | 1 | C22 | ✓ | Transitions that reached a state already seen, so the search stopped rather than expanding it again. Zero on a space that closed means it is a tree, which is what the note about value equality turns on. |
| `SpecReport<S>.States` | property | 1 | C22 | ✓ | Distinct states reached. Worth logging: a jump after a model change usually means an abstraction leaked. |
| `SpecReport<S>.StepsWalked` | property | 1 | C23 | ✓ | Steps taken across every walk. Named apart from CsCheck.Trace`1.Steps, which is one walk's transitions rather than a count of them. |
| `SpecReport<S>.TerminalStates` | property | 1 | C22 | ✓ | States with no enabled action that CsCheck.Spec`1.Terminal(System.Func{`0,System.Boolean}) declared to be the intended end of a trace. Zero when no CsCheck.Spec`1.Terminal(System.Func{`0,System.Boolean}) was declared, in which case every such state is counted a deadlock instead, and zero for CsCheck.Check.Sample``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32), which counts no states. |
| `SpecReport<S>.ToString` | method | 1 | C22 | ✓ | The whole report: the closure line, any diagnostic note, and the requirement and action coverage tables. Pass no writeLine to an engine and print this instead if you would rather choose when. |
| `SpecReport<S>.TracesWalked` | property | 1 | C23 | ✓ | Random walks completed. Zero for CsCheck.Check.Exhaustive``1(CsCheck.Spec{``0},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Boolean), which reports CsCheck.SpecReport`1.States and CsCheck.SpecReport`1.Transitions instead. |
| `SpecReport<S>.Transitions` | property | 1 | C22 | ✓ | Enabled (action, argument) pairs evaluated across every state, so every requirement was checked this many times. Counts a transition into an already seen state, which is why it exceeds CsCheck.SpecReport`1.States. |
| `SpecViolation<S>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | A requirement that failed, the step it failed on and the trace that got there. |
| `SpecViolation<S>.Detail` | field | 1 | C23 | ✓ | How it failed, in words - "triggered but no response within 3 steps". |
| `SpecViolation<S>.Id` | field | 1 | C23 | ✓ | The id the requirement was declared with, for asserting which requirement caught something. |
| `SpecViolation<S>.Quote` | field | 1 | C23 | ✓ | The sentence from the document, as declared. |
| `SpecViolation<S>.StepIndex` | field | 1 | C23 | ✓ | Zero based step index, or -1 for the initial state. |
| `SpecViolation<S>.ToString` | method | 2 | C23 | ✓ | The violation with each state rendered by 's own System.Object.ToString. |
| `SpecViolation<S>.Trace` | field | 1 | C23 | ✓ | The trace that reached the failure, ending on the step that caused it. |
| `Trace<S>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | A sequence of CsCheck.Transition`1 generated from a CsCheck.Spec`1. |
| `Trace<S>.Initial` | field | 1 | C25 | ✓ | The model state the trace starts from. |
| `Trace<S>.NoActionEnabled` | field | 1 | C25 | ✓ | when the walk stopped because nothing was enabled (including an intended CsCheck.Spec`1.Terminal(System.Func{`0,System.Boolean}) end). when the walk reached the requested length. A deadlock is a no-action end that was not declared Terminal; that split lives on CsCheck.SpecReport`1, not here. |
| `Trace<S>.Steps` | field | 1 | C25 | ✓ | The steps in order. Shorter than requested when no further action was enabled. |
| `Trace<S>.ToString` | method | 2 | C25 | ✓ | The trace with each state rendered by 's own System.Object.ToString. |
| `Transition<S>` | type | 1 | 제외: mechanical: 타입 패밀리는 멤버 사용으로 다룹니다(타입 자체는 멤버가 쓰이면 사용된 것으로 봅니다). | ✓ | One step of a CsCheck.Trace`1: the action applied and the model state either side of it. This is what CsCheck.Check.Conform``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32) and CsCheck.Check.ConformExhaustive``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Func{``1,``1}) hand to their apply, so it carries both the printable names and the indices needed to recover the typed argument. |
| `Transition<S>..ctor` | constructor | 1 | 제외: compiler-generated: record의 위치 생성자는 라이브러리가 만들어 돌려줍니다. | — | One step of a CsCheck.Trace`1: the action applied and the model state either side of it. This is what CsCheck.Check.Conform``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.String,System.Int64,System.Int32,System.Int32) and CsCheck.Check.ConformExhaustive``2(CsCheck.Spec{``0},System.Func{``1},System.Func{``1,CsCheck.Transition{``0},System.Boolean},System.Action{System.String},System.Int32,System.Int32,System.Int32,System.Func{``1,``1}) hand to their apply, so it carries both the printable names and the indices needed to recover the typed argument. |
| `Transition<S>.Action` | property | 1 | C25 | ✓ | The action's declared name, as it appears in reports. |
| `Transition<S>.ActionIndex` | property | 1 | C25 | ✓ | Position of the action in the order they were declared on the CsCheck.Spec`1. |
| `Transition<S>.After` | property | 1 | C25 | ✓ | The model state it produced, after any injected CsCheck.Spec`1.Fault(System.String,System.Func{`0,`0,System.Boolean},System.Func{`0,`0,`0}). |
| `Transition<S>.Arg` | property | 1 | C25 | ✓ | The argument rendered by System.Object.ToString, or empty for an action declared without one. |
| `Transition<S>.ArgIndex` | property | 1 | C25 | ✓ | Index into the array passed as the action's domain, so a conformance test can recover the typed argument as domain[]. Zero for an action declared without one. |
| `Transition<S>.Before` | property | 1 | C25 | ✓ | The model state the action was applied to. |
| `Transition<S>.Deconstruct` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `Transition<S>.Equals` | method | 2 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `Transition<S>.GetHashCode` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `Transition<S>.Index` | property | 1 | C25 | ✓ | Zero based position of this step in the trace. |
| `Transition<S>.ToString` | method | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | ✓ | The action as it appears in a trace: Name, or Name(Arg) when it has an argument. |
| `Transition<S>.op_Equality` | operator | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |
| `Transition<S>.op_Inequality` | operator | 1 | 제외: object-member: object, record가 자동으로 갖는 멤버입니다. | — |  |

