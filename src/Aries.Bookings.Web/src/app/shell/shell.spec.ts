import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { Router } from '@angular/router';
import { of } from 'rxjs';
import { App } from '../app';
import { appConfig } from '../app.config';
import { SESSION_STORAGE_KEY, Session, SessionStore } from '../core/auth/session.store';
import { SessionCache } from '../core/cache/session-cache';
import { Shell } from './shell';

// The app-shell (design-system C7, C10; web-architecture C3, C5, C6), drawn by the app around every signed-in screen,
// as the signed `app-shell` snippets in docs/design/screens/_preamble.md have it: a skip link to the one main
// (`main-member` / `main-admin`), one header with a nav named Primary for the session's role (aria-current="page" on
// the current screen's link only), "<name> · <role>", and Sign out. The app is rendered whole, with its own providers
// and routes, so the shell is checked where it sits. Users are seed.json's demo accounts; the browser clock is pinned to
// TestClock.Now (2026-11-24T09:00:00Z), inside both sessions.
const sam: Session = {
  accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
};
const priya: Session = {
  accessToken: 'token-for-priya', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
};
/** Sam's Retrospective in the seed (bookings, row 740): a booking page, a screen that is not in the nav. */
const samsRetrospective = '00000000-0000-4000-8000-400000000740';

// The signed snippets' links, in order (app-shell/member.html, app-shell/admin.html).
const MEMBER_LINKS = [
  ['Find', '/find'], ['My bookings', '/bookings'], ['Activity', '/activity'],
];
const ADMIN_LINKS = [
  ['Find', '/find'], ['My bookings', '/bookings'], ['All bookings', '/admin/bookings'], ['Resources', '/admin/resources'],
  ['Users', '/admin/users'], ['Utilisation', '/admin/utilisation'], ['Activity', '/activity'],
];

const FOCUSABLE = 'a[href], button:not([disabled]), input:not([type="hidden"]):not([disabled]), select:not([disabled]), textarea:not([disabled]), summary, [tabindex]';
const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();

