import { HttpRequest } from '@angular/common/http';
import { HttpTestingController, TestRequest } from '@angular/common/http/testing';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { CANCEL_REASON, REJECT_REASON, allResources, allUsers, bookingRows, ids } from '../../../../testing/f6-utilisation';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { cellOf, choose, controlNamed, isGet, isPost, queryOf } from '../../../../testing/requests';
import { openRouted } from '../../../../testing/routed';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { AdminBookings } from './admin-bookings';

// UTIL-2, API-4, BOOK-4, CON-9, UX-1 and UX-2 on the admin-bookings screen (docs/design/screens/admin-bookings), opened
// as Priya Shah at /admin/bookings. Every row is seed.json's as api-contract C9 shapes it: 014 and 005 (cancelled, who
// and why), 828 (Ben Carter's Thames booking, variant cancel-828) and 821 (Aisha Rahman's pending Board Room request,
// variant reject-pending). The list query is api-contract C8.6's, compared exactly (F3/8); a write body likewise.
// Refusals are api-contract C2.8 rows (pinned-problems.ts). The browser is en-US in New York (UX-1).
const LIST = '/api/bookings';
const { podCancelled, boardCancelledByPriya, benSupplier, aishaPending } = bookingRows;
const ROWS = [podCancelled, boardCancelledByPriya, benSupplier, aishaPending];
const TOTAL = 838;
const CANCEL_LABEL = /^Cancel Ben Carter’s Thames booking, Wed 25\/11\/2026$/;
const cancellationOf = (id: string) => `/api/bookings/${id}/cancellation`;

const pageOf = (items: unknown[], totalCount = items.length, page = 1, pageSize = 25) => ({ items, page, pageSize, totalCount });
const priya = { id: ids.priya, name: 'Priya Shah' };
/** 828 as the API returns it once Priya Shah has cancelled it with variant cancel-828's reason at the design now. */
const benCancelled = { ...benSupplier, status: 'Cancelled', cancelledAt: '2026-11-23T10:00:00Z', cancelledBy: priya, cancelReason: CANCEL_REASON };
/** 821 as the API returns it once approved, and once rejected (Rejected reads as Cancelled on the wire, C8.6). */
const aishaApproved = { ...aishaPending, status: 'Active' };
const aishaRejected = { ...aishaPending, status: 'Cancelled', cancelledAt: '2026-11-23T10:00:00Z', cancelledBy: priya, cancelReason: REJECT_REASON };
/** 818 as api-contract C9 shapes it: Priya Shah's block of Kew (Room, 6 seats), Mon 30/11/2026 08:00 – Wed 02/12/2026
 * 19:00 London (GMT), stored Confirmed (wire Active, C8.6). A block has no attendees, title or "for" user (seed.json). */
const kewBlock = {
  id: '00000000-0000-4000-8000-400000000818',
  kind: 'Block',
  status: 'Active',
  resource: { id: ids.kew, name: 'Kew', type: 'Room', seats: 6, plate: null },
  start: '2026-11-30T08:00:00Z',
  end: '2026-12-02T19:00:00Z',
  attendees: null,
  title: null,
  catering: null,
  bookedFor: null,
  bookedBy: priya,
  cancelledAt: null,
  cancelledBy: null,
  cancelReason: null,
  createdAt: '2026-11-16T09:00:00Z',
};
const BLOCK_TAG = '[data-comp="status-tag · primitive · block"]';

