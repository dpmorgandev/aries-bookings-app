import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { page } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { checkInUrl, f8 } from '../../../../testing/f8-check-in';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { SessionStore } from '../../../core/auth/session.store';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { MyBookings } from './my-bookings';

// BOOK-7 (check-in and auto-release, COULD) and UX-2 on my-bookings' check-in region (docs/design/screens/my-bookings:
// ready, busy, released). The app's clock is the design now, Mon 23/11/2026 10:00 London; the browser is en-US in New
// York (UX-1). api-contract C8.6.1.1: check-in is open from 15 min before a booking's start to 15 min after it, both
// inclusive, for an owner's (the for user's or the booker's) Confirmed room booking (not a car, not a block). The
// check-in is `POST /api/bookings/{id}/check-in` with no body (C8.6 names none; it is not a C11 route, so no
// Idempotency-Key). The signed words: ready and busy draw "Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in
// yet. If you don’t check in within 15 min of the start, the booking is released." with "Check in to Focus Pod 1"
// (busy: "Checking in…", disabled, aria-busy); released draws "Thames · Fri 20/11/2026 · 10:15–12:15. Released 10:30:
// not checked in within 15 min of the start." and the released card's "Released 10:30: not checked in.".
describe('MyBookings · F8 check-in (BOOK-7)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<MyBookings>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<MyBookings>>;

  /** Opens My bookings as `who`; `pastPage` is the query parameter the past list's pager sets (page 1 unless given). */
  async function open(who: (typeof users)[keyof typeof users], pastPage?: number) {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      imports: [MyBookings],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    TestBed.inject(SessionStore).set(sessionOf(who));
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(MyBookings);
    if (pastPage !== undefined) fixture.componentRef.setInput('pastPage', pastPage);
    s = screenOf(fixture);
    await s.settle();
  }

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  const isRead = (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === '/api/bookings';
  const isUpcoming = (r: HttpRequest<unknown>) => isRead(r) && r.params.get('sort') !== '-start';
  const isPast = (r: HttpRequest<unknown>) => isRead(r) && r.params.get('sort') === '-start';
  const isCheckIn = (r: HttpRequest<unknown>) => r.method === 'POST' && /^\/api\/bookings\/[^/]+\/check-in$/.test(r.url);

  /** Answers every pending list read: the upcoming read with `upcoming`, the past read with `past`. */
  async function answer(upcoming: unknown[], past: unknown[] = []) {
    for (const r of backend.match(isUpcoming)) r.flush(page(upcoming));
    for (const r of backend.match(isPast)) r.flush(page(past));
    await s.settle();
  }

  const checkIn = () => s.region('check-in');
  const list = () => s.region('booking-list');
  const cards = () => [...(list()?.querySelectorAll('[data-comp^="booking-card"]') ?? [])];
  const cardOf = (title: string) => s.mustFind(cards().find((c) => words(c).includes(title)), `the booking card of ${title}`);
  const checkInButtons = () => s.buttons(s.host(), /^Check in to /);
  const checkInButton = (resource: string) => s.button(checkIn(), new RegExp(`^Check in to ${resource}$`));
  const checkIns = (): TestRequest[] => backend.match(isCheckIn);

  // --- who and when: the window, the owner, a room, Confirmed -------------------------------------------------------

  it('BOOK-7 · Sam’s Confirmed room booking 838 at 10:15 offers Check in to Focus Pod 1 at 10:00, 15 min before its start, with the signed line', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep]);

    const region = s.mustFind(checkIn(), 'the check-in region');
    expect(region.getAttribute('data-req')).toBe('BOOK-7');
    expect(checkInButton('Focus Pod 1')).toBeTruthy();
    expect(words(region)).toContain(
      'Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet. If you don’t check in within 15 min of the start, the booking is released.');
  });

  it('BOOK-7 · a room booking that started at 09:45 still offers check-in at 10:00, 15 min after its start', async () => {
    await open(users.sam);
    await answer([f8.oneToOneNow]);

    expect(checkInButton('Hampstead')).toBeTruthy();
    expect(words(checkIn())).toContain('Hampstead · Mon 23/11/2026 · 09:45–10:45. Not checked in yet.');
  });

  // F6/10: each row below would trigger the region but for one thing; 838 beside it shows the region is drawn, so the
  // row's own absence is the test.
  const offered = () => checkInButtons().map((b) => words(b));

  it('BOOK-7 · beside 838, a room booking starting at 10:30 (30 min ahead) is offered no check-in', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);

    expect(cards().length, 'booking cards').toBe(2);
    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
    expect(words(checkIn())).not.toContain('Hampstead');
  });

  it('BOOK-7 · beside 838, a room booking that started at 09:30 (30 min ago) is offered no check-in', async () => {
    await open(users.sam);
    await answer([f8.oneToOneTooLate, f8.interviewPrep]);

    expect(cards().length, 'booking cards').toBe(2);
    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
    expect(words(checkIn())).not.toContain('Hampstead');
  });

  it('BOOK-7 · beside 838, a car booking inside the window (Pool Car 1 from 09:45) is offered no check-in', async () => {
    await open(users.sam);
    await answer([f8.carNow, f8.interviewPrep]);

    expect(words(cardOf('Budget review'))).toContain('Pool Car 1');
    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
    expect(words(checkIn())).not.toContain('Pool Car 1');
  });

  it('BOOK-7 · beside 838, a Pending room booking inside the window is offered no check-in', async () => {
    await open(users.sam);
    await answer([f8.oneToOnePending, f8.interviewPrep]);

    expect(cards().length, 'booking cards').toBe(2);
    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
    expect(words(checkIn())).not.toContain('Hampstead');
  });

  it('BOOK-7 · beside 838, a cancelled room booking inside the window is offered no check-in', async () => {
    await open(users.sam);
    await answer([f8.oneToOneCancelled, f8.interviewPrep]);

    expect(cards().length, 'booking cards').toBe(2);
    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
    expect(words(checkIn())).not.toContain('Hampstead');
  });

  it('BOOK-7 · an admin’s list: Priya is offered check-in for her own Hampstead booking, not for Sam’s 838 (not hers)', async () => {
    await open(users.priya);
    await answer([f8.priyaNow, f8.interviewPrep]);

    expect(words(cardOf('Interview prep'))).toContain('Focus Pod 1');
    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Hampstead']);
    expect(words(checkIn())).not.toContain('Focus Pod 1');
  });

  it('BOOK-7 · beside 838, a booking already checked in (checkedInAt 09:45) is offered no check-in and says Checked in', async () => {
    await open(users.sam);
    await answer([f8.oneToOneCheckedIn, f8.interviewPrep]);

    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
    expect(words(s.host())).toContain('Checked in');
  });

  // David's ruling, 2026-11-22, "Data decides": the region shows for every qualifying row in every state, the signed
  // cancelled state included (Sam's past list on page 2, with 740 cancelled; his upcoming list still holds 838).
  it('BOOK-7 · data decides: on the cancelled state (past page 2, 740 cancelled) Sam’s 838 in Upcoming still offers Check in to Focus Pod 1', async () => {
    await open(users.sam, 2);
    const pastReads = backend.match(isPast);
    expect(pastReads.map((r) => r.request.params.get('page')), 'the past read asks for page 2').toStrictEqual(['2']);
    for (const r of pastReads) r.flush({ items: [f8.cancelledRetro], page: 2, pageSize: 5, totalCount: 6 });
    await answer([f8.interviewPrep]);

    expect(words(cardOf('Retrospective'))).toContain('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
    expect(words(checkIn())).toContain('Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet.');
  });

  // A guard (it holds before green too): with no booking to check in and none released, the region is not drawn.
  it('BOOK-7 · F6/10 · with only rows outside the window, a car, a Pending and a cancelled booking, no check-in region is drawn', async () => {
    await open(users.sam);
    await answer([f8.oneToOneTooLate, f8.carNow, f8.oneToOnePending, f8.oneToOneCancelled, f8.oneToOneTooEarly]);

    expect(cards().length, 'booking cards').toBe(5);
    expect(checkInButtons().length, 'Check in to … buttons').toBe(0);
    expect(checkIn(), 'the check-in region').toBeNull();
  });

  // --- the write (UX-2): one POST, busy, no optimistic change ------------------------------------------------------

  it('BOOK-7 · Check in to Focus Pod 1 sends exactly one POST /api/bookings/838/check-in, with no body and no Idempotency-Key', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep]);

    checkInButton('Focus Pod 1').click();
    await s.settle();

    const sent = checkIns();
    expect(sent.length, 'POST …/check-in requests').toBe(1);
    expect(sent[0].request.url).toBe(checkInUrl(f8.interviewPrep.id));
    expect(sent[0].request.body).toBeNull();
    expect(sent[0].request.headers.has('Idempotency-Key'), 'an Idempotency-Key header').toBe(false);
  });

  it('UX-2 · while the check-in is in flight its button reads Checking in…, is disabled and aria-busy, and the line still says Not checked in yet.', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep]);

    checkInButton('Focus Pod 1').click();
    await s.settle();

    const busy = [...(checkIn()?.querySelectorAll('button[aria-busy="true"]') ?? [])] as HTMLButtonElement[];
    expect(busy.length, 'aria-busy buttons in the check-in region').toBe(1);
    expect(words(busy[0])).toBe('Checking in…');
    expect(busy[0].disabled, 'the busy button is disabled').toBe(true);
    expect(words(checkIn())).toContain('Not checked in yet.');
    expect(words(checkIn())).not.toContain('Checked in');
  });

  it('UX-2 · F4/9 · with two bookings in the window, a click on Check in to Hampstead while Focus Pod 1’s is in flight sends nothing: both are disabled', async () => {
    await open(users.sam);
    await answer([f8.oneToOneNow, f8.interviewPrep]);
    expect(checkInButtons().length, 'Check in to … buttons before any click').toBe(2);

    checkInButton('Focus Pod 1').click();
    await s.settle();
    const hampstead = checkInButton('Hampstead');
    expect(hampstead.disabled, 'Check in to Hampstead while Focus Pod 1’s check-in is in flight').toBe(true);
    hampstead.click();
    await s.settle();

    const sent = checkIns();
    expect(sent.map((r) => r.request.url), 'POST …/check-in requests').toStrictEqual([checkInUrl(f8.interviewPrep.id)]);
    for (const button of [...(checkIn()?.querySelectorAll('button') ?? [])] as HTMLButtonElement[]) {
      expect(button.disabled, `the check-in region's button "${words(button)}" while one check-in is in flight`).toBe(true);
    }
  });

  it('UX-2 · a double click on Check in to Focus Pod 1 sends one POST', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep]);

    const button = checkInButton('Focus Pod 1');
    button.click();
    button.click();
    await s.settle();

    expect(checkIns().length, 'POST …/check-in requests').toBe(1);
  });

  it('BOOK-7 · after the API’s 200 (checkedInAt 10:00) the region says Checked in and offers no Check in to Focus Pod 1; the list keeps 838', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep]);

    checkInButton('Focus Pod 1').click();
    await s.settle();
    s.mustFind(checkIns()[0], 'the check-in POST').flush(f8.interviewPrepCheckedIn);
    await s.settle();
    // A fresh read after the write (web-architecture C5a) is answered with the booking as the API now holds it.
    await answer([f8.interviewPrepCheckedIn]);

    expect(s.buttons(s.host(), /^(Check in to Focus Pod 1|Checking in…)$/).length, 'Check in to Focus Pod 1 buttons').toBe(0);
    expect(words(s.host())).toContain('Checked in');
    expect(words(s.host())).not.toContain('Not checked in yet.');
    expect(words(cardOf('Interview prep'))).toContain('Focus Pod 1');
  });

  // --- refusals (C7, F3/11: show the error, keep the list) ---------------------------------------------------------

  /** Whether one line (a p or li) of the check-in region shows a 422's violation `detail`, word for word, with its rule
   * ID BOOK-7 (C2.8; web-architecture C7: "detail · RULE-ID"). */
  const oneLineWith = (detail: string) => [...(checkIn()?.querySelectorAll('p, li') ?? [])]
    .some((line) => words(line).includes(detail) && words(line).includes('BOOK-7'));

  it('BOOK-7 · a 409 BOOK-7 (already checked in) shows the API’s detail with BOOK-7 in the check-in region and keeps the list', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);

    checkInButton('Focus Pod 1').click();
    await s.settle();
    s.mustFind(checkIns()[0], 'the check-in POST').flush(PINNED.alreadyCheckedIn, { status: 409, statusText: 'Conflict' });
    await s.settle();
    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);

    const region = words(s.mustFind(checkIn(), 'the check-in region'));
    expect(region).toContain(PINNED.alreadyCheckedIn.title);
    expect(region).toContain(PINNED.alreadyCheckedIn.detail);
    expect(region).toContain('BOOK-7');
    expect(cards().length, 'booking cards').toBe(2);
    expect(words(list())).not.toContain('The bookings didn’t load.');
  });

  it('BOOK-7 · a 422 BOOK-7 (too late) shows the violation’s detail with BOOK-7 in the check-in region and keeps the list', async () => {
    await open(users.sam);
    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);

    checkInButton('Focus Pod 1').click();
    await s.settle();
    s.mustFind(checkIns()[0], 'the check-in POST').flush(PINNED.checkInClosed, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();
    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);

    const region = words(s.mustFind(checkIn(), 'the check-in region'));
    expect(oneLineWith(PINNED.checkInClosed.violations[0].detail), 'one line of the region shows the C2.8 detail with BOOK-7').toBe(true);
    expect(region).toContain('BOOK-7');
    expect(cards().length, 'booking cards').toBe(2);
    expect(words(list())).not.toContain('The bookings didn’t load.');
  });

  // --- auto-release: the released line and card (UX-1 times) --------------------------------------------------------

  it('BOOK-7 · UX-1 · Maya’s released 770 shows Released 10:30: not checked in within 15 min of the start. in the check-in region, in London time', async () => {
    await open(users.maya);
    await answer([], [f8.sprintPlanningReleased]);

    const region = s.mustFind(checkIn(), 'the check-in region');
    expect(words(region)).toContain('Thames · Fri 20/11/2026 · 10:15–12:15. Released 10:30: not checked in within 15 min of the start.');
    expect(words(region)).toContain('Released');
    expect(words(region)).not.toContain('05:30');
    expect(s.buttons(region, /^Check in to /).length, 'Check in to … buttons').toBe(0);
  });

  it('BOOK-7 · a released 770 is a released card in the past list (Released 10:30: not checked in. and the Released tag); a cancelled 740 stays Cancelled', async () => {
    await open(users.maya);
    await answer([], [f8.sprintPlanningReleased, f8.cancelledRetro]);

    const released = cardOf('Sprint planning');
    expect(released.getAttribute('data-comp')).toBe('booking-card · pattern · released');
    expect(words(released)).toContain('Released 10:30: not checked in.');
    expect(words(released.querySelector('.k-status-tag'))).toBe('Released');
    expect(words(released)).not.toContain('Cancelled');
    const cancelled = cardOf('Retrospective');
    expect(cancelled.getAttribute('data-comp')).toBe('booking-card · pattern · cancelled');
    expect(words(cancelled)).toContain('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
    expect(words(cancelled)).not.toContain('Released');
  });
});
