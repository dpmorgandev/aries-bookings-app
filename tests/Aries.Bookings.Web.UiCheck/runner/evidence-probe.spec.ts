import { test } from '@playwright/test';

// bug2-1.1: scripts/e2e-evidence.test.mjs sets E2E_EVIDENCE_PROBE=1 to make a run of the real runner fail on purpose,
// the way gates.log:12 failed (a test timeout at 1440 that names no step), and then asks what that run left on disk.
// Without the switch this file declares no test, so the normal suite never runs it. The base-url annotation lets the
// check tie the run's report to the API log of the same run (the API logs the address it listens on).
if (process.env['E2E_EVIDENCE_PROBE'] === '1') {
  test('bug2-1.1 · evidence probe · a test that times out on purpose', async ({ page }) => {
    test.setTimeout(5_000);
    test.info().annotations.push({ type: 'base-url', description: process.env['BASE_URL'] ?? '' });

    await page.goto('/sign-in');
    // No element carries this attribute and the wait has no limit of its own, so the test timeout ends the test.
    await page.locator('[data-evidence-probe]').waitFor();
  });
}
