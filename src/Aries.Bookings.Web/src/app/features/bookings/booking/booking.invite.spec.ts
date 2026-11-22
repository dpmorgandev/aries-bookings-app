import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ids, people, serverError } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { f8, inviteUrl } from '../../../../testing/f8-check-in';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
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

    // 820 becomes cancelled the way the signed cancelled state does: Cancel booking, confirm, the server's 200 with the
    // cancelled booking, then any fresh read of it answered the same. (setInput('id') with 820's own id changes nothing.)
    s.button(s.region('cancel'), /^Cancel booking$/).click();
    await s.settle();
    const dialog = s.mustFind(s.region('cancel')?.querySelector('[data-comp^="confirm-dialog"]'), 'the confirm dialog');
    s.button(dialog, /^Cancel booking$/).click();
    await s.settle();
    const cancellations = backend.match((r) => r.method === 'POST' && r.url === `/api/bookings/${f8.boardMeeting.id}/cancellation`);
    s.mustFind(cancellations[0], 'the cancellation POST').flush(f8.boardMeetingCancelled);
    await s.settle();
    for (const read of backend.match(readOf(f8.boardMeeting.id))) read.flush(f8.boardMeetingCancelled);
    await s.settle();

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

  // --- David's ruling, 2026-11-22, "Data decides": the invite link shows on every loaded Booking page (ready, busy,
  // confirm, clash, success, pending, violation) and never for a Block, cancelled, released, loading, error or
  // forbidden. The states are reached as the signed pages draw them: 828 (Ben Carter's, read by the admin) for busy,
  // clash, success and violation; 820 for confirm; 821 (Aisha Rahman's, Pending) for pending. -------------------------

  const changeForm = () => s.region('change-form');
  const cancelRegion = () => s.region('cancel');
  const putsOf = (id: string) => backend.match((r) => r.method === 'PUT' && r.url === `/api/bookings/${id}`);

  /** The invite link of booking `id` is drawn, inside the calendar-invite region, to its C8.6.2 route. */
  function expectInviteFor(id: string, state: string) {
    const links = inviteLinks();
    expect(links.length, `invite links in ${state}`).toBe(1);
    expect(invite()?.contains(links[0] ?? null), `the ${state} invite link is inside the calendar-invite region`).toBe(true);
    expect(links[0]?.getAttribute('href'), `the ${state} invite link`).toBe(inviteUrl(id));
  }

  /** As the admin, 828 moved to Tue 24/11/2026 `start`–`end` with Save change pressed; the PUT is left in flight. */
  async function moveBen(start: string, end: string) {
    await openAs(users.priya, f8.thamesSupplier);
    s.type(s.control(changeForm(), 'Date'), '24/11/2026');
    s.type(s.control(changeForm(), 'Start'), start);
    s.type(s.control(changeForm(), 'End'), end);
    await s.settle();
    s.button(changeForm(), /^Save change$/).click();
    await s.settle();
  }

  it('BOOK-8 · data decides: busy (828’s Save change in flight) still shows the invite link', async () => {
    await moveBen('13:00', '14:00');
    expect(putsOf(f8.thamesSupplier.id).length, 'the PUT in flight').toBe(1);

    expectInviteFor(f8.thamesSupplier.id, 'busy');
  });

  it('BOOK-8 · data decides: confirm (820’s cancel dialog open) still shows the invite link', async () => {
    await openAs(users.priya, f8.boardMeeting);
    s.button(cancelRegion(), /^Cancel booking$/).click();
    await s.settle();
    expect(cancelRegion()?.querySelector('[data-comp^="confirm-dialog"]'), 'the confirm dialog').toBeTruthy();

    expectInviteFor(f8.boardMeeting.id, 'confirm');
  });

  it('BOOK-8 · data decides: clash (828’s PUT refused with 409 BOOK-1) still shows the invite link', async () => {
    await moveBen('14:00', '15:00');
    s.mustFind(putsOf(f8.thamesSupplier.id)[0], 'the PUT')
      .flush({ ...PINNED.bookingClash, instance: `/api/bookings/${f8.thamesSupplier.id}` }, { status: 409, statusText: 'Conflict' });
    await s.settle();
    expect(changeForm()?.querySelector('[data-comp^="clash-panel"]'), 'the clash panel').toBeTruthy();

    expectInviteFor(f8.thamesSupplier.id, 'clash');
  });

  it('BOOK-8 · data decides: success (828 moved, Booking changed) still shows the invite link', async () => {
    await moveBen('13:00', '14:00');
    s.mustFind(putsOf(f8.thamesSupplier.id)[0], 'the PUT').flush(f8.thamesSupplierMoved);
    await s.settle();
    for (const read of backend.match(readOf(f8.thamesSupplier.id))) read.flush(f8.thamesSupplierMoved);
    await s.settle();
    expect(words(s.region('booking-detail')?.querySelector('.k-inline-alert__title'))).toBe('Booking changed');

    expectInviteFor(f8.thamesSupplier.id, 'success');
  });

  it('BOOK-8 · data decides: violation (828’s PUT refused with 422 CON-1 and CON-4) still shows the invite link', async () => {
    await moveBen('16:00', '21:00');
    s.mustFind(putsOf(f8.thamesSupplier.id)[0], 'the PUT')
      .flush({ ...PINNED.twoRulesBroken, instance: `/api/bookings/${f8.thamesSupplier.id}` }, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();
    expect(words(changeForm())).toContain('CON-4');

    expectInviteFor(f8.thamesSupplier.id, 'violation');
  });

  it('BOOK-8 · data decides: pending (Aisha Rahman’s 821, Pending) shows the invite link', async () => {
    await openAs(users.aisha, f8.aishaPending);
    expect(words(s.region('booking-detail'))).toContain('Pending');

    expectInviteFor(f8.aishaPending.id, 'pending');
  });

  it('BOOK-8 · data decides: moving from 820 to another booking still loading takes the invite link away', async () => {
    await openAs(users.priya, f8.boardMeeting);
    expect(inviteLinks().length, 'invite links on 820').toBe(1);

    fixture.componentRef.setInput('id', f8.thamesSupplier.id);
    await s.settle();
    expect(backend.match(readOf(f8.thamesSupplier.id)).length, 'the read of 828 in flight').toBe(1);

    expect(inviteLinks().length, 'invite links while 828 loads').toBe(0);
    expect(invite(), 'the calendar-invite region while 828 loads').toBeNull();
  });

  it('BOOK-8 · data decides: moving from 820 to a booking whose read fails (500) shows no invite link', async () => {
    await openAs(users.priya, f8.boardMeeting);
    expect(inviteLinks().length, 'invite links on 820').toBe(1);

    fixture.componentRef.setInput('id', f8.thamesSupplier.id);
    await s.settle();
    for (const read of backend.match(readOf(f8.thamesSupplier.id))) read.flush(serverError('00-f8-invite-500'), { status: 500, statusText: 'Server Error' });
    await s.settle();

    expect(words(s.region('booking-detail'))).toContain('The booking didn’t load.');
    expect(inviteLinks().length, 'invite links after a failed read').toBe(0);
    expect(invite(), 'the calendar-invite region after a failed read').toBeNull();
  });

  it('BOOK-8 · data decides: moving from 820 to a booking that isn’t yours (403 BOOK-4) shows no invite link', async () => {
    await openAs(users.priya, f8.boardMeeting);
    expect(inviteLinks().length, 'invite links on 820').toBe(1);

    fixture.componentRef.setInput('id', f8.thamesSupplier.id);
    await s.settle();
    for (const read of backend.match(readOf(f8.thamesSupplier.id))) {
      read.flush({ ...PINNED.notYours, instance: `/api/bookings/${f8.thamesSupplier.id}` }, { status: 403, statusText: 'Forbidden' });
    }
    await s.settle();

    expect(words(s.region('booking-detail'))).toContain('This booking isn’t yours.');
    expect(inviteLinks().length, 'invite links on a forbidden booking').toBe(0);
    expect(invite(), 'the calendar-invite region on a forbidden booking').toBeNull();
  });
});
