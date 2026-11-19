import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { cacheInterceptor } from '../cache/cache.interceptor';
import { SessionStore } from '../auth/session.store';
import { AuthService } from './auth.service';

// api-contract C8.1, web-architecture C5a and C6, testing C9. Seed demo users: Sam Okafor (Member), Priya Shah (Admin).
const sam = { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member' as const, isDriver: true, active: true };
const samSession = { accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z', user: sam };

describe('AuthService', () => {
  let auth: AuthService;
  let backend: HttpTestingController;
  const quietly = { error: () => undefined };

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(withInterceptors([cacheInterceptor])), provideHttpClientTesting()],
    });
    auth = TestBed.inject(AuthService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.useRealTimers());

  const meCalls = () => backend.match((r) => r.method === 'GET' && r.url === '/api/me');

  it('USER-2 · signInAs posts only the userId to /api/demo-sessions, never a password', () => {
    auth.signInAs(sam.id).subscribe(quietly);

    const req = backend.expectOne((r) => r.method === 'POST' && r.url === '/api/demo-sessions');
    expect(req.request.body).toEqual({ userId: sam.id });
  });

  it('USER-2 · a demo sign-in puts the returned session in the session store', () => {
    auth.signInAs(sam.id).subscribe(quietly);

    backend.expectOne('/api/demo-sessions').flush(samSession, { status: 201, statusText: 'Created' });

    const store = TestBed.inject(SessionStore);
    expect(store.accessToken()).toBe('token-for-sam');
    expect(store.user()?.role).toBe('Member');
  });

  it('USER-2 · demo accounts are fetched fresh every time', () => {
    auth.demoAccounts().subscribe(quietly);
    backend.expectOne('/api/demo-accounts').flush([{ userId: sam.id, name: 'Sam Okafor', role: 'Member' }]);
    auth.demoAccounts().subscribe(quietly);

    expect(backend.match('/api/demo-accounts').length).toBe(1);
  });

  it('UX-3 · the signed-in user is fetched once per session', () => {
    auth.me().subscribe(quietly);
    meCalls()[0].flush(sam);

    let second: unknown;
    auth.me().subscribe({ next: (u) => (second = u), error: () => undefined });

    expect(meCalls().length).toBe(0);
    expect(second).toEqual(sam);
  });

  it('UX-3 · a successful write clears the cached user, so the next me() asks the API again', () => {
    auth.me().subscribe(quietly);
    meCalls()[0].flush(sam);

    TestBed.inject(HttpClient).post('/api/users', {}).subscribe(quietly);
    backend.expectOne('/api/users').flush({}, { status: 201, statusText: 'Created' });
    auth.me().subscribe(quietly);

    expect(meCalls().length).toBe(1);
  });

  it('UX-3 · sign-out clears the cached user', () => {
    vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    auth.me().subscribe(quietly);
    meCalls()[0].flush(sam);

    auth.signOut();
    auth.me().subscribe(quietly);

    expect(meCalls().length).toBe(1);
  });

  it('USER-2 · sign-out clears the session store and sessionStorage', () => {
    vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    TestBed.inject(SessionStore).set(samSession);

    auth.signOut();

    expect(TestBed.inject(SessionStore).isSignedIn()).toBe(false);
    expect(sessionStorage.length).toBe(0);
  });
});
