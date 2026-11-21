import type { Page } from '../api/page';

/** What the kit's pagination draws for one `Page<T>` (api-contract C9): words and links only, nothing the API did not send. */
export interface Pager {
  /** `1–25 of 838 bookings · page 1 of 34`. */
  summary: string;
  /** Page numbers to link, in order; `null` is a gap (…). */
  pages: (number | null)[];
  current: number;
  previous: number | null;
  next: number | null;
  place: 'first' | 'middle' | 'last';
}

/** The pager of `page`, or null when everything fits on one page. `noun` is the plural of what the rows are. */
export function pagerOf(page: Page<unknown>, noun: string): Pager | null {
  const count = Math.ceil(page.totalCount / page.pageSize);
  if (count <= 1) return null;
  const first = (page.page - 1) * page.pageSize + 1;
  const wanted = new Set([1, page.page - 1, page.page, page.page + 1, count].filter((n) => n >= 1 && n <= count));
  const pages: (number | null)[] = [];
  let before = 0;
  for (const n of [...wanted].sort((a, b) => a - b)) {
    if (n - before > 1) pages.push(null);
    pages.push(n);
    before = n;
  }
  return {
    summary: `${first}–${Math.min(page.page * page.pageSize, page.totalCount)} of ${page.totalCount} ${noun} · page ${page.page} of ${count}`,
    pages,
    current: page.page,
    previous: page.page > 1 ? page.page - 1 : null,
    next: page.page < count ? page.page + 1 : null,
    place: page.page === 1 ? 'first' : page.page === count ? 'last' : 'middle',
  };
}
