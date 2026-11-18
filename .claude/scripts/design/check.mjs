// The catalogue check (ui-research C9). Plain Node, no packages. Run by the main session.
// node .claude/scripts/design/check.mjs [--write]   exits 0 only when every check passes.
// --write rewrites the Uses and Screens columns of docs/design/components.md first (C7).
import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';

const ROOT = execFileSync('git', ['rev-parse', '--show-toplevel'], { encoding: 'utf8' }).trim();
const D = (...p) => path.join(ROOT, 'docs', 'design', ...p);
const WRITE = process.argv.includes('--write');
const rows = []; // [n, check, ok, offending]
const report = (n, name, bad) => rows.push([n, name, bad.length === 0, bad]);

const VOCAB = ['ready', 'loading', 'empty', 'error', 'overflow', 'busy', 'violation', 'clash', 'nudge', 'success', 'confirm',
  'preview', 'pending', 'cancelled', 'released', 'out-of-hours', 'forbidden', 'deactivated', 'no-key', 'thinking',
  'proposal', 'answer', 'misunderstood', 'member-own', 'invalid', 'already-cancelled', 'reject', 'change'];
const ID_RE = /^\| ((?:USER|RES|CON|BOOK|UTIL|AGENT|AUDIT|API|DATA|HAND|UX|A11Y)-\d+) \|/;
const RESEARCH = { 'competitors.md': 'CP', 'component-inventory.md': 'CI', 'patterns-accessibility.md': 'PA', 'data-states.md': 'DT' };

// C9.10: any input missing or empty fails.
const inputs = {
  requirements: path.join(ROOT, 'requirements.md'), screens: D('screens.json'), flows: D('flows.md'),
  components: D('components.md'), pageDirections: D('page-directions.md'),
  ...Object.fromEntries(Object.keys(RESEARCH).map((f) => [f, D('research', f)])),
};
const missing = Object.entries(inputs).filter(([, p]) => !fs.existsSync(p) || fs.statSync(p).size === 0).map(([k]) => k);
report(10, 'every input file present and not empty', missing);
const read = (k) => (missing.includes(k) ? '' : fs.readFileSync(inputs[k], 'utf8').replace(/\r\n/g, '\n'));

const reqIds = [...new Set(read('requirements').split('\n').map((l) => l.match(ID_RE)?.[1]).filter(Boolean))];
let S = { screens: [], notOnScreens: [] };
try { if (!missing.includes('screens')) S = JSON.parse(read('screens')); } catch (e) { report(10, 'screens.json parses', [e.message]); }
const screens = S.screens ?? [];
const nos = S.notOnScreens ?? [];

// Expand "CON-1..5", "BOOK-4..BOOK-8" and plain IDs.
function expand(text) {
  const out = [];
  for (const m of text.matchAll(/\b([A-Z][A-Z0-9]*)-(\d+)(?:\.\.(?:\1-)?(\d+))?/g)) {
    const [, p, a, b] = m;
    for (let i = +a; i <= +(b ?? a); i++) out.push(`${p}-${i}`);
  }
  return out;
}
const uniq = (xs) => [...new Set(xs)];
const same = (a, b) => a.length === b.length && [...a].sort().join('|') === [...b].sort().join('|');

