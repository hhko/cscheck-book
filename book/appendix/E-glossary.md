<!-- GENERATED from ssot/glossary.yaml — 직접 수정 금지 -->
# 부록 E. 용어집

용어 114개입니다. 본문은 이 표기를 쓰고, 금지 표기는 `tool terms`가 오류로 잡습니다.

## 가나다순

### <a id="t-ai-agent"></a>AI 에이전트 (AI agent)

도구를 써서 작업을 스스로 수행하는 언어 모델 기반 프로그램.

- 도입 장: [C29. AI 에이전트와 테스트 갭](../chapters/C29-ai-and-test-gaps.md)

### <a id="t-arbitrary"></a>Arb 방식 (Arbitrary)

QuickCheck, FsCheck처럼 타입마다 생성기와 축소기를 짝지어 등록하는 방식.

- 도입 장: [C12. 축소의 원리](../chapters/C12-shrinking.md)

### <a id="t-pcg"></a>PCG (permuted congruential generator)

CsCheck가 쓰는 의사 난수 생성기. 시드와 스트림으로 상태를 표현합니다.

- 코드 표기: `PCG`
- 도입 장: [C11. 사용자 정의 생성기](../chapters/C11-custom-generators.md)

### <a id="t-ulp"></a>ULP (unit in the last place)

부동소수점 수에서 인접한 두 표현 가능한 값의 간격. 근사 비교의 단위로 씁니다.

- 코드 표기: `Check.Ulps`
- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-closed-hierarchy"></a>closed 계층 (closed hierarchy)

C# 15 closed 한정자로 직접 파생 타입을 선언 어셈블리 안으로 제한한 클래스 계층. switch의 완전성을 컴파일러가 확인합니다.

- 코드 표기: `closed`
- 도입 장: [C19. 동등성 계약 테스트](../chapters/C19-equality.md)

### <a id="t-weighted-choice"></a>가중 선택 (weighted choice)

가중치에 비례하는 확률로 여러 생성기 중 하나를 고르는 일.

- 코드 표기: `Frequency`
- 도입 장: [C07. 조합 I: Select, Where, OneOf, Frequency](../chapters/C07-combinators-1.md)

### <a id="t-value-object"></a>값 객체 (value object)

식별자 없이 값으로만 같음을 판단하는 도메인 객체.

- 도입 장: [C31. 도메인 계층 검증](../chapters/C31-capstone-domain.md)

### <a id="t-skipped"></a>건너뜀 (skipped)

축소 중 이미 찾은 반례보다 크다고 판단해 검사하지 않은 후보의 수. 오류가 아닙니다.

- 코드 표기: `skipped`
- 도입 장: [C03. 실패, 축소, 시드 재현](../chapters/C03-failure-shrinking-seed.md)

### <a id="t-determinism"></a>결정론 (determinism)

같은 시드에서 항상 같은 값이 나오는 성질. 재현의 전제입니다.

- 도입 장: [C11. 사용자 정의 생성기](../chapters/C11-custom-generators.md)

### <a id="t-fault"></a>결함 (fault)

명세나 구현이 의도와 다르게 동작하게 만드는 오류.

- 코드 표기: `Fault`
- 도입 장: [C24. 결함 주입](../chapters/C24-spec-faults.md)

### <a id="t-fault-injection"></a>결함 주입 (fault injection)

명세에 일부러 결함을 넣어 요구사항이 그것을 잡는지 확인하는 방법.

- 쓰지 않는 표기: 폴트 인젝션
- 도입 장: [C24. 결함 주입](../chapters/C24-spec-faults.md)

### <a id="t-associativity"></a>결합 법칙 (associativity)

연산을 묶는 순서를 바꿔도 결과가 같다는 법칙. 부동소수점 덧셈은 지키지 않습니다.

- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-boundary-value"></a>경계값 (boundary value)

범위의 양 끝과 그 바로 안팎의 값. 버그가 몰리는 곳입니다.

- 쓰지 않는 표기: 경계치
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-race-condition"></a>경쟁 조건 (race condition)

실행 순서에 따라 결과가 달라지는 동시성 결함.

- 쓰지 않는 표기: 레이스 컨디션
- 도입 장: [C16. 병렬, 동시성 테스트](../chapters/C16-parallel.md)

### <a id="t-contract-test"></a>계약 테스트 (contract test)

API가 약속한 요청, 응답 형식과 의미를 지키는지 확인하는 테스트.

- 도입 장: [C34. API 계약, 성능, 운영과 회고](../chapters/C34-capstone-api-ops.md)

### <a id="t-tiered-compilation"></a>계층형 컴파일 (tiered compilation)

.NET이 처음에는 빠르게 덜 최적화된 코드를 만들고 자주 쓰는 코드를 다시 최적화하는 방식.

- 쓰지 않는 표기: 티어드 컴파일
- 도입 장: [C20. 성능 테스트](../chapters/C20-performance.md)

### <a id="t-vacuous-truth"></a>공허한 참 (vacuous truth)

