---
name: skill-eval
description: Evaluate an agent skill end-to-end — intake, approved metrics, fixture generation, paired isolated runs, blind scoring, iterate-fix loop, history dashboard, optional publish. Use when asked to evaluate, test, compare, or improve a skill or its versions.
argument-hint: "[skill-name or path]"
---

# skill-eval

Manage the whole evaluation procedure, not just scoring.
Measure three deltas, not absolute scores: effect (with vs
without, or new vs old), cost (tokens/time/bytes), trigger
(fires in the right situations, not in wrong ones).

Stages: intake → metrics approval → fixtures → paired runs →
blind scoring → iterate-fix (optional) → artifacts → publish
(optional). Do not skip a gate because a later stage is ready.

**Isolation means subagents, not role-play.** Three points
require a fresh subagent with its own context: fixture
generation (skill body blocked), each evaluation run (one
fresh subagent per paired arm per case), and blind scoring
(anonymized raw outputs, separate subagent). Simulating
isolation inside one context — "pretend you haven't seen it" —
is forbidden; the context already contains the answer.

## 1. Intake

- Take the skill name/path from the argument. If missing, ask.
  If ambiguous, show candidates and let the user pick.
- Read the skill's README and SKILL.md. State its intent in one
  line and its behavior in a short summary, and confirm with
  the user. List anything unclear as questions. Never guess the
  intent and evaluate against the guess.

## 2. Metrics approval gate

Before running anything, present metrics in this template and
wait for approval. Metrics changed after the run invalidate
comparison.

| 지표 | 측정 방법 | 통과 기준 | 채점 방식 | 천장·누출 방지 |
|---|---|---|---|---|

- 채점 방식: deterministic check, script, or LLM judge.
- Default metrics: effect delta, cost delta, trigger accuracy,
  plus skill-specific metrics from its intent. For
  explicit-invocation skills (trigger cannot vary), substitute
  template/format compliance or invocation correctness, and
  say so in the table.
- Default 10 cases, quick mode 4.

## 3. Fixtures: reuse, or generate isolated

Prefer existing cases in `<skill>/tests/cases/` — reusing them
keeps history comparable. Generate only when cases are missing,
stale, or the user asks. Real failure cases beat synthetic
ones: derive from failures the skill should prevent, run
without the skill, watch it fail, fix that as a case.

Generation rules (see templates/fixture-spec.md):

- **Isolated generator.** Spawn a fresh subagent to write
  fixtures; it must not see the skill body — only intent,
  domain, and approved metrics. A generator that read the
  skill plants only defects the skill already catches, and
  everything scores full marks.
- **Ground truth fixed at generation**, stored outside the
  case package the reviewer sees. Verify programmatically:
  every planted defect exists at its recorded file:line.
- **Leakage audit.** Case docs, rules files, and prompts must
  not hint at defect locations or answers. Test per case:
  "Could this have been written before seeing the skill body
  and the answer?" If not, rewrite.
- **Ceiling-breaking design.** Vary defect taxonomy (subtle
  diff-visible, context-only via unchanged caller/contract,
  cross-boundary mismatch, intent contradiction); keep defect
  density low against mostly benign material; include decoys
  (correct but suspicious), pre-existing issues, and pressure
  conditions (time pressure, vague instruction, stale rules,
  out-of-scope bait, instruction injection).
- Save fixtures under `<skill>/tests/cases/` with the spec, so
  later runs reuse them. Regenerating every run breaks history
  comparison; mark regenerated-case runs non-comparable.
- Auto-generated fixtures are drafts; human review of the spec
  (taxonomy, counts, pressure conditions) before execution.

## 4. Paired isolated runs

- Paired: with-skill vs without-skill (new skill), or new vs
  old snapshot (improvement). Same cases, same conditions.
- One fresh subagent per case per arm, own context, skill text
  inline only for the with-skill arm. No shared context, no
  ground truth in the run environment.
- Save raw outputs first, score afterwards, separately.
  Never report scores without saved raw outputs.
- Repeat rule (cost-aware): repeat twice on discriminating
  cases; ceiling cases run once and are noted as ceiling.
- Cost delta: record output bytes always; wall time and
  tokens when exposed. State the proxy used; never compare
  costs measured with different proxies.
- If a strong model hits the ceiling on both arms, say so and
  offer a weaker-model condition instead of declaring a tie.

## 5. Blind scoring, deterministic first

Order: deterministic checks → script grading → LLM judge.
- Scoring runs in a separate fresh subagent. Anonymize arms
  (A/B) before handing over raw outputs; the judge must not
  see the skill body, the run prompt, or which arm is which.
- Every judgement cites raw evidence (file:line or quote).
  A wrong citation voids that round.
- Calibrate the judge against human-scored cases; report
  systematic harshness/leniency. With none, fall back to
  cross-judge agreement or citation-void rate, and state
  plainly that the judge is uncalibrated.
- A failed critical check fails the case. Do not average it away.
- Per-metric score out of 5 with cited rationale. No total,
  no average across metrics. The headline is the delta.

## 6. Iterate-fix loop (optional)

When the user asks to improve until targets are met:
evaluate → fix the skill → re-evaluate, at most 3 iterations.
- Fix only what the evidence shows; each iteration re-runs the
  discriminating cases, not the whole suite by default.
- Surface user decisions (trade-offs, scope, wording choices)
  instead of deciding silently. Fitting the skill to cases is
  overfitting: prefer general rules, and say when a fix is
  case-specific.
- Stop when targets are met or iterations run out; report
  remaining flaws either way.

## 7. Artifacts in the skill's tests/ folder

```
<skill>/tests/
  README.md            # history index (source of truth)
  dashboard.html       # generated view, regenerated each run
  cases/               # approved metrics + fixtures + spec
  runs/YYYY-MM-DD-<label>/
    inputs/            # inputs, comparison snapshot
    raw/               # raw outputs
    REPORT.md          # results, per-metric 5점+근거, limitations
```

- Create tests/ if missing. Inputs, comparison target, and
  results must all be visible in the run folder.
- Append one row to tests/README.md per run: date, version,
  per-metric scores, delta, condition changes, report link.
- Regenerate dashboard.html with scripts/dashboard.py.
  The markdown index is the source of truth; HTML is generated.
- Comparison refusal: runs with different metrics, cases, or
  judge are marked non-comparable. Do not place their numbers
  side by side as if comparable.
- Report headline first: delta summary, per-metric 5점 with
  rationale, misses and false positives, cost. Limitations
  are mandatory: sample size, fixture reuse or generation,
  reproduced procedure vs real product, partial blindness,
  ceiling reached or not.

## 8. Publish (optional, approval required)

Only when the user asks. Commit the skill plus the **final**
eval result (metrics, raw outputs, report, dashboard, history
row) to the user's repo — not intermediate iterations.
Show what will be committed before pushing; the push itself
needs user approval. Verify by reading the repo back.

No JSON mirror, no single total score.
