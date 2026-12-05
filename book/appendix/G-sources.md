<!-- GENERATED from ssot/sources.yaml — 직접 수정 금지 -->
# 부록 G. 출처, upstream 예제 색인

출처는 모두 [AnthonyLloyd/CsCheck@d32f571](https://github.com/AnthonyLloyd/CsCheck/tree/d32f57134bf24ad86cee1bdc13262def8de62764)(2026-11-29, CsCheck 5.0.2 릴리스)에서 가져왔습니다. 위치는 그 소스를 받아 둔 `reference/CsCheck/` 안의 경로입니다.

| 출처 | 위치 | 설명 | 인용한 장 |
|---|---|---|---|
| <a id="src-agents-md"></a>`src:agents-md` | `AGENTS.md` | upstream 에이전트, 기여 지침(테스트 작성 권고 포함) | C00, C28 |
| <a id="src-causal-cs"></a>`src:causal-cs` | `CsCheck/Causal.cs:102-183` | Causal.Profile 구현 | C21 |
| <a id="src-readme-intro"></a>`src:readme-intro` | `README.md` | README 머리말과 기능 개요 | C01, C27 |
| <a id="src-allocator-alabama"></a>`src:allocator-alabama` | `Tests/Allocator_Tests.cs:348-352` | Alabama paradox 없음 | C15 |
| <a id="src-allocator-total"></a>`src:allocator-total` | `Tests/Allocator_Tests.cs:26-30` | 배분 합계 보존 | C04 |
| <a id="src-arrayserializer-varint"></a>`src:arrayserializer-varint` | `Tests/ArraySerializerTests.cs:9-20` | Varint 왕복 | C04 |
| <a id="src-cachetests-stampede"></a>`src:cachetests-stampede` | `Tests/CacheTests.cs:30-54` | 캐시 쇄도 없음 검증 | C17 |
| <a id="src-checktests-chisquared"></a>`src:checktests-chisquared` | `Tests/CheckTests.cs:933-938` | 카이제곱 검정 | C10 |
| <a id="src-checktests-commutative"></a>`src:checktests-commutative` | `Tests/CheckTests.cs:24-37` | 덧셈 교환 법칙 | C04 |
| <a id="src-checktests-equal-bag"></a>`src:checktests-equal-bag` | `Tests/CheckTests.cs:218-223` | Check.Equal의 백 비교 | C14 |
| <a id="src-checktests-equality-either"></a>`src:checktests-equality-either` | `Tests/CheckTests.cs:1135-1139` | Check.Equality 공용체(Either) | C19 |
| <a id="src-checktests-equality-fields"></a>`src:checktests-equality-fields` | `Tests/CheckTests.cs:997-1003` | Check.Equality 필드 선언 | C19 |
| <a id="src-checktests-faster-matrix"></a>`src:checktests-faster-matrix` | `Tests/CheckTests.cs:138-148` | Faster 기본 예 | C20 |
| <a id="src-checktests-faster-warmup"></a>`src:checktests-faster-warmup` | `Tests/CheckTests.cs:626-638` | Faster warmUp | C20 |
| <a id="src-checktests-modelbased-classify"></a>`src:checktests-modelbased-classify` | `Tests/CheckTests.cs:412-429` | 모델 기반 테스트의 연산 분류 표 | C14 |
| <a id="src-checktests-modelbasedasync"></a>`src:checktests-modelbasedasync` | `Tests/CheckTests.cs:396-405` | 비동기 모델 기반 테스트 | C17 |
| <a id="src-checktests-sampleparallel-dictionary"></a>`src:checktests-sampleparallel-dictionary` | `Tests/CheckTests.cs:589-600` | SampleParallel 기본 | C16 |
| <a id="src-checktests-sampleparallel-replay"></a>`src:checktests-sampleparallel-replay` | `Tests/CheckTests.cs:846-853` | 병렬 실패 재생 | C16 |
| <a id="src-checktests-throwing-generator-seed"></a>`src:checktests-throwing-generator-seed` | `Tests/CheckTests.cs:332-346` | 생성기 예외도 시드로 재현 | C03 |
| <a id="src-fizzbuzz-induction"></a>`src:fizzbuzz-induction` | `Tests/FizzBuzzTests.cs:24-34` | FizzBuzz 귀납 속성 | C02, C04 |
| <a id="src-gentests-abs-minvalue"></a>`src:gentests-abs-minvalue` | `Tests/GenTests.cs:489-494` | Math.Abs(int.MinValue) 반례를 찾는 테스트 | C03 |
| <a id="src-gentests-arrayunique-skips"></a>`src:gentests-arrayunique-skips` | `Tests/GenTests.cs:1080-1087` | ArrayUnique가 축소 중에는 건너뛰고 루트에서는 예외를 던짐 | C06 |
| <a id="src-gentests-bool-distribution"></a>`src:gentests-bool-distribution` | `Tests/GenTests.cs:25-33` | Bool 분포 검정 | C10 |
| <a id="src-gentests-datetime-utc-local"></a>`src:gentests-datetime-utc-local` | `Tests/GenTests.cs:872-884` | DateTime Utc, Local 범위 인덱서 | C05 |
| <a id="src-gentests-dictionary"></a>`src:gentests-dictionary` | `Tests/GenTests.cs:1098-1104` | Dictionary 생성기 | C06 |
| <a id="src-gentests-double-distribution"></a>`src:gentests-double-distribution` | `Tests/GenTests.cs:700-712` | 실수 생성기 분포 | C05 |
| <a id="src-gentests-frequency"></a>`src:gentests-frequency` | `Tests/GenTests.cs:1144-1155` | Frequency 생성기 | C07 |
| <a id="src-gentests-int-extremes"></a>`src:gentests-int-extremes` | `Tests/GenTests.cs:460-487` | 5.0 정수 생성기의 극값 빈도 | C05 |
| <a id="src-gentests-oneof-const"></a>`src:gentests-oneof-const` | `Tests/GenTests.cs:1132-1136` | OneOf 상수 오버로드(5.0에서 OneOfConst 통합) | C07 |
| <a id="src-gentests-recursive"></a>`src:gentests-recursive` | `Tests/GenTests.cs:1260-1272` | Recursive 깊이 제한 | C09 |
| <a id="src-gentests-select-9-16"></a>`src:gentests-select-9-16` | `Tests/GenTests.cs:1020-1033` | Select 9~16 오버로드 | C07 |
| <a id="src-gentests-selectmany-skips"></a>`src:gentests-selectmany-skips` | `Tests/GenTests.cs:1060-1069` | SelectMany 축소 | C08 |
| <a id="src-gentests-shuffle"></a>`src:gentests-shuffle` | `Tests/GenTests.cs:1209-1219` | Shuffle 생성기 | C08 |
| <a id="src-hashtests-example"></a>`src:hashtests-example` | `Tests/HashTests.cs:130-158` | Check.Hash 예 | C18 |
| <a id="src-hashtests-hashstream-parts"></a>`src:hashtests-hashstream-parts` | `Tests/HashTests.cs:160-174` | HashStream 사용 | C18 |
| <a id="src-loggingtests-tyche"></a>`src:loggingtests-tyche` | `Tests/LoggingTests.cs:15-63` | Tyche 로거 | C13 |
| <a id="src-mathx-fsum"></a>`src:mathx-fsum` | `Tests/MathXTests.cs:118-129` | 순서를 섞어도 같은 합(메타모픽) | C04 |
| <a id="src-modeltests-portfolio"></a>`src:modeltests-portfolio` | `Tests/ModelTests.cs:66-85` | 도메인 모델 생성기 | C09 |
| <a id="src-pcgtests-demo"></a>`src:pcgtests-demo` | `Tests/PCGTests.cs:12-36` | PCG 사용 예 | C11 |
| <a id="src-pcgtests-tostring-roundtrip"></a>`src:pcgtests-tostring-roundtrip` | `Tests/PCGTests.cs:201-210` | PCG 시드 문자열 왕복 | C11 |
| <a id="src-shrinking-binheap"></a>`src:shrinking-binheap` | `Tests/ShrinkingChallengeTests.cs:126-186` | 재귀 구조(BinHeap) 축소 | C09 |
| <a id="src-shrinking-challenge"></a>`src:shrinking-challenge` | `Tests/ShrinkingChallengeTests.cs` | Shrinking Challenge 문제 모음 | C12 |
| <a id="src-sievelru-modelbased"></a>`src:sievelru-modelbased` | `Tests/SieveLruCacheTests.cs:86-98` | SIEVE LRU 캐시 모델 기반 테스트 | C14 |
| <a id="src-slimcollections-metamorphic"></a>`src:slimcollections-metamorphic` | `Tests/SlimCollectionsTests.cs:105-115` | MapSlim 메타모픽 테스트 | C15 |
| <a id="src-solveroot-quadratic"></a>`src:solveroot-quadratic` | `Tests/SolveRootTests.cs:168-184` | 이차 방정식 근 | C04 |
| <a id="src-blockingqueue-spec"></a>`src:blockingqueue-spec` | `Tests/Specs/BlockingQueueSpec.cs` | BlockingQueue 명세 | C26 |
| <a id="src-blockingqueue-tests"></a>`src:blockingqueue-tests` | `Tests/Specs/BlockingQueueTests.cs` | BlockingQueue 명세 테스트와 적합성 | C25 |
| <a id="src-fencing-spec"></a>`src:fencing-spec` | `Tests/Specs/FencingSpec.cs` | Fencing 토큰 명세 | C26 |
| <a id="src-refreshcache-spec"></a>`src:refreshcache-spec` | `Tests/Specs/RefreshCacheSpec.cs` | RefreshCache 명세 | C26 |
| <a id="src-specintro-exhaustive"></a>`src:specintro-exhaustive` | `Tests/Specs/SpecIntroTests.cs:101-114` | Spec 입문: 전수 탐색 증명 | C22 |
| <a id="src-specintro-faults"></a>`src:specintro-faults` | `Tests/Specs/SpecIntroTests.cs:120-124` | Spec 입문: 결함이 모두 잡힘 | C24 |
| <a id="src-specintro-mermaid"></a>`src:specintro-mermaid` | `Tests/Specs/SpecIntroTests.cs:155-172` | Spec 입문: Mermaid 상태도 | C22 |
| <a id="src-tunitx-writeline"></a>`src:tunitx-writeline` | `Tests/TUnitX.cs:9-9` | CsCheck 출력을 TUnit 테스트 출력으로 보내는 헬퍼 | C00 |
| <a id="src-utilstests-bigo"></a>`src:utilstests-bigo` | `Tests/UtilsTests.cs:308-318` | BigO 예 | C21 |
| <a id="src-utilstests-env-invariant"></a>`src:utilstests-env-invariant` | `Tests/UtilsTests.cs:124-161` | 환경변수 해석 | C13 |
| <a id="src-utilstests-settings-reject"></a>`src:utilstests-settings-reject` | `Tests/UtilsTests.cs:106-122` | 5.0 설정 검증 | C13 |
| <a id="src-comparison-md"></a>`src:comparison-md` | `docs/Comparison.md` | 다른 PBT 라이브러리와 비교(축소 방식, 버전 간 시드 호환) | C01, C03, C12 |
| <a id="src-gettingstarted-first"></a>`src:gettingstarted-first` | `docs/GettingStarted.md` | 입문 문서 전체 | C02 |
| <a id="src-gettingstarted-when"></a>`src:gettingstarted-when` | `docs/GettingStarted.md:113-117` | CsCheck를 쓸 상황 | C01, C27 |
| <a id="src-gettingstarted-why"></a>`src:gettingstarted-why` | `docs/GettingStarted.md:5-32` | 예제 테스트와 함께 PBT를 쓰는 이유 | C01 |
| <a id="src-spec-md"></a>`src:spec-md` | `docs/Spec.md` | Spec 사용 설명서 | C22, C23, C25, C26 |
| <a id="src-specdesign-md"></a>`src:specdesign-md` | `docs/SpecDesign.md` | Spec 설계 문서 | C23 |
| <a id="src-why-md"></a>`src:why-md` | `docs/Why.md` | CsCheck를 만든 이유 | C01 |
| <a id="src-llms-txt"></a>`src:llms-txt` | `llms.txt` | 언어 모델용 CsCheck 요약 | C28, C29 |
| <a id="src-skill-closing-gaps"></a>`src:skill-closing-gaps` | `plugins/cscheck/skills/closing-test-gaps/SKILL.md` | 테스트 갭 메우기 스킬 | C29 |
| <a id="src-skill-finding-gaps"></a>`src:skill-finding-gaps` | `plugins/cscheck/skills/finding-test-gaps/SKILL.md` | 테스트 갭 찾기 스킬 | C29 |
| <a id="src-skill-writing-tests"></a>`src:skill-writing-tests` | `plugins/cscheck/skills/writing-cscheck-tests/SKILL.md` | CsCheck 테스트 작성 스킬 | C28 |
| <a id="src-perf-md"></a>`src:perf-md` | `plugins/cscheck/skills/writing-cscheck-tests/references/performance.md` | 성능 테스트 권고 | C20 |