검사한 표본이 하나도 없어서 통과한 상태. iter: 0이 이런 결과를 냅니다.

- 도입 장: [C13. 실행 설정, CI, 로깅](../chapters/C13-settings-ci-logging.md)

### <a id="t-deadlock"></a>교착 상태 (deadlock)

종료 상태가 아닌데 할 수 있는 동작이 하나도 없는 상태.

- 쓰지 않는 표기: 데드락
- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-commutativity"></a>교환 법칙 (commutativity)

피연산자의 순서를 바꿔도 결과가 같다는 법칙.

- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-induction-property"></a>귀납 속성 (inductive property)

작은 입력의 결과와 한 단계 큰 입력의 결과 사이 관계로 정의하는 속성.

- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-uniform-distribution"></a>균등 분포 (uniform distribution)

범위 안의 모든 값이 같은 확률로 나오는 분포.

- 코드 표기: `Uniform`
- 도입 장: [C05. 기본 생성기와 값 분포](../chapters/C05-primitive-generators.md)

### <a id="t-extreme-value"></a>극값 (extreme value)

타입의 최솟값과 최댓값. CsCheck 5.0의 정수 생성기는 약 64번에 1번 극값을 냅니다.

- 도입 장: [C05. 기본 생성기와 값 분포](../chapters/C05-primitive-generators.md)

### <a id="t-ssot"></a>단일 진실 원천 (single source of truth)

하나의 사실을 한 파일만 소유하고 나머지는 그 파일에서 생성하는 원칙.

- 허용 표기: SSOT
- 도입 장: [C00. 교재 안내와 실습 환경](../chapters/C00-setup.md)

### <a id="t-algebraic-law"></a>대수 법칙 (algebraic law)

교환 법칙, 결합 법칙, 항등원처럼 연산이 지켜야 하는 수학적 관계.

- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-domain-generator"></a>도메인 생성기 (domain generator)

도메인 모델 객체를 만드는 생성기. 기본 생성기를 조합해 만듭니다.

- 도입 장: [C09. 도메인 모델, 재귀, 경계 생성](../chapters/C09-domain-and-recursive.md)

### <a id="t-equality-contract"></a>동등성 계약 (equality contract)

Equals, GetHashCode, ==가 서로 일관되게 동작해야 한다는 규약.

- 도입 장: [C19. 동등성 계약 테스트](../chapters/C19-equality.md)

### <a id="t-tautological-property"></a>동어반복 속성 (tautological property)

구현을 그대로 다시 계산해 비교하는 속성. 구현과 같은 버그를 공유해 아무것도 검증하지 못합니다.

- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-line-coverage"></a>라인 커버리지 (line coverage)

테스트가 실행한 코드 줄의 비율. 실행했다는 사실만 알려 주고 검증 강도는 알려 주지 않습니다.

- 허용 표기: 코드 커버리지
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-safety-net"></a>리팩터링 안전망 (refactoring safety net)

구조를 바꾸는 동안 동작이 바뀌지 않았음을 확인하는 테스트 묶음.

- 도입 장: [C27. 실전 도입 전략](../chapters/C27-practical-strategies.md)

### <a id="t-metamorphic-relation"></a>메타모픽 관계 (metamorphic relation)

두 실행 결과 사이에 성립해야 하는 관계. 예: 정렬된 입력에 원소를 추가해도 정렬 결과의 순서가 유지됩니다.

- 도입 장: [C15. 메타모픽 테스트](../chapters/C15-metamorphic.md)

### <a id="t-metamorphic-testing"></a>메타모픽 테스트 (metamorphic testing)

정답을 모를 때, 입력을 바꾼 두 실행 결과 사이의 관계로 검사하는 테스트.

- 쓰지 않는 표기: 변성 테스트
- 도입 장: [C15. 메타모픽 테스트](../chapters/C15-metamorphic.md)

### <a id="t-idempotency-key"></a>멱등 키 (idempotency key)

같은 요청을 여러 번 보내도 한 번만 처리되게 하는 요청 식별자.

- 도입 장: [C34. API 계약, 성능, 운영과 회고](../chapters/C34-capstone-api-ops.md)

### <a id="t-idempotence"></a>멱등성 (idempotence)

한 번 적용한 결과에 다시 적용해도 결과가 같은 성질.

- 쓰지 않는 표기: 아이덤포턴스
- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-specification"></a>명세 (specification)

시스템이 지켜야 할 동작을 상태와 요구사항으로 적은 것. CsCheck에서는 Spec<S>입니다.

- 코드 표기: `Spec<S>`
- 쓰지 않는 표기: 스펙 테스트
- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-explicit-test"></a>명시 실행 테스트 (explicit test)

필터로 직접 고를 때만 실행되는 테스트. 이 교재에서는 과제 스텁과 Slow 테스트에만 씁니다.

- 코드 표기: `[Explicit]`
- 도입 장: [C00. 교재 안내와 실습 환경](../chapters/C00-setup.md)

### <a id="t-model"></a>모델 (model)

실제 구현과 같은 동작을 하는, 단순하고 믿을 수 있는 대체 구현.

