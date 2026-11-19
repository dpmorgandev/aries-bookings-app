import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import type { MockInstance } from 'vitest';
import { cacheInterceptor } from './cache.interceptor';
import { SessionCache } from './session-cache';

// web-architecture C5a, testing C9. Bodies are variants user-201 and user-409, deactivate-ben.
const ben = '00000000-0000-4000-8000-100000000007';

describe('cacheInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  let clear: MockInstance<() => void>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([cacheInterceptor])), provideHttpClientTesting()],
    });
    clear = vi.spyOn(TestBed.inject(SessionCache), 'clear').mockImplementation(() => undefined);
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  const quietly = { error: () => undefined };

  it('UX-3 · a 201 to POST /api/users clears the cache', () => {
    http.post('/api/users', {}).subscribe(quietly);

    backend.expectOne('/api/users').flush({ name: 'Grace Owusu' }, { status: 201, statusText: 'Created' });

    expect(clear).toHaveBeenCalled();
  });

  it('UX-3 · a 200 to an action sub-resource (deactivation) clears the cache', () => {
    http.post(`/api/users/${ben}/deactivation`, { reason: 'Left the company' }).subscribe(quietly);

    backend.expectOne(`/api/users/${ben}/deactivation`).flush({ name: 'Ben Carter', active: false });

    expect(clear).toHaveBeenCalled();
  });

  it('UX-3 · a 200 to a PUT clears the cache', () => {
    http.put('/api/resources/00000000-0000-4000-8000-200000000004', {}).subscribe(quietly);

    backend.expectOne('/api/resources/00000000-0000-4000-8000-200000000004').flush({ name: 'Hampstead' });

    expect(clear).toHaveBeenCalled();
  });

  it('UX-3 · a refused POST (409) leaves the cache alone', () => {
    http.post('/api/users', {}).subscribe(quietly);

    backend.expectOne('/api/users').flush({ ruleId: 'USER-1' }, { status: 409, statusText: 'Conflict' });

    expect(clear).not.toHaveBeenCalled();
  });

  it('UX-3 · a POST that fails on the network leaves the cache alone', () => {
    http.post('/api/resources', {}).subscribe(quietly);

    backend.expectOne('/api/resources').error(new ProgressEvent('error'), { status: 0 });

    expect(clear).not.toHaveBeenCalled();
  });

  it('UX-3 · a GET never clears the cache', () => {
    http.get('/api/resources').subscribe(quietly);

    backend.expectOne('/api/resources').flush({ items: [], page: 1, pageSize: 25, totalCount: 0 });

    expect(clear).not.toHaveBeenCalled();
  });

  it('UX-3 · the clear waits for the response: nothing is cleared while the POST is in flight', () => {
    http.post('/api/users', {}).subscribe(quietly);

    expect(clear).not.toHaveBeenCalled();
    backend.expectOne('/api/users').flush({}, { status: 201, statusText: 'Created' });
    expect(clear).toHaveBeenCalledTimes(1);
  });
});