describe('AdminBookings', () => {
  asAnEnUsBrowserInNewYork();

  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<unknown>>;

  beforeEach(() => {
    sessionStorage.clear();
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });

  afterEach(() => vi.useRealTimers());

  async function open(url = '/admin/bookings') {
    ({ backend, s } = await openRouted('admin/bookings', AdminBookings, url, sessionOf(users.priya)));
  }

  /** Answers the filter's option reads (the resources and the users), if the screen sends them. */
  function answerOptions() {
    for (const r of backend.match(isGet('/api/resources'))) r.flush(pageOf(allResources));
    for (const r of backend.match(isGet('/api/users'))) r.flush(pageOf(allUsers));
  }

  /** Answers every pending list read with `body` until none is left (a screen that keeps its state in the URL may read
   * again after its own navigation). */
  async function answer(body: object = pageOf(ROWS, TOTAL)) {
    for (let round = 0; round < 3; round++) {
      const reads = backend.match(isGet(LIST));
      for (const r of reads) r.flush(body);
      answerOptions();
      await s.settle();
      if (reads.length === 0) break;
    }
  }

  const lists = (): TestRequest[] => backend.match(isGet(LIST));
  const filters = () => s.region('filters');
  const tableRegion = () => s.region('booking-table');
  const table = () => tableRegion()?.querySelector('table') ?? null;
  const cancelAny = () => s.region('cancel-any');
  const approvals = () => s.region('approvals');
  const row = (booking: { id: string }) => ({ link: `/bookings/${booking.id}` });
  const select = (label: string) => s.control(filters(), label) as unknown as HTMLSelectElement;
  const posts = (path: string) => backend.match(isPost(path));

  async function filterBy(chosen: { resource?: string; user?: string; type?: string; status?: string; from?: string; to?: string }) {
    if (chosen.resource) choose(select('Resource'), chosen.resource);
    if (chosen.user) choose(select('User'), chosen.user);
    if (chosen.type) choose(select('Type'), chosen.type);
    if (chosen.status) choose(select('Status'), chosen.status);
    if (chosen.from) s.type(s.control(filters(), 'From'), chosen.from);
    if (chosen.to) s.type(s.control(filters(), 'To'), chosen.to);
    await s.settle();
    s.button(filters(), /^Filter bookings$/).click();
    await s.settle();
  }

  async function click(el: HTMLElement | null, what: string) {
    s.mustFind(el, what).click();
    await s.settle();
  }

  /** The row's Cancel (a link or a button named for the booking), then the confirm dialog of cancel-any. */
  async function askToCancelBen() {
    await click(controlNamed(table(), CANCEL_LABEL), 'the Cancel of Ben Carter’s Thames row');
    await answer();
    return s.mustFind(cancelAny()?.querySelector<HTMLElement>('[data-comp^="confirm-dialog"]'), 'the cancel confirm dialog');
  }

  const confirmCancel = (dialog: HTMLElement) => s.button(dialog, /^(Cancel Ben Carter’s booking|Cancelling…)$/);

  // --- the list (UTIL-2, API-4, UX-1) ----------------------------------------------------------------------------

  it('UTIL-2 · opens on every booking, oldest start first: one GET /api/bookings?sort=start and no filter', async () => {
    await open();

    const reads = lists();
    expect(reads.length, 'GET /api/bookings requests').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ sort: 'start' });
  });

  it('UTIL-2 · a row shows its resource, London date and time, people / seats, who it is for and Confirmed: Thames, Wed 25/11/2026, 15:00–17:00, 6 / 8, Ben Carter', async () => {
    await open();
    await answer();

    const ben = row(benSupplier);
    expect(cellOf(table(), ben, 'Resource')).toBe('Thames');
    expect(cellOf(table(), ben, 'Date')).toBe('Wed 25/11/2026');
    expect(cellOf(table(), ben, 'Time')).toBe('15:00–17:00');
    expect(cellOf(table(), ben, 'People / seats')).toBe('6 / 8');
    expect(cellOf(table(), ben, 'For')).toBe('Ben Carter');
    expect(cellOf(table(), ben, 'Status')).toBe('Confirmed');
    expect(cellOf(table(), ben, 'Cancelled by')).toBe('—');
    expect(cellOf(table(), ben, 'Reason')).toBe('—');
  });

  it('UTIL-2 · a cancelled booking stays in the table with Cancelled, who cancelled it and why: Ben Carter’s Board Room, by Priya Shah, Client postponed', async () => {
    await open();
    await answer();

    const board = row(boardCancelledByPriya);
    expect(cellOf(table(), board, 'For')).toBe('Ben Carter');
    expect(cellOf(table(), board, 'Status')).toBe('Cancelled');
    expect(cellOf(table(), board, 'Cancelled by')).toBe('Priya Shah');
    expect(cellOf(table(), board, 'Reason')).toBe('Client postponed');
  });

  it('UX-1 · 005 at 2026-09-28T11:15Z (BST) shows Mon 28/09/2026 and 12:15–13:15 under an en-US browser in New York', async () => {
    await open();
    await answer();

    expect(cellOf(table(), row(boardCancelledByPriya), 'Date')).toBe('Mon 28/09/2026');
    expect(cellOf(table(), row(boardCancelledByPriya), 'Time')).toBe('12:15–13:15');
  });

  it('UTIL-2 · a pending booking reads Pending in the table', async () => {
    await open();
    await answer();

    expect(cellOf(table(), row(aishaPending), 'Status')).toBe('Pending');
    expect(cellOf(table(), row(aishaPending), 'People / seats')).toBe('9 / 12');
  });

  // --- a block among the bookings (F6/2, F6-2.1: every row drawn from kind as well as status) -----------------------

  const BLOCK_PAGE = pageOf([kewBlock, benSupplier, aishaPending]);

  /** The cell under `column` in the row that links to `/bookings/{id}`. */
  function cellElementOf(booking: { id: string }, column: string): HTMLElement | null {
    const t = table();
    if (!t) return null;
    const at = [...t.querySelectorAll('thead th')].map((th) => words(th)).indexOf(column);
    const tr = [...t.querySelectorAll('tbody tr')].find((r) =>
      [...r.querySelectorAll('a')].some((a) => new URL(a.getAttribute('href') ?? '', 'http://localhost').pathname === `/bookings/${booking.id}`));
    return at < 0 ? null : ((tr?.children.item(at) as HTMLElement | null) ?? null);
  }

  it('UTIL-2 · F6-2.1 · Kew’s block (818) shows the kit’s block tag, lock and Block, never Confirmed; Thames keeps Confirmed and Board Room Pending', async () => {
    await open();
    await answer(BLOCK_PAGE);

    const status = s.mustFind(cellElementOf(kewBlock, 'Status'), 'Kew’s Status cell');
    const tags = status.querySelectorAll<HTMLElement>(BLOCK_TAG);
    expect(tags.length, 'status-tag · primitive · block in Kew’s Status cell').toBe(1);
    const tag = s.mustFind(tags.item(0), 'the block tag');
    expect(tag.classList.contains('k-status-tag--block'), 'the tag has k-status-tag--block').toBe(true);
    expect(tag.querySelector('[data-icon="lock"]'), 'the tag’s lock icon').toBeTruthy();
    expect(words(tag)).toBe('Block');
    expect(words(status)).not.toContain('Confirmed');

    const thames = s.mustFind(cellElementOf(benSupplier, 'Status'), 'Thames’s Status cell');
    expect(words(thames.querySelector('.k-status-tag--confirmed'))).toBe('Confirmed');
    expect(thames.querySelector(BLOCK_TAG), 'a block tag on Thames').toBeNull();
    const board = s.mustFind(cellElementOf(aishaPending, 'Status'), 'Board Room’s Status cell');
    expect(words(board.querySelector('.k-status-tag--pending'))).toBe('Pending');
    expect(board.querySelector(BLOCK_TAG), 'a block tag on Board Room').toBeNull();
  });

  it('UTIL-2 · F6-2.1 · Kew’s block names no one and no seats: — in People / seats and in For, not Priya Shah, and its Action offers no Cancel', async () => {
    await open();
    await answer(BLOCK_PAGE);

    expect(cellOf(table(), row(kewBlock), 'People / seats')).toBe('—');
    expect(cellOf(table(), row(kewBlock), 'For')).toBe('—');
    const action = s.mustFind(cellElementOf(kewBlock, 'Action'), 'Kew’s Action cell');
    expect(controlNamed(action, /Cancel/), 'a Cancel on the block').toBeNull();
    expect(words(action)).not.toContain('Cancel');
  });

  it('UTIL-2 · F6-2.1 · Kew’s block gives both ends in full: Date Mon 30/11/2026–Wed 02/12/2026, Time 08:00 Mon–19:00 Wed', async () => {
    await open();
    await answer(BLOCK_PAGE);

    expect(cellOf(table(), row(kewBlock), 'Date')).toBe('Mon 30/11/2026–Wed 02/12/2026');
    expect(cellOf(table(), row(kewBlock), 'Time')).toBe('08:00 Mon–19:00 Wed');
  });

  it('UTIL-2 · each row’s resource opens its booking, /bookings/{id}', async () => {
    await open();
    await answer();

    const link = s.mustFind(s.links(table(), /^Thames$/)[0], 'the Thames link');
    expect(new URL(link.getAttribute('href') ?? '', 'http://localhost').pathname).toBe(`/bookings/${benSupplier.id}`);
  });

  it('UTIL-2 · Filter bookings sends exactly the filters chosen: Thames, Ben Carter, Room, Cancelled, 02/11/2026–08/11/2026', async () => {
    await open();
    await answer();

    await filterBy({ resource: 'Thames', user: 'Ben Carter', type: 'Room', status: 'Cancelled', from: '02/11/2026', to: '08/11/2026' });

    const reads = lists();
    expect(reads.length, 'GET /api/bookings requests after Filter bookings').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({
      resourceId: ids.thames, userId: ids.ben, type: 'Room', status: 'Cancelled', from: '2026-11-02', to: '2026-11-08', sort: 'start',
    });
  });

  it('UTIL-2 · the filters offer every resource and every user the API sent, the deactivated Lucy Evans too', async () => {
    await open();
    await answer();

    expect([...select('Resource').options].map((o) => words(o))).toEqual(['Any resource', ...allResources.map((r) => r.name)]);
    expect([...select('User').options].map((o) => words(o))).toEqual(['Anyone', ...allUsers.map((u) => u.name)]);
  });

  it('UTIL-2 · Status Confirmed asks for the API’s Active (api-contract C8.6: stored Confirmed is wire Active)', async () => {
    await open();
    await answer();

    await filterBy({ status: 'Confirmed' });

    const reads = lists();
    expect(reads.length, 'GET /api/bookings requests after Filter bookings').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ status: 'Active', sort: 'start' });
  });

  it('API-4 · 838 bookings read as 1–25 of 838 bookings · page 1 of 34, and Next asks for page 2 with the same sort', async () => {
    await open();
    await answer();

    const pager = s.mustFind(tableRegion()?.querySelector<HTMLElement>('[data-comp^="pagination"]'), 'the pagination');
    expect(words(pager.querySelector('.k-pagination__summary'))).toBe('1–25 of 838 bookings · page 1 of 34');
    await click(controlNamed(pager, /^Next$/), 'Next');

    const reads = lists();
    expect(reads.length, 'GET /api/bookings requests after Next').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ sort: 'start', page: '2' });
  });

  it('API-4 · page 2 keeps the filters: Status Cancelled, then Next, asks for status=Cancelled&page=2', async () => {
    await open();
    await answer();
    await filterBy({ status: 'Cancelled' });
    await answer(pageOf([podCancelled, boardCancelledByPriya], 76));

    const pager = s.mustFind(tableRegion()?.querySelector<HTMLElement>('[data-comp^="pagination"]'), 'the pagination');
    await click(controlNamed(pager, /^Next$/), 'Next');

    const reads = lists();
    expect(reads.length, 'GET /api/bookings requests after Next').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ status: 'Cancelled', sort: 'start', page: '2' });
  });

  // The signed overflow page links its pages as ?page=N&pageSize=60.
  it('API-4 · opened with ?pageSize=60 it asks the API for 60 a page', async () => {
    await open('/admin/bookings?pageSize=60');

    const reads = lists();
    expect(reads.length, 'GET /api/bookings requests').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ sort: 'start', pageSize: '60' });
  });

  it('UX-2 · the booking table is aria-busy while the read is in flight, and not after', async () => {
    await open();
    expect(tableRegion()?.getAttribute('aria-busy'), 'while GET /api/bookings is in flight').toBe('true');

    await answer();

    expect(tableRegion()?.getAttribute('aria-busy')).not.toBe('true');
    expect(cellOf(table(), row(benSupplier), 'Resource')).toBe('Thames');
  });

  it('UTIL-2 · no booking matches: No bookings match these filters. Clear a filter or widen the dates.', async () => {
    await open();
    await answer(pageOf([]));

    expect(words(tableRegion())).toContain('No bookings match these filters. Clear a filter or widen the dates.');
  });

  // F3/11: a failed read is shown as failed, with its trace ID, never as an empty list.
  it('UTIL-2 · a failed read shows The bookings didn’t load. with the trace ID and Load bookings again, which reads again', async () => {
    await open();
    for (const r of lists()) r.flush({ type: '/problems/server-error', title: 'Something went wrong', status: 500, traceId: '00-f6-ab-500' }, { status: 500, statusText: 'Server Error' });
    answerOptions();
    await s.settle();

    const alert = s.mustFind(tableRegion()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('The bookings didn’t load.');
    expect(words(alert)).toContain('Trace ID 00-f6-ab-500');
    expect(words(tableRegion())).not.toContain('No bookings match');

    s.button(alert, /^Load bookings again$/).click();
    await s.settle();
    expect(lists().length, 'GET /api/bookings after Load bookings again').toBe(1);
  });

  // --- cancel any (BOOK-4, UX-2) ----------------------------------------------------------------------------------

  it('BOOK-4 · Cancel on Ben Carter’s Thames row asks first: Cancel Ben Carter’s booking? for Thames, Wed 25/11/2026, 15:00–17:00, for 6; nothing is sent', async () => {
    await open();
    await answer();

    const dialog = await askToCancelBen();

    expect(words(dialog.querySelector('.k-confirm-dialog__title'))).toBe('Cancel Ben Carter’s booking?');
    expect(words(dialog.querySelector('.k-confirm-dialog__body'))).toContain('Thames, Wed 25/11/2026, 15:00–17:00, for 6.');
    expect(s.control(dialog, 'Reason').hasAttribute('required'), 'the reason is marked required').toBe(true);
    expect(posts(cancellationOf(benSupplier.id)).length, 'cancellations sent before the confirm').toBe(0);
  });

  it('BOOK-4 · the confirm posts exactly { reason: Client postponed } once to /api/bookings/828/cancellation, with no Idempotency-Key', async () => {
    await open();
    await answer();
    const dialog = await askToCancelBen();
    s.type(s.control(dialog, 'Reason'), CANCEL_REASON);
    await s.settle();

    confirmCancel(dialog).click();
    await s.settle();

    const sent = posts(cancellationOf(benSupplier.id));
    expect(sent.length, 'POST …/cancellation requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual({ reason: CANCEL_REASON });
    expect(sent[0].request.headers.has('Idempotency-Key'), 'an Idempotency-Key on the cancellation').toBe(false);
  });

  it('UX-2 · the cancel confirm is disabled and aria-busy while in flight, and a double click sends one', async () => {
    await open();
    await answer();
    const dialog = await askToCancelBen();
    s.type(s.control(dialog, 'Reason'), CANCEL_REASON);
    await s.settle();

    const confirm = confirmCancel(dialog);
    confirm.click();
    confirm.click();
    await s.settle();

    const busy = confirmCancel(dialog);
    expect(busy.disabled, 'the confirm while in flight').toBe(true);
    expect(busy.getAttribute('aria-busy')).toBe('true');
    busy.click();
    await s.settle();
    expect(posts(cancellationOf(benSupplier.id)).length, 'POST …/cancellation requests').toBe(1);
  });

  it('BOOK-4 · the row stays Confirmed until the server answers; after the 200 the banner names the cancellation and a fresh read shows Cancelled by Priya Shah, Client postponed', async () => {
    await open();
    await answer();
    const dialog = await askToCancelBen();
    s.type(s.control(dialog, 'Reason'), CANCEL_REASON);
    await s.settle();
    confirmCancel(dialog).click();
    await s.settle();

    expect(cellOf(table(), row(benSupplier), 'Status'), 'before the server answers').toBe('Confirmed');
    const sent = posts(cancellationOf(benSupplier.id));
    expect(sent.length, 'POST …/cancellation requests').toBe(1);
    sent[0].flush(benCancelled);
    await s.settle();

    const banner = s.mustFind(cancelAny()?.querySelector('[data-comp^="success-banner"]'), 'the success banner');
    expect(words(banner)).toContain('Cancelled Thames, Wed 25/11/2026, 15:00–17:00, 6 / 8 people / seats, for Ben Carter. Reason: Client postponed.');
    const fresh = lists();
    expect(fresh.length, 'a fresh GET /api/bookings after the 200').toBe(1);
    fresh[0].flush(pageOf([podCancelled, boardCancelledByPriya, benCancelled, aishaPending], TOTAL));
    await s.settle();
    expect(cellOf(table(), row(benSupplier), 'Status')).toBe('Cancelled');
    expect(cellOf(table(), row(benSupplier), 'Cancelled by')).toBe('Priya Shah');
    expect(cellOf(table(), row(benSupplier), 'Reason')).toBe(CANCEL_REASON);
  });

  // BOOK-4's reason is the API's rule (it depends on whose booking it is, web-architecture C4.3), so the screen sends
  // what was typed and shows api-contract C2.8's 422 words.
  it('BOOK-4 · confirming with no reason sends {} once and shows the API’s 422 words; the row stays Confirmed', async () => {
    await open();
    await answer();
    const dialog = await askToCancelBen();

    confirmCancel(dialog).click();
    await s.settle();
    const sent = posts(cancellationOf(benSupplier.id));
    expect(sent.length, 'POST …/cancellation requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual({});
    sent[0].flush(PINNED.cancelNeedsReason, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();

    expect(words(cancelAny())).toContain(PINNED.cancelNeedsReason.detail);
    expect(cellOf(table(), row(benSupplier), 'Status')).toBe('Confirmed');
    expect(cancelAny()?.querySelector('[data-comp^="success-banner"]'), 'a success banner').toBeFalsy();
  });

  // --- approvals (CON-9, UX-2) ------------------------------------------------------------------------------------

  it('CON-9 · a pending booking waits for approval: Board Room 9 / 12, Thu 26/11/2026 · 14:00–16:00 · for Aisha Rahman, with Approve and Reject', async () => {
    await open();
    await answer();

    const waiting = s.mustFind(approvals(), 'the approvals region');
    const text = words(waiting);
    expect(text).toContain('Board Room');
    expect(text).toContain('9 / 12');
    expect(text).toContain('Thu 26/11/2026 · 14:00–16:00 · for Aisha Rahman · Design review');
    expect(s.button(waiting, /^Approve Board Room booking$/)).toBeTruthy();
    expect(s.button(waiting, /^Reject Board Room booking$/)).toBeTruthy();
  });

  it('CON-9 · Approve posts exactly {} once to /api/bookings/821/approval; it is disabled and aria-busy in flight', async () => {
    await open();
    await answer();

    const approve = s.button(approvals(), /^Approve Board Room booking$/);
    approve.click();
    approve.click();
    await s.settle();

    const sent = posts(`/api/bookings/${aishaPending.id}/approval`);
    expect(sent.length, 'POST …/approval requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual({});
    const busy = s.mustFind(approvals()?.querySelector<HTMLButtonElement>('button[aria-busy="true"]'), 'the busy Approve');
    expect(busy.disabled).toBe(true);
  });

  it('CON-9 · after the approval the screen reads the bookings again and shows Confirmed only from that read', async () => {
    await open();
    await answer();
    s.button(approvals(), /^Approve Board Room booking$/).click();
    await s.settle();

    expect(cellOf(table(), row(aishaPending), 'Status'), 'before the server answers').toBe('Pending');
    posts(`/api/bookings/${aishaPending.id}/approval`)[0]?.flush(aishaApproved);
    await s.settle();
    const fresh = lists();
    expect(fresh.length, 'a fresh GET /api/bookings after the 200').toBe(1);
    fresh[0].flush(pageOf([podCancelled, boardCancelledByPriya, benSupplier, aishaApproved], TOTAL));
    await s.settle();

    expect(cellOf(table(), row(aishaPending), 'Status')).toBe('Confirmed');
  });

  it('CON-9 · Reject asks Reject Aisha Rahman’s booking? and posts exactly { reason } once to /api/bookings/821/rejection', async () => {
    await open();
    await answer();
    await click(s.button(approvals(), /^Reject Board Room booking$/), 'Reject');

    const dialog = s.mustFind(approvals()?.querySelector<HTMLElement>('[data-comp^="confirm-dialog"]'), 'the reject dialog');
    expect(words(dialog.querySelector('.k-confirm-dialog__title'))).toBe('Reject Aisha Rahman’s booking?');
    expect(posts(`/api/bookings/${aishaPending.id}/rejection`).length, 'rejections sent before the confirm').toBe(0);
    s.type(s.control(dialog, 'Reason'), REJECT_REASON);
    await s.settle();
    s.button(dialog, /^Reject Aisha Rahman’s booking$/).click();
    await s.settle();

    const sent = posts(`/api/bookings/${aishaPending.id}/rejection`);
    expect(sent.length, 'POST …/rejection requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual({ reason: REJECT_REASON });
    sent[0].flush(aishaRejected);
    await s.settle();
    expect(lists().length, 'a fresh GET /api/bookings after the 200').toBe(1);
  });

  it('CON-9 · an approval refused 409 shows the API’s words: This booking is active, so it can’t be approved or rejected', async () => {
    await open();
    await answer();
    s.button(approvals(), /^Approve Board Room booking$/).click();
    await s.settle();

    posts(`/api/bookings/${aishaPending.id}/approval`)[0]?.flush(PINNED.notPending, { status: 409, statusText: 'Conflict' });
    await s.settle();

    expect(words(approvals())).toContain(PINNED.notPending.detail);
  });

  // F4/9: one write at a time on the screen. The signed busy page draws Approve and Reject disabled while the cancel
  // confirm is in flight.
  it('UX-2 · while a cancellation is in flight, Approve and Reject are disabled and a click on Approve sends nothing', async () => {
    await open();
    await answer();
    const dialog = await askToCancelBen();
    s.type(s.control(dialog, 'Reason'), CANCEL_REASON);
    await s.settle();
    confirmCancel(dialog).click();
    await s.settle();

    const approve = s.button(approvals(), /^Approve Board Room booking$/);
    const reject = s.button(approvals(), /^Reject Board Room booking$/);
    expect(approve.disabled, 'Approve while the cancellation is in flight').toBe(true);
    expect(reject.disabled, 'Reject while the cancellation is in flight').toBe(true);
    approve.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true }));
    await s.settle();
    expect(posts(`/api/bookings/${aishaPending.id}/approval`).length, 'POST …/approval requests').toBe(0);
  });

  it('UX-2 · while an approval is in flight, Reject is disabled and sends nothing', async () => {
    await open();
    await answer();
    s.button(approvals(), /^Approve Board Room booking$/).click();
    await s.settle();

    const reject = s.button(approvals(), /^Reject Board Room booking$/);
    expect(reject.disabled, 'Reject while the approval is in flight').toBe(true);
    reject.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true }));
    await s.settle();
    expect(approvals()?.querySelector('[data-comp^="confirm-dialog"]'), 'a reject dialog').toBeFalsy();
    expect(backend.match((r: HttpRequest<unknown>) => r.method === 'POST').length, 'writes besides the one approval').toBe(1);
  });

  // --- the dialogs' kit buttons (F6/4: each dialog button carries the data-comp its signed page gives it) -----------
  // confirm.html:232 and reject.html:243 mark the Keep button 'button · primitive · default', busy.html:232 marks it
  // 'button · primitive · disabled'; the danger button carries no data-comp on any of them.

  const KIT_BUTTON = '[data-comp^="button ·"]';
  const kitButtonsIn = (root: ParentNode | null | undefined) => [...(root?.querySelectorAll<HTMLElement>(KIT_BUTTON) ?? [])];

  /** Asserts that `region`'s only kit button is the button `keep`, with data-comp `comp`, and returns it. */
  function onlyKitButtonIs(region: HTMLElement | null, keep: RegExp, comp: string, where: string) {
    const kit = kitButtonsIn(region);
    expect(kit.map((b) => words(b)), `${where}: the elements whose data-comp starts button ·`).toEqual([expect.stringMatching(keep)]);
    const button = s.button(region, keep);
    expect(kit[0], `${where}: the kit button is the Keep button`).toBe(button);
    expect(button.getAttribute('data-comp'), `${where}: the Keep button’s data-comp`).toBe(comp);
    return button;
  }

  it('BOOK-4 · F6-4.1 · the open cancel-any dialog’s only kit button is Keep Ben Carter’s booking, button · primitive · default; the Cancel button carries no data-comp', async () => {
    await open();
    await answer();
    const dialog = await askToCancelBen();

    const keep = onlyKitButtonIs(cancelAny(), /^Keep Ben Carter’s booking$/, 'button · primitive · default', 'no write in flight');
    expect(keep.disabled, 'Keep with no write in flight').toBe(false);
    expect(confirmCancel(dialog).hasAttribute('data-comp'), 'a data-comp on Cancel Ben Carter’s booking').toBe(false);
  });

  it('BOOK-4 · F6-4.1 · while the cancellation of 828 is held, Keep Ben Carter’s booking is disabled with button · primitive · disabled; Cancelling… carries no data-comp', async () => {
    await open();
    await answer();
    const dialog = await askToCancelBen();
    s.type(s.control(dialog, 'Reason'), CANCEL_REASON);
    await s.settle();
    confirmCancel(dialog).click();
    await s.settle();
    expect(posts(cancellationOf(benSupplier.id)).length, 'POST …/cancellation requests held').toBe(1);

    const keep = onlyKitButtonIs(cancelAny(), /^Keep Ben Carter’s booking$/, 'button · primitive · disabled', 'cancellation in flight');
    expect(keep.disabled, 'Keep while the cancellation is in flight').toBe(true);
    const busy = s.button(dialog, /^Cancelling…$/);
    expect(busy.hasAttribute('data-comp'), 'a data-comp on Cancelling…').toBe(false);
  });

  /** Reject on the Board Room row of the approvals region, then its reject dialog. */
  async function askToRejectAisha() {
    await click(s.button(approvals(), /^Reject Board Room booking$/), 'Reject');
    return s.mustFind(approvals()?.querySelector<HTMLElement>('[data-comp^="confirm-dialog"]'), 'the reject dialog');
  }

  it('CON-9 · F6-4.2 · the open reject dialog’s Keep Aisha Rahman’s booking pending is the approvals region’s only kit button, button · primitive · default; the row’s Approve and Reject are not drawn', async () => {
    await open();
    await answer();
    const dialog = await askToRejectAisha();

    const keep = onlyKitButtonIs(approvals(), /^Keep Aisha Rahman’s booking pending$/, 'button · primitive · default', 'no write in flight');
    expect(keep.disabled, 'Keep with no write in flight').toBe(false);
    expect(s.buttons(approvals(), /^Approve Board Room booking$/).length, 'Approve Board Room booking drawn').toBe(0);
    expect(s.buttons(approvals(), /^Reject Board Room booking$/).length, 'Reject Board Room booking drawn').toBe(0);
    expect(s.button(dialog, /^Reject Aisha Rahman’s booking$/).hasAttribute('data-comp'), 'a data-comp on Reject Aisha Rahman’s booking').toBe(false);
  });

  it('CON-9 · F6-4.2 · while the rejection of 821 is held, Keep Aisha Rahman’s booking pending is disabled with button · primitive · disabled and still the only kit button', async () => {
    await open();
    await answer();
    const dialog = await askToRejectAisha();
    s.type(s.control(dialog, 'Reason'), REJECT_REASON);
    await s.settle();
    s.button(dialog, /^Reject Aisha Rahman’s booking$/).click();
    await s.settle();
    expect(posts(`/api/bookings/${aishaPending.id}/rejection`).length, 'POST …/rejection requests held').toBe(1);

    const keep = onlyKitButtonIs(approvals(), /^Keep Aisha Rahman’s booking pending$/, 'button · primitive · disabled', 'rejection in flight');
    expect(keep.disabled, 'Keep while the rejection is in flight').toBe(true);
    expect(s.buttons(approvals(), /^Approve Board Room booking$/).length, 'Approve Board Room booking drawn').toBe(0);
    expect(s.buttons(approvals(), /^Reject Board Room booking$/).length, 'Reject Board Room booking drawn').toBe(0);
    expect(s.button(dialog, /^Rejecting…$/).hasAttribute('data-comp'), 'a data-comp on Rejecting…').toBe(false);
  });
});