- 도입 장: [C14. 모델 기반 테스트](../chapters/C14-model-based.md)

### <a id="t-model-checking"></a>모델 검사 (model checking)

상태 기계의 도달 가능한 상태를 모두 탐색해 요구사항을 증명하는 방법.

- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-model-based-testing"></a>모델 기반 테스트 (model-based testing)

같은 연산을 실제 구현과 단순한 모델에 적용하고 결과 상태를 비교하는 테스트.

- 쓰지 않는 표기: 모델베이스 테스트
- 도입 장: [C14. 모델 기반 테스트](../chapters/C14-model-based.md)

### <a id="t-best-practice"></a>모범 사례 (best practice)

검증된 좋은 방법.

- 쓰지 않는 표기: 베스트 프랙티스
- 도입 장: [C28. PBT, CsCheck 모범 사례와 안티패턴](../chapters/C28-best-practices.md)

### <a id="t-monte-carlo-search"></a>몬테카를로 탐색 (Monte Carlo search)

무작위 표본을 많이 뽑아 해를 찾는 방법. CsCheck의 축소는 이 방식입니다.

- 도입 장: [C12. 축소의 원리](../chapters/C12-shrinking.md)

### <a id="t-random-testing"></a>무작위 테스트 (random testing)

무작위로 생성한 입력으로 코드를 실행해 검사하는 테스트. 속성 기반 테스트의 바탕입니다.

- 쓰지 않는 표기: 랜덤 테스트
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-mutant"></a>뮤턴트 (mutant)

테스트 강도를 재려고 원래 코드에 작은 결함을 일부러 넣은 변형.

- 쓰지 않는 표기: 돌연변이체
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-mutation-testing"></a>뮤테이션 테스트 (mutation testing)

뮤턴트를 만들어 테스트가 몇 개를 잡는지로 테스트 스위트의 강도를 재는 방법.

- 쓰지 않는 표기: 돌연변이 테스트
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-counterexample"></a>반례 (counterexample)

속성을 거짓으로 만드는 입력.

- 쓰지 않는 표기: 카운터예제, 반대 사례
- 도입 장: [C02. 예제에서 규칙으로: 첫 속성](../chapters/C02-from-examples-to-rules.md)

### <a id="t-iteration"></a>반복 (iteration)

표본 하나를 뽑아 속성을 한 번 검사하는 단위. 기본 100회입니다.

- 코드 표기: `iter`
- 도입 장: [C02. 예제에서 규칙으로: 첫 속성](../chapters/C02-from-examples-to-rules.md)

### <a id="t-range-indexer"></a>범위 인덱서 (range indexer)

Gen.Int[0, 9]처럼 생성 범위를 인덱서로 지정하는 CsCheck 문법.

- 코드 표기: `Gen.Int[min, max]`
- 도입 장: [C05. 기본 생성기와 값 분포](../chapters/C05-primitive-generators.md)

### <a id="t-sign-test"></a>부호 검정 (sign test)

두 측정값 중 어느 쪽이 큰 횟수로 차이를 판단하는 통계 검정. Faster가 씁니다.

- 도입 장: [C20. 성능 테스트](../chapters/C20-performance.md)

### <a id="t-classify"></a>분류 표 (classify)

표본을 라벨로 분류해 각 경우가 얼마나 나왔는지 보여 주는 표.

- 코드 표기: `classify:`
- 도입 장: [C10. 분포 확인](../chapters/C10-distribution.md)

### <a id="t-distribution"></a>분포 (distribution)

생성기가 만드는 값들이 어떤 범위에 얼마나 자주 나오는지의 모양.

- 도입 장: [C05. 기본 생성기와 값 분포](../chapters/C05-primitive-generators.md)

### <a id="t-invariant"></a>불변식 (invariant)

연산 전후로 항상 성립해야 하는 조건.

- 허용 표기: 불변 조건
- 도입 장: [C04. 좋은 속성 찾기: 패턴 카탈로그](../chapters/C04-property-patterns.md)

### <a id="t-flaky-test"></a>불안정한 테스트 (flaky test)

코드가 같아도 실행마다 결과가 달라지는 테스트.

- 쓰지 않는 표기: 플래키 테스트
- 도입 장: [C28. PBT, CsCheck 모범 사례와 안티패턴](../chapters/C28-best-practices.md)

### <a id="t-nondeterminism"></a>비결정성 (nondeterminism)

같은 상태와 동작에서 여러 결과가 가능한 성질.

- 도입 장: [C25. 구현 적합성](../chapters/C25-spec-conformance.md)

### <a id="t-nonempty"></a>비어 있지 않은 컬렉션 (nonempty)

길이가 1 이상인 컬렉션을 만드는 생성기.

- 코드 표기: `Nonempty`
- 도입 장: [C06. 컬렉션 생성기](../chapters/C06-collection-generators.md)

### <a id="t-business-rule"></a>비즈니스 규칙 (business rule)

도메인이 지켜야 할 규칙. OrderFlow에서는 BR-###으로 관리합니다.