describe('Shell', () => {
  let fixture: ComponentFixture<App>;

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    fixture = TestBed.createComponent(App);
    await settle();
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  async function open(url: string, as?: Session) {
    if (as) TestBed.inject(SessionStore).set(as);
    await TestBed.inject(Router).navigateByUrl(url);
    await settle();
  }

  const root = () => fixture.nativeElement as HTMLElement;
  const shell = () => fixture.debugElement.query(By.directive(Shell));
  const mains = () => [...root().querySelectorAll('main')];
  const skipLink = () => [...root().querySelectorAll('a')].find((a) => words(a) === 'Skip to main content') ?? null;
  /** The page's own header: a `header` outside the main (a page-header inside the main is not a banner). */
  const banners = () => [...root().querySelectorAll('header')].filter((h) => h.closest('main') === null);
  const primaryNav = () => root().querySelector<HTMLElement>('nav[aria-label="Primary"]');
  const navLinks = () => [...(primaryNav()?.querySelectorAll('a') ?? [])];
  const signOut = () => [...(banners()[0]?.querySelectorAll('button') ?? [])].find((b) => words(b) === 'Sign out') ?? null;
  const focusables = () => [...root().querySelectorAll<HTMLElement>(FOCUSABLE)].filter((el) => el.getAttribute('tabindex') !== '-1');

  it('A11Y-1 · the first focusable element on a signed-in screen is the "Skip to main content" link, and it targets the main', async () => {
    await open('/bookings', sam);

    const first = focusables()[0];
    expect(words(first), 'the first focusable element').toBe('Skip to main content');
    expect(mains().length, 'main landmarks').toBe(1);
    expect(first?.getAttribute('href'), 'the skip link’s target').toBe(`#${mains()[0]?.id}`);
  });

  it('A11Y-1 · a member’s skip link goes to #main-member, a main that takes focus by script (tabindex -1)', async () => {
    await open('/bookings', sam);

    expect(skipLink()?.getAttribute('href')).toBe('#main-member');
    const main = root().querySelector('#main-member');
    expect(main?.tagName, 'the element #main-member').toBe('MAIN');
    expect(main?.getAttribute('tabindex')).toBe('-1');
  });

  it('A11Y-1 · an admin’s skip link goes to #main-admin, a main that takes focus by script (tabindex -1)', async () => {
    await open('/admin/resources', priya);

    expect(skipLink()?.getAttribute('href')).toBe('#main-admin');
    const main = root().querySelector('#main-admin');
    expect(main?.tagName, 'the element #main-admin').toBe('MAIN');
    expect(main?.getAttribute('tabindex')).toBe('-1');
  });

  it('A11Y-1 · there is exactly one main, the shell’s, and every data-region of the screen is inside it', async () => {
    await open('/bookings', sam);

    expect(mains().length, 'main landmarks').toBe(1);
    const main = mains()[0];
    expect(shell()?.nativeElement.contains(main), 'the main is the shell’s').toBe(true);
    const regions = [...root().querySelectorAll('[data-region]')];
    expect(regions.map((r) => r.getAttribute('data-region')), 'the screen’s regions').toEqual(expect.arrayContaining(['page-header', 'booking-list']));
    expect(regions.filter((r) => !main?.contains(r)).map((r) => r.getAttribute('data-region')), 'regions outside the main').toEqual([]);
  });

  it('A11Y-1 · there is one header outside the main, and it holds the nav named Primary', async () => {
    await open('/bookings', sam);

    expect(banners().length, 'headers outside the main').toBe(1);
    expect(root().querySelectorAll('nav[aria-label="Primary"]').length, 'navs named Primary').toBe(1);
    expect(banners()[0]?.contains(primaryNav()), 'the Primary nav is in the header').toBe(true);
  });

  it('USER-2 · a member’s Primary nav links are exactly Find, My bookings, Activity, in that order', async () => {
    await open('/bookings', sam);

    expect(navLinks().map((a) => [words(a), a.getAttribute('href')])).toEqual(MEMBER_LINKS);
  });

  it('USER-2 · an admin’s Primary nav links are exactly Find, My bookings, All bookings, Resources, Users, Utilisation, Activity, in that order', async () => {
    await open('/admin/resources', priya);

    expect(navLinks().map((a) => [words(a), a.getAttribute('href')])).toEqual(ADMIN_LINKS);
  });

  it('USER-2 · on /bookings only My bookings carries aria-current="page"', async () => {
    await open('/bookings', sam);

    expect(navLinks().map((a) => [words(a), a.getAttribute('aria-current')])).toEqual([
      ['Find', null], ['My bookings', 'page'], ['Activity', null],
    ]);
  });

  it('USER-2 · on /admin/resources only Resources carries aria-current="page"', async () => {
    await open('/admin/resources', priya);

    expect(navLinks().filter((a) => a.getAttribute('aria-current') === 'page').map(words)).toEqual(['Resources']);
    expect(navLinks().filter((a) => a.hasAttribute('aria-current')).length, 'links with any aria-current').toBe(1);
  });

  it('USER-2 · on /find only Find carries aria-current="page"; on a booking’s page, not in the nav, no link does', async () => {
    await open('/find', sam);
    expect(navLinks().filter((a) => a.getAttribute('aria-current') === 'page').map(words), 'current on /find').toEqual(['Find']);

    await open(`/bookings/${samsRetrospective}`);
    expect(navLinks().length, 'the nav is still drawn on the booking page').toBe(3);
    expect(navLinks().filter((a) => a.hasAttribute('aria-current')).map(words), 'current on /bookings/<id>').toEqual([]);
  });

  it('USER-2 · the header names the signed-in user and role: "Sam Okafor · Member"', async () => {
    await open('/bookings', sam);

    const header = banners()[0];
    expect(header, 'the header').toBeTruthy();
    expect([...(header?.querySelectorAll('*') ?? [])].some((el) => words(el) === 'Sam Okafor · Member'), words(header)).toBe(true);
  });

  it('USER-2 · the header names the signed-in user and role: "Priya Shah · Admin"', async () => {
    await open('/admin/resources', priya);

    const header = banners()[0];
    expect(header, 'the header').toBeTruthy();
    expect([...(header?.querySelectorAll('*') ?? [])].some((el) => words(el) === 'Priya Shah · Admin'), words(header)).toBe(true);
  });

  it('USER-2 · Sign out clears the session store, sessionStorage (aries.session) and the session cache, then goes to /sign-in with no shell', async () => {
    await open('/bookings', sam);
    const cache = TestBed.inject(SessionCache);
    cache.get('me', () => of(sam.user)).subscribe();
    expect(sessionStorage.getItem(SESSION_STORAGE_KEY), 'the stored session before sign-out').not.toBeNull();

    const button = signOut();
    expect(button, 'a Sign out button in the header').toBeTruthy();
    button?.click();
    await settle();

    const store = TestBed.inject(SessionStore);
    expect(store.isSignedIn(), 'signed in after Sign out').toBe(false);
    expect(store.accessToken(), 'the access token after Sign out').toBeNull();
    expect(store.user(), 'the user after Sign out').toBeNull();
    expect(sessionStorage.getItem(SESSION_STORAGE_KEY), 'sessionStorage aries.session after Sign out').toBeNull();
    const reload = vi.fn(() => of(priya.user));
    cache.get('me', reload).subscribe();
    expect(reload, 'the cached `me` is gone: the next read loads again').toHaveBeenCalledTimes(1);
    expect(TestBed.inject(Router).url).toBe('/sign-in');
    expect(shell(), 'the shell on /sign-in').toBeNull();
    expect(skipLink(), 'the skip link on /sign-in').toBeNull();
  });

  it('USER-2 · the shell drawn on /find goes when the user opens /kit: no skip link, no Primary nav, no Sign out', async () => {
    await open('/find', sam);
    expect(shell(), 'the shell on /find').not.toBeNull();
    expect(skipLink(), 'the skip link on /find').not.toBeNull();

    await open('/kit');

    expect(TestBed.inject(Router).url).toBe('/kit');
    expect(shell(), 'the shell on /kit').toBeNull();
    expect(skipLink(), 'the skip link on /kit').toBeNull();
    expect(primaryNav(), 'the Primary nav on /kit').toBeNull();
    expect(signOut(), 'Sign out on /kit').toBeNull();
  });

  it('USER-2 · the shell drawn on /find goes when the user opens /sign-in: no skip link, no Primary nav, no Sign out', async () => {
    await open('/find', sam);
    expect(shell(), 'the shell on /find').not.toBeNull();
    expect(primaryNav(), 'the Primary nav on /find').not.toBeNull();

    await open('/sign-in');

    expect(TestBed.inject(Router).url).toBe('/sign-in');
    expect(shell(), 'the shell on /sign-in').toBeNull();
    expect(skipLink(), 'the skip link on /sign-in').toBeNull();
    expect(primaryNav(), 'the Primary nav on /sign-in').toBeNull();
    expect(signOut(), 'Sign out on /sign-in').toBeNull();
  });

  // --- F7: the Assistant opener and the assistant-panel host (design-system C7; web-architecture C8; AGENT-1, 4, 6) ---
  // The signed assistant states draw the opener in the header's tools, before the user's name: a button "Assistant"
  // with aria-expanded. The panel is an `aside` outside the main, closed until the opener is pressed.

  const assistantOpener = () => [...(banners()[0]?.querySelectorAll('button') ?? [])].find((b) => words(b) === 'Assistant') ?? null;
  const assistantPanel = () => root().querySelector('aside');

  it('AGENT-1 · the header’s Assistant button sits before the user’s name, closed (aria-expanded="false"), with no panel drawn', async () => {
    await open('/find', sam);

    const button = assistantOpener();
    expect(button, 'an Assistant button in the header').toBeTruthy();
    expect(button?.getAttribute('aria-expanded')).toBe('false');
    const who = [...(banners()[0]?.querySelectorAll('*') ?? [])].find((el) => words(el) === 'Sam Okafor · Member');
    expect(who && button ? button.compareDocumentPosition(who) & Node.DOCUMENT_POSITION_FOLLOWING : 0, 'the name after the button').toBeTruthy();
    expect(assistantPanel(), 'the panel before it is opened').toBeNull();
  });

  it('AGENT-1 · pressing Assistant opens the panel, an aside outside the main, with aria-expanded="true"; Close the assistant closes it', async () => {
    await open('/find', sam);

    assistantOpener()?.click();
    await settle();
    expect(assistantOpener()?.getAttribute('aria-expanded'), 'aria-expanded when open').toBe('true');
    const aside = assistantPanel();
    expect(aside, 'the panel').toBeTruthy();
    expect(mains()[0]?.contains(aside), 'the panel inside the main').toBe(false);

    const close = [...(aside?.querySelectorAll('button') ?? [])].find((b) => b.getAttribute('aria-label') === 'Close the assistant');
    expect(close, 'a Close the assistant button').toBeTruthy();
    close?.click();
    await settle();
    expect(assistantPanel(), 'the panel after Close').toBeNull();
    expect(assistantOpener()?.getAttribute('aria-expanded'), 'aria-expanded when closed').toBe('false');
  });

  it('AGENT-4 · the open panel stays open when the screen under it changes', async () => {
    await open('/find', sam);
    assistantOpener()?.click();
    await settle();
    expect(assistantPanel(), 'the panel on /find').toBeTruthy();

    await open('/bookings');

    expect(assistantPanel(), 'the panel on /bookings').toBeTruthy();
    expect(assistantOpener()?.getAttribute('aria-expanded')).toBe('true');
  });

  it('AGENT-6 · once signed in the shell asks GET /api/assistant/status, once, before the panel is opened', async () => {
    const backend = TestBed.inject(HttpTestingController);
    await open('/find', sam);
    await open('/bookings');

    const asked = backend.match((r) => r.method === 'GET' && r.url === '/api/assistant/status');
    expect(asked.length, 'GET /api/assistant/status requests').toBe(1);
    asked.forEach((r) => r.flush({ enabled: false, model: 'gpt-6-luna', reason: 'NoKey' }));
  });
});
