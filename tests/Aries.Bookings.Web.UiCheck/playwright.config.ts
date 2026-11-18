import { defineConfig } from '@playwright/test';

// e2e C1: Chromium only, two workers, no retries, a browser that is deliberately not British (UX-1), dark theme,
// one project per signed width. Each parity title ends in its width, so each project runs only its own; the axe
// tests and journeys run once, in the 1440 project (an axe test sets both widths itself).
export default defineConfig({
  testDir: '.',
  // runner/: the UI check's own guards (F3/2, F3/3), unit-level, run once in the 1440 project.
  testMatch: ['parity/**/*.spec.ts', 'journeys/**/*.spec.ts', 'runner/**/*.spec.ts'],
  workers: 2,
  retries: 0,
  fullyParallel: false,
  forbidOnly: true,
  reporter: [
    ['list'],
    ['json', { outputFile: '../../artifacts/test-results/e2e.json' }],
    ['html', { open: 'never', outputFolder: 'playwright-report' }],
  ],
  // e2e C1: baselines live in parity/<screen>.spec.ts-snapshots/*-linux.png (no project name: the width is in the name).
  snapshotPathTemplate: '{testDir}/{testFileDir}/{testFileName}-snapshots/{arg}-{platform}{ext}',
  use: {
    baseURL: process.env.BASE_URL,
    locale: 'en-US',
    timezoneId: 'America/New_York',
    colorScheme: 'dark',
    browserName: 'chromium',
    deviceScaleFactor: 1,
    trace: 'retain-on-failure',
  },
  projects: [
    { name: '1440', use: { viewport: { width: 1440, height: 900 } }, grepInvert: / · 390$/ },
    { name: '390', use: { viewport: { width: 390, height: 844 } }, grep: / · 390$/ },
  ],
});
