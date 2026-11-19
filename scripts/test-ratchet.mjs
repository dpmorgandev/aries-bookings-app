// Test ratchet (testing C10a). Usage: node scripts/test-ratchet.mjs <reports folder>
// Counts passed tests per rule, compares with main's tests/rule-counts.json, fails on a drop, a deleted test file
// or a changed snapshot without a ruling, and on pass writes the branch's counts to tests/rule-counts.json.
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';

const RULE_ID = /^[A-Z][A-Z0-9]*-\d+$/;
const TITLE_RULE = /^([A-Z][A-Z0-9]*-\d+) · /;

function git(args) {
  try {
    return execFileSync('git', args, { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] });
  } catch {
    return null;
  }
}

function countXunit(xml, counts) {
  for (const match of xml.matchAll(/<test\b[^>]*>[\s\S]*?<\/test>/g)) {
    const test = match[0];
    if (!/\bresult="Pass"/.test(test)) continue;
    for (const trait of test.matchAll(/<trait name="Rule" value="([^"]+)"/g)) add(counts, trait[1]);
  }
}

function countJson(report, counts) {
  for (const file of report.testResults ?? []) {
    for (const test of file.assertionResults ?? []) countTitle(test.title ?? test.fullName, test.status, counts);
  }
  for (const suite of report.suites ?? []) countPlaywrightSuite(suite, counts);
}

function countPlaywrightSuite(suite, counts) {
  for (const spec of suite.specs ?? []) {
    const passed = (spec.tests ?? []).every(t => (t.results ?? []).some(r => r.status === 'passed'));
    countTitle(spec.title, passed && (spec.tests ?? []).length > 0 ? 'passed' : 'failed', counts);
  }
  for (const child of suite.suites ?? []) countPlaywrightSuite(child, counts);
}

function countTitle(title, status, counts) {
  if (status !== 'passed' || typeof title !== 'string') return;
  const match = title.match(TITLE_RULE);
  if (match) add(counts, match[1]);
}

function add(counts, id) {
  if (RULE_ID.test(id)) counts[id] = (counts[id] ?? 0) + 1;
}

function readCounts(folder) {
  const counts = {};
  for (const name of fs.readdirSync(folder)) {
    const file = path.join(folder, name);
    if (name.endsWith('.xml')) countXunit(fs.readFileSync(file, 'utf8'), counts);
    else if (name.endsWith('.json')) countJson(JSON.parse(fs.readFileSync(file, 'utf8')), counts);
  }
  return counts;
}

function readRulings() {
  const file = 'tests/ratchet.rulings.txt';
  if (!fs.existsSync(file)) return new Set();
  return new Set(fs.readFileSync(file, 'utf8').split(/\r?\n/).map(l => l.split(' · ')[0].trim()).filter(Boolean));
}

function isTestFile(p) {
  return (p.startsWith('tests/') && p.endsWith('.cs')) || p.endsWith('.spec.ts') ||
    (p.startsWith('tests/postman/') && p.endsWith('.json'));
}

function changedSnapshots() {
  const out = git(['diff', '--name-status', '--diff-filter=MD', 'main...HEAD']) ?? '';
  return out.split(/\r?\n/).map(l => l.split('\t')[1]).filter(p => p && /-snapshots\//.test(p));
}

// The screen is the spec's name (parity/<screen>.spec.ts-snapshots/), so hyphenated screens like admin-resource stay whole.
function screenOf(snapshotPath) {
  return path.basename(path.dirname(snapshotPath)).replace(/\.spec\.ts-snapshots$/, '');
}

const folder = process.argv[2];
if (!folder || !fs.existsSync(folder)) {
  console.error('test-ratchet: usage: node scripts/test-ratchet.mjs <reports folder> (folder missing)');
  process.exit(2);
}

const counts = readCounts(folder);
const floorText = git(['show', 'main:tests/rule-counts.json']);
const floor = floorText ? JSON.parse(floorText) : {};
const rulings = readRulings();
const offenders = [];

for (const [id, min] of Object.entries(floor)) {
  if ((counts[id] ?? 0) < min && !rulings.has(id)) offenders.push(`${id}: ${counts[id] ?? 0} passed, main has ${min}`);
}
const deleted = (git(['diff', '--name-status', '--diff-filter=D', 'main...HEAD']) ?? '')
  .split(/\r?\n/).map(l => l.split('\t')[1]).filter(p => p && isTestFile(p));
for (const p of deleted) if (!rulings.has(p)) offenders.push(`${p}: test file deleted`);
for (const p of changedSnapshots()) {
  if (!rulings.has(`baseline:${screenOf(p)}`)) offenders.push(`${p}: snapshot changed with no baseline ruling`);
}

if (offenders.length > 0) {
  console.error(`test-ratchet: FAIL, ${offenders.length} offender(s)`);
  for (const o of offenders) console.error(`  ${o}`);
  process.exit(1);
}

const sorted = Object.fromEntries(Object.entries(counts).sort(([a], [b]) => a.localeCompare(b)));
fs.writeFileSync('tests/rule-counts.json', JSON.stringify(sorted, null, 2) + '\n');
console.log(`test-ratchet: PASS · floor ${floorText ? 'main' : 'none on main (0)'} · ` +
  Object.entries(sorted).map(([id, n]) => `${id} ${n}`).join(', '));
