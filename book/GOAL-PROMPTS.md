# 2~4단계 시작 안내 (/goal 문장과 실행 방법)

1단계 게이트(`dotnet tasks.cs -- gate --stage 1`)가 통과한 뒤에 사용합니다. `/goal`은 사용자만 입력할 수 있는 Claude Code 명령입니다. 에이전트는 완료 조건을 채울 때까지 턴을 이어 가며, 운영 규칙은 루트 `CLAUDE.md`에서 읽습니다.

## 1. 시작 전 확인

1. 저장소 루트에서 Claude Code를 엽니다.
2. 상태를 확인합니다. 아래 두 명령이 모두 통과해야 합니다.
   ```
   .\scripts\check.ps1 -Summary
   dotnet tasks.cs -- gate --turn
   ```
   `book/gate-log.jsonl`에 `stage 1 PASS` 기록(기준선)이 있어야 합니다.
3. 권한 모드를 고릅니다. 무인으로 진행하려면 `Shift+Tab`으로 auto 모드(자동 수락)로 바꿉니다. 단계마다 확인하고 싶으면 기본 모드로 두고 권한 요청에 답합니다.
4. 작업 트리가 깨끗한지 확인합니다(`git status`). 에이전트가 턴마다 커밋 1개를 남기므로, 시작점이 깨끗해야 되돌리기 쉽습니다.

## 2. 2단계 /goal 문장 (코드 우선 구현)

아래 블록 전체를 그대로 입력합니다.

```
/goal .\book\PLAN.md 의 2단계(코드 우선 구현)를 끝까지 수행한다. 운영 규칙은 CLAUDE.md, 사실의 원천은 ssot/ 와 book/PROGRESS.md 이다. 기준은 .NET 11(net11.0), C# 15이고 모든 코드는 C# 15 최신 문법(ssot/STYLE-GUIDE.md 3절, D-017)으로 쓴다. 빌드, 실행, 검증은 scripts\*.ps1 로만 한다.
진행: C00을 포함해 Part 0부터 Part 8(C34)까지 장 순서대로 SUT, Examples(목표마다 통과 테스트 1개 이상), Facts, Exercises 스텁, Solutions(Part VI는 Specs)를 만들고, 같은 턴에 sut-catalog, exercises(FQN), qa, sources, glossary, practices, release-map, business-rules를 갱신한다. 장마다 .\scripts\build.ps1 -Chapter Cnn → .\scripts\test.ps1 -Chapter Cnn → 과제마다 .\scripts\exercise.ps1 Cnn-Ek -Solution → .\scripts\api.ps1 → 갭 루프(미사용 API는 예제 추가, 목차 보강, 사유 있는 제외 중 하나, decisions.md에 기록) 순서로 진행한다.
게이트 의무: 매 턴 끝 dotnet tasks.cs -- gate --turn 후 커밋 1개, 장 완료 시 dotnet tasks.cs -- gate --chapter Cnn --promote verified, Part 완료 시 dotnet tasks.cs -- gate --part Pn, 마지막에 dotnet tasks.cs -- gate --stage 2. 게이트가 FAIL이면 다음 작업으로 넘어가지 않고 원인을 고친 뒤 같은 게이트를 다시 통과시킨다. 같은 게이트가 3번 연속 실패하면 PROGRESS의 "막힌 점"에 적고 접근을 바꾼다. 장 상태는 게이트로만 바꾼다.
완료 조건(마지막 턴 출력에 실제 명령 결과로 보여야 함):
1) dotnet tasks.cs -- gate --stage 2 → PASS(exit 0). 결과 표에 전체 Release 빌드 경고 0, 오류 0, labs\* 와 capstone\OrderFlow 테스트 실패 0, coverage --check 통과(범위 안 공개 API 패밀리 100% 사용 또는 사유 있는 제외, 장별 주장 일치), 모든 장 verified 이상이 나타남
2) book/gate-log.jsonl 에 C00~C34 모든 장의 verified 장 게이트와 P0~P8 Part 게이트가 PASS로 기록됨
3) 테스트 원장에 결정 없는 삭제, Skip 0, reference 해시와 게이트 정의 해시가 기준선과 일치
제약: reference/ 수정 금지. 생성 블록과 생성 파일(Common\, chapters.json, gates.json, slnx 등) 직접 수정 금지. 실패한 속성을 약화하거나 테스트를 삭제, Skip해서 통과시키지 않는다. 게이트 정의(ssot/gates.yaml)와 검사 도구를 완화하지 않는다. push하지 않는다. 매 턴 끝에 PROGRESS 요약과 dotnet tasks.cs -- gate --turn 결과 표를 출력한다.
또는 150턴이 지나면 중단하고 남은 작업과 이유를 보고한다.
```

