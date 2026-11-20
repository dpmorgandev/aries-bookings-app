// bug2-1.1 (finding bug2/1): a failed e2e run keeps its evidence. Run with `node --test scripts/e2e-evidence.test.mjs`
// in tests/Aries.Bookings.Web.UiCheck. It drives the real runner (scripts/e2e.mjs, the real playwright.config.ts) twice
// with --ignore-snapshots, both times with the evidence probe on (runner/evidence-probe.spec.ts, a test that times out
// on purpose), and filtered to that probe so each run is the app start plus one failing test. Each run must leave one
// folder of its own under artifacts/e2e-runs/ holding its Playwright JSON report, the failing test's error-context.md
// and trace.zip, and the API process's log; the second run must leave the first run's folder exactly as it was.
// It needs what `npm run e2e` needs (Docker or E2E_DATABASE, dotnet, the web app's packages); E2E_SKIP_BUILD is
// passed through unchanged to both runs. Each run's latest-report copy goes to a temp file (E2E_LATEST_REPORT), never to
// artifacts/test-results/e2e.json, the full suite's report that the ratchet and QA read.
import { spawn } from 'node:child_process';
import { createHash } from 'node:crypto';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import test from 'node:test';
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';

const uiCheck = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const repo = path.resolve(uiCheck, '..', '..');
const runsRoot = path.join(repo, 'artifacts', 'e2e-runs');
const PROBE_TITLE = 'bug2-1.1 · evidence probe · a test that times out on purpose';

/** Where these runs' latest-report copies go: a temp folder of this test file's own, removed when it ends. */
const latestDir = fs.mkdtempSync(path.join(os.tmpdir(), 'e2e-evidence-latest-'));
test.after(() => fs.rmSync(latestDir, { recursive: true, force: true }));

/** One `npm run e2e -- --ignore-snapshots` (filtered to the probe), its console echoed to stderr and kept. */
function runSuite() {
  return new Promise((resolve, reject) => {
    const child = spawn(process.execPath, [path.join(uiCheck, 'scripts', 'e2e.mjs'), '--ignore-snapshots', 'evidence-probe'], {
      cwd: uiCheck,
      env: { ...process.env, E2E_EVIDENCE_PROBE: '1', E2E_LATEST_REPORT: path.join(latestDir, 'e2e.json') },
      stdio: ['ignore', 'pipe', 'pipe'],
    });
    let output = '';
    const keep = (chunk) => { output += chunk; process.stderr.write(chunk); };
    child.stdout.on('data', keep);
    child.stderr.on('data', keep);
    child.on('error', reject);
    child.on('close', (code) => resolve({ code, output }));
  });
}

const runFolders = () => (fs.existsSync(runsRoot)
  ? fs.readdirSync(runsRoot, { withFileTypes: true }).filter((e) => e.isDirectory()).map((e) => e.name)
  : []);

function filesUnder(dir) {
  return fs.readdirSync(dir, { recursive: true, withFileTypes: true })
    .filter((e) => e.isFile())
    .map((e) => path.join(e.parentPath ?? e.path, e.name));
}

/** Every file in the folder, relative path → sha256. */
function fingerprint(dir) {
  return Object.fromEntries(filesUnder(dir)
    .map((file) => [path.relative(dir, file).split(path.sep).join('/'), createHash('sha256').update(fs.readFileSync(file)).digest('hex')])
    .sort(([a], [b]) => a.localeCompare(b)));
}

function readJson(file) {
  try { return JSON.parse(fs.readFileSync(file, 'utf8')); } catch { return null; }
}

/** The probe's results in a Playwright JSON report, walking nested suites. */
function probeResults(report) {
  const found = [];
  const walk = (suite) => {
    for (const spec of suite.specs ?? []) {
      if (spec.title.includes('evidence probe')) for (const t of spec.tests ?? []) found.push(...(t.results ?? []));
    }
    for (const child of suite.suites ?? []) walk(child);
  };
  for (const suite of report.suites ?? []) walk(suite);
  return found;
}

