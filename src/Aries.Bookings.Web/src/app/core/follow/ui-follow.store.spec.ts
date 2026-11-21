import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { sessionOf, users } from '../../../testing/f5-constraints';
import { DESIGN_NOW, SAMS_HAMPSTEAD, answerTurn, kewHighlight, memberOwnTurn, searchAction } from '../../../testing/f7-assistant';
import { appConfig } from '../../app.config';
import type { UiAction } from '../api/assistant.service';
import { SessionStore } from '../auth/session.store';
import { UiFollowStore } from './ui-follow.store';

// testing C9 `core/follow/ui-follow.store.spec.ts`, web-architecture C8, assistant C7 (AGENT-4, AGENT-5, AUDIT-3):
// each `uiActions` type, applied in order, through the app's own providers and routes; an unknown type is ignored. The
// actions are the server's, exactly as the red API tests read them: `navigate` routes come from the server's
// UiRoutes (`/search`, `/activity`, `/utilisation`), so the app must open the screen each one names with the query as
// sent. Which screen opened is read from the shell's outlet (the element the route renders), not from a URL spelling,
// so a redirect and an alias read the same. Users are seed.json's; the clock is the design now.
const actions = (...list: object[]) => list as unknown as UiAction[];

describe('UiFollowStore', () => {
  let harness: RouterTestingHarness;
  let store: UiFollowStore;
  let router: Router;

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(DESIGN_NOW));
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    harness = await RouterTestingHarness.create();
    store = TestBed.inject(UiFollowStore);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  async function signedInAt(who: (typeof users)[keyof typeof users], url: string) {
    TestBed.inject(SessionStore).set(sessionOf(who));
    await harness.navigateByUrl(url);
  }

  async function apply(list: UiAction[]) {
    store.apply(list);
    await harness.fixture.whenStable();
    harness.detectChanges();
  }

  /** The screen the route rendered inside the shell, by its element. */
  const shown = (tag: string) => harness.routeNativeElement?.querySelector(tag) ?? null;
  const query = () => router.parseUrl(router.url).queryParams;

  it('AGENT-4 · navigate to /search opens the find screen with the search the assistant ran as its query', async () => {
    await signedInAt(users.sam, '/bookings');

    await apply(actions(searchAction));

    expect(shown('app-find'), `the find screen after navigate /search (at ${router.url})`).not.toBeNull();
    expect(query()).toStrictEqual({
      type: 'Room', start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', attendees: '6', features: 'Screen',
    });
  });

  it('AUDIT-3 · navigate to /activity opens the activity page with the filters the assistant used, and none it left null', async () => {
    await signedInAt(users.sam, '/find');

    await apply(actions(...memberOwnTurn.uiActions));

    expect(shown('app-activity'), `the activity page after navigate /activity (at ${router.url})`).not.toBeNull();
    expect(query()).toStrictEqual({ action: 'booking.cancelled', from: '2026-11-16', to: '2026-11-22' });
  });

  it('AGENT-5 · navigate to /utilisation opens the admin utilisation page for the period and type the assistant used', async () => {
    await signedInAt(users.priya, '/find');

    await apply(actions(...answerTurn.uiActions));

    expect(shown('app-admin-utilisation'), `the utilisation page after navigate /utilisation (at ${router.url})`).not.toBeNull();
    expect(query()).toStrictEqual({ from: '2026-10-26', to: '2026-11-22', type: 'Room' });
  });

  it('AGENT-4 · highlightSlot sets the highlight to that resource, slot and proposal', async () => {
    await signedInAt(users.sam, '/find');

    await apply(actions(kewHighlight));

    expect(store.highlight()).toStrictEqual({
      resourceId: kewHighlight.resourceId, start: kewHighlight.start, end: kewHighlight.end, proposalId: kewHighlight.proposalId,
    });
  });

  it('AGENT-4 · openBooking opens that booking’s page, which opens its card', async () => {
    await signedInAt(users.sam, '/find');

    await apply(actions({ type: 'openBooking', bookingId: SAMS_HAMPSTEAD }));

    expect(router.url).toBe(`/bookings/${SAMS_HAMPSTEAD}`);
    expect(shown('app-booking'), 'the booking page').not.toBeNull();
  });

  it('AGENT-4 · the actions apply in the order given: highlightSlot, then navigate to /search, both take effect', async () => {
    await signedInAt(users.sam, '/bookings');

    await apply(actions(kewHighlight, searchAction));

    expect(store.highlight()?.proposalId, 'the highlight').toBe(kewHighlight.proposalId);
    expect(shown('app-find'), `the find screen (at ${router.url})`).not.toBeNull();
  });

  it('AGENT-4 · in order: openBooking then navigate to /activity ends on the activity page', async () => {
    await signedInAt(users.sam, '/find');

    await apply(actions({ type: 'openBooking', bookingId: SAMS_HAMPSTEAD }, ...memberOwnTurn.uiActions));

    expect(shown('app-activity'), `the last action’s page (at ${router.url})`).not.toBeNull();
  });

  it('AGENT-4 · an unknown action type is ignored and logged to the console; the known ones around it still apply', async () => {
    await signedInAt(users.sam, '/bookings');
    const logged = [vi.spyOn(console, 'log'), vi.spyOn(console, 'info'), vi.spyOn(console, 'warn'), vi.spyOn(console, 'error')];
    logged.forEach((spy) => spy.mockImplementation(() => undefined));

    await apply(actions({ type: 'openDialog', dialog: 'users' }, kewHighlight));

    expect(router.url, 'the page after an unknown action').toBe('/bookings');
    expect(store.highlight()?.proposalId, 'the highlight after it').toBe(kewHighlight.proposalId);
    const lines = logged.flatMap((spy) => spy.mock.calls.map((call) => call.map(String).join(' ')));
    expect(lines.some((line) => line.includes('openDialog')), `console lines: ${JSON.stringify(lines)}`).toBe(true);
    logged.forEach((spy) => spy.mockRestore());
  });
});
