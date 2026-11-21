import { Page, Response } from '@playwright/test';
import { resource, user, variant } from './fixture';

// F6 support (UTIL-1..4, AUDIT-2, BOOK-4, CON-9): the seed rows the admin-utilisation, admin-bookings and activity
// states and journeys use, and reads of the real API with the page's own session. A figure on screen is compared with
// what the API answered for the same query, never with a literal (derived.json is "design estimate: the API is the
// truth").

export const hampstead = resource('hampstead');
export const focusPod1 = resource('focus-pod-1');
export const van = resource('van');
export const maya = user('maya-chen');
export const ben = user('ben-carter');
export const aisha = user('aisha-rahman');

/** Seed 821: Aisha Rahman's Design review, Board Room, Thu 26/11/2026 14:00–16:00 for 9, the one pending booking. */
export const AISHA_PENDING = '00000000-0000-4000-8000-400000000821';

/** The variants the cancel-any and reject states use (docs/design/fixture/variants). */
export const cancelVariant = variant<{ bookingId: string; request: { reason: string } }>('cancel-828');
export const rejectVariant = variant<{ bookingId: string; request: { reason: string } }>('reject-pending');

/** The demo admin's and members' view of an API row of `GET /api/utilisation` (api-contract C8.7). */
export interface UtilisationRow {
  resourceId: string; resourceName: string; type: 'Room' | 'Car'; availableHours: number; bookedHours: number;
  utilisation: number | null; seatUtilisation: number | null; bookingCount: number;
}

export interface Insights {
  mostUsed: UtilisationRow[]; leastUsed: UtilisationRow[]; halfEmpty: UtilisationRow[];
  peakHours: { dayOfWeek: number; hour: number; bookedHours: number }[];
}

export interface ActivityEntry {
  id: number; at: string; actor: { id: string; name: string } | null; onBehalfOf: { id: string; name: string } | null; action: string;
  entityType: string; entityId: string; entityLabel: string | null; changes: { field: string; before: unknown; after: unknown }[];
  reason: string | null; channel: string; assistantPrompt: string | null;
}

export interface ApiPage<T> { items: T[]; page: number; pageSize: number; totalCount: number }

/** A ratio as the screens show it: a whole percentage, a null as — (the screen does not compute it, it shows it). */
export const percent = (ratio: number | null) => (ratio === null ? '—' : `${Math.round(ratio * 100)}%`);

/** The next response of `GET path` (any query) the page receives. */
export const nextRead = (page: Page, path: string): Promise<Response> =>
  page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === path, { timeout: 10_000 });

/** The query of a request or response's URL, as a record. */
export const queryOf = (url: string) => Object.fromEntries(new URL(url).searchParams);

/**
 * A read's query as a record for exact comparison of its filters (F6/9): API-4's defaults, `page=1` and `pageSize=25`
 * (api-contract C9 `Page<T>`), are left out, as src/testing/requests.ts queryOf does, so paging never counts as a
 * filter; any other page or page size stays in and is compared.
 */
export function filtersOf(url: string): Record<string, string> {
  const out = queryOf(url);
  if (out['page'] === '1') delete out['page'];
  if (out['pageSize'] === '25') delete out['pageSize'];
  return out;
}

/** `method path` against the real API with the page's own session (the token the app stored) and, for a write, a JSON
 * body. A check of what the server holds or a write a journey owns; nothing on screen is taken from it. */
export async function apiCall<T = unknown>(page: Page, method: string, path: string, body?: unknown): Promise<{ status: number; body: T }> {
  return page.evaluate(async ([m, p, b]) => {
    const stored = sessionStorage.getItem('aries.session');
    const token = stored ? (JSON.parse(stored) as { accessToken?: string }).accessToken : undefined;
    if (!token) throw new Error('no stored session to call the API with');
    const headers: Record<string, string> = { Authorization: `Bearer ${token}`, 'X-Client': 'web' };
    if (b !== undefined) headers['Content-Type'] = 'application/json';
    if (m === 'POST' && p === '/api/bookings') headers['Idempotency-Key'] = crypto.randomUUID();
    const response = await fetch(p, { method: m, headers, body: b === undefined ? undefined : JSON.stringify(b) });
    const text = await response.text();
    return { status: response.status, body: (text ? JSON.parse(text) : null) as unknown };
  }, [method, path, body] as const) as Promise<{ status: number; body: T }>;
}
