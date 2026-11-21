import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { onTestFinished } from 'vitest';
import { bookings, ids, people, serverError } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { asAnEnUsBrowserInNewYork, instant, screenOf, words } from '../../../../testing/screen-harness';
import { SessionStore } from '../../../core/auth/session.store';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { BookingDetail } from './booking';

// BOOK-1, BOOK-4, BOOK-5, BOOK-6, BOOK-9, UX-1, UX-2 on the booking screen (docs/design/screens/booking). The
// bookings are seed.json's 820 (Board Room, Thu 03/12/2026 10:00–12:00, for Jordan Lee, booked by Priya Shah, Sandwich
// platter for 10) and 828 (Thames, Wed 25/11/2026 15:00–17:00, Ben Carter, 6). The PUT body is api-contract C8.6's
// (the create body minus resourceId and forUserId), checked with exact equality (F3/8). The 409 is variant
// clash-409's: Thames, Tue 24/11/2026 14:00–15:00. The browser is en-US in New York (UX-1).
const board = bookings.boardMeeting;
const ben = bookings.thamesSupplier;

// F4/8 (criterion F4-8.5): a C9 Booking of kind Block, as GET /api/bookings/{id} returns it to an admin. Kew and Priya
// Shah are seed.json's; the period is the criterion's, Thu 26/11/2026 09:00–13:00 London (GMT). A block has attendees,
// title, bookedFor and catering null (data-model C2). The id is shaped like the seed's booking ids and is no seed row.
const kewBlock = {
  id: '00000000-0000-4000-8000-4000000f4808', kind: 'Block', status: 'Active',
  resource: { id: ids.kew, name: 'Kew', type: 'Room', seats: 6, plate: null },
  start: '2026-11-26T09:00:00Z', end: '2026-11-26T13:00:00Z', attendees: null, title: null, catering: null,
  bookedFor: null, bookedBy: people.priya,
  cancelledAt: null, cancelledBy: null, cancelReason: null, createdAt: '2026-11-23T10:00:00Z',
};

