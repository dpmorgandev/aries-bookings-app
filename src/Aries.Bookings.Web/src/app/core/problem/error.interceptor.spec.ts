import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { SESSION_STORAGE_KEY, SessionStore } from '../auth/session.store';
import { errorInterceptor } from './error.interceptor';
import { ApiProblem } from './problem';

// web-architecture C7, testing C9.
const unauthenticated = { type: '/problems/unauthenticated', title: 'Sign in first', status: 401, ruleId: 'USER-2', traceId: '00-401' };

describe('errorInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(withInterceptors([errorInterceptor])), provideHttpClientTesting()],
    });
    TestBed.inject(SessionStore).set({
      accessToken: 'token-for-ben', expiresAt: '2026-11-24T17:00:00Z',
      user: { id: '00000000-0000-4000-8000-100000000007', name: 'Ben Carter', email: 'ben.carter@example.com', role: 'Member', isDriver: false, active: true },
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.useRealTimers());

  /** Every URL the router was asked to go to, whichever API the interceptor uses. */
  function recordNavigations(): () => string[] {
    const router = TestBed.inject(Router);
    const byUrl = vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    const byCommands = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    return () => [
      ...byUrl.mock.calls.map(([url]) => router.serializeUrl(typeof url === 'string' ? router.parseUrl(url) : url)),
      ...byCommands.mock.calls.map(([commands, extras]) => router.serializeUrl(router.createUrlTree(commands, extras))),
    ];
  }

  function call(): { problem?: ApiProblem } {
    const box: { problem?: ApiProblem } = {};
    http.get('/api/me').subscribe({ error: (e: ApiProblem) => (box.problem = e) });
    return box;
  }

  it('USER-2 · a 401 clears the session and the sessionStorage key, then goes to /sign-in', () => {
    const navigations = recordNavigations();
    call();

    backend.expectOne('/api/me').flush(unauthenticated, { status: 401, statusText: 'Unauthorized' });

    expect(TestBed.inject(SessionStore).isSignedIn()).toBe(false);
    expect(sessionStorage.getItem(SESSION_STORAGE_KEY)).toBeNull();
    expect(navigations().some((url) => url.startsWith('/sign-in'))).toBe(true);
  });

  it('USER-3 · a user deactivated mid-session is sent back to /sign-in on the next call', () => {
    const navigations = recordNavigations();
    const box = call();

    backend.expectOne('/api/me').flush(unauthenticated, { status: 401, statusText: 'Unauthorized' });

    expect(navigations().some((url) => url.startsWith('/sign-in'))).toBe(true);
    expect(box.problem?.status).toBe(401);
  });

  it('USER-3 · a 403 USER-3 reaches the caller as an ApiProblem with its detail, and keeps the session', () => {
    const box = call();

    backend.expectOne('/api/me').flush(
      { type: '/problems/user-3', title: 'Account deactivated', status: 403, ruleId: 'USER-3',
        detail: 'Your account is deactivated, so you cannot make changes.', traceId: '00-u3' },
      { status: 403, statusText: 'Forbidden' });

    expect(box.problem?.status).toBe(403);
    expect(box.problem?.ruleId).toBe('USER-3');
    expect(box.problem?.detail).toBe('Your account is deactivated, so you cannot make changes.');
    expect(box.problem?.violations).toEqual([]);
    expect(TestBed.inject(SessionStore).isSignedIn()).toBe(true);
  });

  it('USER-1 · a 409 reaches the caller as an ApiProblem, not an HttpErrorResponse', () => {
    const box = call();

    backend.expectOne('/api/me').flush(
      { type: '/problems/user-1', title: 'Email already used', status: 409, ruleId: 'USER-1',
        detail: 'maya.chen@example.com is already used by another user. Enter a different email.', traceId: '00-u1' },
      { status: 409, statusText: 'Conflict' });

    expect(box.problem?.status).toBe(409);
    expect(box.problem?.ruleId).toBe('USER-1');
    expect(box.problem?.alternatives).toEqual([]);
  });
});
