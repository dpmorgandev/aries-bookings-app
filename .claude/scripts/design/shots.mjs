// Full-page screenshots of static design pages (ui-research C12). Plain Node 22, no packages: it drives the
// machine's Chrome (or Edge) headless over the DevTools protocol, dark colour scheme, at 1440 and 390 px.
//   node .claude/scripts/design/shots.mjs --mockups
//     → docs/design/mockups/shots/<dir>-<screen>-<width>.png and docs/design/mockups/review.html
//   node .claude/scripts/design/shots.mjs --page <file.html> --out <file.png> [--width 1440]
// Exits 1 if a page fails to load or a shot is empty.
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { spawn, execFileSync } from 'node:child_process';
import { pathToFileURL } from 'node:url';

const ROOT = execFileSync('git', ['rev-parse', '--show-toplevel'], { encoding: 'utf8' }).trim();
const arg = (k) => { const i = process.argv.indexOf(k); return i > 0 ? process.argv[i + 1] : undefined; };
const BROWSERS = [
  process.env.CHROME_PATH,
  'C:/Program Files/Google/Chrome/Application/chrome.exe',
  'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',
  '/usr/bin/google-chrome', '/usr/bin/chromium', '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
].filter(Boolean);

async function launch() {
  const exe = BROWSERS.find((p) => fs.existsSync(p));
  if (!exe) throw new Error('no Chrome or Edge found; set CHROME_PATH');
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'aries-shots-'));
  const proc = spawn(exe, ['--headless=new', '--remote-debugging-port=0', `--user-data-dir=${profile}`, '--hide-scrollbars',
    '--force-color-profile=srgb', '--no-first-run', '--no-default-browser-check', 'about:blank'], { stdio: ['ignore', 'ignore', 'pipe'] });
  const wsUrl = await new Promise((resolve, reject) => {
    let buf = '';
    const t = setTimeout(() => reject(new Error('browser did not start')), 20000);
    proc.stderr.on('data', (d) => {
      buf += d;
      const m = buf.match(/DevTools listening on (ws:\/\/\S+)/);
      if (m) { clearTimeout(t); resolve(m[1]); }
    });
  });
  const ws = new WebSocket(wsUrl);
  await new Promise((r, j) => { ws.onopen = r; ws.onerror = j; });
  let id = 0;
  const pending = new Map();
  const listeners = [];
  ws.onmessage = (e) => {
    const msg = JSON.parse(e.data);
    if (msg.id && pending.has(msg.id)) {
      const { resolve, reject } = pending.get(msg.id);
      pending.delete(msg.id);
      msg.error ? reject(new Error(msg.error.message)) : resolve(msg.result);
    } else listeners.forEach((l) => l(msg));
  };
  const send = (method, params = {}, sessionId) => new Promise((resolve, reject) => {
    const n = ++id;
    pending.set(n, { resolve, reject });
    ws.send(JSON.stringify({ id: n, method, params, ...(sessionId ? { sessionId } : {}) }));
  });
  const once = (method, sessionId) => new Promise((resolve) => {
    const l = (m) => { if (m.method === method && m.sessionId === sessionId) { listeners.splice(listeners.indexOf(l), 1); resolve(m.params); } };
    listeners.push(l);
  });
  const close = () => { try { ws.close(); } catch { /* closing */ } proc.kill(); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { /* locked */ } };
  return { send, once, close };
}

async function shoot(b, file, out, width) {
  const { targetId } = await b.send('Target.createTarget', { url: 'about:blank' });
  const { sessionId } = await b.send('Target.attachToTarget', { targetId, flatten: true });
  const s = (m, p) => b.send(m, p, sessionId);
  await s('Page.enable');
  await s('Emulation.setEmulatedMedia', { features: [{ name: 'prefers-color-scheme', value: 'dark' }] });
  await s('Emulation.setDeviceMetricsOverride', { width, height: 900, deviceScaleFactor: 1, mobile: width < 500 });
  const loaded = b.once('Page.loadEventFired', sessionId);
  const nav = await s('Page.navigate', { url: pathToFileURL(file).href });
  if (nav.errorText) throw new Error(`${file}: ${nav.errorText}`);
  await loaded;
  await s('Runtime.evaluate', { expression: 'document.fonts ? document.fonts.ready.then(() => true) : true', awaitPromise: true });
  const { cssContentSize } = await s('Page.getLayoutMetrics');
  const height = Math.max(900, Math.ceil(cssContentSize.height));
  const { data } = await s('Page.captureScreenshot', { format: 'png', captureBeyondViewport: true, clip: { x: 0, y: 0, width, height, scale: 1 } });
  const bytes = Buffer.from(data, 'base64');
  if (bytes.length < 1000) throw new Error(`${out}: empty shot`);
  fs.mkdirSync(path.dirname(out), { recursive: true });
  fs.writeFileSync(out, bytes);
  await b.send('Target.closeTarget', { targetId });
  return { out, width, height };
}

