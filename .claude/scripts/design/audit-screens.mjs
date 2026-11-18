// Screens audit (screens C5): renders every docs/design/screens/<id>/<state>.html in Chrome at 1440 and 390 (dark,
// en-US locale) and fails (exit 1) on any of C5's checks; check 9 is ui-research C9's check.mjs, which must still pass.
//   node .claude/scripts/design/audit-screens.mjs [--screens a,b] [--shots] [--sign]
// --shots also writes docs/design/screens/<id>/_shots/<state>-{1440,390}.png, and over all screens the review page
// docs/design/review.html (C6). --sign writes each docs/design/screens/<id>/screen.json (C7) when every check passes.
// Fixed UI copy that names a figure lives in docs/design/screens/_fixed-copy.txt, one phrase per line.
import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';
import { spawnSync, execSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { createRequire } from 'node:module';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(HERE, '..', '..', '..');
const req = createRequire(path.join(HERE, 'package.json'));
const D = path.join(ROOT, 'docs/design');
const SCREENS_DIR = path.join(D, 'screens');
const SNIP = path.join(D, 'stylekit/components');
const arg = (n) => { const i = process.argv.indexOf(n); return i < 0 ? null : process.argv[i + 1]; };
const SHOTS = process.argv.includes('--shots');
const SIGN = process.argv.includes('--sign');
const LINKS = ['../../../../src/Aries.Bookings.Web/src/app/kit/tokens.css', '../../../../src/Aries.Bookings.Web/src/app/kit/kit.css'];
const EXEMPT = new Set(['k-num', 'k-icon']); // kit utilities with no data-comp (D3 notes)
const NAMES = ['tags', 'states', 'consistency', 'hygiene', 'render', 'honesty', 'busy', 'inputs', 'check.mjs'];
const fails = {};
const fail = (n, where, msg) => (fails[n] ??= []).push(`${where}: ${msg}`);
const read = (p) => fs.readFileSync(p, 'utf8').replace(/\r\n/g, '\n');
const json = (p) => JSON.parse(read(p));

// 8. inputs; fail closed.
const need = ['screens.json', 'fixture/seed.json', 'fixture/derived.json', 'stylekit/audit.json'].map((p) => path.join(D, p));
for (const p of [...need, SNIP, ...LINKS.map((l) => path.resolve(SCREENS_DIR, 'x', l))]) if (!fs.existsSync(p) || (fs.statSync(p).isFile() && !fs.statSync(p).size)) fail(8, 'input', `missing or empty: ${path.relative(ROOT, p)}`);
if (fails[8]) finish([]);
const cat = json(path.join(D, 'screens.json'));
const seed = json(path.join(D, 'fixture/seed.json'));
const derived = json(path.join(D, 'fixture/derived.json'));
const only = arg('--screens')?.split(',').map((s) => s.trim()).filter(Boolean);
for (const id of only ?? []) if (!cat.screens.some((s) => s.id === id)) fail(8, id, 'not a screen in screens.json');
const screens = cat.screens.filter((s) => !only || only.includes(s.id));
if (!screens.length) fail(8, 'input', 'no screens selected');

// Snippets: root tag and classes per id/state, and every k-* class an id's snippets use.
const snip = {}; const used = {};
for (const id of fs.existsSync(SNIP) ? fs.readdirSync(SNIP) : []) {
  used[id] = new Set();
  for (const f of fs.readdirSync(path.join(SNIP, id))) {
    const h = read(path.join(SNIP, id, f));
    const m = h.match(/^\s*<([a-z0-9-]+)([^>]*)>/i);
    const cls = (m?.[2].match(/\sclass="([^"]*)"/)?.[1] ?? '').split(/\s+/).filter(Boolean).sort().join(' ');
    // <state>.html is the first instance; <state>.v<n>.html are the sink's other variants of that state (F1/3).
    (snip[`${id}/${f.replace(/(\.v\d+)?\.html$/, '')}`] ??= []).push({ tag: m?.[1].toLowerCase(), cls });
    for (const c of h.matchAll(/\sclass="([^"]*)"/g)) for (const k of c[1].split(/\s+/)) if (k.startsWith('k-')) used[id].add(k);
  }
}
const stateFile = (s) => s.replace(/[^a-z0-9-]/gi, '-');

// 6. the honesty corpus: every value in the fixture, ISO instants in their London display form, ratios as percent.
const fixed = [];
const fmt = (o) => new Intl.DateTimeFormat('en-GB', { timeZone: 'Europe/London', hourCycle: 'h23', ...o });
const corpus = (...roots) => { const strs = new Set(); const nums = new Set(); const walk = (v, key = '') => {
  if (Array.isArray(v)) { nums.add(String(v.length)); v.forEach((x) => walk(x, key)); return; }
  if (v && typeof v === 'object') { Object.entries(v).forEach(([k, x]) => walk(x, k)); return; }
  if (typeof v === 'number') {
    nums.add(String(v)); nums.add(String(Math.round(v)));
    if (v > 0 && v < 1) { nums.add(String(Math.round(v * 100))); nums.add((v * 100).toFixed(1)); }
    if (/minutes/i.test(key)) { nums.add(String(v / 60)); nums.add(String(Math.round(v / 60))); }
    return;
  }
  if (typeof v !== 'string') return;
  strs.add(v);
  for (const n of v.match(/\d+(?:[.,]\d+)?/g) ?? []) nums.add(n);
  if (/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}/.test(v)) {
    const d = new Date(v);
    strs.add(fmt({ day: '2-digit', month: '2-digit', year: 'numeric' }).format(d));
    strs.add(fmt({ hour: '2-digit', minute: '2-digit' }).format(d));
  }
}; roots.forEach((r) => walk(r));
  return { nums, long: [...strs].filter((x) => x.length >= 8).sort((a, b) => b.length - a.length),
    tokens: new Set([...strs].filter((x) => /^\d{2}\/\d{2}\/\d{4}$|^\d{2}:\d{2}$/.test(x))) };
};
const fixedPath = path.join(SCREENS_DIR, '_fixed-copy.txt');
if (fs.existsSync(fixedPath)) fixed.push(...read(fixedPath).split('\n').map((l) => l.trim()).filter(Boolean));
const corpora = {}; // a page may cite the seed, derived and only its own screen's variants
for (const s of screens) {
  const vs = s.data.filter((x) => x.startsWith('variants/')).map((v) => path.join(D, 'fixture', `${v}.json`));
  for (const p of vs) if (!fs.existsSync(p)) fail(8, s.id, `missing ${path.relative(D, p)}`);
  corpora[s.id] = corpus(seed, derived, ...vs.filter((p) => fs.existsSync(p)).map(json));
}
const userNames = seed.users.map((u) => u.name);
const firsts = new Set(userNames.map((n) => n.split(' ')[0]));