- 도입 장: [C30. 실무 예제 개요와 테스트 전략](../chapters/C30-capstone-overview.md)

### <a id="t-state-space"></a>상태 공간 (state space)

명세에서 도달할 수 있는 모든 상태의 집합.

- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-state-machine"></a>상태 기계 (state machine)

상태와 상태 사이의 전이로 동작을 표현한 모델.

- 쓰지 않는 표기: 상태 머신
- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-generator"></a>생성기 (generator)

무작위 값을 만들고 그 값의 크기를 함께 알려 주는 객체. CsCheck에서는 Gen<T>입니다.

- 코드 표기: `Gen<T>`, `Gen`
- 쓰지 않는 표기: 제너레이터, 발생기
- 도입 장: [C02. 예제에서 규칙으로: 첫 속성](../chapters/C02-from-examples-to-rules.md)

### <a id="t-shuffle"></a>섞기 (shuffle)

컬렉션의 순서를 무작위로 바꾸는 생성기.

- 코드 표기: `Shuffle`
- 도입 장: [C08. 조합 II: SelectMany, 쿼리 구문, 섞기](../chapters/C08-combinators-2.md)

### <a id="t-selection-bias"></a>선택 편향 (selection bias)

작성자가 떠올린 입력만 검사해서 생기는 사각지대.

- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-linearizability"></a>선형화 가능성 (linearizability)

동시 실행 결과가 연산들을 어떤 순서로 하나씩 실행한 결과와 같다는 성질.

- 도입 장: [C16. 병렬, 동시성 테스트](../chapters/C16-parallel.md)

### <a id="t-property-pbt"></a>속성 (property)

생성된 모든 입력에 대해 참이어야 하는 규칙. C#의 프로퍼티와 다른 말입니다.

- 쓰지 않는 표기: 성질(property)
- 도입 장: [C02. 예제에서 규칙으로: 첫 속성](../chapters/C02-from-examples-to-rules.md)

### <a id="t-property-based-testing"></a>속성 기반 테스트 (property-based testing)

입력 전체에 대해 성립해야 하는 규칙을 적고, 입력은 생성기가 무작위로 만들어 검사하는 테스트.

- 허용 표기: PBT
- 쓰지 않는 표기: 성질 기반 테스트, 프로퍼티 기반 테스트, 특성 기반 테스트
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-sigma"></a>시그마 (sigma)

결론을 내리는 데 필요한 통계적 확신의 정도.

- 코드 표기: `sigma`
- 도입 장: [C20. 성능 테스트](../chapters/C20-performance.md)

### <a id="t-seed"></a>시드 (seed)

난수 생성기의 시작 상태. 실패 메시지의 시드로 같은 입력을 다시 만들 수 있습니다.

- 코드 표기: `seed:`, `CsCheck_Seed`
- 쓰지 않는 표기: 씨드, 씨앗값
- 도입 장: [C03. 실패, 축소, 시드 재현](../chapters/C03-failure-shrinking-seed.md)

### <a id="t-lab"></a>실습 프로젝트 (lab)

장마다 하나씩 두는 자기완결 TUnit 테스트 프로젝트. 다른 장과 파일을 공유하지 않습니다.

- 코드 표기: `labs/Cnn-*`
- 도입 장: [C00. 교재 안내와 실습 환경](../chapters/C00-setup.md)

### <a id="t-safety-property"></a>안전성 요구 (safety property)

나쁜 일이 절대 일어나지 않는다는 요구.

- 도입 장: [C23. 요구사항 심화](../chapters/C23-spec-requirements.md)

### <a id="t-anti-pattern"></a>안티패턴 (anti-pattern)

흔히 쓰이지만 문제를 일으키는 방법.

- 쓰지 않는 표기: 안티 패턴
- 도입 장: [C28. PBT, CsCheck 모범 사례와 안티패턴](../chapters/C28-best-practices.md)

### <a id="t-operation"></a>연산 (operation)

모델 기반 테스트에서 실제 구현과 모델에 함께 적용하는 동작 하나.

- 코드 표기: `Gen.Operation`
- 도입 장: [C14. 모델 기반 테스트](../chapters/C14-model-based.md)

### <a id="t-warm-up"></a>예열 (warm-up)

측정 전에 코드를 미리 실행해 JIT 최적화를 끝내는 일.

- 코드 표기: `warmUp`
- 허용 표기: 워밍업
- 도입 장: [C20. 성능 테스트](../chapters/C20-performance.md)

### <a id="t-example-based-testing"></a>예제 기반 테스트 (example-based testing)

작성자가 고른 입력과 기대 출력을 하나씩 적어 검사하는 테스트.

- 쓰지 않는 표기: 예시 기반 테스트
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-round-trip"></a>왕복 (round-trip)

변환한 뒤 되돌리면 원래 값이 나와야 한다는 속성 패턴. 직렬화와 인코딩 검사에 씁니다.

- 쓰지 않는 표기: 라운드트립, 라운드 트립
- 도입 장: [C02. 예제에서 규칙으로: 첫 속성](../chapters/C02-from-examples-to-rules.md)