const esc = (s) => String(s ?? '').replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);

async function mockups(b) {
  const base = path.join(ROOT, 'docs', 'design', 'mockups');
  const dirs = JSON.parse(fs.readFileSync(path.join(ROOT, 'docs', 'design', 'directions.json'), 'utf8')).directions;
  const shots = [];
  for (const d of dirs) for (const screen of ['book', 'admin-utilisation']) for (const width of [1440, 390]) {
    const file = path.join(base, d.id, `${screen}.html`);
    if (!fs.existsSync(file)) throw new Error(`missing ${path.relative(ROOT, file)}`);
    const out = path.join(base, 'shots', `${d.id}-${screen}-${width}.png`);
    shots.push(await shoot(b, file, out, width));
    console.log(`shot ${path.relative(ROOT, out)} (${width}×${shots.at(-1).height})`);
  }
  const rowsHtml = dirs.map((d) => `
  <section class="dir">
    <h2>${esc(d.id)} · ${esc(d.name)}</h2>
    <p><strong>Idea:</strong> ${esc(d.governingIdea)}</p>
    <p><strong>Proposition:</strong> ${esc(d.singleMindedProposition)}</p>
    <p><strong>Excludes:</strong> ${(d.excludes ?? []).map(esc).join(' · ')}</p>
    <div class="shots">${['book', 'admin-utilisation'].flatMap((s) => [1440, 390].map((w) =>
      `<figure><a href="shots/${d.id}-${s}-${w}.png"><img src="shots/${d.id}-${s}-${w}.png" alt="${esc(d.id)} ${s} at ${w} px" loading="lazy"></a><figcaption>${s} · ${w}</figcaption></figure>`)).join('')}</div>
  </section>`).join('');
  fs.writeFileSync(path.join(base, 'review.html'), `<!doctype html>
<html lang="en-GB"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Gate D2: three directions</title>
<style>
  :root { color-scheme: dark; }
  body { margin: 0; padding: 24px; background: #111; color: #eee; font: 16px/1.5 system-ui, sans-serif; }
  .dir { border-top: 1px solid #444; padding: 16px 0 32px; }
  .shots { display: grid; grid-template-columns: 3fr 1fr 3fr 1fr; gap: 12px; align-items: start; }
  figure { margin: 0; } img { width: 100%; height: auto; border: 1px solid #333; }
  figcaption { font-size: 14px; color: #aaa; }
  @media (max-width: 48rem) { .shots { grid-template-columns: 1fr 1fr; } }
</style></head><body>
<h1>Gate D2: pick one direction</h1>
<p>Three directions × book (clash state) and admin-utilisation (ready) × 1440 and 390. Click a shot for full size.</p>
${rowsHtml}
</body></html>
`);
  console.log('wrote docs/design/mockups/review.html');
}

const b = await launch();
try {
  if (process.argv.includes('--mockups')) await mockups(b);
  else if (arg('--page')) {
    const r = await shoot(b, path.resolve(arg('--page')), path.resolve(arg('--out')), Number(arg('--width') ?? 1440));
    console.log(`shot ${r.out} (${r.width}×${r.height})`);
  } else {
    console.error('usage: shots.mjs --mockups | --page <file.html> --out <file.png> [--width 1440]');
    process.exitCode = 1;
  }
} catch (e) {
  console.error(`shots: ${e.message}`);
  process.exitCode = 1;
} finally {
  b.close();
}
