import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { bookings as seedBookings, ids, page } from '../../../testing/f4-bookings';
import { cacheInterceptor } from '../cache/cache.interceptor';
import { idempotencyInterceptor } from '../write/idempotency.interceptor';
import { writeAction } from '../write/write-action';
import { BookingsService } from './bookings.service';

// api-contract C8.6 (bodies pinned, F3/8: checked with exact equality), C11 (API-5), web-architecture C5a (UX-3:
// bookings are never cached). The request is variant clash-409's: Thames, Tue 24/11/2026 14:00–15:00, 6 people.
const request = { resourceId: ids.thames, start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', attendees: 6, title: 'Team workshop' };
const change = { start: '2026-11-24T13:00:00Z', end: '2026-11-24T14:00:00Z', attendees: 6, title: 'Supplier meeting' };
const ben828 = seedBookings.thamesSupplier.id;

describe('BookingsService', () => {
  let service: BookingsService;
  let backend: HttpTestingController;
  const quietly = { error: () => undefined };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor])), provideHttpClientTesting()],
    });
    service = TestBed.inject(BookingsService);
    backend = TestBed.inject(HttpTestingController);
  });

  const isList = (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === '/api/bookings';
  const creates = () => backend.match((r) => r.method === 'POST' && r.url === '/api/bookings');

  it('BOOK-6 · list reads GET /api/bookings with the query as given: from as a London date and the sort', () => {
    service.list({ from: '2026-11-23', sort: 'start' }).subscribe(quietly);

    const reads = backend.match(isList);
    expect(reads.length, 'GET /api/bookings requests').toBe(1);
    expect(reads[0].request.params.get('from')).toBe('2026-11-23');
    expect(reads[0].request.params.get('sort')).toBe('start');
  });

  it('UX-3 · bookings are read fresh on every call, never from the session cache', () => {
    service.list({ to: '2026-11-22', sort: '-start' }).subscribe(quietly);
    backend.match(isList).forEach((r) => r.flush(page([seedBookings.kewInterview])));
    service.list({ to: '2026-11-22', sort: '-start' }).subscribe(quietly);

    expect(backend.match(isList).length, 'the second list is a second request').toBe(1);
  });

  it('BOOK-6 · get reads GET /api/bookings/{id}', () => {
    service.get(ben828).subscribe(quietly);

    expect(backend.match((r) => r.method === 'GET' && r.url === `/api/bookings/${ben828}`).length).toBe(1);
  });

  it('BOOK-2 · create posts exactly {resourceId, start, end, attendees, title} to /api/bookings', () => {
    service.create(request, 'b6c7a3c4-1f0e-4d5e-9a1b-2c3d4e5f6a7b').subscribe(quietly);

    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual(request);
  });

  it('API-5 · create carries the action key as the Idempotency-Key header', () => {
    service.create(request, 'b6c7a3c4-1f0e-4d5e-9a1b-2c3d4e5f6a7b').subscribe(quietly);

    expect(creates()[0]?.request.headers.get('Idempotency-Key')).toBe('b6c7a3c4-1f0e-4d5e-9a1b-2c3d4e5f6a7b');
  });

  it('API-5 · a retry of the same booking after a 503 resends the same Idempotency-Key, and after a 201 a new one', () => {
    const book = writeAction((key) => service.create(request, key));
    book.run().subscribe(quietly);
    const first = creates()[0];
    first?.flush({ title: 'Service unavailable', status: 503 }, { status: 503, statusText: 'Service Unavailable' });
    book.run().subscribe(quietly);
    const retry = creates()[0];
    retry?.flush(seedBookings.thamesSupplierMoved, { status: 201, statusText: 'Created' });
    book.run().subscribe(quietly);
    const next = creates()[0];

    const key = first?.request.headers.get('Idempotency-Key');
    expect(key, 'the first POST has a key').toBeTruthy();
    expect(retry?.request.headers.get('Idempotency-Key')).toBe(key);
    expect(next?.request.headers.get('Idempotency-Key')).not.toBe(key);
  });

  it('BOOK-5 · change puts exactly {start, end, attendees, title} to /api/bookings/{id}, with no Idempotency-Key', () => {
    service.change(ben828, change).subscribe(quietly);

    const sent = backend.match((r) => r.method === 'PUT' && r.url === `/api/bookings/${ben828}`);
    expect(sent.length, 'PUT /api/bookings/{id} requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual(change);
    expect(sent[0].request.headers.has('Idempotency-Key')).toBe(false);
  });

  it('BOOK-4 · cancel with no reason posts an empty body to /api/bookings/{id}/cancellation, with no Idempotency-Key', () => {
    service.cancel(ben828).subscribe(quietly);

    const sent = backend.match((r) => r.method === 'POST' && r.url === `/api/bookings/${ben828}/cancellation`);
    expect(sent.length, 'cancellation POSTs').toBe(1);
    expect(sent[0].request.body).toStrictEqual({});
    expect(sent[0].request.headers.has('Idempotency-Key')).toBe(false);
  });

  it('BOOK-4 · cancel with a reason posts exactly {reason}', () => {
    service.cancel(ben828, 'Client postponed').subscribe(quietly);

    const sent = backend.match((r) => r.method === 'POST' && r.url === `/api/bookings/${ben828}/cancellation`);
    expect(sent[0]?.request.body).toStrictEqual({ reason: 'Client postponed' });
  });
});
