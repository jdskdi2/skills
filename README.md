# skills

개인용·PR용 코드 리뷰 스킬과 스킬 평가 패키지.

- `my-code-review/` — 개인 코드 리뷰 스킬 (recall 중심, 관점 A~E, 표 형식 출력)
- `pr-code-review/` — PR 리뷰 스킬 (의도 검사, Blocker/Warning/Nit 표 형식)
- `skill-eval/` — 스킬 평가 패키지 (지표 승인, paired 격리 실행, 블라인드 채점, dashboard)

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
