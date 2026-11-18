// Kit audit (design-system C11): joins the sections into kitchen-sink.html, cuts the snippets, renders the sink in
// Chrome at 1440 and 390 (en-US locale, dark), and fails (exit 1) on any of C11's eleven checks.
//   node .claude/scripts/design/audit-kit.mjs [--tokens-only]
// Needs, in .claude/scripts/design/node_modules: @playwright/test, @axe-core/playwright, lucide-static@1.67.0.
import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { createRequire } from 'node:module';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(HERE, '..', '..', '..');
const req = createRequire(path.join(HERE, 'package.json'));
const KIT = path.join(ROOT, 'src/Aries.Bookings.Web/src/app/kit');
const SK = path.join(ROOT, 'docs/design/stylekit');
const ORDER = ['tokens', 'forms', 'booking', 'data-assistant', 'layouts'];
const TOKENS_ONLY = process.argv.includes('--tokens-only');
const fails = {};
let contrast = [];
const fail = (n, msg) => (fails[n] ??= []).push(msg);
const read = (p) => fs.readFileSync(p, 'utf8').replace(/\r\n/g, '\n');

// 11. inputs present; fail closed.
const tokensCss = path.join(KIT, 'tokens.css');
const sections = ORDER.map((b) => [b, path.join(SK, 'sections', `${b}.html`)]).filter(([b, p]) => fs.existsSync(p) || b !== 'layouts');
const batches = ['forms', 'booking', 'data-assistant', 'layouts'].map((b) => [b, path.join(KIT, 'css', `${b}.css`)]).filter(([b, p]) => fs.existsSync(p) || b !== 'layouts');
const need = [tokensCss, path.join(SK, 'sections/tokens.html'), ...(TOKENS_ONLY ? [] : [...sections.map((s) => s[1]), ...batches.map((b) => b[1])])];
for (const p of need) if (!fs.existsSync(p) || !fs.statSync(p).size) fail(11, `missing or empty: ${path.relative(ROOT, p)}`);
if (fails[11]) finish();

// Components and states from components.md.
const comps = {};
for (const l of read(path.join(ROOT, 'docs/design/components.md')).split('\n')) {
  const m = l.match(/^\| `([a-z0-9-]+)` \| ([^|]+) \|/);
  if (m) comps[m[1]] = m[2].split(',').map((s) => s.trim()).filter(Boolean);
}

