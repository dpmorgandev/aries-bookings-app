import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ids, people } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { f8, inviteUrl } from '../../../../testing/f8-check-in';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { authInterceptor } from '../../../core/auth/auth.interceptor';
import { SessionStore } from '../../../core/auth/session.store';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { BookingDetail } from './booking';

// BOOK-8 (calendar invite, mocked) and BOOK-7's released state on the booking screen (docs/design/screens/booking:
// calendar-invite is signed in ready only; released draws page-header, booking-detail and history-link). The invite is
// api-contract C8.6.2's `GET /api/bookings/{id}/calendar-invite` (Owner/Admin, `text/calendar`, a Block 404). The
// signed link reads "Download the calendar invite (.ics)" and carries `download`. The route needs the bearer token
// (C8.6: Owner/Admin), which the app sends only on its own HTTP client's requests (web-architecture C6), so a click
// fetches the invite through that client and the browser's own navigation to the href is prevented. Seed rows: 820
// (Board Room, for Jordan Lee, booked by Priya Shah), read as Priya; 770 (Thames, Maya Chen's Sprint planning, released
// 20/11/2026 10:30), read as Maya. The browser is en-US in New York (UX-1).

/** A C9 Booking of kind Block on Kew by Priya Shah, Thu 26/11/2026 09:00–13:00 (seed-shaped id, no seed row). */
const kewBlock = {
  id: '00000000-0000-4000-8000-4000000f8808', kind: 'Block', status: 'Active',
  resource: { id: ids.kew, name: 'Kew', type: 'Room', seats: 6, plate: null },
  start: '2026-11-26T09:00:00Z', end: '2026-11-26T13:00:00Z', attendees: null, title: null, catering: null,
  bookedFor: null, bookedBy: people.priya,
  cancelledAt: null, cancelledBy: null, cancelReason: null, createdAt: '2026-11-23T10:00:00Z', checkedInAt: null, releasedAt: null,
};

const INVITE_WORDS = 'Download the calendar invite (.ics)';

describe('BookingDetail · F8 calendar invite (BOOK-8) and released (BOOK-7)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<BookingDetail>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<BookingDetail>>;

  const readOf = (id: string) => (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === `/api/bookings/${id}`;

  async function show(body: { id: string }) {
    fixture.componentRef.setInput('id', body.id);
    await s.settle();
    for (const read of backend.match(readOf(body.id))) read.flush(body);
    await s.settle();
  }

  async function openAs(who: (typeof users)[keyof typeof users], body: { id: string }) {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      imports: [BookingDetail],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([authInterceptor, idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    TestBed.inject(SessionStore).set(sessionOf(who));
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(BookingDetail);
    s = screenOf(fixture);
    await show(body);
  }

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  const invite = () => s.region('calendar-invite');
  const inviteLinks = () => s.links(s.host(), /^Download the calendar invite \(\.ics\)$/);
  const inviteLink = () => s.mustFind(inviteLinks()[0], `the link ${INVITE_WORDS}`);
  const inviteReads = () => backend.match((r) => r.method === 'GET' && r.url === inviteUrl(f8.boardMeeting.id));

  it('BOOK-8 · 820’s calendar-invite region has the link Download the calendar invite (.ics) to GET /api/bookings/820/calendar-invite, with download', async () => {
    await openAs(users.priya, f8.boardMeeting);

    const region = s.mustFind(invite(), 'the calendar-invite region');
    expect(region.getAttribute('data-req')).toBe('BOOK-8');
    const link = inviteLink();
    expect(region.contains(link), 'the link is inside the calendar-invite region').toBe(true);
    expect(link.getAttribute('href')).toBe(inviteUrl(f8.boardMeeting.id));
    expect(link.hasAttribute('download'), 'the link has a download attribute').toBe(true);
    expect(link.getAttribute('data-comp')).toBe('link · primitive · default');
  });

  it('BOOK-8 · a click on the invite link fetches GET /api/bookings/820/calendar-invite once through the app’s client, with the bearer token, and does not navigate', async () => {
    await openAs(users.priya, f8.boardMeeting);

    const click = new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 });
    const navigated = inviteLink().dispatchEvent(click);
    await s.settle();

    expect(navigated, 'the browser’s own navigation to the href (it would carry no token) is prevented').toBe(false);
    const reads = inviteReads();
    expect(reads.length, `GET ${inviteUrl(f8.boardMeeting.id)} requests`).toBe(1);
    expect(reads[0].request.headers.get('Authorization')).toBe(`Bearer ${sessionOf(users.priya).accessToken}`);
  });

  it('BOOK-8 · moving from 820 to a Block (Kew, 26/11/2026 09:00–13:00) takes the invite link away: a block has no invitee (C8.6.2: 404)', async () => {
    await openAs(users.priya, f8.boardMeeting);
    expect(inviteLinks().length, 'invite links on 820').toBe(1);

    await show(kewBlock);

    expect(words(s.region('booking-detail'))).toContain('Kew');
    expect(inviteLinks().length, 'invite links on the block').toBe(0);
    expect(invite(), 'the calendar-invite region on the block').toBeNull();
  });

  it('BOOK-8 · moving from 820 to its cancelled read takes the invite link away (signed cancelled state: no calendar-invite)', async () => {
    await openAs(users.priya, f8.boardMeeting);
    expect(inviteLinks().length, 'invite links on 820').toBe(1);

    await show(f8.boardMeetingCancelled);

    expect(words(s.region('booking-detail'))).toContain('Cancelled');
    expect(inviteLinks().length, 'invite links on the cancelled 820').toBe(0);
    expect(invite(), 'the calendar-invite region on the cancelled 820').toBeNull();
  });

  it('BOOK-7 · Maya’s released 770 reads Released 10:30: not checked in. with the Released tag, never Cancelled, in London time', async () => {
    await openAs(users.maya, f8.sprintPlanningReleased);

    const card = s.mustFind(s.region('booking-detail')?.querySelector('[data-comp^="booking-card"]'), 'the booking card');
    expect(card.getAttribute('data-comp')).toBe('booking-card · pattern · released');
    expect(words(card)).toContain('Released 10:30: not checked in.');
    expect(words(card.querySelector('.k-status-tag'))).toBe('Released');
    expect(words(card)).not.toContain('Cancelled');
    expect(words(card)).not.toContain('05:30');
  });

  it('BOOK-7 · F6/10 · a released booking (770) draws no change form, no cancel and no invite link; its history link stays', async () => {
    await openAs(users.maya, f8.sprintPlanningReleased);

    expect(s.region('booking-detail'), 'the booking-detail region').toBeTruthy();
    expect(s.region('change-form'), 'the change-form region').toBeNull();
    expect(s.region('cancel'), 'the cancel region').toBeNull();
    expect(invite(), 'the calendar-invite region').toBeNull();
    expect(inviteLinks().length, 'invite links').toBe(0);
    expect(s.region('history-link'), 'the history-link region').toBeTruthy();
  });
});
