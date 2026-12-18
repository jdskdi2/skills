#!/usr/bin/env python3
"""Generate tests/dashboard.html from tests/README.md history table.

Usage: python3 dashboard.py <skill>/tests
The markdown index is the source of truth; HTML is a generated view.
Fails loudly if required columns are missing.
"""
import html
import re
import sys
from pathlib import Path

REQUIRED = ["날짜", "버전", "지표별 점수", "delta", "조건 변경", "보고서"]
COLORS = ["#2563eb", "#059669", "#d97706", "#dc2626", "#7c3aed", "#0891b2"]


def parse_history(readme: Path):
    header, rows = None, []
    for line in readme.read_text(encoding="utf-8").splitlines():
        line = line.strip()
        if not line.startswith("|") or "---" in line:
            continue
        cells = [c.strip() for c in line.strip("|").split("|")]
        if header is None:
            header = cells
            missing = [c for c in REQUIRED if c not in header]
            if missing:
                raise SystemExit(f"이력 표에 필수 열이 없습니다: {missing}")
            continue
        rows.append(dict(zip(header, cells)))
    if header is None:
        raise SystemExit("이력 표를 찾지 못했습니다")
    return rows


def parse_scores(text):
    return {n: float(v) for n, v in re.findall(r"([가-힣A-Za-z]+)\s*([0-5](?:\.\d+)?)", text)}


def chart(rows, metrics):
    """One combined trend chart, y axis 0-5, x = runs."""
    w, h, pad_l, pad_b, pad_t = 760, 280, 36, 34, 28
    iw, ih = w - pad_l - 16, h - pad_b - pad_t
    n = len(rows)
    def x(i): return pad_l + (iw * i / max(n - 1, 1))
    def y(v): return pad_t + ih * (1 - v / 5)
    parts = [f'<svg viewBox="0 0 {w} {h}" class="chart" role="img">']
    for gv in range(6):
        parts.append(f'<line x1="{pad_l}" y1="{y(gv):.0f}" x2="{w-16}" y2="{y(gv):.0f}" class="grid"/>')
        parts.append(f'<text x="{pad_l-8}" y="{y(gv)+4:.0f}" class="axis" text-anchor="end">{gv}</text>')
    for i, r in enumerate(rows):
        parts.append(f'<text x="{x(i):.0f}" y="{h-10}" class="axis" text-anchor="middle">{html.escape(r["버전"])}</text>')
    for mi, m in enumerate(metrics):
        pts = [(i, parse_scores(r["지표별 점수"]).get(m)) for i, r in enumerate(rows)]
        pts = [(i, v) for i, v in pts if v is not None]
        if not pts:
            continue
        color = COLORS[mi % len(COLORS)]
        coords = " ".join(f"{x(i):.0f},{y(v):.0f}" for i, v in pts)
        parts.append(f'<polyline points="{coords}" fill="none" stroke="{color}" stroke-width="2.5" stroke-linejoin="round"/>')
        for i, v in pts:
            parts.append(f'<circle cx="{x(i):.0f}" cy="{y(v):.0f}" r="4" fill="{color}"><title>{html.escape(m)} {v:g}점</title></circle>')
            parts.append(f'<text x="{x(i):.0f}" y="{y(v)-10:.0f}" class="val" text-anchor="middle" fill="{color}">{v:g}</text>')
    parts.append("</svg>")
    legend = "".join(
        f'<span class="legend"><span class="dot" style="background:{COLORS[i%len(COLORS)]}"></span>{html.escape(m)}</span>'
        for i, m in enumerate(metrics)
    )
    return f'<div class="legend-row">{legend}</div>' + "".join(parts)


def pill(score):
    cls = "good" if score >= 5 else "ok" if score >= 4 else "warn" if score >= 3 else "bad"
    return f'<span class="pill {cls}">{score:g}</span>'