// 3. no literal colours in kit CSS; every tokens.css colour has a source comment.
const COLOUR = /#[0-9a-f]{3,8}\b|\brgba?\(|\bhsla?\(|:\s*(?:white|black|red|green|blue|gray|grey|orange|yellow|purple|pink)\b/i;
for (const [b, p] of TOKENS_ONLY ? [] : batches) read(p).split('\n').forEach((l, i) => { if (COLOUR.test(l.replace(/\/\*.*?\*\//g, ''))) fail(3, `${b}.css:${i + 1} literal colour`); });
const tok = read(tokensCss);
const pal = {};
for (const l of tok.split('\n')) {
  const m = l.match(/^\s*(--c-[a-z-]+)\s*:\s*(#[0-9a-f]{6})\s*;(.*)$/i);
  if (!m) continue;
  pal[m[1]] = m[2];
  if (!/source:|proposed:/.test(m[3])) fail(3, `tokens.css ${m[1]} has no source comment`);
}
if (!/color-scheme:\s*dark/.test(tok)) fail(3, 'tokens.css lacks color-scheme: dark');

// 4. C4 pairs.
const lum = (hex) => [1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16) / 255).map((c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4)).reduce((s, c, i) => s + c * [0.2126, 0.7152, 0.0722][i], 0);
const ratio = (a, b) => { const [x, y] = [lum(a), lum(b)].sort((p, q) => q - p); return Math.round(((x + 0.05) / (y + 0.05)) * 100) / 100; };
const BGS = ['--c-bg', '--c-surface', '--c-surface-sunken'];
const PAIRS = [
  ...['--c-text', '--c-text-muted', '--c-primary', '--c-danger', '--c-success', '--c-warning'].flatMap((fg) => BGS.map((bg) => [fg, bg, 4.5])),
  ['--c-on-primary', '--c-primary', 4.5], ['--c-on-danger', '--c-danger', 4.5],
  ...['--c-border-strong', '--c-focus', '--c-primary'].flatMap((fg) => ['--c-bg', '--c-surface'].map((bg) => [fg, bg, 3])),
];
contrast = PAIRS.map(([fg, bg, min]) => {
  if (!pal[fg] || !pal[bg]) { fail(4, `token ${pal[fg] ? bg : fg} missing`); return { fg, bg, min, ratio: null, pass: false }; }
  const r = ratio(pal[fg], pal[bg]);
  if (r < min) fail(4, `${fg} on ${bg} ${r} < ${min}`);
  return { fg, bg, min, ratio: r, pass: r >= min };
});

// Join the sink and cut the snippets (C3).
const parts = sections.filter(([b]) => !TOKENS_ONLY || b === 'tokens').map(([b, p]) => `<!-- section: ${b} -->\n${read(p).trim()}`);
const sink = `<!doctype html>
<html lang="en-GB"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Kitchen sink</title>
<link rel="icon" href="data:,">
<link rel="stylesheet" href="../../../src/Aries.Bookings.Web/src/app/kit/tokens.css">
${TOKENS_ONLY ? '' : '<link rel="stylesheet" href="../../../src/Aries.Bookings.Web/src/app/kit/kit.css">'}
</head><body>
<main>
${parts.join('\n\n')}
</main>
</body></html>
`;
fs.writeFileSync(path.join(SK, 'kitchen-sink.html'), sink);

// 10 and the snippet cut happen in the browser, where the DOM is parsed.
const { chromium } = req('@playwright/test');
const AxeBuilder = req('@axe-core/playwright').default;
const lucideDir = path.join(path.dirname(req.resolve('lucide-static/package.json')), 'icons');
const lucideVersion = JSON.parse(fs.readFileSync(path.join(path.dirname(lucideDir), 'package.json'), 'utf8')).version;
if (lucideVersion !== '1.67.0') fail(2, `lucide-static is ${lucideVersion}, not 1.67.0`);

const server = http.createServer((q, s) => {
  const p = path.join(ROOT, decodeURIComponent(new URL(q.url, 'http://x').pathname));
  if (!p.startsWith(ROOT) || !fs.existsSync(p) || fs.statSync(p).isDirectory()) { s.writeHead(404); return s.end(); }
  const type = { '.html': 'text/html', '.css': 'text/css', '.woff2': 'font/woff2', '.svg': 'image/svg+xml' }[path.extname(p)] ?? 'application/octet-stream';
  s.writeHead(200, { 'content-type': type }); fs.createReadStream(p).pipe(s);
});
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const URL_ = `http://127.0.0.1:${server.address().port}/docs/design/stylekit/kitchen-sink.html`;
const browser = await chromium.launch({ channel: process.env.AUDIT_CHANNEL ?? 'chrome' });
fs.mkdirSync(path.join(SK, '_shots'), { recursive: true });
let instances = [];

for (const width of [1440, 390]) {
  for (const reduced of width === 1440 ? [false, true] : [false]) {
    const ctx = await browser.newContext({ viewport: { width, height: 900 }, locale: 'en-US', colorScheme: 'dark', reducedMotion: reduced ? 'reduce' : 'no-preference' });
    const page = await ctx.newPage();
    page.on('request', (r) => { if (!/^http:\/\/127\.0\.0\.1:/.test(r.url()) && !r.url().startsWith('data:')) fail(8, `request left localhost: ${r.url()}`); });
    page.on('requestfailed', (r) => fail(8, `request failed: ${r.url()}`));
    page.on('response', (r) => { if (r.status() >= 400) fail(8, `${r.status()} ${r.url()}`); });
    page.on('console', (m) => { if (m.type() === 'error') fail(8, `console: ${m.text()}`); });
    await page.goto(URL_, { waitUntil: 'networkidle' });
    if (reduced) {
      // 7. nothing lasts longer than 0 ms with reduced motion.
      const slow = await page.evaluate(() => [...document.querySelectorAll('*')].filter((e) => {
        const c = getComputedStyle(e); const ms = (v) => Math.max(...v.split(',').map((x) => parseFloat(x) * (x.includes('ms') ? 1 : 1000)));
        return ms(c.transitionDuration) > 0 || (c.animationName !== 'none' && ms(c.animationDuration) > 0);
      }).map((e) => e.closest('[data-comp]')?.getAttribute('data-comp') ?? e.tagName));
      for (const s of new Set(slow)) fail(7, `motion under reduce: ${s}`);
    } else {
      // Cut before the screenshot and axe: both touch inputs and leave style="" behind (F1/3).
      const clean = await page.evaluate(() => [...document.querySelectorAll('[data-comp]')].map((e) => ({ dc: e.getAttribute('data-comp'), html: e.outerHTML })));
      await page.screenshot({ path: path.join(SK, '_shots', `sink-${width}.png`), fullPage: true });
      // Chrome wraps a full-page capture past ~16,384 px, so the look uses tiles of 8,000 px (F1/4).
      const tall = await page.evaluate(() => document.documentElement.scrollHeight);
      for (const f of fs.readdirSync(path.join(SK, '_shots')).filter((f) => f.startsWith(`sink-${width}-`))) fs.rmSync(path.join(SK, '_shots', f));
      for (let y = 0, n = 1; y < tall; y += 8000, n++) {
        await page.screenshot({ path: path.join(SK, '_shots', `sink-${width}-${String(n).padStart(2, '0')}.png`), fullPage: true, clip: { x: 0, y, width, height: Math.min(8000, tall - y) } });
      }
      const res = await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']).analyze();
      for (const v of res.violations) fail(5, `${width}: ${v.id} (${v.nodes.length}) ${v.nodes[0]?.target.join(' ')}`);
      const info = await page.evaluate(() => ({
        sideways: document.documentElement.scrollWidth > window.innerWidth,
        small: [...document.querySelectorAll('a[href], button, input:not([type=hidden]), select, textarea, summary, [role=button], [tabindex]:not([tabindex="-1"])')]
          .filter((e) => { const r = e.getBoundingClientRect(); return r.width > 0 && (r.width < 24 || r.height < 24); })
          .map((e) => e.closest('[data-comp]')?.getAttribute('data-comp') ?? e.outerHTML.slice(0, 60)),
        nativeDate: [...document.querySelectorAll('input[type=date], input[type=time], input[type=datetime-local]')].length,
        dates: [...document.querySelectorAll('[data-comp^="date-field"] input, [data-comp^="time-field"] input')]
          .map((e) => ({ comp: e.closest('[data-comp]').getAttribute('data-comp'), v: e.value, ph: e.placeholder })),
        busy: [...document.querySelectorAll('[data-comp$="· busy"]')].map((e) => {
          const c = e.matches('button, input, select, textarea') ? e : e.querySelector('button, input[type=submit]');
          return { comp: e.getAttribute('data-comp'), ok: !c || (c.disabled && c.getAttribute('aria-busy') === 'true'), control: !!c };
        }),
        icons: [...document.querySelectorAll('[data-icon]')].map((e) => e.getAttribute('data-icon')),
      }));
      info.instances = clean;
      if (info.sideways && width === 390) fail(6, 'page scrolls sideways at 390');
      for (const s of new Set(info.small)) fail(6, `${width}: under 24×24: ${s}`);
      if (info.nativeDate) fail(9, `${info.nativeDate} native date/time inputs`);
      for (const d of info.dates) {
        const re = d.comp.startsWith('date-field') ? /^(\d{2}\/\d{2}\/\d{4})?$/ : /^(\d{2}:\d{2})?$/;
        const ph = d.comp.startsWith('date-field') ? /^(dd\/mm\/yyyy)?$/ : /^(HH:mm|hh:mm)?$/;
        if (!re.test(d.v) || !ph.test(d.ph)) fail(9, `${d.comp}: value "${d.v}" placeholder "${d.ph}"`);
      }
      for (const b of info.busy) if (b.control && !b.ok) fail(10, `${b.comp}: busy control lacks disabled and aria-busy="true"`);
      for (const n of new Set(info.icons)) if (!fs.existsSync(path.join(lucideDir, `${n}.svg`))) fail(2, `icon ${n} not in lucide-static ${lucideVersion}`);
      if (width === 1440) instances = info.instances;
    }
    await ctx.close();
  }
}
await browser.close();
server.close();

// 1. data-comp ids and states = components.md (after the tokens dispatch only).
const seen = {};
for (const { dc } of instances) {
  const [id, , state] = dc.split('·').map((s) => s.trim());
  (seen[id] ??= new Set()).add(state);
}
if (!TOKENS_ONLY) {
  for (const id of Object.keys(seen)) if (!comps[id]) fail(1, `data-comp ${id} not in components.md`);
  for (const [id, states] of Object.entries(comps)) {
    if (!seen[id]) { fail(1, `${id} has no instance`); continue; }
    for (const s of states) if (!seen[id].has(s)) fail(1, `${id} lacks state ${s}`);
  }
  // 11. one root per batch file.
  const roots = {};
  for (const [b, p] of batches) for (const m of read(p).matchAll(/^\.k-([a-z0-9-]+)(?=[\s{,:])/gm)) (roots[m[1]] ??= new Set()).add(b);
  for (const [id, bs] of Object.entries(roots)) if (bs.size > 1) fail(11, `k-${id} defined in ${[...bs].join(' and ')}`);
  // Snippets.
  fs.rmSync(path.join(SK, 'components'), { recursive: true, force: true });
  // Every distinct instance of an id·state is kept: <state>.html is the first, <state>.v2.html… the other
  // variants (button plain/danger/quiet, alternative rows with empty seats). Last-wins dropped them (F1/3).
  const cut = {};
  for (const { dc, html } of instances) {
    const [id, , state] = dc.split('·').map((s) => s.trim());
    const key = `${id}/${state.replace(/[^a-z0-9-]/gi, '-')}`;
    if (!(cut[key] ??= []).includes(html)) cut[key].push(html);
  }
  for (const [key, htmls] of Object.entries(cut)) {
    const [id, base] = key.split('/');
    fs.mkdirSync(path.join(SK, 'components', id), { recursive: true });
    htmls.forEach((h, i) => fs.writeFileSync(path.join(SK, 'components', id, `${base}${i ? `.v${i + 1}` : ''}.html`), h + '\n'));
  }
}
finish();

function finish() {
  const checks = Array.from({ length: 11 }, (_, i) => ({ check: i + 1, pass: !fails[i + 1], offending: fails[i + 1] ?? [] }));
  if (fs.existsSync(SK)) fs.writeFileSync(path.join(SK, 'audit.json'), JSON.stringify({ tokensOnly: TOKENS_ONLY, checks, contrast }, null, 2) + '\n');
  console.log('| # | Result | Offending |\n|---|---|---|');
  for (const c of checks) console.log(`| ${c.check} | ${c.pass ? 'pass' : 'FAIL'} | ${c.offending.slice(0, 6).join('; ')}${c.offending.length > 6 ? ` +${c.offending.length - 6}` : ''} |`);
  process.exit(Object.keys(fails).length ? 1 : 0);
}