function honesty(where, text, { nums, long, tokens }) {
  let t = text;
  for (const x of [...fixed, ...long]) if (t.includes(x)) t = t.split(x).join(' ');
  t = t.replace(/\b[A-Z]{2,6}-\d+\b/g, ' ');
  for (const m of t.match(/[\w.+-]+@[\w-]+\.[\w.]+/g) ?? []) fail(6, where, `email not in the fixture: ${m}`);
  for (const m of t.match(/\b\d{1,2}(?::\d{2})?\s?(?:am|pm)\b/gi) ?? []) fail(6, where, `not a 24-hour time (UX-1): ${m}`);
  for (const m of t.match(/\b\d{1,4}[/.-]\d{1,2}[/.-]\d{1,4}\b/g) ?? []) {
    if (!/^\d{2}\/\d{2}\/\d{4}$/.test(m)) fail(6, where, `not dd/mm/yyyy (UX-1): ${m}`);
    else if (!tokens.has(m)) fail(6, where, `date not in the fixture: ${m}`);
  }
  t = t.replace(/\b\d{1,4}[/.-]\d{1,2}[/.-]\d{1,4}\b/g, ' ');
  for (const m of t.match(/\b\d{1,2}:\d{2}\b/g) ?? []) {
    if (!/^([01]\d|2[0-3]):[0-5]\d$/.test(m)) fail(6, where, `not HH:mm (UX-1): ${m}`);
    else if (!tokens.has(m)) fail(6, where, `time not in the fixture: ${m}`);
  }
  t = t.replace(/\b\d{1,2}:\d{2}\b/g, ' ');
  for (const m of t.match(/\b\d+(?:[.,]\d+)?\b/g) ?? []) if (!nums.has(m) && !nums.has(m.replace(',', ''))) fail(6, where, `number not in the fixture: ${m}`);
  for (const m of t.match(/\b[A-Z][a-z]+ [A-Z][a-z]+\b/g) ?? []) if (firsts.has(m.split(' ')[0]) && !userNames.includes(m)) fail(6, where, `name not in the fixture: ${m}`);
}

