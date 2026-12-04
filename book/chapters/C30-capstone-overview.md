<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C30. 실무 예제 개요와 테스트 전략

> Part VIII. 최종 실무 예제: 주문 처리 서비스 OrderFlow · 상태 `planned` · 실습 [`capstone/OrderFlow`](../../capstone/OrderFlow/docs/business-rules.md) · 선수 장 [C29](C29-ai-and-test-gaps.md)

## 목적

비즈니스 규칙서를 읽고, 규칙마다 검증 기법을 고르고, 도메인 생성기 라이브러리를 설계합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C30-O1 | 비즈니스 규칙서와 솔루션 구조를 이해합니다. |
| C30-O2 | 규칙마다 검증 기법을 고르는 테스트 전략 표를 작성합니다. |
| C30-O3 | 도메인 생성기 라이브러리(OrderFlow.Testing)를 설계합니다. |
| C30-O4 | 빠른 스위트와 야간 장시간 실행으로 CI 계획을 세웁니다. |

## 배경

OrderFlow는 주문 생성부터 결제, 출고, 취소, 환불까지를 다루는 레이어드 서비스입니다. 실무 저장소처럼 테스트 유틸리티 프로젝트를 둡니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [비즈니스 규칙](../appendix/E-glossary.md#t-business-rule) | business rule | 도메인이 지켜야 할 규칙. OrderFlow에서는 BR-###으로 관리합니다. |
| [테스트 전략](../appendix/E-glossary.md#t-test-strategy) | test strategy | 무엇을 어떤 기법으로 얼마나 검증할지 정한 계획. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A·FAQ

이 장의 문답은 아직 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

이 장의 과제는 아직 없습니다.
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례·함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처·더 읽을거리

이 장에 등록된 출처는 아직 없습니다.
<!-- /GENERATED -->