### <a id="t-requirement"></a>요구사항 (requirement)

명세가 검사하는 조건 하나. ID와 문서 인용문을 함께 적습니다.

- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-dependent-generation"></a>의존 생성 (dependent generation)

앞서 생성한 값에 따라 다음 생성기를 고르는 생성 방식.

- 코드 표기: `SelectMany`
- 도입 장: [C08. 조합 II: SelectMany, 쿼리 구문, 섞기](../chapters/C08-combinators-2.md)

### <a id="t-causal-profiling"></a>인과 프로파일링 (causal profiling)

코드 영역을 가상으로 빠르게 했을 때 전체 시간이 얼마나 줄어드는지 측정하는 방법.

- 코드 표기: `Causal.Profile`
- 도입 장: [C21. 복잡도, 인과 프로파일링](../chapters/C21-bigo-and-causal.md)

### <a id="t-recursive-generator"></a>재귀 생성기 (recursive generator)

트리처럼 자기 자신을 포함하는 구조를 깊이를 제한해 만드는 생성기.

- 코드 표기: `Gen.Recursive`
- 도입 장: [C09. 도메인 모델, 재귀, 경계 생성](../chapters/C09-domain-and-recursive.md)

### <a id="t-replay"></a>재생 (replay)

실패한 병렬 실행을 시드와 스레드 순서로 다시 실행하는 일.

- 코드 표기: `replay`
- 도입 장: [C16. 병렬, 동시성 테스트](../chapters/C16-parallel.md)

### <a id="t-reproduction"></a>재현 (reproduction)

실패를 같은 입력으로 다시 일으키는 일. 시드가 있으면 결정적으로 재현됩니다.

- 도입 장: [C03. 실패, 축소, 시드 재현](../chapters/C03-failure-shrinking-seed.md)

### <a id="t-repository"></a>저장소 (repository)

도메인 객체의 저장과 조회를 맡는 계층.

- 쓰지 않는 표기: 리포지토리, 레포지토리
- 도입 장: [C32. 애플리케이션, 인프라 계층: 상태, 동시성, 영속성](../chapters/C32-capstone-application.md)

### <a id="t-conformance"></a>적합성 (conformance)

구현이 명세의 전이를 그대로 따르는 성질.

- 코드 표기: `Check.Conform`
- 쓰지 않는 표기: 준수성
- 도입 장: [C25. 구현 적합성](../chapters/C25-spec-conformance.md)

### <a id="t-exhaustive-search"></a>전수 탐색 (exhaustive search)

도달 가능한 모든 상태와 전이를 빠짐없이 방문하는 탐색.

- 코드 표기: `Check.Exhaustive`
- 허용 표기: 완전 탐색
- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-big-o"></a>점근 복잡도 (Big O)

입력 크기가 커질 때 실행 시간이 늘어나는 정도.

- 코드 표기: `BigO`
- 도입 장: [C21. 복잡도, 인과 프로파일링](../chapters/C21-bigo-and-causal.md)

### <a id="t-combinatorial-explosion"></a>조합 폭발 (combinatorial explosion)

입력 차원이 늘수록 검사할 조합 수가 기하급수적으로 늘어나는 현상.

- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-combinator"></a>조합자 (combinator)

생성기를 받아 새 생성기를 만드는 함수. Select, Where, SelectMany 등이 있습니다.

- 쓰지 않는 표기: 컴비네이터, 콤비네이터
- 도입 장: [C07. 조합 I: Select, Where, OneOf, Frequency](../chapters/C07-combinators-1.md)

### <a id="t-terminal-state"></a>종료 상태 (terminal state)

동작이 끝나는 것이 의도된 상태.

- 코드 표기: `Terminal`
- 도입 장: [C22. Spec 입문](../chapters/C22-spec-intro.md)

### <a id="t-single-flight"></a>중복 호출 병합 (single-flight)

같은 키에 대한 동시 요청을 한 번의 실제 호출로 합치는 기법.

- 도입 장: [C17. 비동기 코드 테스트](../chapters/C17-async.md)

### <a id="t-median-estimate"></a>중앙값 추정 (median estimate)

측정값의 중앙값과 그 오차 범위.

- 코드 표기: `MedianEstimate`
- 도입 장: [C21. 복잡도, 인과 프로파일링](../chapters/C21-bigo-and-causal.md)

### <a id="t-liveness-property"></a>진행 요구 (liveness property)

좋은 일이 정해진 단계 안에 반드시 일어난다는 요구.

- 코드 표기: `Response`
- 도입 장: [C23. 요구사항 심화](../chapters/C23-spec-requirements.md)

### <a id="t-minimal-counterexample"></a>최소 반례 (minimal counterexample)

축소가 찾은 가장 단순한 반례. 실패 메시지의 마지막 줄에 나옵니다.

- 도입 장: [C03. 실패, 축소, 시드 재현](../chapters/C03-failure-shrinking-seed.md)

### <a id="t-shrinking"></a>축소 (shrinking)

