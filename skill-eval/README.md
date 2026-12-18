# skill-eval

스킬이 실제로 도움이 되는지, 얼마나 되는지 평가하는 스킬 패키지.

## 왜

스킬이 길다고 효과적인 게 아니다. 평가가 쉬우면 전부 만점이 나와
구분이 안 된다(천장 효과). skill-eval은 절대 점수가 아니라
효과·비용·트리거 세 delta를 재고, 천장과 정답 누출을 케이스 설계에서 막는다.

## 구성

```
skill-eval/
  SKILL.md              # 평가 절차 (에이전트가 읽는 본문)
  README.md             # 이 문서
  scripts/
    dashboard.py        # tests/README.md 이력 표 → dashboard.html 생성
  templates/
    metrics.md          # 평가지표 승인 템플릿
    report.md           # 실행 보고서 템플릿
    history-index.md    # tests/README.md 초기 형태
```

## 사용법

```
/skill-eval <skill-name 또는 경로>
```

1. 스킬의 README/SKILL.md를 읽고 의도를 한 줄로 확인받는다.
2. 평가지표를 템플릿으로 제시하고 승인받는다.
3. with vs without(또는 new vs old) paired로 격리 실행한다.
4. 원본을 저장한 뒤 블라인드 채점한다. 지표별 5점 + 근거, 총점 없음.
5. 산출물은 대상 스킬 폴더의 `tests/` 안에 쌓이고,
   `tests/dashboard.html`에서 이력과 추세를 본다.

## 원칙

- 지표는 실행 전에 승인. 사후 변경 시 전후 비교 무효.
- 케이스는 실제 실패에서 역산, 압박 조건 포함, 누출 감사 통과.
- 원본 findings 저장 후 채점. 원본 없는 점수 보고 금지.
- 조건(지표·케이스·채점자)이 바뀐 실행끼리는 비교하지 않는다.
- JSON 이중 출력, 단일 총점, 자동 수리 루프 없음.

## dashboard 재생성

```bash
python3 scripts/dashboard.py <skill>/tests
```

`tests/README.md` 이력 표를 읽어 `tests/dashboard.html`을 만든다.
원본은 마크다운 표, HTML은 생성물이다.

## 지표·반복·비용 규칙 (2026-12-18 피드백 반영)

- 명시 호출 스킬은 트리거 대신 템플릿/형식 준수나 호출 정확도를 잰다.
- 반복은 구분 가능한 케이스만 2회, 천장 케이스는 1회 + 천장 명시.
- 비용은 출력 바이트 기본, 가능하면 시간·토큰. 사용한 대리 지표를 밝힌다.
- judge 보정용 사람 채점이 없으면 교차 judge 일치율이나 인용 무효율로 대체하고 미보정임을 밝힌다.
- dashboard 파서는 헤더 이름으로 열을 찾고, 필수 열이 없으면 실패로 알린다.
