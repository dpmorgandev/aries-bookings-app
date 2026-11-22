import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { ApiResource, newBooking, page, resources, serverError } from '../../../../testing/f4-bookings';
import { DESIGN_NOW, menu, rules as f5Rules, sessionOf, users } from '../../../../testing/f5-constraints';
import { allResources, ids as f6ids } from '../../../../testing/f6-utilisation';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { isGet } from '../../../../testing/requests';
import { asAnEnUsBrowserInNewYork, screenOf } from '../../../../testing/screen-harness';
import { SessionStore } from '../../../core/auth/session.store';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { Book } from './book';

// bug3 item 10 (UTIL-4; F6/10): the book screen's nudge region is signed in its nudge state only
// (docs/design/screens/book/screen.json: nudge → ["nudge"]). Every other state is reached here with data that would
// draw it: Sam Okafor's Board Room (12 seats) for 2 on Tue 24/11/2026 10:00–11:00, whose availability names Focus
// Pod 2 as the smaller alternative (as book.spec.ts's F6 block), or the same slot whose availability read failed (a
// 500), which today draws the nudge region's own error. States: busy (the POST in flight, the first one and one sent
// again after a 422), invalid (a shape error found before any request), violation (a 422), clash (a 409 BOOK-1) and
// success (the 201). The 422 is C2.8's BOOK-2 start-in-the-past row, the 409 C2.8's POST /api/bookings BOOK-1 row
// (pinned-problems.ts). The 422 and 409 after a nudge that loaded are book.spec.ts's F6-10.2 tests, not repeated.
describe('Book · bug3 · the nudge only in its signed state (UTIL-4)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<Book>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<Book>>;

  const boardRoom = resources.boardRoom;
  const focusPod2: ApiResource = { ...(allResources.find((r) => r.id === f6ids.focusPod2) as ApiResource), features: [] };
  const summaryOf = (r: ApiResource) => ({ id: r.id, name: r.name, type: r.type, seats: r.seats, plate: r.plate });
  const SLOT = { start: '2026-11-24T10:00:00Z', end: '2026-11-24T11:00:00Z' };
  const availableForTwo = [
    { resource: focusPod2, rules: [], smallerAlternative: null },
    { resource: resources.kew, rules: f5Rules.kew, smallerAlternative: summaryOf(focusPod2) },
    { resource: boardRoom, rules: f5Rules.boardRoom, smallerAlternative: summaryOf(focusPod2) },
  ];
  const boardRoomBooked = newBooking(boardRoom, SLOT.start, SLOT.end);

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(DESIGN_NOW));
    sessionStorage.clear();
  });
  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  async function open() {
    TestBed.configureTestingModule({
      imports: [Book],
      providers: [
        provideRouter([{ path: '**', children: [] }], withComponentInputBinding()),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    TestBed.inject(SessionStore).set(sessionOf(users.sam));
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Book);
    fixture.componentRef.setInput('resourceId', boardRoom.id);
    fixture.componentRef.setInput('start', SLOT.start);
    fixture.componentRef.setInput('end', SLOT.end);
    fixture.componentRef.setInput('attendees', '2');
    s = screenOf(fixture);
    await s.settle();
  }

  /** Answers the screen's reads; the availability one with Focus Pod 2 as the Board Room's smaller alternative, or a 500. */
  async function answerReads(nudgeRead: 'names Focus Pod 2' | 'fails') {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}`)) read.flush(boardRoom);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === '/api/resources')) read.flush(page([boardRoom, resources.thames, resources.kew]));
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}/rules`)) read.flush(f5Rules.boardRoom);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === '/api/catering-items')) read.flush(menu);
    for (const read of backend.match(isGet('/api/availability'))) {
      if (nudgeRead === 'fails') read.flush(serverError('00-bug3-nudge-500'), { status: 500, statusText: 'Server Error' });
      else read.flush(availableForTwo);
    }
    await s.settle();
  }

  const form = () => s.region('booking-form');
  const creates = (): TestRequest[] => backend.match((r) => r.method === 'POST' && r.url === '/api/bookings');
  const nudgeRegions = () => s.host().querySelectorAll('[data-region="nudge"]').length;

  /** Types the title and presses Book Board Room; returns the POSTs sent. */
  async function pressBook(): Promise<TestRequest[]> {
    s.type(s.control(form(), 'Title'), 'Team workshop');
    await s.settle();
    s.button(form(), /^(Book Board Room|Booking…)$/).click();
    await s.settle();
    return creates();
  }

  async function sendOneAndHold(): Promise<TestRequest> {
    const sent = await pressBook();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    return sent[0];
  }

  async function answer(request: TestRequest, body: object, status: number, statusText: string) {
    request.flush(body, { status, statusText });
    await s.settle();
  }

  // --- with the nudge loaded (the data that draws it) ---------------------------------------------------------------

  it('UTIL-4 · busy: while Book Board Room’s POST is in flight no nudge region is drawn', async () => {
    await open();
    await answerReads('names Focus Pod 2');
    expect(nudgeRegions(), 'the nudge region before the submit (the data draws it)').toBe(1);

    const pending = await sendOneAndHold();

    expect(nudgeRegions(), '[data-region="nudge"] elements while the POST is in flight').toBe(0);
    await answer(pending, boardRoomBooked, 201, 'Created');
  });

  it('UTIL-4 · busy again: after a 422, Book Board Room sent a second time draws no nudge region while that POST is in flight', async () => {
    await open();
    await answerReads('names Focus Pod 2');
    await answer(await sendOneAndHold(), PINNED.startInPast, 422, 'Unprocessable Entity');
    expect(nudgeRegions(), '[data-region="nudge"] elements after the 422').toBe(0);

    const again = await sendOneAndHold();

    expect(nudgeRegions(), '[data-region="nudge"] elements while the second POST is in flight').toBe(0);
    await answer(again, boardRoomBooked, 201, 'Created');
  });

  it('UTIL-4 · invalid: Book Board Room with People emptied sends nothing, shows the error summary and draws no nudge region', async () => {
    await open();
    await answerReads('names Focus Pod 2');
    s.type(s.control(form(), 'People'), '');
    await s.settle();

    const sent = await pressBook();

    expect(sent.length, 'POST /api/bookings requests for a shape error').toBe(0);
    expect(s.region('error-summary'), 'the error-summary region').not.toBeNull();
    expect(nudgeRegions(), '[data-region="nudge"] elements in the invalid state').toBe(0);
  });

  // A pin: the 201's success state already hides the nudge that loaded (book.ts isNudging reads `booked`). Kept beside
  // the failing rows so every signed state is covered with the data that would draw it (F6/10).
  it('UTIL-4 · success: after the 201 no nudge region is drawn beside the booking', async () => {
    await open();
    await answerReads('names Focus Pod 2');

    await answer(await sendOneAndHold(), boardRoomBooked, 201, 'Created');

    expect(s.region('success'), 'the success region').not.toBeNull();
    expect(nudgeRegions(), '[data-region="nudge"] elements after the 201').toBe(0);
  });

  // --- with the nudge's availability read failed -----------------------------------------------------------------

  it('UTIL-4 · a failed nudge read, then a 422: the violation list shows and no nudge region is drawn', async () => {
    await open();
    await answerReads('fails');

    await answer(await sendOneAndHold(), PINNED.startInPast, 422, 'Unprocessable Entity');

    expect(s.region('violation-list'), 'the violation-list region').not.toBeNull();
    expect(nudgeRegions(), '[data-region="nudge"] elements after the 422').toBe(0);
  });

  it('UTIL-4 · a failed nudge read, then a 409 BOOK-1: the clash panel shows and no nudge region is drawn', async () => {
    await open();
    await answerReads('fails');

    await answer(await sendOneAndHold(), PINNED.bookingClash, 409, 'Conflict');

    expect(s.region('clash-panel'), 'the clash-panel region').not.toBeNull();
    expect(nudgeRegions(), '[data-region="nudge"] elements after the 409').toBe(0);
  });

  it('UTIL-4 · a failed nudge read, then the 201: the success region shows and no nudge region is drawn', async () => {
    await open();
    await answerReads('fails');

    await answer(await sendOneAndHold(), boardRoomBooked, 201, 'Created');

    expect(s.region('success'), 'the success region').not.toBeNull();
    expect(nudgeRegions(), '[data-region="nudge"] elements after the 201').toBe(0);
  });

  it('UTIL-4 · a failed nudge read: while Book Board Room’s POST is in flight no nudge region is drawn', async () => {
    await open();
    await answerReads('fails');

    const pending = await sendOneAndHold();

    expect(nudgeRegions(), '[data-region="nudge"] elements while the POST is in flight').toBe(0);
    await answer(pending, boardRoomBooked, 201, 'Created');
  });

  it('UTIL-4 · a failed nudge read, then Book Board Room with People emptied: the error summary shows and no nudge region is drawn', async () => {
    await open();
    await answerReads('fails');
    s.type(s.control(form(), 'People'), '');
    await s.settle();

    const sent = await pressBook();

    expect(sent.length, 'POST /api/bookings requests for a shape error').toBe(0);
    expect(s.region('error-summary'), 'the error-summary region').not.toBeNull();
    expect(nudgeRegions(), '[data-region="nudge"] elements in the invalid state').toBe(0);
  });
});
