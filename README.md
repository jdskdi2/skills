# skills

PR 전후 코드 리뷰와 스킬 평가를 위한 스킬 패키지다.

| 스킬 | 용도 | 핵심 | 출력 |
| --- | --- | --- | --- |
| `my-code-review` | PR 올리기 전 셀프 리뷰 | 빠짐없이 잡는 데 집중한다. 5가지 관점(줄 단위 스캔, 삭제된 동작, 호출자 추적, 언어 함정, C#/TS 계약)으로 최대 20건까지 검토한다. | Important / Nit / Pre-existing 표 |
| `pr-code-review` | 동료 PR 리뷰 | PR 의도를 먼저 확인하고, 확실한 이슈(confidence 80 이상)만 걸러 게시한다. | 의도·구조 섹션 + Blocker / Warning / Nit 표 |
| `skill-eval` | 스킬 평가·개선 | 평가 지표를 먼저 승인받은 뒤, 격리 환경에서 비교 실행하고 블라인드 채점(지표별 5점, 총점 없음)한다. | 보고서 + `tests/` 이력 + `dashboard.html` |

각 스킬의 `tests/` 폴더에는 `skill-eval`로 돌린 최종 평가 결과(지표, 원본 findings, 보고서, dashboard)가 들어 있다.

## 설치

```bash
npx skills add jdskdi2/skills
```

특정 스킬만 설치하려면 아래처럼 지정한다.

```bash
npx skills add jdskdi2/skills --skill my-code-review
npx skills add jdskdi2/skills --skill pr-code-review
npx skills add jdskdi2/skills --skill skill-eval
```
