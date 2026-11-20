// F11-2.2 (finding F11/2, adds to USER-2): every e2e run leaves a loopback probe log. Run with
// `node --test scripts/e2e-probe.test.mjs` in tests/Aries.Bookings.Web.UiCheck. It drives the real runner
// (scripts/e2e.mjs, the real playwright.config.ts) with --ignore-snapshots twice: once failing (the evidence probe,
// runner/evidence-probe.spec.ts, a test that times out on purpose) and once passing (one runner/ guard that needs no
// app). After each it reads the run's own new folder under artifacts/e2e-runs/ and asks for probe.log: lines from the
// first 200 from the API's GET /health until the API was stopped, at most about 500 ms apart, for two targets, the
// API's /health and a loopback HTTP server e2e.mjs started itself; each line "<UTC time> <target URL> <status or 'no
// answer'> <elapsed> ms"; no line holding a token, a password, the signing key or a connection string. After the
// failed run the console names each target's longest gap with its UTC start.
// It needs what `npm run e2e` needs (Docker or E2E_DATABASE, dotnet, the web app's packages); E2E_SKIP_BUILD is
// passed through unchanged. Each run's latest-report copy goes to a temp file (E2E_LATEST_REPORT), never to
// artifacts/test-results/e2e.json, the full suite's report that the ratchet and QA read.
import { spawn } from 'node:child_process';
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
const PASSING_TITLE = 'USER-2 · a loopback or HTTPS BASE_URL, or none, gets no secure-origin switch';
/** "At most about 500 ms apart": the longest step allowed between two lines of one target. */
const MAX_STEP_MS = 800;
/** "From the first 200 from /health": how far a target's first line may lie from /health's first 200. */
const START_SLACK_MS = 1_000;

const LINE = /^(\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d(?:\.\d{1,3})?Z)\s+(\S+)\s+(\d{3}|no answer)\s+(\d+)\s*ms\s*$/;
const ISO = /\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d(?:\.\d{1,3})?Z/;
// A connection string's keys, a bearer token or a JWT, the API's setting names, or any run of 24+ base64url
// characters (the run's seed password is 24 of them, the signing key 64; a time or a loopback URL has none).
const SECRET = /password|username=|host=|database=|bearer|authorization|signingkey|demopassword|eyJ[A-Za-z0-9_-]{8,}|[A-Za-z0-9_-]{24,}/i;

/** Where these runs' latest-report copies go: a temp folder of this test file's own, removed when it ends. */
const latestDir = fs.mkdtempSync(path.join(os.tmpdir(), 'e2e-probe-latest-'));
test.after(() => fs.rmSync(latestDir, { recursive: true, force: true }));

