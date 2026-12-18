---
name: skill-eval
description: Evaluate an agent skill — paired with/without runs, approved metrics, blind scoring, history dashboard. Use when asked to evaluate, test, or compare a skill or its versions.
argument-hint: "[skill-name or path]"
---

# skill-eval

Evaluate whether a skill actually helps, and by how much.
Absolute scores are not the point. Measure three deltas:
effect (with vs without, or new vs old), cost (tokens/time),
trigger (fires in the right situations, not in wrong ones).

## 1. Identify the skill and its intent

- Take the skill name/path from the argument. If missing, ask.
  If ambiguous, show candidates and let the user pick.
- Read the skill's SKILL.md (and README.md if present). State its intent in one
  line and its behavior in a short summary, and confirm with
  the user. List anything unclear as questions. Never guess the
  intent and evaluate against the guess.

## 2. Propose metrics, get approval

Before running anything, present metrics in this template and
wait for approval. Metrics changed after the run invalidate
comparison.

| 지표 | 측정 방법 | 통과 기준 | 채점 방식 | 천장·누출 방지 |
|---|---|---|---|---|

- 채점 방식: deterministic check, script, or LLM judge.
- Default metrics: effect delta, cost delta, trigger accuracy,
  plus skill-specific metrics derived from its intent.
  For explicit-invocation skills (trigger cannot vary), substitute
  template/format compliance or invocation correctness, and say so
  in the metrics table.
- Cases: derive from real failures the skill should prevent.
  Run without the skill first, watch it fail, fix that as a case.
  Include pressure conditions (time pressure, vague instruction,
  stale rules, out-of-scope bait) or everything scores full marks
  and nothing is distinguished (ceiling effect).
- Leakage audit per case: "Could this case have been written
  before seeing the skill body and the answer?" If not, rewrite.
  Never put the answer in the case or the rubric.
- Default 10 cases; use quick mode (4 cases) for focused
  wording/format edits or cost-constrained checks. Auto-generated
  cases are drafts only; human review before execution.

## 3. Run paired and isolated

- Paired: with-skill vs without-skill (new skill), or new vs old
  snapshot (improvement). Same cases, same conditions.
- Isolated environment per case and per arm. No shared context.
- Save raw outputs first, score afterwards, separately.
  Never report scores without saved raw outputs.
- Repeat rule (cost-aware): repeat twice on discriminating cases
  (where arms can differ); ceiling cases run once and are noted as
  ceiling. One run's number on a discriminating case is
  indistinguishable from rerun noise — repeat those, not everything.
- Cost delta: record output bytes always; wall time when the
  harness exposes it; tokens when reported. State which proxy was
  used. Never compare costs measured with different proxies.
- If a strong model hits the ceiling on both arms, say so and
  offer a weaker-model condition instead of declaring a tie.

## 4. Score blind, deterministic first

Order: deterministic checks → script grading → LLM judge.
- The judge must not see the skill body or the run prompt.
- Every judgement cites raw evidence (file:line or quote).
  A wrong citation voids that round.
- Calibrate the judge against a few human-scored cases;
  report any systematic harshness/leniency. If no human-scored
  cases exist, fall back to cross-judge agreement (second judge on
  the same raw outputs) or citation-void rate, and state plainly
  that the judge is uncalibrated.
- A failed critical check fails the case. Do not average it away.
- Per-metric score out of 5 with cited rationale. No total,
  no average across metrics. The headline is the delta.

## 5. Store everything in the skill's tests/ folder

```
<skill>/tests/
  README.md            # history index (source of truth)
  dashboard.html       # generated view, regenerated each run
  cases/               # approved metrics + case definitions
  runs/YYYY-MM-DD-<label>/
    inputs/            # inputs, comparison snapshot
    raw/               # raw outputs
    REPORT.md          # results, per-metric 5점+근거, limitations
```

- Create tests/ if missing. Inputs, comparison target, and
  results must all be visible in the run folder.
- Append one row to tests/README.md per run: date, version,
  per-metric scores, delta, condition changes, report link.
- Regenerate dashboard.html with skill-eval's scripts/dashboard.py.
  The markdown index is the source of truth; HTML is generated.
- Comparison refusal: runs with different metrics, cases, or
  judge are marked non-comparable in the index. Do not place
  their numbers side by side as if comparable.

## 6. Report

Markdown report, headline first: delta summary, then per-metric
5점 with rationale, misses and false positives, cost.
Limitations are mandatory: sample size, fixture reuse,
reproduced procedure vs real product, partial blindness,
ceiling reached or not.

No JSON mirror, no single total score, no auto-repair loop
(fitting the skill to cases is overfitting; if proposed,
human approval gate required).
