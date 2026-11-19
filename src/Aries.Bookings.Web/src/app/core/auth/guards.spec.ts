import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot, GuardResult, MaybeAsync, Router, RouterStateSnapshot, UrlTree, provideRouter,
} from '@angular/router';
import { firstValueFrom, isObservable } from 'rxjs';
import { authGuard } from './auth.guard';
import { roleGuard } from './role.guard';
import { Session, SessionStore } from './session.store';

// web-architecture C5, testing C9. Seed users: Priya Shah (Admin), Sam Okafor (Member).
const priya: Session = {
  accessToken: 'token-for-priya', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
};
const sam: Session = {
  accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
};

const at = (url: string) => ({ url }) as RouterStateSnapshot;
const route = {} as ActivatedRouteSnapshot;

async function settle(result: MaybeAsync<GuardResult>): Promise<GuardResult> {
  return isObservable(result) ? firstValueFrom(result) : await result;
}

describe('route guards', () => {
  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  afterEach(() => vi.useRealTimers());

  const run = (guard: typeof authGuard, url: string) => TestBed.runInInjectionContext(() => settle(guard(route, at(url))));

  it('USER-2 · authGuard sends a visitor with no session to /sign-in with the returnUrl', async () => {
    const result = await run(authGuard, '/admin/users');

    expect(result).toBeInstanceOf(UrlTree);
    expect(TestBed.inject(Router).serializeUrl(result as UrlTree)).toBe('/sign-in?returnUrl=%2Fadmin%2Fusers');
  });

  it('USER-2 · authGuard lets a signed-in user through', async () => {
    TestBed.inject(SessionStore).set(sam);

    expect(await run(authGuard, '/admin/users')).toBe(true);
  });

  it('USER-2 · authGuard treats an expired session as no session', async () => {
    TestBed.inject(SessionStore).set({ ...sam, expiresAt: '2026-11-24T08:00:00Z' });

    const result = await run(authGuard, '/admin/resources');

    expect(result).toBeInstanceOf(UrlTree);
    expect(TestBed.inject(Router).serializeUrl(result as UrlTree)).toBe('/sign-in?returnUrl=%2Fadmin%2Fresources');
  });

  it('USER-2 · roleGuard(Admin) turns a Member away from an admin route', async () => {
    TestBed.inject(SessionStore).set(sam);

    const result = await run(roleGuard('Admin'), '/admin/users');

    expect(result).not.toBe(true);
    expect(result).toBeInstanceOf(UrlTree);
    const target = TestBed.inject(Router).serializeUrl(result as UrlTree);
    expect(target.startsWith('/admin')).toBe(false);
    expect(target.startsWith('/sign-in')).toBe(false);
  });

  it('USER-2 · roleGuard(Admin) lets an Admin through', async () => {
    TestBed.inject(SessionStore).set(priya);

    expect(await run(roleGuard('Admin'), '/admin/users')).toBe(true);
  });
});
