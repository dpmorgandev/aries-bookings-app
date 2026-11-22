import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { page } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { f8 } from '../../../../testing/f8-check-in';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { SessionStore } from '../../../core/auth/session.store';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { MyBookings } from './my-bookings';

// bug3 item 11 (BOOK-7, BOOK-6): my-bookings' check-in region speaks only of the caller's own room bookings
// (api-contract C8.6.1.1: "Owner" is the booking's forUser or its booker). An admin's list (GET /api/bookings answers
// an Admin every user's rows, C8.6) holds other people's released bookings; the region must not list them. The released
// booking is seed 770, Maya Chen's Sprint planning on Thames, Fri 20/11/2026 10:15–12:15, released at 10:30 (f8); the
// admin is Priya Shah, whose own Hampstead booking from 09:45 is inside its check-in window at the design now, Mon
// 23/11/2026 10:00 London. The browser is en-US in New York (UX-1).
//
// Only the owner check is tested. "Released recently" has no bound in the signed my-bookings screen or in api-contract
// C8.6.1, and the signed released state itself draws a release three days before the design now (20/11 at a 23/11
// now), so no age limit is pinned here (named in the red receipt's notes).
describe('MyBookings · bug3 · the check-in region lists the caller’s own bookings only (BOOK-7)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<MyBookings>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<MyBookings>>;

  async function open(who: (typeof users)[keyof typeof users]) {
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

  async function answer(upcoming: unknown[], past: unknown[] = []) {
    for (const r of backend.match(isUpcoming)) r.flush(page(upcoming));
    for (const r of backend.match(isPast)) r.flush(page(past));
    await s.settle();
  }

  const checkIn = () => s.region('check-in');
  const list = () => s.region('booking-list');

  it('BOOK-7 · an admin’s list: Maya’s released 770 is not Priya’s, so with nothing of hers to check in no check-in region is drawn', async () => {
    await open(users.priya);
    await answer([], [f8.sprintPlanningReleased]);

    expect(words(list()), 'the past list still shows 770').toContain('Sprint planning');
    expect(checkIn(), 'the check-in region').toBeNull();
  });

  it('BOOK-7 · an admin’s list: the check-in region offers Priya’s own Hampstead and says nothing of Maya’s released Thames 770', async () => {
    await open(users.priya);
    await answer([f8.priyaNow], [f8.sprintPlanningReleased]);

    const region = s.mustFind(checkIn(), 'the check-in region');
    expect(s.buttons(region, /^Check in to /).map((b) => words(b))).toStrictEqual(['Check in to Hampstead']);
    expect(words(region)).not.toContain('Thames');
    expect(words(region)).not.toContain('Released');
  });
});