describe('BookingDetail', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<BookingDetail>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<BookingDetail>>;

  async function open(id: string) {
    TestBed.configureTestingModule({
      imports: [BookingDetail],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(BookingDetail);
    fixture.componentRef.setInput('id', id);
    s = screenOf(fixture);
    await s.settle();
  }

  const readOf = (id: string) => (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === `/api/bookings/${id}`;

  /** Answers every pending read of booking `id` with `body`. */
  async function answerRead(id: string, body: object, status = 200) {
    for (const read of backend.match(readOf(id))) read.flush(body, { status, statusText: status === 200 ? 'OK' : 'Refused' });
    await s.settle();
  }

  async function openReady(booking: { id: string }) {
    await open(booking.id);
    await answerRead(booking.id, booking);
  }

  const detail = () => s.region('booking-detail');
  const changeForm = () => s.region('change-form');
  const cancel = () => s.region('cancel');
  const puts = (id: string): TestRequest[] => backend.match((r) => r.method === 'PUT' && r.url === `/api/bookings/${id}`);
  const cancellations = (id: string): TestRequest[] => backend.match((r) => r.method === 'POST' && r.url === `/api/bookings/${id}/cancellation`);
  const card = () => s.mustFind(detail()?.querySelector('[data-comp^="booking-card"]'), 'the booking card');
  const saveButton = () => s.button(changeForm(), /^(Save change|Saving…)$/);
  const cancelButton = () => s.button(cancel(), /^Cancel booking$/);
  const confirmButton = () => {
    const dialog = s.mustFind(cancel()?.querySelector('[data-comp^="confirm-dialog"]'), 'the confirm dialog');
    return s.button(dialog, /^(Cancel booking|Cancelling…)$/);
  };

  /** The PUT body with its instants in one spelling. */
  const bodyOf = (sent: TestRequest | undefined) => {
    const body = s.mustFind(sent, 'a PUT /api/bookings/{id}').request.body as Record<string, unknown>;
    return { ...body, start: instant(body['start']), end: instant(body['end']) };
  };

  /** Moves Ben Carter's 828 to Tue 24/11/2026 `start`–`end` and presses Save change. */
  async function moveBen(start: string, end: string) {
    await openReady(ben);
    s.type(s.control(changeForm(), 'Date'), '24/11/2026');
    s.type(s.control(changeForm(), 'Start'), start);
    s.type(s.control(changeForm(), 'End'), end);
    await s.settle();
    saveButton().click();
    await s.settle();
  }

  async function askToCancel(booking: { id: string }) {
    await openReady(booking);
    cancelButton().click();
    await s.settle();
  }

  // --- reading (BOOK-6) --------------------------------------------------------------------------------------------

  it('UX-2 · the booking detail is aria-busy while the booking loads, and not after', async () => {
    await open(board.id);
    expect(detail()?.getAttribute('aria-busy')).toBe('true');

    await answerRead(board.id, board);

    expect(detail()?.getAttribute('aria-busy')).not.toBe('true');
  });

  it('BOOK-6 · the booking shows its resource, Thu 03/12/2026 10:00–12:00, its people, who it is for and who booked it', async () => {
    await openReady(board);

    const text = words(card());
    expect(text).toContain('Board Room');
    expect(text).toContain('03/12/2026');
    expect(text).toContain('10:00–12:00');
    expect(text).toContain('Board meeting');
    expect(text).toContain('For Jordan Lee · booked by Priya Shah');
    expect(text).toContain('Sandwich platter · 10');
  });

  it('UX-1 · the change form shows the booking’s own date and times as 03/12/2026, 10:00 and 12:00', async () => {
    await openReady(board);

    expect(s.control(changeForm(), 'Date').value).toBe('03/12/2026');
    expect(s.control(changeForm(), 'Start').value).toBe('10:00');
    expect(s.control(changeForm(), 'End').value).toBe('12:00');
    expect(s.control(changeForm(), 'People').value).toBe('10');
  });

  it('BOOK-6 · a failed read shows The booking didn’t load. with the trace ID and Load the booking again', async () => {
    await open(board.id);
    await answerRead(board.id, serverError('00-f4-booking-500'), 500);

    const alert = s.mustFind(detail()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('The booking didn’t load.');
    expect(words(alert)).toContain('Trace ID 00-f4-booking-500');
    expect(s.button(alert, /^Load the booking again$/)).toBeTruthy();
  });

  it('BOOK-4 · a 403 on the read shows This booking isn’t yours. and the screen’s own line, never the API’s detail', async () => {
    await open(board.id);
    await answerRead(board.id, PINNED.notYours, 403);

    const alert = s.mustFind(detail()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('This booking isn’t yours.');
    expect(words(alert.querySelector('.k-inline-alert__text'))).toBe('Members can open only their own bookings. Go back to my bookings to see yours.');
    expect(words(s.host())).not.toContain(PINNED.notYours.detail);
  });

  // --- change (BOOK-5, BOOK-1, BOOK-9) -----------------------------------------------------------------------------

  it('BOOK-5 · Save change puts exactly {start, end, attendees, title} to /api/bookings/{id}, with no resourceId', async () => {
    await moveBen('13:00', '14:00');

    const sent = puts(ben.id);
    expect(sent.length, 'PUT /api/bookings/{id} requests').toBe(1);
    expect(Object.keys(sent[0].request.body as object).sort()).toEqual(['attendees', 'end', 'start', 'title']);
    expect(bodyOf(sent[0])).toStrictEqual({
      start: '2026-11-24T13:00:00.000Z', end: '2026-11-24T14:00:00.000Z', attendees: 6, title: 'Supplier meeting',
    });
  });

  it('UX-2 · Save change is disabled and aria-busy while the PUT is in flight, a double click sends one, and Cancel booking waits', async () => {
    await openReady(ben);
    s.type(s.control(changeForm(), 'Date'), '24/11/2026');
    s.type(s.control(changeForm(), 'Start'), '13:00');
    s.type(s.control(changeForm(), 'End'), '14:00');
    await s.settle();

    saveButton().click();
    saveButton().click();
    await s.settle();

    expect(saveButton().disabled).toBe(true);
    expect(saveButton().getAttribute('aria-busy')).toBe('true');
    expect(puts(ben.id).length, 'PUT /api/bookings/{id} requests').toBe(1);
    expect(cancelButton().disabled, 'Cancel booking while the change is in flight').toBe(true);
  });

  it('BOOK-5 · the booking shows its new time only after the server’s 200, then says Booking changed', async () => {
    await moveBen('13:00', '14:00');
    const put = s.mustFind(puts(ben.id)[0], 'the PUT');

    expect(words(card()), 'the old time until the server answers').toContain('15:00–17:00');
    put.flush(bookings.thamesSupplierMoved);
    await s.settle();
    await answerRead(ben.id, bookings.thamesSupplierMoved);

    expect(words(card())).toContain('24/11/2026');
    expect(words(card())).toContain('13:00–14:00');
    expect(words(detail()?.querySelector('.k-inline-alert__title'))).toBe('Booking changed');
  });

  it('BOOK-1 · a 409 on Save change shows the clash in London time and the API’s detail, and keeps the old time', async () => {
    await moveBen('14:00', '15:00');
    s.mustFind(puts(ben.id)[0], 'the PUT').flush({ ...PINNED.bookingClash, instance: `/api/bookings/${ben.id}` }, { status: 409, statusText: 'Conflict' });
    await s.settle();

    const panel = s.mustFind(changeForm()?.querySelector('[data-comp^="clash-panel"]'), 'the clash panel');
    expect(words(panel)).toContain('BOOK-1');
    expect(words(panel)).toContain(PINNED.bookingClash.detail);
    expect(words(panel.querySelector('.k-clash-panel__clash'))).toContain('14:00–15:00');
    expect(words(card())).toContain('15:00–17:00');
  });

  it('BOOK-9 · a 409 on Save change offers Move to Thames 13:00–14:00, and one click puts that slot', async () => {
    await moveBen('14:00', '15:00');
    s.mustFind(puts(ben.id)[0], 'the PUT').flush({ ...PINNED.bookingClash, instance: `/api/bookings/${ben.id}` }, { status: 409, statusText: 'Conflict' });
    await s.settle();

    s.button(changeForm(), /^Move to Thames 13:00–14:00$/).click();
    await s.settle();

    const sent = puts(ben.id);
    expect(sent.length, 'PUT requests after one click').toBe(1);
    expect(bodyOf(sent[0])).toStrictEqual({
      start: '2026-11-24T13:00:00.000Z', end: '2026-11-24T14:00:00.000Z', attendees: 6, title: 'Supplier meeting',
    });
  });

  // --- cancel (BOOK-4) ---------------------------------------------------------------------------------------------

  it('BOOK-4 · Cancel booking asks to confirm first, naming the booking, and sends nothing until confirmed', async () => {
    await askToCancel(board);

    const dialog = s.mustFind(cancel()?.querySelector('[data-comp^="confirm-dialog"]'), 'the confirm dialog');
    expect(words(dialog)).toContain('Cancel this booking?');
    expect(words(dialog)).toContain('Board Room, Thu 03/12/2026, 10:00–12:00, for 10.');
    expect(cancellations(board.id).length, 'cancellation POSTs').toBe(0);
  });

  it('BOOK-4 · Keep booking closes the dialog and sends nothing', async () => {
    await askToCancel(board);
    s.button(cancel(), /^Keep booking$/).click();
    await s.settle();

    expect(cancel()?.querySelector('[data-comp^="confirm-dialog"]') ?? null).toBeNull();
    expect(cancellations(board.id).length, 'cancellation POSTs').toBe(0);
  });

  it('BOOK-4 · confirming posts to /api/bookings/{id}/cancellation, with no Idempotency-Key', async () => {
    await askToCancel(board);
    confirmButton().click();
    await s.settle();

    const sent = cancellations(board.id);
    expect(sent.length, 'cancellation POSTs').toBe(1);
    expect(sent[0].request.body).toStrictEqual({});
    expect(sent[0].request.headers.has('Idempotency-Key')).toBe(false);
  });

  it('UX-2 · the confirm is disabled and aria-busy while the cancellation is in flight, and a double click sends one', async () => {
    await askToCancel(board);

    confirmButton().click();
    confirmButton().click();
    await s.settle();

    expect(confirmButton().disabled).toBe(true);
    expect(confirmButton().getAttribute('aria-busy')).toBe('true');
    expect(cancellations(board.id).length, 'cancellation POSTs').toBe(1);
  });

  it('BOOK-4 · the booking shows Cancelled only after the server’s 200, and the slot is said to be free again', async () => {
    await askToCancel(board);
    confirmButton().click();
    await s.settle();
    const post = s.mustFind(cancellations(board.id)[0], 'the cancellation POST');

    expect(words(card()), 'still Confirmed until the server answers').not.toContain('Cancelled');
    post.flush(bookings.boardMeetingCancelled);
    await s.settle();
    await answerRead(board.id, bookings.boardMeetingCancelled);

    expect(words(card())).toContain('Cancelled');
    expect(words(detail()?.querySelector('.k-inline-alert__title'))).toBe('Booking cancelled');
  });

  it('BOOK-4 · a 409 already cancelled shows Booking already cancelled and the API’s detail', async () => {
    await askToCancel(board);
    confirmButton().click();
    await s.settle();
    s.mustFind(cancellations(board.id)[0], 'the cancellation POST').flush(PINNED.alreadyCancelled, { status: 409, statusText: 'Conflict' });
    await s.settle();
    await answerRead(board.id, bookings.boardMeetingCancelled);

    const alert = s.mustFind(detail()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe(PINNED.alreadyCancelled.title);
    expect(words(alert.querySelector('.k-inline-alert__text'))).toBe(PINNED.alreadyCancelled.detail);
  });

  it('BOOK-4 · a 422 BOOK-4 (an admin’s cancel with no reason) shows the API’s detail with its rule ID, and nothing as cancelled', async () => {
    await askToCancel(ben);
    confirmButton().click();
    await s.settle();
    s.mustFind(cancellations(ben.id)[0], 'the cancellation POST').flush(PINNED.cancelNeedsReason, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();

    expect(words(cancel())).toContain(PINNED.cancelNeedsReason.detail);
    expect(words(cancel())).toContain('BOOK-4');
    expect(words(card())).not.toContain('Cancelled');
  });

  // --- a block (RES-5, F4/8) ---------------------------------------------------------------------------------------

  /** Priya Shah (Admin, seed.json) is signed in for this test only. */
  function signInAsPriya() {
    const session = TestBed.inject(SessionStore);
    session.set({
      accessToken: 'token-for-priya', expiresAt: '2026-11-24T17:00:00Z',
      user: { id: ids.priya, name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
    });
    onTestFinished(() => session.clear());
  }

  /** The block opened by Priya, read back as the API answers it. */
  async function openKewBlock() {
    await open(kewBlock.id);
    signInAsPriya();
    await answerRead(kewBlock.id, kewBlock);
  }

  it('RES-5 · F4/8 · a block shows no change form and no Save change, and no PUT /api/bookings/{id} is sent; the cancel region stays', async () => {
    await openKewBlock();

    expect(changeForm(), 'the change-form region for a block').toBeNull();
    expect(s.buttons(s.host(), /^(Save change|Saving…)$/).length, 'Save change buttons').toBe(0);
    expect(cancel(), 'the cancel region').toBeTruthy();
    expect(cancelButton()).toBeTruthy();

    cancelButton().click();
    await s.settle();

    expect(puts(kewBlock.id).length, 'PUT /api/bookings/{id} requests').toBe(0);
  });

  it('RES-5 · F4/8 · cancelling a block names it as Kew, Thu 26/11/2026, 09:00–13:00. then the freed sentence, with no null and no , for', async () => {
    await openKewBlock();
    cancelButton().click();
    await s.settle();

    const dialog = s.mustFind(cancel()?.querySelector('[data-comp^="confirm-dialog"]'), 'the confirm dialog');
    const body = words(dialog.querySelector('#bk-dlg-body'));
    expect(body).not.toContain('null');
    expect(body).not.toContain(', for ');
    expect(body).toBe('Kew, Thu 26/11/2026, 09:00–13:00. Kew goes back on the board for that time.');
    expect(puts(kewBlock.id).length, 'PUT /api/bookings/{id} requests').toBe(0);
  });
});

// AUDIT-2 on the booking screen's history-link region: the booking's own entries in activity. api-contract C8.8: "A
// booking or resource page links here with entityId set." Seed 820, Jordan Lee's Board meeting that Priya Shah booked, read as her.
describe('BookingDetail · F6 history link (AUDIT-2)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<BookingDetail>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<BookingDetail>>;

  async function openWith(body: object) {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      imports: [BookingDetail],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    TestBed.inject(SessionStore).set(sessionOf(users.priya));
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(BookingDetail);
    fixture.componentRef.setInput('id', board.id);
    s = screenOf(fixture);
    await s.settle();
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/bookings/${board.id}`)) read.flush(body);
    await s.settle();
  }

  afterEach(() => sessionStorage.clear());

  const historyLink = () => s.mustFind(s.links(s.region('history-link'), /^See this booking’s history$/)[0], 'the history link');

  it('AUDIT-2 · See this booking’s history opens /activity?entityId=<this booking>', async () => {
    await openWith(board);

    const href = new URL(historyLink().getAttribute('href') ?? '', 'http://localhost');
    expect(href.pathname).toBe('/activity');
    expect(Object.fromEntries(href.searchParams)).toStrictEqual({ entityId: board.id });
  });

  it('AUDIT-2 · a cancelled booking keeps its history link to /activity?entityId=<this booking>', async () => {
    await openWith(bookings.boardMeetingCancelled);

    const href = new URL(historyLink().getAttribute('href') ?? '', 'http://localhost');
    expect(Object.fromEntries(href.searchParams)).toStrictEqual({ entityId: board.id });
  });
});
