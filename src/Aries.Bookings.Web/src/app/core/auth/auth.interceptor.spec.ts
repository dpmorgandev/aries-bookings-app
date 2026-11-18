import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { authInterceptor } from './auth.interceptor';
import { SessionStore } from './session.store';

// web-architecture C6, testing C9.
describe('authInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([authInterceptor])), provideHttpClientTesting()],
    });
    TestBed.inject(SessionStore).set({
      accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
      user: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.useRealTimers());

  it('USER-2 · adds the bearer token to a request under /api/', () => {
    http.get('/api/me').subscribe({ error: () => undefined });

    expect(backend.expectOne('/api/me').request.headers.get('Authorization')).toBe('Bearer token-for-sam');
  });

  it('USER-2 · sends no token to a URL outside /api/', () => {
    http.get('/health').subscribe({ error: () => undefined });
    http.get('https://example.com/api/me').subscribe({ error: () => undefined });

    expect(backend.expectOne('/health').request.headers.has('Authorization')).toBe(false);
    expect(backend.expectOne('https://example.com/api/me').request.headers.has('Authorization')).toBe(false);
  });

  it('USER-2 · sends no token when nobody is signed in', () => {
    TestBed.inject(SessionStore).clear();

    http.get('/api/demo-accounts').subscribe({ error: () => undefined });

    expect(backend.expectOne('/api/demo-accounts').request.headers.has('Authorization')).toBe(false);
  });
});
