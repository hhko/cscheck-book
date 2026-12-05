<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# 목차

| 상태 | 장 수 |
|---|---|
| planned | 0 |
| coded | 0 |
| verified | 35 |
| written | 0 |

## Part 0. 시작하기

교재 구성과 실습 환경, 스크립트로 장을 빌드하고 실행하는 방법을 익힙니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C00 | [교재 안내와 실습 환경](chapters/C00-setup.md) | 4 | 1 | verified | `labs/C00-setup` |

## Part 1. 속성 기반 테스트 첫걸음

기존 테스트의 한계에서 출발해 첫 속성을 쓰고, 실패를 읽고 재현하고, 좋은 속성을 찾는 패턴을 익힙니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C01 | [기존 테스트의 한계와 PBT가 필요한 이유](chapters/C01-why-pbt.md) | 5 | 2 | verified | `labs/C01-why-pbt` |
| C02 | [예제에서 규칙으로: 첫 속성](chapters/C02-from-examples-to-rules.md) | 4 | 3 | verified | `labs/C02-from-examples-to-rules` |
| C03 | [실패, 축소, 시드 재현](chapters/C03-failure-shrinking-seed.md) | 4 | 3 | verified | `labs/C03-failure-shrinking-seed` |
| C04 | [좋은 속성 찾기: 패턴 카탈로그](chapters/C04-property-patterns.md) | 4 | 4 | verified | `labs/C04-property-patterns` |

## Part 2. 생성기 완전 정복

기본 생성기부터 컬렉션, 조합자, 도메인, 재귀 생성기, 분포 확인, 사용자 정의 생성기까지 다룹니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C05 | [기본 생성기와 값 분포](chapters/C05-primitive-generators.md) | 5 | 3 | verified | `labs/C05-primitive-generators` |
| C06 | [컬렉션 생성기](chapters/C06-collection-generators.md) | 4 | 3 | verified | `labs/C06-collection-generators` |
| C07 | [조합 I: Select, Where, OneOf, Frequency](chapters/C07-combinators-1.md) | 4 | 3 | verified | `labs/C07-combinators-1` |
| C08 | [조합 II: SelectMany, 쿼리 구문, 섞기](chapters/C08-combinators-2.md) | 3 | 3 | verified | `labs/C08-combinators-2` |
| C09 | [도메인 모델, 재귀, 경계 생성](chapters/C09-domain-and-recursive.md) | 3 | 3 | verified | `labs/C09-domain-and-recursive` |
| C10 | [분포 확인](chapters/C10-distribution.md) | 3 | 3 | verified | `labs/C10-distribution` |
| C11 | [사용자 정의 생성기](chapters/C11-custom-generators.md) | 4 | 3 | verified | `labs/C11-custom-generators` |

## Part 3. 엔진 원리와 운영

축소가 어떻게 동작하는지와 실행 설정, CI, 로깅을 다룹니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C12 | [축소의 원리](chapters/C12-shrinking.md) | 3 | 3 | verified | `labs/C12-shrinking` |
| C13 | [실행 설정, CI, 로깅](chapters/C13-settings-ci-logging.md) | 4 | 2 | verified | `labs/C13-settings-ci-logging` |

## Part 4. 상태가 있는 시스템

모델 기반, 메타모픽, 병렬, 비동기 테스트로 상태와 동시성을 검증합니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C14 | [모델 기반 테스트](chapters/C14-model-based.md) | 3 | 4 | verified | `labs/C14-model-based` |
| C15 | [메타모픽 테스트](chapters/C15-metamorphic.md) | 3 | 3 | verified | `labs/C15-metamorphic` |
| C16 | [병렬, 동시성 테스트](chapters/C16-parallel.md) | 4 | 3 | verified | `labs/C16-parallel` |
| C17 | [비동기 코드 테스트](chapters/C17-async.md) | 3 | 2 | verified | `labs/C17-async` |

## Part 5. 회귀, 동등성, 성능

