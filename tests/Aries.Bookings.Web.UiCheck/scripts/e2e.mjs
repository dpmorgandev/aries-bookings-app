// `npm run e2e [-- <playwright test options>]` (e2e C1): build the web app once, publish the API once with that build
// in its wwwroot, start it once (E2e environment, demo seed on, the clock fixed at the design now, a fresh database),
// run every parity spec, axe test and journey against it, then stop it. Never `ng serve`.
//
// Database: E2E_DATABASE (a connection string to a Postgres server without `Database=`, e.g. CI's postgres:17
// service) gets a new database for this run; without it a throwaway postgres:17 container is started through Docker.
// Shots are Linux only: off Linux, Playwright runs inside mcr.microsoft.com/playwright:v1.65.1-noble against the app
// on the host, unless the run ignores snapshots (`-- --ignore-snapshots`) or E2E_DOCKER=0. There the browser still sees
// the app on http://127.0.0.1:<port>, a secure context, through a loopback port forward (scripts/loopback.mjs, F3/2).
// Evidence (bug2/1): each run writes into a folder of its own, artifacts/e2e-runs/<UTC timestamp>/: Playwright's JSON
// report (e2e.json), its HTML report (playwright-report/), its output folder (test-results/: error contexts, traces)
// and the API process's stdout and stderr (api.stdout.log, api.stderr.log, also echoed to the console as before). No
// run clears or writes into another run's folder. The JSON report is then copied to artifacts/test-results/e2e.json,
// which the test ratchet and QA read, or to E2E_LATEST_REPORT if set (a file path; scripts/*.test.mjs point it at a
// temp file, so their short nested runs never replace the full suite's report).
// Probe (F11/2, bug2-5.1): the run's folder also holds probe.log, a line every 500 ms for the API's GET /health and for
// a loopback HTTP server this script starts itself (scripts/probe.mjs, its sockets on a thread of their own,
// scripts/probe-worker.mjs), from /health's first 200 until the API has
// stopped. A failed run then prints each target's longest gap with its UTC start, so a stall names its layer: both
// targets stalling at once is the host's loopback path, /health alone is the API.
// Secrets (the signing key, the seed accounts' shared password, the database password) are made at random for the
// run and live only in the child processes' environments.
import { spawn, spawnSync } from 'node:child_process';
import { randomBytes } from 'node:crypto';
import fs from 'node:fs';
import net from 'node:net';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { longestGaps, startProbe, startProbeThread } from './probe.mjs';

const DESIGN_NOW = '2026-11-23T10:00:00Z';
const PLAYWRIGHT_IMAGE = 'mcr.microsoft.com/playwright:v1.65.1-noble';

const uiCheck = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const repo = path.resolve(uiCheck, '..', '..');
const web = path.join(repo, 'src', 'Aries.Bookings.Web');
const appDir = path.join(repo, 'artifacts', 'e2e-app');
const runsRoot = path.join(repo, 'artifacts', 'e2e-runs');
const latestReport = process.env.E2E_LATEST_REPORT
  ? path.resolve(process.env.E2E_LATEST_REPORT)
  : path.join(repo, 'artifacts', 'test-results', 'e2e.json');