/** What one run's folder must hold: its report, the probe's error context and trace, and its own API log. */
function assertEvidence(dir, label) {
  const files = filesUnder(dir);

  const reports = files.filter((f) => f.endsWith('.json')).map((f) => ({ f, json: readJson(f) }))
    .filter(({ json }) => json && Array.isArray(json.suites) && json.stats && json.config);
  assert.equal(reports.length, 1, `${label}: one Playwright JSON report in ${dir}; found ${reports.map((r) => r.f).join(', ') || 'none'}`);
  const results = probeResults(reports[0].json);
  assert.equal(results.length, 1, `${label}: the JSON report holds the probe's one result`);
  assert.ok(['failed', 'timedOut'].includes(results[0].status), `${label}: the report records the probe as failed; it says ${results[0].status}`);
  const baseUrl = reports[0].json.suites.flatMap(function all(s) { return [...(s.specs ?? []), ...(s.suites ?? []).flatMap(all)]; })
    .flatMap((spec) => spec.tests ?? [])
    .flatMap((t) => [...(t.annotations ?? []), ...(t.results ?? []).flatMap((r) => r.annotations ?? [])])
    .find((a) => a.type === 'base-url')?.description;
  assert.match(baseUrl ?? '', /^http:\/\/127\.0\.0\.1:\d+$/, `${label}: the probe's base-url annotation names the run's app`);

  const contexts = files.filter((f) => path.basename(f) === 'error-context.md' && fs.readFileSync(f, 'utf8').includes('evidence probe'));
  assert.equal(contexts.length, 1, `${label}: the failing probe's error-context.md is in ${dir}`);
  const trace = path.join(path.dirname(contexts[0]), 'trace.zip');
  assert.ok(fs.existsSync(trace) && fs.statSync(trace).size > 0, `${label}: the failing probe's trace.zip sits beside its error-context.md (${trace})`);

  const apiLogs = files.filter((f) => !f.endsWith('.json') && !f.endsWith('.zip')
    && fs.readFileSync(f, 'utf8').includes(`Now listening on: ${baseUrl}`));
  assert.ok(apiLogs.length >= 1, `${label}: the API process's log from this run (it says "Now listening on: ${baseUrl}") is in ${dir}`);
  return baseUrl;
}

test(`bug2-1.1 · a second e2e run leaves the first, failed run's report, error context, trace and API log unchanged in their own folder`, { timeout: 40 * 60_000 }, async () => {
  const before = new Set(runFolders());

  const first = await runSuite();
  assert.ok(first.output.includes(PROBE_TITLE), 'run 1 reached Playwright and ran the probe (if not, the app or its database did not start: an environment failure, not this check)');
  assert.notEqual(first.code, 0, 'run 1 fails, because the probe times out');
  const firstNew = runFolders().filter((name) => !before.has(name));
  assert.equal(firstNew.length, 1, `run 1 writes one folder of its own under ${runsRoot}; new folders: ${firstNew.join(', ') || 'none'}`);
  const firstDir = path.join(runsRoot, firstNew[0]);
  assertEvidence(firstDir, 'run 1');
  const firstPrint = fingerprint(firstDir);

  const second = await runSuite();
  assert.ok(second.output.includes(PROBE_TITLE), 'run 2 reached Playwright and ran the probe');
  const secondNew = runFolders().filter((name) => !before.has(name) && name !== firstNew[0]);
  assert.equal(secondNew.length, 1, `run 2 writes one folder of its own, separate from run 1's ${firstNew[0]}; new folders: ${secondNew.join(', ') || 'none'}`);
  assertEvidence(path.join(runsRoot, secondNew[0]), 'run 2');

  assert.ok(fs.existsSync(firstDir), `run 1's folder ${firstDir} is still on disk after run 2`);
  assert.deepEqual(fingerprint(firstDir), firstPrint, `run 1's folder ${firstDir} is unchanged after run 2: same files, same bytes`);
  assertEvidence(firstDir, 'run 1, after run 2');
});
