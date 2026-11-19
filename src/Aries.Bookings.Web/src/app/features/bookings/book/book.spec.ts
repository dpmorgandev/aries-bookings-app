import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { fields400, newBooking, page, resources } from '../../../../testing/f4-bookings';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { asAnEnUsBrowserInNewYork, instant, screenOf, words } from '../../../../testing/screen-harness';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { Book } from './book';

// BOOK-1, BOOK-2, BOOK-9, UX-1, UX-2, API-5 on the book screen (docs/design/screens/book), opened from find as
// /book?resourceId=&start=&end=&attendees= (the inputs below). The request is variant clash-409's: Thames,
// Tue 24/11/2026 14:00–15:00, 6 people, "Team workshop"; its 409 offers Thames at three other times and Kew. The POST
// body is api-contract C8.6's, checked with exact equality (F3/8). The browser is en-US in New York (UX-1).
const thames = resources.thames;
const kew = resources.kew;
const title = 'Team workshop';

describe('Book', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<Book>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<Book>>;

  async function open(slot = { start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z' }, resource: typeof thames = thames) {
    TestBed.configureTestingModule({
      imports: [Book],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Book);
    fixture.componentRef.setInput('resourceId', resource.id);
    fixture.componentRef.setInput('start', slot.start);
    fixture.componentRef.setInput('end', slot.end);
    fixture.componentRef.setInput('attendees', '6');
    s = screenOf(fixture);
    await s.settle();
    await answerReads(resource);
  }

  /** Answers the reads of the resource the screen was opened for (by id, or the session's resource list). */
  async function answerReads(resource: typeof thames = thames) {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${resource.id}`)) read.flush(resource);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === '/api/resources')) read.flush(page([resources.boardRoom, thames, kew]));
    await s.settle();
  }

  const form = () => s.region('booking-form');
  const clash = () => s.region('clash-panel');
  const success = () => s.region('success');
  const isCreate = (r: HttpRequest<unknown>) => r.method === 'POST' && r.url === '/api/bookings';
  const creates = (): TestRequest[] => backend.match(isCreate);
  const bookButton = (name = 'Thames') => s.button(form(), new RegExp(`^(Book ${name}|Booking…)$`));

  /** The POST body with its instants in one spelling, so `14:00:00Z` and `14:00:00.000Z` compare equal. */
  const bodyOf = (sent: TestRequest | undefined) => {
    const body = s.mustFind(sent, 'a POST /api/bookings').request.body as Record<string, unknown>;
    return { ...body, start: instant(body['start']), end: instant(body['end']) };
  };

  async function typeTitleAndBook(name = 'Thames') {
    s.type(s.control(form(), 'Title'), title);
    await s.settle();
    bookButton(name).click();
    await s.settle();
  }

  async function bookAndClash() {
    await typeTitleAndBook();
    s.mustFind(creates()[0], 'the POST').flush(PINNED.bookingClash, { status: 409, statusText: 'Conflict' });
    await s.settle();
  }

  const alternativeButton = (name: RegExp) => s.button(clash(), name);

  it('UX-1 · the form shows the slot it was opened with as 24/11/2026, 14:00 and 15:00 under an en-US browser', async () => {
    await open();

    expect(s.control(form(), 'Date').value).toBe('24/11/2026');
    expect(s.control(form(), 'Start').value).toBe('14:00');
    expect(s.control(form(), 'End').value).toBe('15:00');
    expect(s.control(form(), 'People').value).toBe('6');
  });

  it('UX-1 · a slot opened at 2027-06-15T13:00Z shows 15/06/2027 14:00 (British Summer Time)', async () => {
    await open({ start: '2027-06-15T13:00:00Z', end: '2027-06-15T14:00:00Z' });

    expect(s.control(form(), 'Date').value).toBe('15/06/2027');
    expect(s.control(form(), 'Start').value).toBe('14:00');
  });

  it('BOOK-2 · Book Thames posts exactly api-contract C8.6’s body: Thames, 14:00Z–15:00Z, 6, Team workshop', async () => {
    await open();
    await typeTitleAndBook();

    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    expect(Object.keys(sent[0].request.body as object).sort()).toEqual(['attendees', 'end', 'resourceId', 'start', 'title']);
    expect(bodyOf(sent[0])).toStrictEqual({
      resourceId: thames.id, start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: 6, title,
    });
  });

  it('UX-1 · a booking typed for 28/03/2027 09:00–10:00, the spring clock change, is sent as 08:00Z–09:00Z', async () => {
    await open();
    s.type(s.control(form(), 'Date'), '28/03/2027');
    s.type(s.control(form(), 'Start'), '09:00');
    s.type(s.control(form(), 'End'), '10:00');
    await typeTitleAndBook();

    const body = bodyOf(creates()[0]);
    expect(body['start']).toBe('2027-03-28T08:00:00.000Z');
    expect(body['end']).toBe('2027-03-28T09:00:00.000Z');
  });

  it('UX-1 · a booking typed for 31/10/2027 09:00–10:00, the autumn clock change, is sent as 09:00Z–10:00Z', async () => {
    await open();
    s.type(s.control(form(), 'Date'), '31/10/2027');
    s.type(s.control(form(), 'Start'), '09:00');
    s.type(s.control(form(), 'End'), '10:00');
    await typeTitleAndBook();

    const body = bodyOf(creates()[0]);
    expect(body['start']).toBe('2027-10-31T09:00:00.000Z');
    expect(body['end']).toBe('2027-10-31T10:00:00.000Z');
  });

  it('UX-1 · a date typed as 13/01/2027 books 13 January', async () => {
    await open();
    s.type(s.control(form(), 'Date'), '13/01/2027');
    await typeTitleAndBook();

    expect(bodyOf(creates()[0])['start']).toBe('2027-01-13T14:00:00.000Z');
  });

  it('UX-1 · a date typed as 31/02/2027 is refused with Enter a date as dd/mm/yyyy, and nothing is sent', async () => {
    await open();
    s.type(s.control(form(), 'Date'), '31/02/2027');
    await typeTitleAndBook();

    const date = s.control(form(), 'Date');
    expect(date.getAttribute('aria-invalid')).toBe('true');
    expect(s.describedBy(date)).toContain('Enter a date as dd/mm/yyyy');
    expect(creates().length, 'POST /api/bookings requests').toBe(0);
  });

  it('UX-2 · Book is disabled and aria-busy while the POST is in flight, and a double click sends one', async () => {
    await open();
    s.type(s.control(form(), 'Title'), title);
    await s.settle();

    bookButton().click();
    bookButton().click();
    await s.settle();

    expect(bookButton().disabled).toBe(true);
    expect(bookButton().getAttribute('aria-busy')).toBe('true');
    expect(creates().length, 'POST /api/bookings requests').toBe(1);
  });

  it('UX-2 · the booking shows as booked only after the server’s 201', async () => {
    await open();
    await typeTitleAndBook();
    const post = s.mustFind(creates()[0], 'the POST');

    expect(success()?.querySelector('[data-comp^="success-banner"]') ?? null, 'no success before the 201').toBeNull();
    post.flush(newBooking(thames, '2026-11-24T14:00:00Z', '2026-11-24T15:00:00Z'), { status: 201, statusText: 'Created' });
    await s.settle();

    const banner = s.mustFind(success()?.querySelector('[data-comp^="success-banner"]'), 'the success banner');
    expect(words(banner)).toContain('Booked Thames');
    expect(words(banner)).toContain('24/11/2026, 14:00–15:00');
  });

  it('API-5 · Book carries an Idempotency-Key, and a retry after a 503 resends the same key', async () => {
    await open();
    await typeTitleAndBook();
    const first = s.mustFind(creates()[0], 'the first POST');
    const key = first.request.headers.get('Idempotency-Key');
    first.flush({ title: 'Service unavailable', status: 503, traceId: '00-f4-book-503' }, { status: 503, statusText: 'Service Unavailable' });
    await s.settle();

    bookButton().click();
    await s.settle();

    expect(key, 'the first POST has a key').toBeTruthy();
    expect(s.mustFind(creates()[0], 'the retried POST').request.headers.get('Idempotency-Key')).toBe(key);
  });

  it('BOOK-1 · a 409 shows Resource already booked, BOOK-1, the API’s detail and the clashing 14:00–15:00 in London time', async () => {
    await open();
    await bookAndClash();

    const panel = s.mustFind(clash()?.querySelector('[data-comp^="clash-panel"]'), 'the clash panel');
    expect(words(panel)).toContain('Resource already booked');
    expect(words(panel)).toContain('BOOK-1');
    expect(words(panel)).toContain(PINNED.bookingClash.detail);
    expect(words(panel.querySelector('.k-clash-panel__clash'))).toContain('14:00–15:00');
    expect(success()?.querySelector('[data-comp^="success-banner"]') ?? null).toBeNull();
  });

  it('BOOK-9 · a 409 offers each alternative as one Book button: Thames 13:00–14:00, 15:00–16:00, 12:45–13:45 and Kew 14:00–15:00', async () => {
    await open();
    await bookAndClash();

    const offered = [...(clash()?.querySelectorAll('[data-comp^="alternative-card"] button') ?? [])].map((b) => words(b));
    expect(offered).toEqual(['Book Thames 13:00–14:00', 'Book Thames 15:00–16:00', 'Book Thames 12:45–13:45', 'Book Kew 14:00–15:00']);
  });

  it('BOOK-9 · one click on Book Kew 14:00–15:00 posts the same request with Kew and that slot, as a new action with a new key', async () => {
    await open();
    await bookAndClash();

    alternativeButton(/^Book Kew 14:00–15:00$/).click();
    await s.settle();

    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests after one click').toBe(1);
    expect(bodyOf(sent[0])).toStrictEqual({
      resourceId: kew.id, start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: 6, title,
    });
    expect(sent[0].request.headers.get('Idempotency-Key'), 'the alternative carries a key').toBeTruthy();
  });

  it('BOOK-9 · the alternative’s key is not the refused booking’s key', async () => {
    await open();
    await typeTitleAndBook();
    const refused = s.mustFind(creates()[0], 'the first POST');
    const refusedKey = refused.request.headers.get('Idempotency-Key');
    refused.flush(PINNED.bookingClash, { status: 409, statusText: 'Conflict' });
    await s.settle();

    alternativeButton(/^Book Thames 13:00–14:00$/).click();
    await s.settle();

    const sent = s.mustFind(creates()[0], 'the alternative POST');
    expect(bodyOf(sent)['start']).toBe('2026-11-24T13:00:00.000Z');
    expect(sent.request.headers.get('Idempotency-Key')).not.toBe(refusedKey);
  });

  it('UX-2 · the alternative’s button is disabled and aria-busy while its POST is in flight, and a double click sends one', async () => {
    await open();
    await bookAndClash();
    const kewButton = () => alternativeButton(/^(Book Kew 14:00–15:00|Booking…)/);

    kewButton().click();
    kewButton().click();
    await s.settle();

    expect(kewButton().disabled).toBe(true);
    expect(kewButton().getAttribute('aria-busy')).toBe('true');
    expect(creates().length, 'POST /api/bookings requests').toBe(1);
  });

  it('BOOK-9 · after the alternative’s 201 the success shows Kew, and before it nothing is booked', async () => {
    await open();
    await bookAndClash();
    alternativeButton(/^Book Kew 14:00–15:00$/).click();
    await s.settle();
    const post = s.mustFind(creates()[0], 'the alternative POST');

    expect(success()?.querySelector('[data-comp^="success-banner"]') ?? null, 'no success before the 201').toBeNull();
    post.flush(newBooking(kew, '2026-11-24T14:00:00Z', '2026-11-24T15:00:00Z'), { status: 201, statusText: 'Created' });
    await s.settle();

    expect(words(success()?.querySelector('[data-comp^="success-banner"]'))).toContain('Booked Kew');
  });

  it('BOOK-2 · a 400 shows each errors{} entry beside Start and End, and in the summary', async () => {
    await open();
    await typeTitleAndBook();
    s.mustFind(creates()[0], 'the POST').flush(fields400, { status: 400, statusText: 'Bad Request' });
    await s.settle();

    const start = s.control(form(), 'Start');
    const end = s.control(form(), 'End');
    expect(start.getAttribute('aria-invalid')).toBe('true');
    expect(s.describedBy(start)).toContain('Times are on the quarter hour, e.g. 14:15');
    expect(end.getAttribute('aria-invalid')).toBe('true');
    expect(s.describedBy(end)).toContain('End must be after the start. Pick an end after 14:10.');
    const summary = s.mustFind(s.region('error-summary'), 'the error summary');
    expect([...summary.querySelectorAll('.k-error-summary__list li')].map((li) => words(li))).toEqual([
      'Times are on the quarter hour, e.g. 14:15', 'End must be after the start. Pick an end after 14:10.',
    ]);
  });

  it('BOOK-2 · a 422 BOOK-2 shows the API’s detail with its rule ID, and nothing as booked', async () => {
    await open();
    await typeTitleAndBook();
    s.mustFind(creates()[0], 'the POST').flush(PINNED.startInPast, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();

    expect(words(s.host())).toContain(PINNED.startInPast.detail);
    expect(words(s.host())).toContain('BOOK-2');
    expect(success()?.querySelector('[data-comp^="success-banner"]') ?? null).toBeNull();
  });

  it('RES-2 · a 422 RES-2 (Thames retired) shows the API’s detail with its rule ID', async () => {
    await open();
    await typeTitleAndBook();
    s.mustFind(creates()[0], 'the POST').flush(PINNED.resourceRetired, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();

    expect(words(s.host())).toContain(PINNED.resourceRetired.detail);
    expect(words(s.host())).toContain('RES-2');
  });
});
