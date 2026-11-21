import { HttpRequest } from '@angular/common/http';
import { words } from './screen-harness';

// F6 test helpers: a request's path and query read the same whether a service puts the query in HttpParams or in the
// URL string, and DOM helpers for the kit's tables and selects. Test code only: no app code imports this.

const parsed = (r: HttpRequest<unknown>) => new URL(r.urlWithParams, 'http://localhost');

/** The request's path, without its query. */
export const pathOf = (r: HttpRequest<unknown>) => parsed(r).pathname;

/** A GET to exactly `path` (any query). */
export const isGet = (path: string) => (r: HttpRequest<unknown>) => r.method === 'GET' && pathOf(r) === path;

/** A POST to exactly `path`. */
export const isPost = (path: string) => (r: HttpRequest<unknown>) => r.method === 'POST' && pathOf(r) === path;

/**
 * The request's query as a plain record, for exact equality against api-contract C8.6, C8.7 and C8.8 (F3/8). API-4's
 * defaults, `page=1` and `pageSize=25` (C9 `Page<T>`), are left out, so a screen that sends them and one that leaves
 * them to the API read the same; any other page or page size stays in and is compared.
 */
export function queryOf(r: HttpRequest<unknown>): Record<string, string> {
  const out: Record<string, string> = {};
  for (const [key, value] of parsed(r).searchParams) out[key] = key in out ? `${out[key]},${value}` : value;
  if (out['page'] === '1') delete out['page'];
  if (out['pageSize'] === '25') delete out['pageSize'];
  return out;
}

/** Picks the option a person reads as `label` in a native select (the kit's `k-select`), as a person does. */
export function choose(select: HTMLSelectElement, label: string) {
  const option = [...select.options].find((o) => words(o) === label);
  if (!option) throw new Error(`no option "${label}" in the select (it offers ${[...select.options].map((o) => `"${words(o)}"`).join(', ')})`);
  select.value = option.value;
  option.selected = true;
  select.dispatchEvent(new Event('input', { bubbles: true }));
  select.dispatchEvent(new Event('change', { bubbles: true }));
}

/** The options a select offers, as a person reads them. */
export const optionsOf = (select: HTMLSelectElement) => [...select.options].map((o) => words(o));

/** A link or button inside `root` whose visible words or aria-label match `name`. */
export function controlNamed(root: ParentNode | null | undefined, name: RegExp): HTMLElement | null {
  const all = [...(root?.querySelectorAll<HTMLElement>('a, button') ?? [])];
  return all.find((el) => name.test(words(el)) || name.test(el.getAttribute('aria-label') ?? '')) ?? null;
}

/** One table cell, found by its column's header words and the row's header cell (`th scope="row"`) or a link in the
 * row whose path is `rowLink`. */
export function cellOf(table: Element | null | undefined, row: { name?: string; link?: string }, column: string): string | null {
  if (!table) return null;
  const headers = [...table.querySelectorAll('thead th')].map((th) => words(th));
  const at = headers.indexOf(column);
  if (at < 0) return null;
  const rows = [...table.querySelectorAll('tbody tr')];
  const found = rows.find((tr) => {
    if (row.link) {
      return [...tr.querySelectorAll('a')].some((a) => new URL(a.getAttribute('href') ?? '', 'http://localhost').pathname === row.link);
    }
    return words(tr.querySelector('th')) === row.name;
  });
  if (!found) return null;
  const cell = found.children.item(at);
  return cell ? words(cell) : null;
}

/** The header cells of each body row, as a person reads the first column. */
export const rowNames = (table: Element | null | undefined) =>
  [...(table?.querySelectorAll('tbody tr') ?? [])].map((tr) => words(tr.querySelector('th')));

/** An href's path and its query as a record. */
export function hrefOf(link: Element | null | undefined): { path: string; query: Record<string, string> } | null {
  const href = link?.getAttribute('href');
  if (!href) return null;
  const url = new URL(href, 'http://localhost');
  return { path: url.pathname, query: Object.fromEntries(url.searchParams) };
}
