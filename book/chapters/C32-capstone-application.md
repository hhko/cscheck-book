<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C32. 애플리케이션, 인프라 계층: 상태, 동시성, 영속성

> Part 8. 최종 실무 예제: 주문 처리 서비스 OrderFlow, 상태 `verified`, 실습 [`capstone/OrderFlow`](../../capstone/OrderFlow/docs/business-rules.md), 선수 장 [C31](C31-capstone-domain.md)

## 목적

재고 예약, 동시 예약, 비동기 저장소, 직렬화와 영속성 왕복을 검증합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C32-O1 | 재고 예약을 모델 기반으로 검증합니다. |
| C32-O2 | 동시 예약의 선형화 가능성을 검사해 초과 예약 버그를 찾습니다. |
| C32-O3 | 비동기 저장소와 중복 호출 병합 캐시를 검증합니다. |
| C32-O4 | JSON DTO와 EF Core, SQLite 저장소의 왕복을 검증하고 decimal, DateTimeOffset 표현 함정을 찾습니다. |

## 배경

애플리케이션 계층은 상태와 동시성, 인프라 계층은 표현 변환에서 버그가 납니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [저장소](../appendix/E-glossary.md#t-repository) | repository | 도메인 객체의 저장과 조회를 맡는 계층. |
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
