import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { appConfig } from './app.config';
import { Session, SessionStore } from './core/auth/session.store';

// web-architecture C5 (USER-2) through the app's own providers and routes; the not-found screen
// (docs/design/screens/not-found) names the path in its message region. Users are seed.json's.
const priya: Session = {
  accessToken: 'token-for-priya', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
};
const sam: Session = {
  accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
};
/** An id shaped like the seed's resource ids that no seed resource has. */
const unknownResource = '00000000-0000-4000-8000-2000000000ff';

const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();

describe('app routes', () => {
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    harness = await RouterTestingHarness.create();
  });

  afterEach(() => vi.useRealTimers());

  const message = () => harness.routeNativeElement?.querySelector('[data-region="message"]') ?? null;

  it('USER-2 · an unknown route shows the not-found message naming the path', async () => {
    TestBed.inject(SessionStore).set(sam);

    await harness.navigateByUrl('/rooms');

    expect(words(message())).toContain('/rooms');
  });

  it('USER-2 · a visitor with no session who opens /admin/users lands on sign-in with the returnUrl', async () => {
    await harness.navigateByUrl('/admin/users');

    expect(TestBed.inject(Router).url).toBe('/sign-in?returnUrl=%2Fadmin%2Fusers');
  });

  // `/` is the address a visitor types first. It must reach authGuard like every other route (web-architecture C5),
  // never the unguarded `**`, which would show a signed-out visitor "There is no page at /".
  it('USER-2 · a visitor with no session who opens / lands on sign-in with a returnUrl, not the not-found message', async () => {
    await harness.navigateByUrl('/');

    expect(TestBed.inject(Router).url, 'the router URL after opening /').toBe('/sign-in?returnUrl=%2Ffind');
    expect(words(message()), 'the not-found message').not.toContain('There is no page at');
  });

  it('USER-2 · a signed-in Member who opens / lands on /find', async () => {
    TestBed.inject(SessionStore).set(sam);

    await harness.navigateByUrl('/');

    expect(TestBed.inject(Router).url, 'the router URL after opening / signed in').toBe('/find');
  });

  it('USER-2 · a Member who opens /admin/users is turned away with a message naming the path', async () => {
    TestBed.inject(SessionStore).set(sam);

    await harness.navigateByUrl('/admin/users');

    expect(TestBed.inject(Router).url.startsWith('/admin/users')).toBe(false);
    expect(words(harness.routeNativeElement)).toContain('/admin/users');
  });

  it('USER-2 · a Member who opens /admin/resources is turned away too', async () => {
    TestBed.inject(SessionStore).set(sam);

    await harness.navigateByUrl('/admin/resources');

    expect(words(harness.routeNativeElement)).toContain('/admin/resources');
    expect(harness.routeNativeElement?.querySelector('[data-region="resource-table"]')).toBeNull();
  });

  it('USER-2 · an Admin reaches /admin/users', async () => {
    TestBed.inject(SessionStore).set(priya);

    await harness.navigateByUrl('/admin/users');

    expect(TestBed.inject(Router).url).toBe('/admin/users');
    expect(harness.routeNativeElement?.querySelector('[data-region="user-table"]')).not.toBeNull();
  });

  it('USER-2 · an unknown resource id shows the not-found message', async () => {
    TestBed.inject(SessionStore).set(priya);

    await harness.navigateByUrl(`/admin/resources/${unknownResource}`);
    const backend = TestBed.inject(HttpTestingController);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${unknownResource}`)) {
      read.flush({ type: '/problems/not-found', title: 'Not found', status: 404, detail: 'No resource has that id.', traceId: '00-404' },
        { status: 404, statusText: 'Not Found' });
    }
    await harness.fixture.whenStable();
    harness.detectChanges();

    expect(message()).not.toBeNull();
    expect(harness.routeNativeElement?.querySelector('[data-region="resource-form"] input')).toBeNull();
  });
});