회귀 고정, 동등성 계약, 성능 비교, 복잡도와 인과 프로파일링을 다룹니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C18 | [회귀 테스트](chapters/C18-regression.md) | 3 | 2 | verified | `labs/C18-regression` |
| C19 | [동등성 계약 테스트](chapters/C19-equality.md) | 4 | 3 | verified | `labs/C19-equality` |
| C20 | [성능 테스트](chapters/C20-performance.md) | 4 | 2 | verified | `labs/C20-performance` |
| C21 | [복잡도, 인과 프로파일링](chapters/C21-bigo-and-causal.md) | 3 | 2 | verified | `labs/C21-bigo-and-causal` |

## Part 6. 명세(Spec) 테스트

요구사항을 상태 기계로 옮겨 전수 탐색으로 증명하고, 결함 주입과 구현 적합성까지 확인합니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C22 | [Spec 입문](chapters/C22-spec-intro.md) | 4 | 2 | verified | `labs/C22-spec-intro` |
| C23 | [요구사항 심화](chapters/C23-spec-requirements.md) | 4 | 3 | verified | `labs/C23-spec-requirements` |
| C24 | [결함 주입](chapters/C24-spec-faults.md) | 3 | 2 | verified | `labs/C24-spec-faults` |
| C25 | [구현 적합성](chapters/C25-spec-conformance.md) | 4 | 2 | verified | `labs/C25-spec-conformance` |
| C26 | [Spec 사례 연구](chapters/C26-spec-case-studies.md) | 2 | 2 | verified | `labs/C26-spec-case-studies` |

## Part 7. 실전 모범 사례와 생태계

실전 도입 전략, 모범 사례와 안티패턴, AI 에이전트와 테스트 갭을 다룹니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C27 | [실전 도입 전략](chapters/C27-practical-strategies.md) | 4 | 2 | verified | `labs/C27-practical-strategies` |
| C28 | [PBT, CsCheck 모범 사례와 안티패턴](chapters/C28-best-practices.md) | 4 | 3 | verified | `labs/C28-best-practices` |
| C29 | [AI 에이전트와 테스트 갭](chapters/C29-ai-and-test-gaps.md) | 2 | 1 | verified | `labs/C29-ai-and-test-gaps` |

## Part 8. 최종 실무 예제: 주문 처리 서비스 OrderFlow

레이어드 솔루션 하나에 앞의 모든 기법을 적용합니다.

| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |
|---|---|---|---|---|---|
| C30 | [실무 예제 개요와 테스트 전략](chapters/C30-capstone-overview.md) | 4 | 0 | verified | `capstone/OrderFlow` |
| C31 | [도메인 계층 검증](chapters/C31-capstone-domain.md) | 4 | 0 | verified | `capstone/OrderFlow` |
| C32 | [애플리케이션, 인프라 계층: 상태, 동시성, 영속성](chapters/C32-capstone-application.md) | 4 | 0 | verified | `capstone/OrderFlow` |
| C33 | [주문 수명주기 명세와 적합성](chapters/C33-capstone-lifecycle-spec.md) | 4 | 0 | verified | `capstone/OrderFlow` |
| C34 | [API 계약, 성능, 운영과 회고](chapters/C34-capstone-api-ops.md) | 4 | 0 | verified | `capstone/OrderFlow` |

## 부록

- [부록 A. 버전 역사와 마이그레이션](appendix/A-releases.md)
- [부록 B. 공개 API 레퍼런스, 커버리지](appendix/B-api-coverage.md)
- [부록 C. 치트시트](appendix/C-cheatsheet.md)
- [부록 D. 라이브러리 비교](appendix/D-comparison.md)
- [부록 E. 용어집](appendix/E-glossary.md)
- [부록 F. 통합 FAQ](appendix/F-faq.md)
- [부록 G. 출처, upstream 예제 색인](appendix/G-sources.md)
- [부록 H. 모범 사례, 안티패턴 체크리스트](appendix/H-practices.md)
