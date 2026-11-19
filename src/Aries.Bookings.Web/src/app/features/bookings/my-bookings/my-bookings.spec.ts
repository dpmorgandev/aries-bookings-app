import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { bookings, page, serverError } from '../../../../testing/f4-bookings';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { MyBookings } from './my-bookings';

// BOOK-6 (and BOOK-4's history), UX-1, UX-2 on the my-bookings screen (docs/design/screens/my-bookings). "Now" is the
// design now, Mon 23/11/2026 10:00 London; the rows are seed.json's Sam Okafor's. The list reads api-contract C8.6
// `GET /api/bookings` with C1.4's office dates: upcoming from today soonest first, past up to yesterday newest first
// (as the red Api.Tests read them). The browser is en-US in New York (UX-1).
describe('MyBookings', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<MyBookings>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<MyBookings>>;

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
    TestBed.configureTestingModule({
      imports: [MyBookings],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(MyBookings);
    s = screenOf(fixture);
    await s.settle();
  });

  afterEach(() => vi.useRealTimers());

  const list = () => s.region('booking-list');
  const isRead = (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === '/api/bookings';
  const reads = () => backend.match(isRead);
  const isUpcoming = (r: HttpRequest<unknown>) => isRead(r) && r.params.get('sort') !== '-start';
  const isPast = (r: HttpRequest<unknown>) => isRead(r) && r.params.get('sort') === '-start';
  const cards = () => [...(list()?.querySelectorAll('[data-comp^="booking-card"]') ?? [])];
  const cardOf = (title: string) => s.mustFind(cards().find((c) => words(c).includes(title)), `the booking card of ${title}`);

  async function answer(upcoming: unknown[], past: unknown[]) {
    for (const r of backend.match(isUpcoming)) r.flush(page(upcoming));
    for (const r of backend.match(isPast)) r.flush(page(past));
    await s.settle();
  }

  it('BOOK-6 · reads the upcoming bookings from today’s London date, soonest first', () => {
    const upcoming = backend.match((r) => isRead(r) && r.params.get('from') === '2026-11-23');

    expect(upcoming.length, 'GET /api/bookings?from=2026-11-23 requests').toBe(1);
    expect(upcoming[0].request.params.get('sort')).toBe('start');
  });

  it('BOOK-6 · reads the past bookings up to yesterday’s London date, newest first', () => {
    const past = backend.match((r) => isRead(r) && r.params.get('to') === '2026-11-22');

    expect(past.length, 'GET /api/bookings?to=2026-11-22 requests').toBe(1);
    expect(past[0].request.params.get('sort')).toBe('-start');
  });

  // Finding F4/2 (F4-2.1): HttpTestingController.match removes what it returns, so the reads checked here are the ones
  // flushed here; nothing drains them in between.
  it('UX-2 · the booking list is aria-busy while it loads, and not after', async () => {
    const upcoming = backend.match(isUpcoming);
    const past = backend.match(isPast);
    expect(upcoming.length, 'pending upcoming reads (GET /api/bookings?from=2026-11-23&sort=start)').toBe(1);
    expect(past.length, 'pending past reads (GET /api/bookings?to=2026-11-22&sort=-start)').toBe(1);
    expect(list()?.getAttribute('aria-busy')).toBe('true');

    upcoming[0].flush(page([bookings.interviewPrep]));
    past[0].flush(page([bookings.kewInterview]));
    await s.settle();

    expect(list()?.getAttribute('aria-busy')).not.toBe('true');
    expect(cards().length, 'booking cards').toBe(2);
    expect(words(cardOf('Interview prep'))).toContain('Focus Pod 1');
    expect(words(cardOf('Kew'))).toContain('Interview');
  });

  it('BOOK-6 · shows each upcoming and past booking the API returned, with its resource and dd/mm/yyyy London times', async () => {
    await answer([bookings.interviewPrep, bookings.oneToOne], [bookings.kewInterview]);

    expect(cards().length, 'booking cards').toBe(3);
    const prep = words(cardOf('Interview prep'));
    expect(prep).toContain('Focus Pod 1');
    expect(prep).toContain('23/11/2026');
    expect(prep).toContain('10:15–11:15');
    const past = words(cardOf('Kew'));
    expect(past).toContain('Interview');
    expect(past).toContain('20/11/2026');
    expect(past).toContain('17:30–18:30');
  });

  it('BOOK-6 · the upcoming list comes before the past list', async () => {
    await answer([bookings.oneToOne], [bookings.kewInterview]);

    const [first, second] = cards();
    expect(words(first)).toContain('Hampstead');
    expect(words(second)).toContain('Kew');
  });

  it('BOOK-4 · a cancelled booking stays in the history, with Cancelled, when, by whom and why', async () => {
    await answer([], [bookings.cancelledRetro]);

    const retro = words(cardOf('Retrospective'));
    expect(retro).toContain('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
  });

  it('BOOK-6 · each booking links to its own page, /bookings/{id}', async () => {
    await answer([bookings.interviewPrep], []);

    const link = s.mustFind(s.links(cardOf('Interview prep'), /^Focus Pod 1$/)[0], 'the Focus Pod 1 link');
    expect(new URL(link.getAttribute('href') ?? '', 'http://localhost/').pathname).toBe(`/bookings/${bookings.interviewPrep.id}`);
  });

  it('BOOK-6 · with no bookings at all the list says No bookings yet.', async () => {
    await answer([], []);

    expect(words(list()?.querySelector('[data-comp^="empty-state"]'))).toContain('No bookings yet.');
  });

  // F3/11: a failed read is shown as failed, with its trace ID, never as an empty list.
  it('BOOK-6 · a failed read shows The bookings didn’t load. with the trace ID, never No bookings yet.', async () => {
    for (const r of reads()) r.flush(serverError('00-f4-my-500'), { status: 500, statusText: 'Server Error' });
    await s.settle();

    const alert = s.mustFind(list()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('The bookings didn’t load.');
    expect(words(alert)).toContain('Trace ID 00-f4-my-500');
    expect(s.button(alert, /^Load my bookings again$/)).toBeTruthy();
    expect(words(list())).not.toContain('No bookings yet.');
  });
});