/** One `node scripts/e2e.mjs <args>`, its console echoed to stderr and kept. */
function runSuite(args, env = {}) {
  return new Promise((resolve, reject) => {
    const child = spawn(process.execPath, [path.join(uiCheck, 'scripts', 'e2e.mjs'), ...args], {
      cwd: uiCheck,
      env: { ...process.env, ...env, E2E_LATEST_REPORT: path.join(latestDir, 'e2e.json') },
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

/** The one folder the run made under artifacts/e2e-runs. */
function newFolder(before, label) {
  const made = runFolders().filter((name) => !before.has(name));
  assert.equal(made.length, 1, `${label}: the run writes one folder of its own under ${runsRoot}; new folders: ${made.join(', ') || 'none'}`);
  return path.join(runsRoot, made[0]);
}

function readJson(file) {
  try { return JSON.parse(fs.readFileSync(file, 'utf8')); } catch { return null; }
}

/** The API's port, from the "Now listening on: http://127.0.0.1:<port>" line in this run's API log. */
function apiPort(dir, label) {
  const log = path.join(dir, 'api.stdout.log');
  const text = fs.existsSync(log) ? fs.readFileSync(log, 'utf8') : '';
  const found = /Now listening on: http:\/\/(?:127\.0\.0\.1|0\.0\.0\.0):(\d+)/.exec(text);
  assert.ok(found, `${label}: the run's API log ${log} says which port the API listened on`);
  return Number(found[1]);
}

/** When the run's tests started and ended, from its Playwright JSON report. */
function testWindow(dir, label) {
  const report = readJson(path.join(dir, 'e2e.json'));
  assert.ok(report?.stats?.startTime, `${label}: the run's Playwright report e2e.json is in ${dir}`);
  const start = Date.parse(report.stats.startTime);
  return { start, end: start + Number(report.stats.duration ?? 0), report };
}

const isLoopbackHost = (host) => host === '127.0.0.1' || host === 'localhost' || host === '[::1]';

/**
 * What probe.log in `dir` must hold; returns the two target URLs (health, loopback). Each failure names the line.
 */
function assertProbeLog(dir, label) {
  const file = path.join(dir, 'probe.log');
  assert.ok(fs.existsSync(file), `${label}: the run's folder ${dir} holds probe.log; it holds ${fs.readdirSync(dir).join(', ') || 'nothing'}`);
  const lines = fs.readFileSync(file, 'utf8').split(/\r?\n/).filter((l) => l.trim() !== '');
  assert.ok(lines.length > 0, `${label}: probe.log has lines`);

  for (const line of lines) assert.doesNotMatch(line, SECRET, `${label}: no probe.log line holds a token, a password, the signing key or a connection string: "${line}"`);

  const rows = lines.map((line, i) => {
    const m = LINE.exec(line);
    assert.ok(m, `${label}: probe.log line ${i + 1} reads "<UTC time> <target URL> <status or 'no answer'> <elapsed> ms": "${line}"`);
    return { line, at: Date.parse(m[1]), target: m[2], status: m[3], elapsed: Number(m[4]) };
  });

  const port = apiPort(dir, label);
  const targets = [...new Set(rows.map((r) => r.target))];
  assert.equal(targets.length, 2, `${label}: probe.log has exactly two targets; it has ${targets.join(', ')}`);
  const parsed = targets.map((t) => { try { return new URL(t); } catch { return null; } });
  const health = targets.find((t, i) => parsed[i] && parsed[i].pathname === '/health' && Number(parsed[i].port) === port && isLoopbackHost(parsed[i].hostname));
  const loopback = targets.find((t, i) => t !== health && parsed[i] && parsed[i].protocol === 'http:' && isLoopbackHost(parsed[i].hostname) && Number(parsed[i].port) !== port);
  assert.ok(health, `${label}: one target is the API's GET /health on port ${port}; targets: ${targets.join(', ')}`);
  assert.ok(loopback, `${label}: the other target is a loopback HTTP server of e2e.mjs's own, not the API's port ${port}; targets: ${targets.join(', ')}`);

  const byTarget = (t) => rows.filter((r) => r.target === t);
  const healthRows = byTarget(health);
  assert.equal(healthRows[0].status, '200', `${label}: probe.log starts at the first 200 from /health; its first /health line is "${healthRows[0].line}"`);
  const firstOk = healthRows[0].at;
  const { start, end } = testWindow(dir, label);
  assert.ok(firstOk <= start, `${label}: the first 200 from /health (${new Date(firstOk).toISOString()}) comes before the tests start (${new Date(start).toISOString()})`);

  for (const [name, t] of [['/health', health], ['the loopback server', loopback]]) {
    const own = byTarget(t);
    assert.ok(Math.abs(own[0].at - firstOk) <= START_SLACK_MS, `${label}: ${name}'s lines start with the first 200 from /health (${new Date(firstOk).toISOString()}); its first is "${own[0].line}"`);
    for (let i = 1; i < own.length; i++) {
      const step = own[i].at - own[i - 1].at;
      assert.ok(step >= 0 && step <= MAX_STEP_MS, `${label}: ${name}'s lines are at most about 500 ms apart; ${step} ms between "${own[i - 1].line}" and "${own[i].line}"`);
    }
    const last = own[own.length - 1];
    assert.ok(last.at >= end, `${label}: ${name}'s lines run until the API was stopped, after the tests ended (${new Date(end).toISOString()}); its last is "${last.line}"`);
  }
  return { health, loopback, rows };
}

test('USER-2 · a failed e2e run leaves probe.log for /health and a loopback server of its own, and the console names each target\'s longest gap with its UTC start', { timeout: 20 * 60_000 }, async () => {
  const before = new Set(runFolders());
  const run = await runSuite(['--ignore-snapshots', 'evidence-probe'], { E2E_EVIDENCE_PROBE: '1' });
  assert.ok(run.output.includes(PROBE_TITLE), 'the run reached Playwright and ran the probe (if not, the app or its database did not start: an environment failure, not this check)');
  assert.notEqual(run.code, 0, 'the run fails, because the probe times out');
  const dir = newFolder(before, 'failed run');

  const { health, loopback, rows } = assertProbeLog(dir, 'failed run');

  const consoleLines = run.output.split(/\r?\n/);
  for (const [name, target] of [['/health', health], ['the loopback server', loopback]]) {
    const named = consoleLines.find((l) => l.includes(target) && /longest gap/i.test(l) && ISO.test(l));
    assert.ok(named, `failed run: the console names ${name} (${target})'s longest gap with its UTC start, on one line with "longest gap"`);
    const at = Date.parse(ISO.exec(named)[0]);
    const own = rows.filter((r) => r.target === target);
    assert.ok(at >= own[0].at && at <= own[own.length - 1].at, `failed run: ${name}'s longest gap starts inside its probe.log lines: "${named}"`);
  }
});

test('USER-2 · a passed e2e run leaves probe.log for /health and a loopback server of its own too', { timeout: 20 * 60_000 }, async () => {
  const before = new Set(runFolders());
  const run = await runSuite(['--ignore-snapshots', '-g', 'loopback.or.HTTPS.BASE_URL']);
  assert.ok(run.output.includes(PASSING_TITLE), 'the run reached Playwright and ran the one passing guard (if not, the app or its database did not start: an environment failure, not this check)');
  assert.equal(run.code, 0, 'the run passes');
  const dir = newFolder(before, 'passed run');
  const { report } = testWindow(dir, 'passed run');
  assert.equal(report.stats.unexpected, 0, 'passed run: the report has no failed test');

  assertProbeLog(dir, 'passed run');
});
