import { HttpClient, HttpContext, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { IDEMPOTENCY_KEY } from './idempotency.interceptor';
import { WriteAction, writeAction } from './write-action';

// web-architecture C5a, testing C9. The body is variant user-201 (Grace Owusu).
const UUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
const grace = { name: 'Grace Owusu', email: 'grace.owusu@example.com', role: 'Member', isDriver: false };
const created = { id: '0193b2c3-0000-7000-8000-000000000301', ...grace, active: true };

describe('writeAction', () => {
  let backend: HttpTestingController;
  let keys: string[];
  let action: WriteAction<unknown>;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    backend = TestBed.inject(HttpTestingController);
    const http = TestBed.inject(HttpClient);
    keys = [];
    action = TestBed.runInInjectionContext(() => writeAction((key) => {
      keys.push(key);
      return http.post('/api/users', grace, { context: new HttpContext().set(IDEMPOTENCY_KEY, key) });
    }));
  });

  const posts = () => backend.match((r) => r.method === 'POST' && r.url === '/api/users');
  const quietly = { error: () => undefined };

  it('UX-2 · busy is false before run', () => {
    expect(action.busy()).toBe(false);
  });

  it('UX-2 · busy is true while the call is in flight', () => {
    action.run().subscribe(quietly);

    expect(action.busy()).toBe(true);
  });

  it('UX-2 · busy goes back to false after a 201', () => {
    action.run().subscribe(quietly);

    posts()[0].flush(created, { status: 201, statusText: 'Created' });

    expect(action.busy()).toBe(false);
  });

  it('UX-2 · busy goes back to false after an error', () => {
    action.run().subscribe(quietly);

    posts()[0].flush({ status: 409, ruleId: 'USER-1', title: 'Email already used' }, { status: 409, statusText: 'Conflict' });

    expect(action.busy()).toBe(false);
  });

  it('UX-2 · run sends the call even when nobody subscribes, as a template click does', () => {
    action.run();

    expect(posts().length).toBe(1);
  });

  it('UX-2 · a second run while busy sends no second request', () => {
    action.run().subscribe(quietly);
    action.run().subscribe(quietly);
    action.run();

    expect(posts().length).toBe(1);
    expect(keys.length).toBe(1);
  });

  it('UX-2 · run hands the subscriber the server response', () => {
    let result: unknown;
    action.run().subscribe({ next: (r) => (result = r), error: () => undefined });

    posts()[0].flush(created, { status: 201, statusText: 'Created' });

    expect(result).toEqual(created);
  });

  it('API-5 · the key passed to the call is a UUID', () => {
    action.run().subscribe(quietly);

    expect(keys[0]).toMatch(UUID);
    expect(posts()[0].request.context.get(IDEMPOTENCY_KEY)).toBe(keys[0]);
  });

  it('API-5 · the key is reused after a network failure (status 0)', () => {
    action.run().subscribe(quietly);
    posts()[0].error(new ProgressEvent('error'), { status: 0, statusText: 'Unknown Error' });

    action.run().subscribe(quietly);

    expect(keys.length).toBe(2);
    expect(keys[1]).toBe(keys[0]);
  });

  it('API-5 · the key is reused after a 503', () => {
    action.run().subscribe(quietly);
    posts()[0].flush({ status: 503, title: 'Service unavailable' }, { status: 503, statusText: 'Service Unavailable' });

    action.run().subscribe(quietly);

    expect(keys[1]).toBe(keys[0]);
  });

  it('API-5 · the key is reused after a 502 and after a 504', () => {
    action.run().subscribe(quietly);
    posts()[0].flush('bad gateway', { status: 502, statusText: 'Bad Gateway' });
    action.run().subscribe(quietly);
    posts()[0].flush('gateway timeout', { status: 504, statusText: 'Gateway Timeout' });
    action.run().subscribe(quietly);

    expect(new Set(keys).size).toBe(1);
    expect(keys.length).toBe(3);
  });

  it('API-5 · a new key after a 201', () => {
    action.run().subscribe(quietly);
    posts()[0].flush(created, { status: 201, statusText: 'Created' });

    action.run().subscribe(quietly);

    expect(keys[1]).toMatch(UUID);
    expect(keys[1]).not.toBe(keys[0]);
  });

  it('API-5 · a new key after a 422, so a corrected form is a new action', () => {
    action.run().subscribe(quietly);
    posts()[0].flush({ status: 422, ruleId: 'RES-1', title: 'Not valid', violations: [] }, { status: 422, statusText: 'Unprocessable Entity' });

    action.run().subscribe(quietly);

    expect(keys[1]).not.toBe(keys[0]);
  });

  it('UX-2 · there is no automatic retry: a 503 is sent once', () => {
    action.run().subscribe(quietly);
    posts()[0].flush({ status: 503, title: 'Service unavailable' }, { status: 503, statusText: 'Service Unavailable' });

    expect(posts().length).toBe(0);
    expect(keys.length).toBe(1);
  });
});
