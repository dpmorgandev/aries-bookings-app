import { HttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { appConfig } from './app.config';
import { UsersService } from './core/api/users.service';
import { SessionStore } from './core/auth/session.store';
import { SessionCache } from './core/cache/session-cache';
import { ApiProblem } from './core/problem/problem';

// The app's own HTTP chain (app.config.ts): each interceptor is unit-tested beside its file; these prove they are
// wired in. Users are seed.json's; the new user is variant user-201.
const grace = { name: 'Grace Owusu', email: 'grace.owusu@example.com', role: 'Member' as const, isDriver: false };

describe('appConfig HTTP chain', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  const quietly = { error: () => undefined };

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.useRealTimers());

  it('AUDIT-1 · every /api call from the app says X-Client: web, so the audit records the UI channel', () => {
    http.get('/api/me').subscribe(quietly);
    http.post('/api/users', grace).subscribe(quietly);

    expect(backend.expectOne((r) => r.method === 'GET' && r.url === '/api/me').request.headers.get('X-Client')).toBe('web');
    expect(backend.expectOne((r) => r.method === 'POST' && r.url === '/api/users').request.headers.get('X-Client')).toBe('web');
  });

  it('USER-2 · the app adds the bearer token to /api calls', () => {
    TestBed.inject(SessionStore).set({
      accessToken: 'token-for-priya', expiresAt: '2026-11-24T17:00:00Z',
      user: { id: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
    });

    http.get('/api/me').subscribe(quietly);

    expect(backend.expectOne('/api/me').request.headers.get('Authorization')).toBe('Bearer token-for-priya');
  });

  it('API-5 · the app puts Idempotency-Key on POST /api/users', () => {
    TestBed.inject(UsersService).create(grace, '5e4d3c2b-1a09-4f8e-9d7c-6b5a4f3e2d1c').subscribe(quietly);

    expect(backend.expectOne((r) => r.method === 'POST' && r.url === '/api/users').request.headers.get('Idempotency-Key'))
      .toBe('5e4d3c2b-1a09-4f8e-9d7c-6b5a4f3e2d1c');
  });

  it('UX-3 · the app clears the session cache after a 2xx write', () => {
    const clear = vi.spyOn(TestBed.inject(SessionCache), 'clear').mockImplementation(() => undefined);
    http.post('/api/users', grace).subscribe(quietly);

    backend.expectOne((r) => r.method === 'POST' && r.url === '/api/users').flush({}, { status: 201, statusText: 'Created' });

    expect(clear).toHaveBeenCalled();
  });

  it('USER-1 · the app hands a refusal to the screen as an ApiProblem', () => {
    let problem: ApiProblem | undefined;
    http.post('/api/users', grace).subscribe({ error: (e: ApiProblem) => (problem = e) });

    backend.expectOne((r) => r.method === 'POST' && r.url === '/api/users').flush(
      { type: '/problems/user-1', title: 'Email already used', status: 409, ruleId: 'USER-1',
        detail: 'grace.owusu@example.com is already used by another user. Enter a different email.', traceId: '00-u1' },
      { status: 409, statusText: 'Conflict' });

    expect(problem?.ruleId).toBe('USER-1');
    expect(problem?.violations).toEqual([]);
  });
});