## 3. 3단계 /goal 문장 (MD 본문 작성)

2단계 게이트가 통과하고 결과를 검토한 뒤 입력합니다.

```
/goal .\book\PLAN.md 의 3단계(MD 본문 작성)를 끝까지 수행한다. 운영 규칙은 CLAUDE.md, 사실의 원천은 ssot/ 와 book/PROGRESS.md 이다. 장마다 작성 섹션(핵심 개념, 예제 해설, 정답 해설)을 ssot/STYLE-GUIDE.md의 문체, 용어 규칙(합니다체, 용어집 표기와 첫 등장 형식, [[t:id]], [[src:id]] 인용, 버전 숫자 직접 표기 금지)으로 쓰고, 표준 섹션은 .\scripts\tool.ps1 render 로만 만든다. 부록 C, D를 작성한다. 코드 스니펫은 lab 코드의 snippet 영역에서만 가져온다.
게이트 의무: 매 턴 끝 dotnet tasks.cs -- gate --turn 후 커밋 1개, 장 완료 시 dotnet tasks.cs -- gate --chapter Cnn --promote written, Part 완료 시 dotnet tasks.cs -- gate --part Pn, 마지막에 dotnet tasks.cs -- gate --stage 3. FAIL이면 고친 뒤 같은 게이트를 다시 통과시킨다.
완료 조건: dotnet tasks.cs -- gate --stage 3 → PASS(모든 장 written, terms --strict, verify-book --appendix 통과)와 book/gate-log.jsonl 의 C00~C34 written 장 게이트, P0~P8 Part 게이트 PASS 기록을 마지막 턴에 실제 명령 결과로 보인다.
제약: 2단계와 같다(reference, 생성물 수정 금지, 테스트 약화, 삭제, Skip 금지, 게이트 완화 금지, push 금지).
또는 120턴이 지나면 중단하고 남은 작업과 이유를 보고한다.
```

## 4. 4단계 /goal 문장 (최종 검증)

```
/goal .\book\PLAN.md 의 4단계(최종 검증)를 수행한다. book/README.md를 완성하고 지표(API 커버리지, 테스트, 과제, 용어, 문답, 모범 사례 수)를 요약한 뒤 dotnet tasks.cs -- gate --stage 4 를 통과시킨다.
완료 조건(마지막 턴 출력에 실제 명령 결과로 보여야 함): dotnet tasks.cs -- gate --stage 4 → PASS(exit 0). 결과 표에 전체 Release 빌드 경고 0, 오류 0, Examples, Facts, Solutions, Specs, Slow 테스트 실패 0, tools check --all 통과, 모든 장 written, PROGRESS 전 항목 완료가 나타난다.
제약: 2단계와 같다. 또는 40턴이 지나면 중단하고 남은 작업과 이유를 보고한다.
```

## 5. 진행 중 확인과 재개

- 진행 상황: `book/PROGRESS.md`(현재 초점, 체크리스트, 최근 게이트 표), `.\scripts\list.ps1`(장 상태), `git log --oneline`(턴마다 커밋 1개).
- 중단: 진행 중에 메시지를 보내면 에이전트가 그 턴에서 응답합니다. 멈추려면 `Esc`를 누릅니다.
- 재개: 세션이 끊기거나 컨텍스트가 압축되어도 같은 `/goal` 문장을 다시 입력하면 됩니다. 에이전트는 CLAUDE.md의 시작 절차(PROGRESS 읽기 → `check.ps1 -Summary` → 다음 작업 선택)로 이어서 진행합니다.
- 막힘: PROGRESS의 "막힌 점"에 항목이 생기면 내용을 보고 결정을 내려 메시지로 알려 줍니다. 에이전트가 그 결정을 `ssot/decisions.md`에 D-###으로 남깁니다.
- 되돌리기: 커밋 하나가 작업 하나이므로 `git revert <커밋>`으로 한 턴을 되돌립니다. 게이트가 장 상태를 게이트 기록과 대조하므로 `curriculum.yaml`의 status를 손으로 되돌리지 않습니다.
