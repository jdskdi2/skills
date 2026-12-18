# skills

개인용·PR용 코드 리뷰 스킬과 스킬 평가 패키지.

| 스킬 | 용도 | 핵심 | 출력 |
|---|---|---|---|
| `my-code-review` | PR 올리기 전 내 코드 리뷰 | recall 중심, 관점 A~E (줄 단위 스캔, 삭제된 동작, 호출자 추적, 언어 함정, C#/TS 계약), 상한 20 | Important/Nit/Pre-existing 표 |
| `pr-code-review` | 남의 PR 리뷰 | 의도 검사 먼저, precision 중심, confidence 80 이상만 게시 | 의도·구조 섹션 + Blocker/Warning/Nit 표 |
| `skill-eval` | 스킬 평가·개선 | 지표 승인, paired 격리 실행, 원본 저장 후 블라인드 채점, 지표별 5점(총점 없음) | 보고서 + tests/ 이력 + dashboard.html |

각 스킬의 `tests/`에는 skill-eval로 돌린 최종 평가 결과(지표, 원본 findings, 보고서, dashboard)가 들어 있다.

## 설치

```bash
npx skills add jdskdi2/skills
```

특정 스킬만 설치하려면:

```bash
npx skills add jdskdi2/skills --skill my-code-review
npx skills add jdskdi2/skills --skill pr-code-review
npx skills add jdskdi2/skills --skill skill-eval
```
