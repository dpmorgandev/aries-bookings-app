// API map check (screens C8): node .claude/scripts/design/check-api-map.mjs   exits 0 only when every check passes.
// docs/design/api-map.md is one table: | Screen · region | Shows | API call (api-contract C8) | Response field (C9) |
//  - "Screen · region" holds one or more "<screen> · <region>" separated by ", "; a bare "<screen>" covers all its regions.
//  - "Shows" holds screens.json shows items exactly as written, separated by ", " (backticks optional).
//  - "API call" holds one or more `METHOD /api/...` in backticks, or starts "browser-only:" with the reason (C8 ruling).
// Fails if a shows item has no row, a row names a screen or region that doesn't exist, or a route isn't in
// docs/contracts/api-contract.md. Missing inputs fail closed.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const P = { map: 'docs/design/api-map.md', screens: 'docs/design/screens.json', api: 'docs/contracts/api-contract.md' };
const bad = [];
for (const p of Object.values(P)) if (!fs.existsSync(path.join(ROOT, p)) || !fs.statSync(path.join(ROOT, p)).size) bad.push(`missing or empty: ${p}`);
if (bad.length) done();
const read = (p) => fs.readFileSync(path.join(ROOT, p), 'utf8').replace(/\r\n/g, '\n');
const screens = JSON.parse(read(P.screens)).screens;
const apiLines = read(P.api).split('\n');
const norm = (route) => route.replace(/\?.*$/, '').replace(/\{[^}]*\}/g, '{}').replace(/\/$/, '');

const cells = (l) => l.split('|').slice(1, -1).map((c) => c.trim());
const rows = read(P.map).split('\n').filter((l) => /^\|/.test(l) && !/^\|\s*-/.test(l)).map(cells).filter((c) => c.length >= 4 && !/^Screen/.test(c[0]));
if (!rows.length) bad.push('api-map.md has no rows');

const covered = new Set();
for (const [where, shows, call] of rows) {
  const targets = where.split(/,\s*/).flatMap((w) => {
    const [sid, rid] = w.split('·').map((x) => x.trim());
    const s = screens.find((x) => x.id === sid);
    if (!s) { bad.push(`row "${where}": no screen ${sid}`); return []; }
    if (rid && !s.regions.some((r) => r.id === rid)) { bad.push(`row "${where}": no region ${sid} · ${rid}`); return []; }
    return s.regions.filter((r) => !rid || r.id === rid).map((r) => `${sid} · ${r.id}`);
  });
  const items = shows.replace(/`/g, '').split(/,\s*/).filter(Boolean);
  for (const t of targets) for (const i of items) covered.add(`${t} · ${i}`);
  if (/^browser-only:\s*\S/i.test(call)) continue;
  const routes = [...call.matchAll(/`(GET|POST|PUT|PATCH|DELETE)\s+(\/api\/[^`\s]*)`/g)];
  if (!routes.length) bad.push(`row "${where}": API call names no \`METHOD /api/...\` and is not browser-only`);
  for (const [, method, route] of routes) {
    const r = norm(route);
    const ok = apiLines.some((l) => l.includes(method) && [...l.matchAll(/\/api\/[A-Za-z0-9{}\/_-]+/g)].some((m) => norm(m[0]) === r));
    if (!ok) bad.push(`row "${where}": ${method} ${route} is not in api-contract.md`);
  }
}
for (const s of screens) for (const r of s.regions) for (const i of r.shows ?? []) if (!covered.has(`${s.id} · ${r.id} · ${i}`)) bad.push(`no row: ${s.id} · ${r.id} shows ${i}`);
done();

function done() {
  for (const b of bad.slice(0, 40)) console.log(`FAIL ${b}`);
  if (bad.length > 40) console.log(`… +${bad.length - 40} more`);
  console.log(bad.length ? `check-api-map: ${bad.length} failing` : 'check-api-map: pass');
  process.exit(bad.length ? 1 : 0);
}