실패한 입력을, 실패를 유지한 채 더 단순한 입력으로 줄이는 과정.

- 코드 표기: `shrinks`
- 쓰지 않는 표기: 슈링킹, 쉬링킹, 수축
- 도입 장: [C03. 실패, 축소, 시드 재현](../chapters/C03-failure-shrinking-seed.md)

### <a id="t-chi-squared-test"></a>카이제곱 검정 (chi-squared test)

관측 빈도가 기대 빈도와 맞는지 판단하는 통계 검정.

- 코드 표기: `Check.ChiSquared`
- 쓰지 않는 표기: 카이스퀘어 검정, 카이 제곱 검정
- 도입 장: [C10. 분포 확인](../chapters/C10-distribution.md)

### <a id="t-cache-stampede"></a>캐시 쇄도 (cache stampede)

캐시가 비는 순간 많은 요청이 동시에 원본을 호출하는 현상.

- 도입 장: [C17. 비동기 코드 테스트](../chapters/C17-async.md)

### <a id="t-query-syntax"></a>쿼리 구문 (query syntax)

from … select 형태의 LINQ 문법. 생성기를 조합하는 코드를 읽기 쉽게 만듭니다.

- 허용 표기: LINQ 쿼리 구문
- 도입 장: [C08. 조합 II: SelectMany, 쿼리 구문, 섞기](../chapters/C08-combinators-2.md)

### <a id="t-size"></a>크기 (size)

생성값의 복잡도를 나타내는 CsCheck 값. 축소는 크기가 더 작은 실패 입력을 고릅니다.

- 코드 표기: `Size`
- 도입 장: [C11. 사용자 정의 생성기](../chapters/C11-custom-generators.md)

### <a id="t-search-boundary"></a>탐색 경계 (boundary)

전수 탐색이 확장하지 않을 상태를 정하는 조건.

- 코드 표기: `Boundary`
- 도입 장: [C23. 요구사항 심화](../chapters/C23-spec-requirements.md)

### <a id="t-test-gap"></a>테스트 갭 (test gap)

테스트가 검증하지 못하는 코드나 동작.

- 도입 장: [C29. AI 에이전트와 테스트 갭](../chapters/C29-ai-and-test-gaps.md)

### <a id="t-sut"></a>테스트 대상 (system under test)

테스트가 검증하는 코드.

- 허용 표기: SUT
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-test-oracle"></a>테스트 오라클 (test oracle)

올바른 결과를 알려 주는 기준. 단순한 참조 구현이나 이전 버전이 흔한 예입니다.

- 허용 표기: 오라클
- 도입 장: [C01. 기존 테스트의 한계와 PBT가 필요한 이유](../chapters/C01-why-pbt.md)

### <a id="t-test-strategy"></a>테스트 전략 (test strategy)

무엇을 어떤 기법으로 얼마나 검증할지 정한 계획.

- 도입 장: [C30. 실무 예제 개요와 테스트 전략](../chapters/C30-capstone-overview.md)

### <a id="t-test-output"></a>테스트 출력 (test output)

테스트 실행 결과에 함께 남는 텍스트. CsCheck의 writeLine을 여기에 연결합니다.

- 코드 표기: `writeLine`
- 도입 장: [C00. 교재 안내와 실습 환경](../chapters/C00-setup.md)

### <a id="t-test-filter"></a>테스트 필터 (tree node filter)

Microsoft.Testing.Platform이 실행할 테스트를 경로와 속성으로 고르는 식.

- 코드 표기: `--treenode-filter`
- 도입 장: [C00. 교재 안내와 실습 환경](../chapters/C00-setup.md)

### <a id="t-integrated-shrinking"></a>통합 축소 (integrated shrinking)

생성과 축소를 한 메커니즘으로 처리해 축소기를 따로 쓰지 않는 방식.

- 도입 장: [C12. 축소의 원리](../chapters/C12-shrinking.md)

### <a id="t-anti-degeneracy"></a>퇴화 방지 쌍 (anti-degeneracy pair)

요구사항이 항상 참이 되는 퇴화를 막으려고 함께 두는 도달 가능성 요구.

- 도입 장: [C24. 결함 주입](../chapters/C24-spec-faults.md)

### <a id="t-trace"></a>트레이스 (trace)

초기 상태에서 시작한 전이의 나열.

- 코드 표기: `Trace<S>`
- 허용 표기: 실행 경로
- 도입 장: [C25. 구현 적합성](../chapters/C25-spec-conformance.md)

### <a id="t-attribute-csharp"></a>특성 (attribute)

C# 코드 요소에 메타데이터를 다는 문법. 예: [Test], [Property].

- 쓰지 않는 표기: 어트리뷰트, 애트리뷰트
- 도입 장: [C00. 교재 안내와 실습 환경](../chapters/C00-setup.md)

### <a id="t-special-value"></a>특수값 (special value)

NaN, 무한대, -0.0, 최소 정규수처럼 부동소수점 버그를 잘 일으키는 값.