const playwrightArgs = process.argv.slice(2);
const onWindows = process.platform === 'win32';
const inDocker = process.platform !== 'linux' && process.env.E2E_DOCKER !== '0' && !playwrightArgs.includes('--ignore-snapshots');

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));
const secret = (bytes) => randomBytes(bytes).toString('base64url');
const shellQuote = (arg) => (/[\s"^&|<>]/.test(arg) ? `"${arg.replace(/"/g, '\\"')}"` : arg);

/** Runs a command to completion; npm and npx need a shell on Windows. */
function run(command, args, options = {}) {
  const useShell = onWindows && ['npm', 'npx'].includes(command);
  const result = spawnSync(command, useShell ? args.map(shellQuote) : args, { stdio: 'inherit', shell: useShell, ...options });
  if (result.error) throw result.error;
  return result.status ?? 1;
}

/**
 * As run(), but without blocking: the API's output is piped through this process (startApp), so the event loop must
 * keep draining it while the tests run, or a full pipe would stall the API.
 */
function runAsync(command, args, options = {}) {
  const useShell = onWindows && ['npm', 'npx'].includes(command);
  return new Promise((resolve, reject) => {
    const child = spawn(command, useShell ? args.map(shellQuote) : args, { stdio: 'inherit', shell: useShell, ...options });
    child.on('error', reject);
    child.on('close', (code) => resolve(code ?? 1));
  });
}

function must(command, args, options) {
  const status = run(command, args, options);
  if (status !== 0) throw new Error(`${command} ${args.join(' ')} exited ${status}`);
}

function freePort() {
  return new Promise((resolve, reject) => {
    const server = net.createServer();
    server.unref();
    server.on('error', reject);
    server.listen(0, '127.0.0.1', () => {
      const { port } = server.address();
      server.close(() => resolve(port));
    });
  });
}

async function freshDatabase() {
  const name = `e2e_${new Date().toISOString().replace(/\D/g, '').slice(0, 14)}`;
  if (process.env.E2E_DATABASE) {
    return { connection: `${process.env.E2E_DATABASE.replace(/;?\s*$/, '')};Database=${name}`, stop: () => undefined };
  }
  const dbSecret = secret(18);
  const started = spawnSync('docker', ['run', '-d', '--rm', '-e', `POSTGRES_PASSWORD=${dbSecret}`, '-p', '127.0.0.1::5432', 'postgres:17'], { encoding: 'utf8' });
  if (started.status !== 0) throw new Error(`could not start postgres:17 through Docker (is it running?): ${started.stderr}`);
  const id = started.stdout.trim();
  const stop = () => spawnSync('docker', ['stop', id], { stdio: 'ignore' });
  const mapped = spawnSync('docker', ['port', id, '5432/tcp'], { encoding: 'utf8' }).stdout.trim().split(/\r?\n/)[0];
  const port = mapped.split(':').pop();
  // The image's first start runs a socket-only server, then restarts; TCP answers only once the real one is up.
  for (let i = 0; ; i++) {
    if (spawnSync('docker', ['exec', id, 'pg_isready', '-h', '127.0.0.1', '-U', 'postgres'], { stdio: 'ignore' }).status === 0) break;
    if (i > 60) { stop(); throw new Error('postgres:17 did not become ready in 60 s'); }
    await sleep(1000);
  }
  const connection = ['Host=127.0.0.1', `Port=${port}`, `Database=${name}`, 'Username=postgres'].join(';');
  return { connection: `${connection};Password=${dbSecret}`, stop };
}

/** A new, empty folder under artifacts/e2e-runs named for the UTC time; never one that already exists. */
async function newRunDir() {
  fs.mkdirSync(runsRoot, { recursive: true });
  for (;;) {
    const dir = path.join(runsRoot, new Date().toISOString().replace(/:/g, '-').replace('.', '-'));
    try {
      fs.mkdirSync(dir);
      return dir;
    } catch (err) {
      if (err.code !== 'EEXIST') throw err;
      await sleep(5);
    }
  }
}

/** Starts the API with its stdout and stderr each echoed to the console and written to a log in the run's folder. */
function startApp(args, options, runDir) {
  const app = spawn('dotnet', args, { ...options, stdio: ['ignore', 'pipe', 'pipe'] });
  const logs = [];
  for (const [name, source, sink] of [['stdout', app.stdout, process.stdout], ['stderr', app.stderr, process.stderr]]) {
    const log = fs.createWriteStream(path.join(runDir, `api.${name}.log`));
    source.on('data', (chunk) => { sink.write(chunk); log.write(chunk); });
    logs.push(new Promise((resolve) => source.on('close', () => log.end(resolve))));
  }
  /** Stops the API and waits (up to 15 s) until both logs are complete and closed. */
  app.stop = async () => {
    app.kill();
    await Promise.race([Promise.all(logs), sleep(15_000)]);
  };
  return app;
}

/**
 * Waits for the first 200 from `url`, asked through the probe's thread, and returns that ask (when it was sent, its
 * status, its elapsed ms): probe.log's first line.
 */
async function waitForHealth(url, app, ask, timeoutMs) {
  const until = Date.now() + timeoutMs;
  while (Date.now() < until) {
    if (app.exitCode !== null) throw new Error(`the app exited with ${app.exitCode} before /health answered`);
    // Not listening yet is no answer; anything but 200 is not up yet.
    const answer = await ask(url, 5_000).done;
    if (answer.status === 200) return answer;
    await sleep(500);
  }
  throw new Error(`${url} did not answer 200 in ${timeoutMs / 1000} s`);
}

async function main() {
  if (process.env.E2E_SKIP_BUILD !== '1') {
    must('npm', ['run', 'build'], { cwd: web });
    fs.rmSync(appDir, { recursive: true, force: true });
    must('dotnet', ['publish', path.join(repo, 'src', 'Aries.Bookings.Api'), '-c', 'Release', '-o', appDir]);
    fs.cpSync(path.join(web, 'dist', 'aries-bookings-web', 'browser'), path.join(appDir, 'wwwroot'), { recursive: true });
  }

  const runDir = await newRunDir();
  const db = await freshDatabase();
  const port = await freePort();
  const seedSecret = secret(18);
  const appEnv = {
    ...process.env,
    ASPNETCORE_ENVIRONMENT: 'E2e',
    ASPNETCORE_URLS: `http://${inDocker ? '0.0.0.0' : '127.0.0.1'}:${port}`,
    ConnectionStrings__Bookings: db.connection,
    ConnectionStrings__Migrations: db.connection,
    Seed__Enabled: 'true',
    Demo__PickerEnabled: 'true',
    Clock__FixedNow: DESIGN_NOW,
  };
  appEnv.Auth__SigningKey = secret(48);
  appEnv.Seed__DemoPassword = seedSecret;

  const healthUrl = `http://127.0.0.1:${port}/health`;
  const probeLog = path.join(runDir, 'probe.log');
  let probeThread = null;
  let probe = null;
  let app = null;
  let status = 1;
  try {
    probeThread = await startProbeThread();
    app = startApp([path.join(appDir, 'Aries.Bookings.Api.dll')], { cwd: appDir, env: appEnv }, runDir);
    const firstOk = await waitForHealth(healthUrl, app, probeThread.ask, 180_000);
    probe = startProbe(probeLog, [healthUrl, probeThread.url], probeThread.ask, { target: healthUrl, ...firstOk });
    // The browser always sees http://127.0.0.1:<port>, a secure context (e2e C1, F3/2). In Docker, scripts/loopback.mjs
    // forwards that port inside the container to the app on the host (E2E_APP_ORIGIN).
    const testEnv = { ...process.env, BASE_URL: `http://127.0.0.1:${port}` };
    if (inDocker) testEnv.E2E_APP_ORIGIN = `http://host.docker.internal:${port}`;
    testEnv.E2E_SEED_PASSWORD = seedSecret;
    // Relative to this folder, so it names the same place on the host and at /work/... in the Docker image.
    testEnv.E2E_RUN_DIR = path.relative(uiCheck, runDir).split(path.sep).join('/');
    status = await (inDocker
      ? runAsync('docker', [
          'run', '--rm', '--ipc=host', '--add-host=host.docker.internal:host-gateway',
          '-v', `${repo}:/work`, '-w', '/work/tests/Aries.Bookings.Web.UiCheck',
          '-e', 'BASE_URL', '-e', 'E2E_APP_ORIGIN', '-e', 'E2E_SEED_PASSWORD', '-e', 'E2E_RUN_DIR', '-e', 'E2E_SHOTS', '-e', 'CI',
          PLAYWRIGHT_IMAGE, 'node', 'scripts/loopback.mjs', ...playwrightArgs,
        ], { env: testEnv })
      : runAsync('npx', ['playwright', 'test', ...playwrightArgs], { cwd: uiCheck, env: testEnv }));
  } finally {
    // The probe runs until the API has stopped, then ends; the loopback server goes on every path, probe or not.
    try {
      if (app) await app.stop();
    } finally {
      if (probe) {
        const rows = await probe.stop();
        if (status !== 0) for (const said of longestGaps(rows, path.relative(repo, probeLog).split(path.sep).join('/'))) console.error(said);
      }
      if (probeThread) await probeThread.stop();
      db.stop();
    }
    const report = path.join(runDir, 'e2e.json');
    if (fs.existsSync(report)) {
      fs.mkdirSync(path.dirname(latestReport), { recursive: true });
      fs.copyFileSync(report, latestReport);
    }
  }
  process.exitCode = status;
}

main().catch((err) => {
  console.error(`e2e: ${err.message}`);
  process.exitCode = 1;
});
