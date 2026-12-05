<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C34. API 계약, 성능, 운영과 회고

> Part 8. 최종 실무 예제: 주문 처리 서비스 OrderFlow, 상태 `verified`, 실습 [`capstone/OrderFlow`](../../capstone/OrderFlow/docs/business-rules.md), 선수 장 [C33](C33-capstone-lifecycle-spec.md)

## 목적

API 계약을 검증하고, 성능 회귀를 막고, 운영 절차와 테스트 강도를 회고합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C34-O1 | WebApplicationFactory에 생성된 요청을 보내 왕복, 멱등 키, 검증 오류 응답을 확인합니다. |
| C34-O2 | Faster로 최적화를 검증하고 BigO로 복잡도 회귀를 막습니다. |
| C34-O3 | 시드 재현 절차와 반례 승격으로 CI 실패에 대응합니다. |
| C34-O4 | 뮤턴트로 테스트 강도를 측정하고 회고합니다. |

## 배경

실무 서비스는 API 계약, 성능, 장애 대응 절차까지 검증해야 합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [계약 테스트](../appendix/E-glossary.md#t-contract-test) | contract test | API가 약속한 요청, 응답 형식과 의미를 지키는지 확인하는 테스트. |
| [멱등 키](../appendix/E-glossary.md#t-idempotency-key) | idempotency key | 같은 요청을 여러 번 보내도 한 번만 처리되게 하는 요청 식별자. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

이 장의 문답은 아직 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

이 장의 과제는 아직 없습니다.
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

이 장에 등록된 출처는 아직 없습니다.
<!-- /GENERATED -->