- 코드 표기: `Special`
- 도입 장: [C05. 기본 생성기와 값 분포](../chapters/C05-primitive-generators.md)

### <a id="t-discriminated-union"></a>판별 공용체 (discriminated union)

여러 경우 중 정확히 하나의 값을 가지는 타입. C# 15부터 union 키워드로 선언합니다.

- 코드 표기: `union`
- 허용 표기: union
- 쓰지 않는 표기: 디스크리미네이티드 유니언
- 도입 장: [C19. 동등성 계약 테스트](../chapters/C19-equality.md)

### <a id="t-sample"></a>표본 (sample)

생성기에서 뽑은 값. CsCheck의 Sample 메서드는 표본을 반복해서 뽑아 속성을 검사합니다.

- 코드 표기: `Sample`
- 도입 장: [C02. 예제에서 규칙으로: 첫 속성](../chapters/C02-from-examples-to-rules.md)

### <a id="t-sample-logger"></a>표본 로거 (sample logger)

표본과 결과를 기록하는 CsCheck 확장 지점.

- 코드 표기: `ISampleLogger`
- 도입 장: [C13. 실행 설정, CI, 로깅](../chapters/C13-settings-ci-logging.md)

### <a id="t-property-csharp"></a>프로퍼티 (property (C#))

C# 클래스의 get/set 멤버. 속성 기반 테스트의 속성과 구분하려고 음차합니다.

- 도입 장: [C02. 예제에서 규칙으로: 첫 속성](../chapters/C02-from-examples-to-rules.md)

### <a id="t-filtering"></a>필터링 (filtering)

조건에 맞지 않는 생성값을 버리는 일. 너무 많이 버리면 느려지고 분포가 왜곡됩니다.

- 코드 표기: `Where`
- 도입 장: [C07. 조합 I: Select, Where, OneOf, Frequency](../chapters/C07-combinators-1.md)

### <a id="t-hash-check"></a>해시 회귀 검사 (hash check)

많은 출력을 해시 하나로 요약해 이전 실행과 비교하는 CsCheck의 회귀 검사.

- 코드 표기: `Check.Hash`
- 도입 장: [C18. 회귀 테스트](../chapters/C18-regression.md)

### <a id="t-extension-property"></a>확장 프로퍼티 (extension property)

C# 14 extension 블록으로 기존 타입에 붙인 프로퍼티. CsCheck 5.0의 Array, List 등이 해당합니다.

- 도입 장: [C06. 컬렉션 생성기](../chapters/C06-collection-generators.md)

### <a id="t-environment-variable"></a>환경변수 (environment variable)

프로세스에 전달되는 이름-값 설정. CsCheck_Seed처럼 테스트 설정을 코드 밖에서 바꿀 때 씁니다.

- 코드 표기: `CsCheck_Iter`, `CsCheck_Time`
- 도입 장: [C13. 실행 설정, CI, 로깅](../chapters/C13-settings-ci-logging.md)

### <a id="t-regression-test"></a>회귀 테스트 (regression test)

이전에 맞았던 결과가 바뀌지 않았는지 확인하는 테스트.

- 도입 장: [C18. 회귀 테스트](../chapters/C18-regression.md)

## 영문 색인

