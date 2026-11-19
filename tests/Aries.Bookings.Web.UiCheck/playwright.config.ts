import { defineConfig } from '@playwright/test';
import { secureOriginArgs } from './support/secure-context';

// bug2/1: `npm run e2e` gives each run a folder of its own (E2E_RUN_DIR, relative to this folder, so the same value
// works on the host and in the Docker image) and Playwright writes the run's JSON report, HTML report and output
// folder (error contexts, traces) there, never into a folder an earlier run wrote. scripts/e2e.mjs then copies the
// JSON report to artifacts/test-results/e2e.json. Without E2E_RUN_DIR (a bare `npx playwright test`) the old places.
const runDir = process.env['E2E_RUN_DIR'];
const jsonReport = runDir ? `${runDir}/e2e.json` : '../../artifacts/test-results/e2e.json';
const htmlReport = runDir ? `${runDir}/playwright-report` : 'playwright-report';
const outputDir = runDir ? `${runDir}/test-results` : 'test-results';

// e2e C1: Chromium only, two workers, no retries, a browser that is deliberately not British (UX-1), dark theme,
// one project per signed width. Each parity title ends in its width, so each project runs only its own; the axe
// tests run once, in the 1440 project (an axe test sets both widths itself); journeys run once, in their own project.
export default defineConfig({
  testDir: '.',
  // runner/: the UI check's own guards (F3/2, F3/3), unit-level, run once in the 1440 project.
  testMatch: ['parity/**/*.spec.ts', 'journeys/**/*.spec.ts', 'runner/**/*.spec.ts'],
  workers: 2,
  retries: 0,
  fullyParallel: false,
  forbidOnly: true,
  outputDir,
  reporter: [
    ['list'],
    ['json', { outputFile: jsonReport }],
    ['html', { open: 'never', outputFolder: htmlReport }],
  ],
  // e2e C1: baselines live in parity/<screen>.spec.ts-snapshots/*-linux.png (no project name: the width is in the name).
  snapshotPathTemplate: '{testDir}/{testFileDir}/{testFileName}-snapshots/{arg}-{platform}{ext}',
  // e2e C1, testing C10 (F3/3): a missing baseline fails and writes no file. Only an explicit --update-snapshots on
  // the command line (QA's =missing, a ruled =changed) writes one; the command line takes precedence over this.
  updateSnapshots: 'none',
  // e2e C1, Secure context (F3/2): one check before any test; an origin that is not a secure context stops the run.
  globalSetup: './support/global-setup.ts',
  use: {
    baseURL: process.env.BASE_URL,
    // e2e C1, Secure context (F3/2): a plain-HTTP, non-loopback BASE_URL gets Chromium's secure-origin switch;
    // loopback and HTTPS get none. Playwright's headless shell ignores the switch (checked in the 1.65.1 image), so
    // `npm run e2e` gives every run a loopback BASE_URL (scripts/loopback.mjs on the Docker path) and the global
    // setup stops the run if the origin is still not a secure context.
    launchOptions: { args: secureOriginArgs(process.env.BASE_URL) },
    locale: 'en-US',
    timezoneId: 'America/New_York',
    colorScheme: 'dark',
    browserName: 'chromium',
    deviceScaleFactor: 1,
    trace: 'retain-on-failure',
  },
  // F4: journeys write to the one shared database (a booking made, changed, cancelled; a block that cancels a seed
  // booking), so they run in their own project, at 1440, after both parity projects have finished; every parity
  // state then reads the seed as it was. A run of journeys alone: `-- --project=journeys --no-deps`.
  // F4/7: the journeys also share that database with each other, in no fixed file order (two workers; one worker runs
  // them alphabetically). Each journey finds its own writes by the ids the API returned (a card whose link goes to
  // /bookings/<id>), never by a title, name or slot another journey may also write; each also writes a title of its
  // own. Prove a change with the journeys alone at `--workers=1` as well as the full run.
  projects: [
    { name: '1440', use: { viewport: { width: 1440, height: 900 } }, grepInvert: / · 390$/, testIgnore: 'journeys/**' },
    { name: '390', use: { viewport: { width: 390, height: 844 } }, grep: / · 390$/, testIgnore: 'journeys/**' },
    { name: 'journeys', use: { viewport: { width: 1440, height: 900 } }, testMatch: 'journeys/**/*.spec.ts', dependencies: ['1440', '390'] },
  ],
});
