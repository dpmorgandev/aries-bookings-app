import { HttpClient, HttpContext, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { IDEMPOTENCY_KEY, idempotencyInterceptor } from './idempotency.interceptor';

// web-architecture C5a, api-contract C11.1, testing C9. Ids are seed rows (Hampstead, Ben Carter).
const UUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
const hampstead = '00000000-0000-4000-8000-200000000004';
const ben = '00000000-0000-4000-8000-100000000007';
const proposal = '00000000-0000-4000-8000-700000000201';

describe('idempotencyInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  const withKey = (key: string) => ({ context: new HttpContext().set(IDEMPOTENCY_KEY, key) });

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([idempotencyInterceptor])), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  const header = (method: string, url: string) =>
    backend.expectOne((r) => r.method === method && r.url === url).request.headers.get('Idempotency-Key');

  it('API-5 · POST /api/users carries the action key as Idempotency-Key', () => {
    http.post('/api/users', {}, withKey('6f1c1e0a-2b1d-4c55-9a7e-1d2f3a4b5c6d')).subscribe({ error: () => undefined });

    expect(header('POST', '/api/users')).toBe('6f1c1e0a-2b1d-4c55-9a7e-1d2f3a4b5c6d');
  });

  it('API-5 · POST /api/resources carries the action key as Idempotency-Key', () => {
    http.post('/api/resources', {}, withKey('0b7e6a43-5a8f-4f0e-8d1c-2e3f4a5b6c7d')).subscribe({ error: () => undefined });

    expect(header('POST', '/api/resources')).toBe('0b7e6a43-5a8f-4f0e-8d1c-2e3f4a5b6c7d');
  });

  it('API-5 · the other three create calls of C11.1 carry it too', () => {
    http.post('/api/bookings', {}, withKey('key-bookings')).subscribe({ error: () => undefined });
    http.post(`/api/resources/${hampstead}/blocks`, {}, withKey('key-blocks')).subscribe({ error: () => undefined });
    http.post(`/api/assistant/proposals/${proposal}/confirmation`, {}, withKey('key-confirm')).subscribe({ error: () => undefined });

    expect(header('POST', '/api/bookings')).toBe('key-bookings');
    expect(header('POST', `/api/resources/${hampstead}/blocks`)).toBe('key-blocks');
    expect(header('POST', `/api/assistant/proposals/${proposal}/confirmation`)).toBe('key-confirm');
  });

  it('API-5 · a create call with no key on its context still gets a fresh UUID', () => {
    http.post('/api/users', {}).subscribe({ error: () => undefined });

    expect(header('POST', '/api/users')).toMatch(UUID);
  });

  it('API-5 · no header on a GET of a create route', () => {
    http.get('/api/users').subscribe({ error: () => undefined });
    http.get('/api/resources').subscribe({ error: () => undefined });

    expect(header('GET', '/api/users')).toBeNull();
    expect(header('GET', '/api/resources')).toBeNull();
  });

  it('API-5 · no header on the POSTs that are not creates, even with a key on the context', () => {
    http.post(`/api/users/${ben}/deactivation`, { reason: 'Left the company' }, withKey('k1')).subscribe({ error: () => undefined });
    http.post(`/api/resources/${hampstead}/retirement`, { reason: 'Floor L3 closing for refurbishment' }, withKey('k2')).subscribe({ error: () => undefined });
    http.post('/api/sessions', {}, withKey('k3')).subscribe({ error: () => undefined });
    http.post('/api/demo-sessions', {}, withKey('k4')).subscribe({ error: () => undefined });

    expect(header('POST', `/api/users/${ben}/deactivation`)).toBeNull();
    expect(header('POST', `/api/resources/${hampstead}/retirement`)).toBeNull();
    expect(header('POST', '/api/sessions')).toBeNull();
    expect(header('POST', '/api/demo-sessions')).toBeNull();
  });

  it('API-5 · no header on a PUT', () => {
    http.put(`/api/resources/${hampstead}`, {}, withKey('k5')).subscribe({ error: () => undefined });

    expect(header('PUT', `/api/resources/${hampstead}`)).toBeNull();
  });
});
