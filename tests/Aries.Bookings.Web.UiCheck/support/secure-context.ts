import { Page } from '@playwright/test';

// e2e C1, Secure context (F3/2): the browser sees the app's origin as a secure context, as CI on 127.0.0.1 and live
// over HTTPS do, and the run stops at once, naming the origin, when a page of the app is not one.

/** Hosts a browser already treats as potentially trustworthy over plain HTTP (W3C Secure Contexts, §3.2). */
function isLoopback(hostname: string): boolean {
  const host = hostname.toLowerCase();
  return host === 'localhost' || host.endsWith('.localhost') || host === '[::1]' || /^127(\.\d{1,3}){3}$/.test(host);
}

/**
 * The Chromium launch arguments for a run against `baseUrl`: `--unsafely-treat-insecure-origin-as-secure=<origin>`
 * when the origin is plain HTTP on a host that is not loopback (the Docker path's `host.docker.internal`), and none
 * when the origin already is a secure context (`localhost`, `127.0.0.1`, HTTPS) or there is no BASE_URL.
 */
export function secureOriginArgs(baseUrl: string | undefined): string[] {
  if (!baseUrl || baseUrl.trim() === '') return [];
  const url = new URL(baseUrl);
  if (url.protocol !== 'http:' || isLoopback(url.hostname)) return [];
  return [`--unsafely-treat-insecure-origin-as-secure=${url.origin}`];
}

/**
 * Throws one error naming the page's origin and saying it is "not a secure context" when `window.isSecureContext`
 * is false; returns when it is true.
 */
export async function assertSecureContext(page: Page): Promise<void> {
  const seen = await page.evaluate(() => ({ secure: window.isSecureContext, origin: window.location.origin }));
  if (seen.secure) return;
  throw new Error(
    `${seen.origin} is not a secure context (window.isSecureContext is false), so secure-context APIs such as ` +
      'crypto.randomUUID() are missing and no write can be sent. Point BASE_URL at 127.0.0.1, localhost or HTTPS ' +
      '(npm run e2e forwards a loopback port on the Docker path) (e2e C1, F3/2).',
  );
}