| 영문 | 한글 |
|---|---|
| AI agent | [AI 에이전트](#t-ai-agent) |
| algebraic law | [대수 법칙](#t-algebraic-law) |
| anti-degeneracy pair | [퇴화 방지 쌍](#t-anti-degeneracy) |
| anti-pattern | [안티패턴](#t-anti-pattern) |
| Arbitrary | [Arb 방식](#t-arbitrary) |
| associativity | [결합 법칙](#t-associativity) |
| attribute | [특성](#t-attribute-csharp) |
| best practice | [모범 사례](#t-best-practice) |
| Big O | [점근 복잡도](#t-big-o) |
| boundary | [탐색 경계](#t-search-boundary) |
| boundary value | [경계값](#t-boundary-value) |
| business rule | [비즈니스 규칙](#t-business-rule) |
| cache stampede | [캐시 쇄도](#t-cache-stampede) |
| causal profiling | [인과 프로파일링](#t-causal-profiling) |
| chi-squared test | [카이제곱 검정](#t-chi-squared-test) |
| classify | [분류 표](#t-classify) |
| closed hierarchy | [closed 계층](#t-closed-hierarchy) |
| combinator | [조합자](#t-combinator) |
| combinatorial explosion | [조합 폭발](#t-combinatorial-explosion) |
| commutativity | [교환 법칙](#t-commutativity) |
| conformance | [적합성](#t-conformance) |
| contract test | [계약 테스트](#t-contract-test) |
| counterexample | [반례](#t-counterexample) |
| deadlock | [교착 상태](#t-deadlock) |
| dependent generation | [의존 생성](#t-dependent-generation) |
| determinism | [결정론](#t-determinism) |
| discriminated union | [판별 공용체](#t-discriminated-union) |
| distribution | [분포](#t-distribution) |
| domain generator | [도메인 생성기](#t-domain-generator) |
| environment variable | [환경변수](#t-environment-variable) |
| equality contract | [동등성 계약](#t-equality-contract) |
| example-based testing | [예제 기반 테스트](#t-example-based-testing) |
| exhaustive search | [전수 탐색](#t-exhaustive-search) |
| explicit test | [명시 실행 테스트](#t-explicit-test) |
| extension property | [확장 프로퍼티](#t-extension-property) |
| extreme value | [극값](#t-extreme-value) |
| fault | [결함](#t-fault) |
| fault injection | [결함 주입](#t-fault-injection) |
| filtering | [필터링](#t-filtering) |
| flaky test | [불안정한 테스트](#t-flaky-test) |
| generator | [생성기](#t-generator) |
| hash check | [해시 회귀 검사](#t-hash-check) |
| idempotence | [멱등성](#t-idempotence) |
| idempotency key | [멱등 키](#t-idempotency-key) |
| inductive property | [귀납 속성](#t-induction-property) |
| integrated shrinking | [통합 축소](#t-integrated-shrinking) |
| invariant | [불변식](#t-invariant) |
| iteration | [반복](#t-iteration) |
| lab | [실습 프로젝트](#t-lab) |
| line coverage | [라인 커버리지](#t-line-coverage) |
| linearizability | [선형화 가능성](#t-linearizability) |
| liveness property | [진행 요구](#t-liveness-property) |
| median estimate | [중앙값 추정](#t-median-estimate) |
| metamorphic relation | [메타모픽 관계](#t-metamorphic-relation) |
| metamorphic testing | [메타모픽 테스트](#t-metamorphic-testing) |
| minimal counterexample | [최소 반례](#t-minimal-counterexample) |
| model | [모델](#t-model) |
| model checking | [모델 검사](#t-model-checking) |
| model-based testing | [모델 기반 테스트](#t-model-based-testing) |
| Monte Carlo search | [몬테카를로 탐색](#t-monte-carlo-search) |
| mutant | [뮤턴트](#t-mutant) |
| mutation testing | [뮤테이션 테스트](#t-mutation-testing) |
| nondeterminism | [비결정성](#t-nondeterminism) |
| nonempty | [비어 있지 않은 컬렉션](#t-nonempty) |
| operation | [연산](#t-operation) |
| permuted congruential generator | [PCG](#t-pcg) |
| property | [속성](#t-property-pbt) |
| property (C#) | [프로퍼티](#t-property-csharp) |
| property-based testing | [속성 기반 테스트](#t-property-based-testing) |
| query syntax | [쿼리 구문](#t-query-syntax) |
| race condition | [경쟁 조건](#t-race-condition) |
| random testing | [무작위 테스트](#t-random-testing) |
| range indexer | [범위 인덱서](#t-range-indexer) |
| recursive generator | [재귀 생성기](#t-recursive-generator) |
| refactoring safety net | [리팩터링 안전망](#t-safety-net) |
| regression test | [회귀 테스트](#t-regression-test) |
| replay | [재생](#t-replay) |
| repository | [저장소](#t-repository) |
| reproduction | [재현](#t-reproduction) |
| requirement | [요구사항](#t-requirement) |
| round-trip | [왕복](#t-round-trip) |
| safety property | [안전성 요구](#t-safety-property) |
| sample | [표본](#t-sample) |
| sample logger | [표본 로거](#t-sample-logger) |
| seed | [시드](#t-seed) |
| selection bias | [선택 편향](#t-selection-bias) |
| shrinking | [축소](#t-shrinking) |
| shuffle | [섞기](#t-shuffle) |
| sigma | [시그마](#t-sigma) |
| sign test | [부호 검정](#t-sign-test) |
| single source of truth | [단일 진실 원천](#t-ssot) |
| single-flight | [중복 호출 병합](#t-single-flight) |
| size | [크기](#t-size) |
| skipped | [건너뜀](#t-skipped) |
| special value | [특수값](#t-special-value) |
| specification | [명세](#t-specification) |
| state machine | [상태 기계](#t-state-machine) |
| state space | [상태 공간](#t-state-space) |
| system under test | [테스트 대상](#t-sut) |
| tautological property | [동어반복 속성](#t-tautological-property) |
| terminal state | [종료 상태](#t-terminal-state) |
| test gap | [테스트 갭](#t-test-gap) |
| test oracle | [테스트 오라클](#t-test-oracle) |
| test output | [테스트 출력](#t-test-output) |
| test strategy | [테스트 전략](#t-test-strategy) |
| tiered compilation | [계층형 컴파일](#t-tiered-compilation) |
| trace | [트레이스](#t-trace) |
| tree node filter | [테스트 필터](#t-test-filter) |
| uniform distribution | [균등 분포](#t-uniform-distribution) |
| unit in the last place | [ULP](#t-ulp) |
| vacuous truth | [공허한 참](#t-vacuous-truth) |
| value object | [값 객체](#t-value-object) |
| warm-up | [예열](#t-warm-up) |
| weighted choice | [가중 선택](#t-weighted-choice) |
