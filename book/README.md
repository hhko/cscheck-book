# CsCheck로 배우는 속성 기반 테스트

<!-- TODO(작성): 표지와 소개 -->

<!-- GENERATED:toc from ssot/curriculum.yaml — 직접 수정 금지 -->
## 목차

**Part 0. 시작하기**

- [C00. 교재 안내와 실습 환경](chapters/C00-setup.md)

**Part 1. 속성 기반 테스트 첫걸음**

- [C01. 기존 테스트의 한계와 PBT가 필요한 이유](chapters/C01-why-pbt.md)
- [C02. 예제에서 규칙으로: 첫 속성](chapters/C02-from-examples-to-rules.md)
- [C03. 실패, 축소, 시드 재현](chapters/C03-failure-shrinking-seed.md)
- [C04. 좋은 속성 찾기: 패턴 카탈로그](chapters/C04-property-patterns.md)

**Part 2. 생성기 완전 정복**

- [C05. 기본 생성기와 값 분포](chapters/C05-primitive-generators.md)
- [C06. 컬렉션 생성기](chapters/C06-collection-generators.md)
- [C07. 조합 I: Select, Where, OneOf, Frequency](chapters/C07-combinators-1.md)
- [C08. 조합 II: SelectMany, 쿼리 구문, 섞기](chapters/C08-combinators-2.md)
- [C09. 도메인 모델, 재귀, 경계 생성](chapters/C09-domain-and-recursive.md)
- [C10. 분포 확인](chapters/C10-distribution.md)
- [C11. 사용자 정의 생성기](chapters/C11-custom-generators.md)

**Part 3. 엔진 원리와 운영**

- [C12. 축소의 원리](chapters/C12-shrinking.md)
- [C13. 실행 설정, CI, 로깅](chapters/C13-settings-ci-logging.md)

**Part 4. 상태가 있는 시스템**

- [C14. 모델 기반 테스트](chapters/C14-model-based.md)
- [C15. 메타모픽 테스트](chapters/C15-metamorphic.md)
- [C16. 병렬, 동시성 테스트](chapters/C16-parallel.md)
- [C17. 비동기 코드 테스트](chapters/C17-async.md)

**Part 5. 회귀, 동등성, 성능**

- [C18. 회귀 테스트](chapters/C18-regression.md)
- [C19. 동등성 계약 테스트](chapters/C19-equality.md)
- [C20. 성능 테스트](chapters/C20-performance.md)
- [C21. 복잡도, 인과 프로파일링](chapters/C21-bigo-and-causal.md)

**Part 6. 명세(Spec) 테스트**

- [C22. Spec 입문](chapters/C22-spec-intro.md)
- [C23. 요구사항 심화](chapters/C23-spec-requirements.md)
- [C24. 결함 주입](chapters/C24-spec-faults.md)
- [C25. 구현 적합성](chapters/C25-spec-conformance.md)
- [C26. Spec 사례 연구](chapters/C26-spec-case-studies.md)

**Part 7. 실전 모범 사례와 생태계**

- [C27. 실전 도입 전략](chapters/C27-practical-strategies.md)
- [C28. PBT, CsCheck 모범 사례와 안티패턴](chapters/C28-best-practices.md)
- [C29. AI 에이전트와 테스트 갭](chapters/C29-ai-and-test-gaps.md)

**Part 8. 최종 실무 예제: 주문 처리 서비스 OrderFlow**

- [C30. 실무 예제 개요와 테스트 전략](chapters/C30-capstone-overview.md)
- [C31. 도메인 계층 검증](chapters/C31-capstone-domain.md)
- [C32. 애플리케이션, 인프라 계층: 상태, 동시성, 영속성](chapters/C32-capstone-application.md)
- [C33. 주문 수명주기 명세와 적합성](chapters/C33-capstone-lifecycle-spec.md)
- [C34. API 계약, 성능, 운영과 회고](chapters/C34-capstone-api-ops.md)

## 학습 경로

- **입문 경로**: PBT를 처음 접한다면 첫 속성부터 생성기와 축소까지 차례로 익힙니다.
  - C00 → C01 → C02 → C03 → C04 → C05 → C06 → C07 → C10 → C12
- **실무 빠른 경로**: 바로 실무에 적용하려면 첫 속성과 조합 다음에 실행 설정, 모델 기반, 병렬, 회귀 테스트, 도입 전략과 모범 사례를 보고 실무 예제 앞부분(C30~C32)으로 넘어갑니다.
  - C00 → C01 → C02 → C03 → C04 → C07 → C08 → C13 → C14 → C16 → C18 → C27 → C28 → C30 → C31 → C32
- **Spec 심화 경로**: 요구사항을 명세로 옮겨 증명하는 기법을 익힙니다.
  - C00 → C02 → C03 → C14 → C22 → C23 → C24 → C25 → C26 → C33
<!-- /GENERATED -->
