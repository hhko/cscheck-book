<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C31. 도메인 계층 검증

> Part 8. 최종 실무 예제: 주문 처리 서비스 OrderFlow, 상태 `verified`, 실습 [`capstone/OrderFlow`](../../capstone/OrderFlow/docs/business-rules.md), 선수 장 [C30](C30-capstone-overview.md)

## 목적

값 객체의 동등성과 가격, 할인, 세금 규칙을 속성으로 검증합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C31-O1 | Money, Quantity, Sku 값 객체의 동등성 계약을 검증합니다. |
| C31-O2 | 주문 합계, 할인, 세금 규칙을 불변식, 오라클, 메타모픽 속성으로 검증합니다. |
| C31-O3 | 할인 배분의 합계 보존과 단조성, 반올림 경계를 검증합니다. |
| C31-O4 | 가격 엔진 결과를 Single과 Hash로 고정합니다. |

## 배경

도메인 계층은 순수 함수가 많아 속성 기반 테스트가 가장 잘 맞는 곳입니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [값 객체](../appendix/E-glossary.md#t-value-object) | value object | 식별자 없이 값으로만 같음을 판단하는 도메인 객체. |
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
