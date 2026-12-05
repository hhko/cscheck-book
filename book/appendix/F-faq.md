<!-- GENERATED from ssot/qa.yaml — 직접 수정 금지 -->
# 부록 F. 통합 FAQ

장별 FAQ를 주제별로 모았습니다.

## PBT 일반

**예제 테스트를 모두 지워야 하나요?** <sub>(C01-F1, [C01](../chapters/C01-why-pbt.md))</sub>

아닙니다. 예제 테스트는 문서 역할과 특정 회귀 고정에 좋습니다. PBT는 규칙을 검사하고, 찾은 반례는 예제 테스트로 남겨 함께 씁니다.

**라인 커버리지가 100%면 충분하지 않나요?** <sub>(C01-F2, [C01](../chapters/C01-why-pbt.md))</sub>

커버리지는 코드가 실행되었다는 사실만 알려 줍니다. 결과를 제대로 검사했는지는 뮤턴트 검출 수로 확인해야 합니다.

## Sample

**Sample은 몇 번 반복하나요?** <sub>(C02-F1, [C02](../chapters/C02-from-examples-to-rules.md))</sub>

기본 100회입니다. iter 인자나 CsCheck_Iter 환경변수로 바꿉니다.

## Spec

**상태 공간이 크면 전수 탐색을 못 하나요?** <sub>(C22-F1, [C22](../chapters/C22-spec-intro.md))</sub>

Boundary로 탐색 경계를 정하거나 Check.Sample로 표본 탐색을 합니다.

**결함이 NotFound로 나오면 무엇을 뜻하나요?** <sub>(C24-F1, [C24](../chapters/C24-spec-faults.md))</sub>

표본 탐색에서 결함이 적용된 전이를 만나지 못했다는 뜻입니다. 탐색을 늘리거나 전수 탐색을 씁니다.

## 모델 기반

**연산의 반환값은 어디서 검사하나요?** <sub>(C14-F1, [C14](../chapters/C14-model-based.md))</sub>

연산 람다 안에서 실제 구현과 모델의 반환값을 비교합니다. 최종 상태 비교는 반환값을 보지 않습니다.

## 모범 사례

**실패한 속성을 고치려고 조건을 약하게 바꿔도 되나요?** <sub>(C28-F1, [C28](../chapters/C28-best-practices.md))</sub>

안 됩니다. 반례가 실제 버그인지 먼저 확인하고, 규칙이 틀렸을 때만 근거를 적고 바꿉니다.

## 병렬

**병렬 테스트 실패를 재현하려면 어떻게 하나요?** <sub>(C16-F1, [C16](../chapters/C16-parallel.md))</sub>

실패 메시지의 시드(스레드 순서 접미사 포함)를 replay로 넘겨 같은 실행을 재생합니다.

## 분포

**1%로만 나오는 입력은 100회 반복에서 한 번이라도 나오나요?** <sub>(C10-F1, [C10](../chapters/C10-distribution.md))</sub>

약 63% 확률로 한 번 이상 나오고, 약 37% 확률로 한 번도 나오지 않습니다.

## 비동기

**Gen.Operation에 async 람다를 쓸 수 있나요?** <sub>(C17-F1, [C17](../chapters/C17-async.md))</sub>

CsCheck 5.0부터 컴파일 오류입니다. 비동기 연산은 GenOperationAsync.Create와 SampleModelBasedAsync를 씁니다.

## 생성기

**Gen.Int는 극값을 얼마나 자주 내나요?** <sub>(C05-F1, [C05](../chapters/C05-primitive-generators.md))</sub>

CsCheck 5.0부터 약 64번에 1번 최솟값이나 최댓값을 냅니다.

**Gen.Single과 gen.Single()은 같은 것인가요?** <sub>(C05-F2, [C05](../chapters/C05-primitive-generators.md))</sub>

다릅니다. Gen.Single은 float 생성기이고, gen.Single()은 생성기에서 값 하나를 뽑는 확장 메서드입니다.

**Gen.Int.Array가 CS1061 오류를 냅니다.** <sub>(C06-F1, [C06](../chapters/C06-collection-generators.md))</sub>

CsCheck 5.0부터 Array, List 등은 확장 프로퍼티라 파일에 using CsCheck;가 있어야 합니다.

**Where를 많이 쓰면 어떻게 되나요?** <sub>(C07-F1, [C07](../chapters/C07-combinators-1.md))</sub>

조건에 맞는 값을 찾을 때까지 다시 생성하므로 느려지고 분포가 왜곡됩니다. 가능하면 Select로 조건을 만족하는 값을 직접 만듭니다.

## 성능

**Faster 결과가 실행마다 다릅니다.** <sub>(C20-F1, [C20](../chapters/C20-performance.md))</sub>

성능 측정은 잡음이 있습니다. Release 빌드, warmUp, 충분한 sigma로 판단하고 수치는 예시로만 인용합니다.

## 실패와 재현

**실패 메시지의 skipped는 오류인가요?** <sub>(C03-F1, [C03](../chapters/C03-failure-shrinking-seed.md))</sub>

아닙니다. 축소 중 이미 찾은 반례보다 크다고 판단해 검사하지 않은 후보의 수입니다.

**CI에서 실패한 테스트를 로컬에서 재현하려면 어떻게 하나요?** <sub>(C03-F2, [C03](../chapters/C03-failure-shrinking-seed.md))</sub>

실패 메시지의 시드를 seed: 인자나 CsCheck_Seed 환경변수로 넘기면 같은 입력이 다시 만들어집니다.

## 실행 설정

**iter: 0이면 어떻게 되나요?** <sub>(C13-F1, [C13](../chapters/C13-settings-ci-logging.md))</sub>

아무 반복도 실행하지 않고 통과합니다. 속성을 한 번도 검사하지 않은 공허한 참입니다.

**잘못된 CsCheck_ 환경변수는 무시되나요?** <sub>(C13-F2, [C13](../chapters/C13-settings-ci-logging.md))</sub>

CsCheck 5.0부터 잘못된 설정은 예외를 던집니다.

## 실행 환경

**왜 Release로 실행하나요?** <sub>(C00-F1, [C00](../chapters/C00-setup.md))</sub>

성능 장(C20, C21)의 측정이 Debug 빌드에서는 의미가 없고, CsCheck 반복 실행도 Release에서 빠르기 때문입니다.

**과제 테스트가 기본 실행에서 빠지는 이유는 무엇인가요?** <sub>(C00-F2, [C00](../chapters/C00-setup.md))</sub>

과제 스텁은 [Explicit]이라 필터로 직접 고를 때만 실행됩니다. 구현 전에는 실패하는 것이 정상이기 때문입니다.

## 회귀

**Check.Hash의 기대값은 어디에 저장되나요?** <sub>(C18-F1, [C18](../chapters/C18-regression.md))</sub>

기대 해시는 테스트 코드의 expected 인자에 적습니다. expected 없이 실행하면 'Hash is …'로 값을 알려 줍니다. expected를 준 올바른 실행은 더한 값들을 로컬 캐시(%LOCALAPPDATA%/CsCheck)에 저장하고, 나중에 해시가 달라지면 이 캐시와 비교해 처음 달라진 값을 보고합니다.
