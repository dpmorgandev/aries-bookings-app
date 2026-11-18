import { FullConfig, chromium } from '@playwright/test';
import { assertSecureContext, secureOriginArgs } from './secure-context';

// e2e C1, Secure context (F3/2): once, before any test, open the app's /sign-in in a browser launched as the tests'
// browser is, and stop the whole run with one error naming the origin if the page is not a secure context. Without
// a BASE_URL (the runner/ guards alone, no app) there is nothing to check.

const GUARD_MS = 30_000;

export default async function globalSetup(config: FullConfig) {
  const baseUrl = process.env['BASE_URL'];
  if (!baseUrl) return;
  const launchOptions = config.projects[0]?.use.launchOptions ?? { args: secureOriginArgs(baseUrl) };
  const browser = await chromium.launch(launchOptions);
  try {
    const page = await browser.newPage();
    await page.goto(new URL('/sign-in', baseUrl).toString(), { timeout: GUARD_MS, waitUntil: 'domcontentloaded' });
    await assertSecureContext(page);
  } finally {
    await browser.close();
  }
}