// 1. every requirement ID on a region's req or in notOnScreens, not both; no unknown ID.
{
  const onRegions = uniq(screens.flatMap((s) => (s.regions ?? []).flatMap((r) => r.req ?? [])));
  const off = nos.map((n) => n.id);
  const bad = [];
  for (const id of reqIds) {
    const a = onRegions.includes(id), b = off.includes(id);
    if (!a && !b) bad.push(`${id} on no screen`);
    if (a && b) bad.push(`${id} both`);
  }
  for (const id of uniq([...onRegions, ...off])) if (!reqIds.includes(id) && !id.startsWith('OUT-')) bad.push(`${id} unknown`);
  report(1, 'every requirement on a region or in notOnScreens, not both', bad);
}
// 2. each screen's requirements and components equal its regions' unions.
{
  const bad = [];
  for (const s of screens) {
    const regs = s.regions ?? [];
    if (!same(uniq(s.requirements ?? []), uniq(regs.flatMap((r) => r.req ?? [])))) bad.push(`${s.id} requirements`);
    if (!same(uniq(s.components ?? []), uniq(regs.flatMap((r) => r.components ?? [])))) bad.push(`${s.id} components`);
  }
  report(2, 'screen requirements and components = unions of its regions', bad);
}
// 3. region states within the screen's states; every state in the vocabulary.
{
  const bad = [];
  for (const s of screens) {
    for (const st of s.states ?? []) if (!VOCAB.includes(st)) bad.push(`${s.id}: ${st} not in vocabulary`);
    for (const r of s.regions ?? []) for (const st of r.states ?? []) if (!(s.states ?? []).includes(st)) bad.push(`${s.id}.${r.id}: ${st}`);
  }
  report(3, 'region states in screen states; states in the C6 vocabulary', bad);
}
// 4. flows: every screen in some chain, chains name only screens, Coverage = rule → flows from Rules: lines.
{
  const bad = [];
  const text = read('flows');
  const flows = [];
  for (const block of text.split(/^## /m).slice(1)) {
    const id = block.match(/^(FL-\d+)/)?.[1];
    if (!id) continue;
    const line = (k) => block.match(new RegExp(`^${k}:\\s*(.*)$`, 'm'))?.[1] ?? '';
    flows.push({ id, rules: uniq(expand(line('Rules'))), screens: line('Screens').split(/→|->/).map((x) => x.trim().replace(/`/g, '')).filter(Boolean) });
  }
  const ids = screens.map((s) => s.id);
  for (const s of ids) if (!flows.some((f) => f.screens.includes(s))) bad.push(`${s} in no flow`);
  for (const f of flows) for (const s of f.screens) if (!ids.includes(s)) bad.push(`${f.id} names unknown screen ${s}`);
  for (const f of flows) for (const r of f.rules) if (!reqIds.includes(r)) bad.push(`${f.id} names unknown rule ${r}`);
  const cov = text.split(/^## Coverage/m)[1] ?? '';
  if (!cov) bad.push('no ## Coverage');
  const table = {};
  for (const l of cov.split('\n')) {
    const m = l.match(/^\|\s*([A-Z][A-Z0-9]*-\d+)\s*\|\s*(.*?)\s*\|\s*$/);
    if (m) table[m[1]] = uniq(m[2].split(/[,\s]+/).filter((x) => /^FL-\d+$/.test(x)));
  }
  const want = {};
  for (const f of flows) for (const r of f.rules) (want[r] ??= []).push(f.id);
  for (const id of reqIds) {
    const w = uniq(want[id] ?? []), t = table[id] ?? [];
    if (!(id in table)) bad.push(`Coverage has no row for ${id}`);
    else if (!same(w, t)) bad.push(`Coverage ${id}: has ${t.join(' ') || '—'}, Rules: lines give ${w.join(' ') || '—'}`);
  }
  report(4, 'flows cover every screen; Coverage = Rules: lines', bad);
}
// 5. components.md: one row per component any region names, Uses and Screens as computed.
{
  const bad = [];
  const uses = {}, on = {};
  for (const s of screens) for (const r of s.regions ?? []) for (const c of r.components ?? []) {
    uses[c] = (uses[c] ?? 0) + 1;
    (on[c] ??= new Set()).add(s.id);
  }
  let text = read('components');
  const ROW = /^\|\s*`([a-z0-9-]+)`\s*\|([^|]*)\|([^|]*)\|([^|]*)\|([^|]*)\|\s*$/;
  if (WRITE && text) {
    text = text.split('\n').map((l) => {
      const m = l.match(ROW);
      if (!m) return l;
      return `| \`${m[1]}\` |${m[2]}|${m[3]}| ${uses[m[1]] ?? 0} | ${[...(on[m[1]] ?? [])].join(', ')} |`;
    }).join('\n');
    fs.writeFileSync(inputs.components, text);
  }
  const listed = {};
  for (const l of text.split('\n')) {
    const m = l.match(ROW);
    if (!m) continue;
    if (listed[m[1]]) bad.push(`${m[1]} listed twice`);
    listed[m[1]] = { uses: +m[4].trim(), screens: m[5].split(',').map((x) => x.trim()).filter(Boolean), seed: m[3].trim() };
  }
  for (const c of Object.keys(uses)) if (!listed[c]) bad.push(`${c} has no row`);
  for (const [c, v] of Object.entries(listed)) {
    if (!uses[c]) bad.push(`${c} is named by no region`);
    else if (v.uses !== uses[c] || !same(v.screens, [...on[c]])) bad.push(`${c} Uses/Screens differ (run --write)`);
  }
  for (const sec of ['## Primitives', '## Patterns', '## Layouts']) if (text && !text.includes(sec)) bad.push(`missing ${sec}`);
  report(5, 'components.md: one row per named component, Uses and Screens computed', bad);
  globalThis.__seeds = Object.entries(listed).map(([c, v]) => [c, v.seed]);
}
// 6. page-directions.md: one entry per screen, Regions: in screens.json order.
{
  const bad = [];
  const text = read('pageDirections');
  const entries = {};
  for (const block of text.split(/^## /m).slice(1)) {
    const id = block.split('\n')[0].trim().replace(/`/g, '');
    entries[id] = (block.match(/^Regions:\s*(.*)$/m)?.[1] ?? '').split(',').map((x) => x.trim().replace(/`/g, '')).filter(Boolean);
    for (const k of ['Question', 'Signature', 'Primary action', 'Excludes']) if (!new RegExp(`^${k}:`, 'm').test(block)) bad.push(`${id} has no ${k}:`);
  }
  for (const s of screens) {
    if (!entries[s.id]) bad.push(`${s.id} has no entry`);
    else if (entries[s.id].join('|') !== (s.regions ?? []).map((r) => r.id).join('|')) bad.push(`${s.id} Regions: not in screens.json order`);
  }
  for (const id of Object.keys(entries)) if (!screens.some((s) => s.id === id)) bad.push(`${id} is not a screen`);
  report(6, 'page-directions.md: one entry per screen, regions in order', bad);
}
// 7. research IDs well formed and unique; every Seed and citations ID resolves.
const researchIds = new Set();
{
  const bad = [];
  for (const [file, prefix] of Object.entries(RESEARCH)) {
    const seen = new Set();
    for (const l of read(file).split('\n')) {
      if (!l.startsWith('### ')) continue;
      const id = l.slice(4).split(' ')[0];
      if (!new RegExp(`^${prefix}-\\d+$`).test(id)) bad.push(`${file}: heading "${l.slice(4, 40)}"`);
      else if (seen.has(id)) bad.push(`${file}: ${id} twice`);
      seen.add(id);
      researchIds.add(id);
    }
  }
  for (const [c, seed] of globalThis.__seeds ?? []) {
    if (/^new:\s*\S/.test(seed)) continue;
    const ids = seed.match(/\b(CP|CI|PA|DT)-\d+\b/g) ?? [];
    if (!ids.length) bad.push(`${c}: Seed is neither research IDs nor "new: <reason>"`);
    for (const id of ids) if (!researchIds.has(id)) bad.push(`${c}: Seed ${id} unresolved`);
  }
  if (fs.existsSync(D('directions.json'))) {
    try {
      for (const d of JSON.parse(fs.readFileSync(D('directions.json'), 'utf8')).directions ?? [])
        for (const id of d.citations ?? []) if (!researchIds.has(id)) bad.push(`${d.id}: citation ${id} unresolved`);
    } catch { /* reported by check 8 */ }
  }
  report(7, 'research IDs well formed and unique; Seed and citations resolve', bad);
}
// 8. directions.json, once present: five directions meeting C11, distinct archetype and tone, AA pairs recomputed.
{
  const bad = [];
  const file = D('directions.json');
  if (fs.existsSync(file)) {
    let J;
    try { J = JSON.parse(fs.readFileSync(file, 'utf8')); } catch (e) { bad.push(`directions.json: ${e.message}`); }
    const ds = J?.directions ?? [];
    if (J && (ds.length !== 5 || ds.map((d) => d.id).join() !== 'dir-a,dir-b,dir-c,dir-d,dir-e')) bad.push('exactly dir-a … dir-e');
    const LEVERS = ['question', 'place', 'data-shape', 'loudest-answer', 'signature', 'states', 'primary-action'];
    const COLOURS = ['--c-bg', '--c-surface', '--c-surface-sunken', '--c-text', '--c-text-muted', '--c-border', '--c-border-strong',
      '--c-primary', '--c-on-primary', '--c-focus', '--c-danger', '--c-on-danger', '--c-success', '--c-warning', '--c-info'];
    const BGS = ['--c-bg', '--c-surface', '--c-surface-sunken'];
    const PAIRS = [
      ...['--c-text', '--c-text-muted', '--c-primary', '--c-danger', '--c-success', '--c-warning'].flatMap((fg) => BGS.map((bg) => [fg, bg, 4.5])),
      ['--c-on-primary', '--c-primary', 4.5], ['--c-on-danger', '--c-danger', 4.5],
      ...['--c-border-strong', '--c-focus'].flatMap((fg) => ['--c-bg', '--c-surface'].map((bg) => [fg, bg, 3])),
    ];
    const lum = (hex) => {
      const h = hex.replace('#', '');
      const [r, g, b] = [0, 2, 4].map((i) => parseInt(h.length === 3 ? h[i / 2].repeat(2) : h.slice(i, i + 2), 16) / 255)
        .map((c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4));
      return 0.2126 * r + 0.7152 * g + 0.0722 * b;
    };
    const ratio = (a, b) => { const [x, y] = [lum(a), lum(b)].sort((p, q) => q - p); return (x + 0.05) / (y + 0.05); };
    for (const d of ds) {
      for (const k of ['name', 'governingIdea', 'singleMindedProposition', 'layoutArchetype', 'toneRegister', 'signatureMove', 'world'])
        if (typeof d[k] !== 'string' || !d[k].trim()) bad.push(`${d.id}.${k} missing`);
      if (!Array.isArray(d.interfaceEmphasis) || !d.interfaceEmphasis.length || d.interfaceEmphasis.some((x) => !LEVERS.includes(x))) bad.push(`${d.id}.interfaceEmphasis`);
      if ((d.excludes ?? []).length < 3) bad.push(`${d.id}: excludes < 3`);
      if ((d.citations ?? []).length < 4) bad.push(`${d.id}: citations < 4`);
      if ((d.voiceSample ?? []).length < 3) bad.push(`${d.id}: voiceSample < 3`);
      const pal = d.derivedStyle?.palette ?? {};
      for (const c of COLOURS) if (!/^#[0-9a-f]{6}$/i.test(pal[c] ?? '')) bad.push(`${d.id}: palette ${c} missing or not #rrggbb`);
      if (!['compact', 'regular', 'airy'].includes(d.derivedStyle?.density)) bad.push(`${d.id}: density`);
      for (const [fg, bg, min] of PAIRS) {
        if (!pal[fg] || !pal[bg]) continue;
        const r = ratio(pal[fg], pal[bg]);
        const claimed = (d.derivedStyle?.aaPairs ?? []).find((p) => p.fg === fg && p.bg === bg);
        if (!claimed) bad.push(`${d.id}: aaPairs lacks ${fg} on ${bg}`);
        else if (Math.abs(claimed.ratio - r) > 0.06) bad.push(`${d.id}: ${fg} on ${bg} claims ${claimed.ratio}, is ${r.toFixed(2)}`);
        if (r < min) bad.push(`${d.id}: ${fg} on ${bg} is ${r.toFixed(2)} < ${min}`);
      }
      if (lum(pal['--c-bg'] ?? '#000000') > 0.2) bad.push(`${d.id}: --c-bg is not a dark background`);
    }
    for (const k of ['layoutArchetype', 'toneRegister']) {
      const vs = ds.map((d) => (d[k] ?? '').trim().toLowerCase());
      if (new Set(vs).size !== vs.length) bad.push(`${k} not distinct`);
    }
  }
  report(8, 'directions.json (once present): C11 shape, distinct, AA on dark', bad);
}
// 9. every notOnScreens entry has a reason and verifiedBy.
report(9, 'notOnScreens entries have reason and verifiedBy', nos.filter((n) => !n.reason?.trim() || !n.verifiedBy?.trim()).map((n) => n.id ?? '?'));

rows.sort((a, b) => a[0] - b[0]);
console.log('| # | Check | Result | Offending |');
console.log('|---|---|---|---|');
for (const [n, name, ok, bad] of rows) console.log(`| ${n} | ${name} | ${ok ? 'pass' : 'fail'} | ${bad.slice(0, 12).join('; ')}${bad.length > 12 ? `; +${bad.length - 12} more` : ''} |`);
process.exit(rows.every((r) => r[2]) ? 0 : 1);
