import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { bookings, serverError } from '../../../../testing/f4-bookings';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { BookingDetail } from './booking';

// bug3 item 11 (BOOK-6): the booking page moved from one booking to another (its `:id` input changes, as a link from
// one booking page to another or the assistant's openBooking does). The signed loading and error states
// (docs/design/screens/booking/screen.json) draw page-header and booking-detail only, with the title "Booking": no
// change-form, cancel, calendar-invite or history-link. So while the next booking loads the previous one's regions and
// card are gone, and a failed read shows only the error. The first booking is seed 820 (Board Room, Thu 03/12/2026
// 10:00–12:00, Board meeting); the next is seed 828 (Thames, Wed 25/11/2026 15:00–17:00, Ben Carter's Supplier
// meeting). The 404 body is the read's own (title Not found); the 500 is C2.7's generic one. The browser is en-US in
// New York (UX-1).
const board = bookings.boardMeeting;
const ben = bookings.thamesSupplier;
const ACTION_REGIONS = ['change-form', 'cancel', 'calendar-invite', 'history-link'] as const;

describe('BookingDetail · bug3 · from one booking to the next (BOOK-6)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<BookingDetail>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<BookingDetail>>;

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });
  afterEach(() => vi.useRealTimers());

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

  async function answerRead(id: string, body: object, status = 200) {
    for (const read of backend.match(readOf(id))) read.flush(body, { status, statusText: status === 200 ? 'OK' : 'Refused' });
    await s.settle();
  }

  /** Board Room 820 open and answered, every region of its ready state drawn; then the page moves to `next`. */
  async function fromBoardMeetingTo(next: string) {
    await open(board.id);
    await answerRead(board.id, board);
    for (const id of ACTION_REGIONS) expect(s.region(id), `${id} on 820 before the move`).not.toBeNull();
    fixture.componentRef.setInput('id', next);
    await s.settle();
  }

  const detail = () => s.region('booking-detail');
  const title = () => words(s.region('page-header')?.querySelector('h1'));
  const drawn = () => ACTION_REGIONS.filter((id) => s.region(id) !== null);

  it('BOOK-6 · while 828 loads after 820, 820’s change, cancel, invite and history regions and its card are gone; the title is Booking', async () => {
    await fromBoardMeetingTo(ben.id);

    expect(drawn(), 'regions of the booking left behind, while the next one loads').toStrictEqual([]);
    expect(detail()?.querySelector('[data-comp^="booking-card"]') ?? null, 'a booking card while 828 loads').toBeNull();
    expect(words(detail()), 'the booking detail while 828 loads').not.toContain('Board Room');
    expect(detail()?.getAttribute('aria-busy')).toBe('true');
    expect(title(), 'the page title while 828 loads').toBe('Booking');
  });

  it('BOOK-6 · once 828 answers the page shows 828 alone: its own card and regions, nothing of 820', async () => {
    await fromBoardMeetingTo(ben.id);
    await answerRead(ben.id, ben);

    const card = s.mustFind(detail()?.querySelector('[data-comp^="booking-card"]'), 'the booking card');
    expect(words(card)).toContain('Thames');
    expect(words(card)).toContain('15:00–17:00');
    expect(words(card)).not.toContain('Board Room');
    expect(title()).toBe('Thames');
    expect(s.region('history-link')?.querySelector('a')?.getAttribute('href')).toBe(`/activity?entityId=${ben.id}`);
  });

  it('BOOK-6 · 820, then a booking that answers 404: only the error shows, with no region or card of 820 and the title Booking', async () => {
    await fromBoardMeetingTo(ben.id);
    await answerRead(ben.id, { title: 'Not found', status: 404, traceId: '00-bug3-404' }, 404);

    expect(words(detail()?.querySelector('.k-inline-alert__title'))).toBe('Not found');
    expect(drawn(), 'regions of the booking left behind, after the 404').toStrictEqual([]);
    expect(detail()?.querySelector('[data-comp^="booking-card"]') ?? null, 'a booking card after the 404').toBeNull();
    expect(title(), 'the page title after the 404').toBe('Booking');
  });

  it('BOOK-6 · 820, then a booking whose read fails with a 500: only The booking didn’t load. shows, with no region of 820 and the title Booking', async () => {
    await fromBoardMeetingTo(ben.id);
    await answerRead(ben.id, serverError('00-bug3-booking-500'), 500);

    expect(words(detail()?.querySelector('.k-inline-alert__title'))).toBe('The booking didn’t load.');
    expect(drawn(), 'regions of the booking left behind, after the 500').toStrictEqual([]);
    expect(title(), 'the page title after the 500').toBe('Booking');
  });
});
