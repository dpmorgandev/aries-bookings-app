import { Page } from '@playwright/test';

// e2e C1, Secure context (F3/2): the browser sees the app's origin as a secure context, as CI on 127.0.0.1 and live
// over HTTPS do, and the run stops at once, naming the origin, when a page of the app is not one.

/**
 * The Chromium launch arguments for a run against `baseUrl`: `--unsafely-treat-insecure-origin-as-secure=<origin>`
 * when the origin is plain HTTP on a host that is not loopback (the Docker path's `host.docker.internal`), and none
 * when the origin already is a secure context (`localhost`, `127.0.0.1`, HTTPS) or there is no BASE_URL.
 */
export function secureOriginArgs(baseUrl: string | undefined): string[] {
  throw new Error(`secureOriginArgs(${String(baseUrl)}) is not built yet (F3/2)`);
}

/**
 * Throws one error naming the page's origin and saying it is "not a secure context" when `window.isSecureContext`
 * is false; returns when it is true.
 */
export async function assertSecureContext(page: Page): Promise<void> {
  throw new Error(`assertSecureContext(${page.url()}) is not built yet (F3/2)`);
}
