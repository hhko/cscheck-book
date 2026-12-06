# ssot/: 단일 진실 원천 지도

하나의 사실은 아래 파일 하나만 소유합니다. 다른 곳은 ID로 참조하거나 `tool render`가 생성합니다.

| 파일 | 소유하는 사실 | 생성, 소비처 | 검증 |
|---|---|---|---|
| `curriculum.yaml` | Part, 장, 학습목표(API), 도입 용어, 출처, 릴리스, 장 상태, 학습 경로, 장 템플릿 | TOC, 장 머리 블록, lab 뼈대, slnx, `scripts/chapters.json` | ssot validate, 게이트 기록 대조 |
| `glossary.yaml` | 용어(한글, 영문, 코드 표기, 정의, 허용/금지 이형, 도입 장) | 부록 E, 용어 린트 | ssot validate, terms |
| `exercises.yaml` | 과제(유형 A~E, 난이도, 목표, SUT, 스텁/정답 FQN) | 장 과제 블록 | 장 계약 |
| `qa.yaml` | Q&A, FAQ와 뒷받침 Fact 테스트 | 장 문답 블록, 부록 F | 장 계약 |
| `sut-catalog.yaml` | 테스트 대상과 정상, 버그, 뮤턴트 변형 | 과제, 정답 해설 | 장 계약 |
| `sources.yaml` | upstream 기준 커밋(저장소, 커밋, 날짜, 릴리스)과 인용 출처(경로, 줄, 해시) | `[[src:id]]`, 부록 G, README 준비물, CI 원본 받기 | ssot validate(커밋, 릴리스, zip 주석), sources drift |
| `release-map.yaml` | 릴리스 항목 ↔ 장, API | 장 릴리스 블록, 부록 A | ssot validate |
| `practices.yaml` | 모범 사례 BP, 안티패턴 AP와 시연 테스트 | 장 모범 사례 블록, 부록 H | 장 계약 |
| `api-scope.yaml` | API 커버리지 제외 규칙과 사유 | coverage | ssot validate |
| `gates.yaml` | 게이트 수준별 검사 | `scripts/gates.json` | 해시 기준선 + D-### |
| `layout.yaml` | 저장소 배치: 솔루션, lab 루트와 폴더 구성, 실무 예제 폴더와 프로젝트, 규칙서, 도구 프로젝트 경로(D-043) | build, test, exercise, render(slnx, `scripts/chapters.json`), scaffold, usage | ssot validate(경로 형식, 존재, capstone.dir 아래) |
| `decisions.md` | 결정 로그 D-### | PLAN, PROGRESS 참조 | 번호 연속 |
| `STYLE-GUIDE.md` | 문체, 장 템플릿, C# 15 코드 규칙, 명명 | verify-book, csharp | (없음) |
| `templates/lab/` | lab csproj 뼈대, 공통 헬퍼 원본 | 각 lab의 `Common/` | scaffold --verify |
| `schemas/` | (생성) YAML JSON Schema | 편집기 검증 | `tool ssot schema` |

SSOT 밖의 원천: 빌드, 버전(`global.json`, `Directory.Build.props`, `Directory.Packages.props`), 실무 예제 규칙서(위치는 `layout.yaml`의 `capstone.business_rules`), 운영 규칙(`CLAUDE.md`), 진행(`book/PROGRESS.md`), 수집형(`api/`, `book/gate-log.jsonl`).

변경 순서: SSOT 수정 → `tool ssot validate` → `tool render` → 코드, 본문 → `dotnet tasks.cs -- gate --turn`.