// 2 and 4 from the files; then render each page.
const pages = [];
for (const s of screens) {
  const dir = path.join(SCREENS_DIR, s.id);
  const files = fs.existsSync(dir) ? fs.readdirSync(dir).filter((f) => f.endsWith('.html') && !f.startsWith('_')) : [];
  for (const st of s.states) if (!files.includes(`${st}.html`)) fail(2, s.id, `state ${st} has no page`);
  for (const f of files) {
    const st = f.replace(/\.html$/, '');
    if (!s.states.includes(st)) { fail(2, s.id, `${f} is not a listed state`); continue; }
    const where = `${s.id}/${st}`; const src = read(path.join(dir, f));
    if (/<script\b/i.test(src)) fail(4, where, 'script element');
    if (/<style\b/i.test(src)) fail(4, where, 'style element');
    if (/\sstyle\s*=/i.test(src)) fail(4, where, 'style attribute');
    if (/\s(?:href|src|action|srcset)\s*=\s*"(?:[a-z]+:|\/\/)/i.test(src.replace(/href="data:,"/g, ''))) fail(4, where, 'external URL');
    const links = [...src.matchAll(/<link\b[^>]*rel="stylesheet"[^>]*>/gi)].map((m) => m[0].match(/href="([^"]*)"/)?.[1]);
    if (links.join('|') !== LINKS.join('|')) fail(4, where, `stylesheets ${links.join(', ') || 'none'}; expected tokens.css then kit.css`);
    if (/#[0-9a-f]{3}(?:[0-9a-f]{3})?(?:[0-9a-f]{2})?\b|\brgba?\(|\bhsla?\(/i.test(src.replace(/\s(?:href|id|aria-[a-z]+|for)="[^"]*"/gi, ''))) fail(4, where, 'literal colour');
    pages.push({ s, st, where, file: path.join(dir, f) });
  }
}

const { chromium } = req('@playwright/test');
const AxeBuilder = req('@axe-core/playwright').default;
const server = http.createServer((q, r) => {
  const p = path.join(ROOT, decodeURIComponent(new URL(q.url, 'http://x').pathname));
  if (!p.startsWith(ROOT) || !fs.existsSync(p) || fs.statSync(p).isDirectory()) { r.writeHead(404); return r.end(); }
  r.writeHead(200, { 'content-type': { '.html': 'text/html', '.css': 'text/css', '.woff2': 'font/woff2', '.svg': 'image/svg+xml' }[path.extname(p)] ?? 'application/octet-stream' });
  fs.createReadStream(p).pipe(r);
});
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;
const browser = pages.length ? await chromium.launch({ channel: process.env.AUDIT_CHANNEL ?? 'chrome' }) : null;
const found = {};
for (const pg of pages) {
  const { s, st, where } = pg;
  for (const width of [1440, 390]) {
    const ctx = await browser.newContext({ viewport: { width, height: 900 }, locale: 'en-US', colorScheme: 'dark' });
    const page = await ctx.newPage();
    page.on('request', (r) => { if (!r.url().startsWith(base) && !r.url().startsWith('data:')) fail(5, where, `request left localhost: ${r.url()}`); });
    page.on('requestfailed', (r) => fail(5, where, `request failed: ${r.url()}`));
    page.on('response', (r) => { if (r.status() >= 400) fail(5, where, `${r.status()} ${r.url().slice(base.length)}`); });
    page.on('console', (m) => { if (m.type() === 'error') fail(5, where, `console: ${m.text()}`); });
    await page.goto(base + '/' + path.relative(ROOT, pg.file).split(path.sep).join('/'), { waitUntil: 'networkidle' });
    const info = await page.evaluate(() => {
      const comp = (e) => e.closest('[data-comp]');
      const id = (e) => e?.getAttribute('data-comp').split('·')[0].trim();
      return {
        text: document.body.innerText, sideways: document.documentElement.scrollWidth > window.innerWidth,
        small: [...document.querySelectorAll('a[href], button, input:not([type=hidden]), select, textarea, summary, [role=button], [tabindex]:not([tabindex="-1"])')]
          .filter((e) => { const r = e.getBoundingClientRect(); return r.width > 0 && (r.width < 24 || r.height < 24); }).map((e) => id(comp(e)) ?? e.tagName),
        regions: [...document.querySelectorAll('[data-region]')].map((e) => ({ id: e.getAttribute('data-region'), req: e.getAttribute('data-req') ?? '', text: e.innerText })),
        comps: [...document.querySelectorAll('[data-comp]')].map((e) => ({ dc: e.getAttribute('data-comp'), tag: e.tagName.toLowerCase(), cls: [...e.classList].sort().join(' '), region: e.closest('[data-region]')?.getAttribute('data-region') ?? null, under: e.closest('[data-under]')?.getAttribute('data-under') ?? null })),
        classes: [...document.querySelectorAll('[class]')].filter((e) => !e.closest('svg')).flatMap((e) => [...e.classList].map((c) => ({ c, comp: id(comp(e)) ?? null }))),
        busy: [...document.querySelectorAll('[aria-busy="true"]')].filter((e) => e.matches('button, input, select, textarea')).map((e) => e.disabled),
      };
    });
    if (!info.text.trim()) fail(5, where, 'blank page');
    if (info.sideways) fail(5, where, `scrolls sideways at ${width}`);
    for (const x of new Set(info.small)) fail(5, where, `${width}: under 24×24: ${x}`);
    const axe = await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']).analyze();
    for (const v of axe.violations) fail(5, where, `${width}: axe ${v.id} ${v.nodes[0]?.target.join(' ')}`);
    if (SHOTS) {
      fs.mkdirSync(path.join(SCREENS_DIR, s.id, '_shots'), { recursive: true });
      await page.screenshot({ path: path.join(SCREENS_DIR, s.id, '_shots', `${st}-${width}.png`), fullPage: true });
    }
    await ctx.close();
    if (width !== 1440) continue;
    // 1. tags.
    const want = s.regions.filter((r) => r.states.includes(st));
    for (const r of info.regions) {
      const def = s.regions.find((x) => x.id === r.id);
      if (!def) fail(1, where, `data-region ${r.id} is not a ${s.id} region`);
      else if (r.req !== def.req.join(' ')) fail(1, where, `${r.id} data-req "${r.req}" ≠ "${def.req.join(' ')}"`);
    }
    for (const r of want) if (!info.regions.some((x) => x.id === r.id)) fail(1, where, `region ${r.id} missing`);
    const order = info.regions.map((r) => r.id).filter((x) => want.some((w) => w.id === x));
    if (order.join() !== want.map((w) => w.id).filter((x) => order.includes(x)).join()) fail(1, where, `regions out of screens.json order: ${order.join(', ')}`);
    // 3. consistency.
    for (const c of info.comps) {
      const [cid, , cst] = c.dc.split('·').map((x) => x.trim());
      const sn = snip[`${cid}/${stateFile(cst ?? '')}`];
      if (!sn) fail(3, where, `no snippet for ${c.dc}`);
      else if (!sn.some((v) => v.tag === c.tag && v.cls === c.cls)) fail(3, where, `${c.dc} root <${c.tag} ${c.cls}> ≠ any snippet (${sn.map((v) => `<${v.tag} ${v.cls}>`).join(' | ')})`);
      // The page drawn under the assistant panel (screens C2) is checked against its own screen's entry.
      const under = !c.region && c.under ? cat.screens.find((x) => x.id === c.under) : null;
      if (!c.region && c.under && !under) fail(3, where, `data-under ${c.under} is not a screen`);
      const allowed = c.region ? s.regions.find((r) => r.id === c.region)?.components ?? [] : (under?.components ?? s.components);
      if (!allowed.includes(cid)) fail(3, where, `${cid} not in ${c.region ? `region ${c.region}` : under ? `${under.id} (under the panel)` : 'the screen'}'s components`);
    }
    for (const { c, comp } of info.classes) {
      if (EXEMPT.has(c) || c.startsWith('s-')) continue;
      if (!c.startsWith('k-')) fail(3, where, `class ${c} is neither k-* nor s-*`);
      else if (!comp) fail(3, where, `${c} outside any data-comp`);
      else if (!used[comp]?.has(c)) fail(3, where, `${c} not used by ${comp}'s snippets`);
    }
    // 6, 7.
    honesty(where, info.text, corpora[s.id]);
    if (st === 'busy' && (!info.busy.length || info.busy.some((d) => !d))) fail(7, where, 'write control not disabled with aria-busy="true"');
    found[where] = info;
  }
}
await browser?.close();
server.close();

// 9. the catalogue check still passes.
const chk = spawnSync(process.execPath, [path.join(HERE, 'check.mjs')], { cwd: ROOT, encoding: 'utf8' });
if (chk.status !== 0) fail(9, 'check.mjs', (chk.stdout + chk.stderr).split('\n').filter((l) => /FAIL|false|Error/.test(l)).slice(0, 5).join(' / ') || `exit ${chk.status}`);

finish(pages);

function finish(pgs) {
  const checks = NAMES.map((n, i) => ({ check: i + 1, name: n, pass: !fails[i + 1], offending: fails[i + 1] ?? [] }));
  const failing = {};
  for (const c of checks) for (const o of c.offending) (failing[o.split('/')[0].split(':')[0]] ??= []).push(`${c.check} ${o}`);
  const out = path.join(SCREENS_DIR, 'audit.json');
  const prev = fs.existsSync(out) ? json(out) : { attempts: {} };
  const attempts = prev.attempts ?? {};
  for (const s of screens) attempts[s.id] = failing[s.id] ? (attempts[s.id] ?? 0) + 1 : 0;
  fs.mkdirSync(SCREENS_DIR, { recursive: true });
  fs.writeFileSync(out, JSON.stringify({ screens: screens.map((s) => s.id), checks, attempts, failing }, null, 2) + '\n');
  console.log('| # | Check | Result | Offending |\n|---|---|---|---|');
  for (const c of checks) console.log(`| ${c.check} | ${c.name} | ${c.pass ? 'pass' : 'FAIL'} | ${c.offending.slice(0, 6).join('; ')}${c.offending.length > 6 ? ` +${c.offending.length - 6}` : ''} |`);
  const ok = !Object.keys(fails).length;
  if (SHOTS && !only && pgs.length) reviewPage(failing, attempts);
  if (SIGN) { if (!ok || only) console.log('--sign refused: the audit must pass over every screen'); else sign(); }
  process.exit(ok ? 0 : 1);
}

function reviewPage(failing, attempts) {
  const esc = (x) => String(x).replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);
  const fl = (s) => Math.min(...s.flows.map((f) => Number(f.split('-')[1])));
  const sorted = [...cat.screens].sort((a, b) => fl(a) - fl(b));
  const reqs = {};
  for (const s of cat.screens) for (const r of s.regions) for (const id of r.req) (reqs[id] ??= []).push(`${s.id} · ${r.id}`);
  const verdicts = ['member', 'admin', 'assistant'].map((g) => {
    const p = path.join(D, 'reviews', `screens-${g}.md`);
    return `<li>${g}: ${fs.existsSync(p) ? esc(read(p).match(/\b(PASS|FAIL)\b/)?.[0] ?? 'no verdict') : 'not reviewed'}</li>`;
  }).join('');
  const dir = read(path.join(D, 'signoff.md')).match(/^D2 .*pick (dir-[a-e])/m)?.[1];
  const kit = json(path.join(D, 'stylekit/audit.json'));
  const img = (p, alt) => `<img src="${p}" alt="${esc(alt)}" loading="lazy">`;
  const html = `<!doctype html><html lang="en-GB"><head><meta charset="utf-8"><title>F1 screens review</title>
<style>body{background:#121314;color:#ebeced;font:16px/1.5 system-ui,sans-serif;margin:0;padding:24px}a{color:#f4aa4a}
img{max-width:100%;border:1px solid #2b2d30}.pair{display:grid;grid-template-columns:3fr 1fr;gap:16px;align-items:start}
table{border-collapse:collapse}td,th{border-bottom:1px solid #2b2d30;padding:4px 8px;text-align:left}.bad{color:#ff8aa0}</style></head><body>
<h1>F1 screens review</h1>
<h2>Still failing</h2>${Object.keys(failing).length ? `<ul>${Object.entries(failing).map(([id, f]) => `<li class="bad">${esc(id)} (attempt ${attempts[id] ?? 0}): ${f.map(esc).join('; ')}</li>`).join('')}</ul>` : '<p>None.</p>'}
<h2>Design-review verdicts</h2><ul>${verdicts}</ul>
<h2>Requirements</h2><table>${Object.entries(reqs).sort().map(([id, w]) => `<tr><th>${esc(id)}</th><td>${w.map(esc).join(', ')}</td></tr>`).join('')}</table>
<h2>Reference</h2>${dir ? img(`mockups/shots/${dir}-book-1440.png`, `${dir} canary mockup`) : ''}
<div class="pair">${img('stylekit/_shots/sink-1440.png', 'sink 1440')}${img('stylekit/_shots/sink-390.png', 'sink 390')}</div>
<table><tr><th>Pair</th><th>Ratio</th><th>Needs</th></tr>${kit.contrast.map((c) => `<tr><td>${c.fg} on ${c.bg}</td><td>${c.ratio}</td><td>${c.min}</td></tr>`).join('')}</table>
${sorted.map((s) => `<h2 id="${s.id}">${esc(s.title)} <small>${s.route} · ${s.group} · ${failing[s.id] ? '<span class="bad">FAIL</span>' : 'pass'}</small></h2>
${s.states.map((st) => `<h3>${st} · <a href="screens/${s.id}/${st}.html">page</a></h3>
<p>${s.regions.filter((r) => r.states.includes(st)).map((r) => `${r.id}${r.req.length ? ` (${r.req.join(' ')})` : ''}`).join(' · ')}</p>
<div class="pair">${img(`screens/${s.id}/_shots/${st}-1440.png`, `${s.id} ${st} 1440`)}${img(`screens/${s.id}/_shots/${st}-390.png`, `${s.id} ${st} 390`)}</div>`).join('')}`).join('\n')}
</body></html>
`;
  fs.writeFileSync(path.join(D, 'review.html'), html);
  console.log('wrote docs/design/review.html');
}

function sign() {
  const sha = execSync('git rev-parse --short HEAD', { cwd: ROOT, encoding: 'utf8' }).trim();
  const slug = (n) => n.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');
  const named = [
    ...seed.users.flatMap((u) => [[u.name, `seed.users[${slug(u.name)}].name`], [u.email, `seed.users[${slug(u.name)}].email`]]),
    ...seed.resources.flatMap((r) => [[r.name, `seed.resources[${slug(r.name)}].name`], ...(r.plate ? [[r.plate, `seed.resources[${slug(r.name)}].plate`]] : [])]),
    ...seed.cateringItems.map((c) => [c.name, `seed.cateringItems[${slug(c.name)}].name`]),
    ...Object.entries(derived.rules).flatMap(([rid, rs]) => rs.map((r) => [r.text, `derived.rules[${slug(seed.resources.find((x) => x.id === rid)?.name ?? rid)}].${r.ruleId}`])),
  ].sort((a, b) => b[0].length - a[0].length);
  for (const s of cat.screens) {
    const fields = []; const comps = {};
    for (const st of s.states) {
      const info = found[`${s.id}/${st}`];
      for (const c of info?.comps ?? []) if (c.region) (comps[c.region] ??= new Set()).add(c.dc.split('·')[0].trim());
      for (const r of info?.regions ?? []) {
        const hit = new Set();
        for (const [text, source] of named) if (r.text.includes(text) && !hit.has(text) && ![...hit].some((h) => h.includes(text))) { hit.add(text); fields.push({ state: st, region: r.id, text, source }); }
      }
    }
    const out = { id: s.id, route: s.route, roles: s.roles, signedAt: sha, states: s.states,
      regions: s.regions.map((r) => ({ id: r.id, dataReq: r.req, components: [...(comps[r.id] ?? [])], states: r.states })), fixtureFields: fields };
    fs.writeFileSync(path.join(SCREENS_DIR, s.id, 'screen.json'), JSON.stringify(out, null, 2) + '\n');
  }
  console.log(`signed ${cat.screens.length} screen.json files at ${sha}`);
}