def main():
    if len(sys.argv) < 2:
        print("usage: dashboard.py <skill>/tests")
        return 1
    tests = Path(sys.argv[1])
    readme = tests / "README.md"
    if not readme.exists():
        print(f"no history index: {readme}")
        return 1
    rows = parse_history(readme)
    skill = tests.parent.name
    metrics = list(parse_scores(rows[-1]["지표별 점수"]).keys()) if rows else []
    latest = parse_scores(rows[-1]["지표별 점수"]) if rows else {}

    cards = "".join(
        f'<div class="card"><div class="card-label">{html.escape(m)}</div>'
        f'<div class="card-value">{latest.get(m, 0):g}<span class="card-max"> / 5</span></div></div>'
        for m in metrics
    )
    trs = ""
    for r in reversed(rows):
        scores = parse_scores(r["지표별 점수"])
        score_cells = "".join(
            f'<span class="score">{html.escape(m)} {pill(scores.get(m, 0))}</span>' for m in metrics
        )
        report = r["보고서"]
        link = f'<a href="{html.escape(report)}">보고서</a>' if report else "-"
        trs += (
            f"<tr><td class='nowrap'>{html.escape(r['날짜'])}</td>"
            f"<td><strong>{html.escape(r['버전'])}</strong></td>"
            f"<td>{score_cells}</td>"
            f"<td>{html.escape(r['delta'])}</td>"
            f"<td class='muted'>{html.escape(r['조건 변경'])}</td>"
            f"<td class='nowrap'>{link}</td></tr>"
        )

    doc = f"""<!DOCTYPE html>
<html lang="ko"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{html.escape(skill)} 테스트 이력</title>
<style>
:root{{--bg:#f6f7f9;--surface:#fff;--text:#1a1d23;--muted:#6b7280;--border:#e5e7eb;--accent:#2563eb}}
@media(prefers-color-scheme:dark){{:root{{--bg:#111318;--surface:#1a1d23;--text:#e5e7eb;--muted:#9ca3af;--border:#2a2e37}}}}
*{{box-sizing:border-box}}
body{{font-family:-apple-system,"Segoe UI",system-ui,sans-serif;background:var(--bg);color:var(--text);margin:0;padding:2rem 1rem}}
.wrap{{max-width:880px;margin:0 auto}}
h1{{font-size:1.5rem;margin:0 0 .25rem}}
.sub{{color:var(--muted);margin:0 0 1.5rem;font-size:.9rem}}
.cards{{display:grid;grid-template-columns:repeat(auto-fit,minmax(140px,1fr));gap:.75rem;margin-bottom:1.5rem}}
.card{{background:var(--surface);border:1px solid var(--border);border-radius:12px;padding:1rem 1.25rem}}
.card-label{{color:var(--muted);font-size:.85rem;margin-bottom:.25rem}}
.card-value{{font-size:2rem;font-weight:700;line-height:1}}
.card-max{{font-size:1rem;color:var(--muted);font-weight:400}}
.panel{{background:var(--surface);border:1px solid var(--border);border-radius:12px;padding:1.25rem;margin-bottom:1.5rem}}
.panel h2{{font-size:1rem;margin:0 0 1rem}}
.chart{{width:100%;height:auto}}
.grid{{stroke:var(--border);stroke-width:1}}
.axis{{fill:var(--muted);font-size:12px}}
.val{{font-size:12px;font-weight:600}}
.legend-row{{display:flex;gap:1rem;flex-wrap:wrap;margin-bottom:.5rem}}
.legend{{display:inline-flex;align-items:center;gap:.4rem;font-size:.9rem}}
.dot{{width:10px;height:10px;border-radius:50%;display:inline-block}}
.table-wrap{{overflow-x:auto}}
table{{border-collapse:collapse;width:100%;font-size:.92rem}}
th,td{{padding:.65rem .75rem;text-align:left;border-bottom:1px solid var(--border);vertical-align:top}}
th{{color:var(--muted);font-weight:600;font-size:.82rem;white-space:nowrap}}
tr:last-child td{{border-bottom:none}}
.nowrap{{white-space:nowrap}} .muted{{color:var(--muted)}}
.score{{display:inline-block;margin:0 .6rem .25rem 0;white-space:nowrap}}
.pill{{display:inline-block;min-width:1.6rem;text-align:center;padding:.1rem .45rem;border-radius:999px;font-weight:700;font-size:.85rem}}
.pill.good{{background:#dcfce7;color:#166534}} .pill.ok{{background:#dbeafe;color:#1e40af}}
.pill.warn{{background:#fef3c7;color:#92400e}} .pill.bad{{background:#fee2e2;color:#991b1b}}
a{{color:var(--accent);text-decoration:none}} a:hover{{text-decoration:underline}}
.foot{{color:var(--muted);font-size:.82rem}}
</style></head><body><div class="wrap">
<h1>{html.escape(skill)} 테스트 이력</h1>
<p class="sub">실행 {len(rows)}회 · 최신 {html.escape(rows[-1]['날짜']) if rows else '-'} ({html.escape(rows[-1]['버전']) if rows else '-'}) · 조건이 바뀐 실행은 비교 주의</p>
<div class="cards">{cards}</div>
<div class="panel"><h2>지표별 추세</h2>{chart(rows, metrics)}</div>
<div class="panel"><h2>실행 이력</h2><div class="table-wrap"><table>
<thead><tr><th>날짜</th><th>버전</th><th>지표별 점수</th><th>delta</th><th>조건 변경</th><th>보고서</th></tr></thead>
<tbody>{trs}</tbody></table></div></div>
<p class="foot">원본은 README.md 이력 표입니다. 이 파일은 dashboard.py가 생성합니다.</p>
</div></body></html>
"""
    out = tests / "dashboard.html"
    out.write_text(doc, encoding="utf-8")
    print(f"wrote {out} ({len(rows)} runs)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
