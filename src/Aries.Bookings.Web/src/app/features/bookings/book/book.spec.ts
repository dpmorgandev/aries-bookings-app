import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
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

  /** The clash panel's alternative row for `name` at `time` (London), found by its cells, so it is still found while
   * its button reads "Booking…" or after it turns gone. */
  const card = (name: string, time: string) => s.mustFind(
    [...(clash()?.querySelectorAll<HTMLElement>('[data-comp^="alternative-card"]') ?? [])].find((row) =>
      words(row.querySelector('.k-alternative-card__name')) === name && words(row.querySelector('.k-alternative-card__time')) === time),
    `the ${name} ${time} alternative`,
  );
  const cardButton = (name: string, time: string) =>
    s.mustFind(card(name, time).querySelector<HTMLButtonElement>('button'), `the ${name} ${time} book button`);
  /** A click as a person makes it, and one dispatched straight at the button (so a disabled button's own guard is tested too). */
  const clickHard = (button: HTMLButtonElement) => {
    button.click();
    button.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 }));
  };
  /** The alternatives other than Kew 14:00–15:00, in PINNED.bookingClash's order. */
  const thamesAlternatives = [['Thames', '13:00–14:00'], ['Thames', '15:00–16:00'], ['Thames', '12:45–13:45']] as const;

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

  // Finding F4/9 (F4-9.1, F4-9.2): one refusal, several write controls for the same request. While any one of them is
  // in flight, every other one is disabled and sends nothing (UX-2); each alternative keeps its own key (API-5).

  it('UX-2 · Finding F4/9 · while Kew’s alternative books, the other three are disabled and send nothing; after Kew’s 409 Thames 13:00–14:00 books with its own key', async () => {
    await open();
    await bookAndClash();

    cardButton('Kew', '14:00–15:00').click();
    await s.settle();
    const first = creates();
    expect(first.length, 'POST /api/bookings requests after the Kew click').toBe(1);
    const kewPost = first[0];
    const kewKey = kewPost.request.headers.get('Idempotency-Key');

    const kewButton = cardButton('Kew', '14:00–15:00');
    expect(kewButton.disabled, 'Kew disabled').toBe(true);
    expect(kewButton.getAttribute('aria-busy'), 'Kew aria-busy').toBe('true');
    expect(words(kewButton)).toBe('Booking…');
    for (const [name, time] of thamesAlternatives) {
      const other = cardButton(name, time);
      expect(other.disabled, `${name} ${time} disabled while Kew books`).toBe(true);
      expect(other.getAttribute('aria-busy'), `${name} ${time} not busy`).toBeNull();
      expect(words(other)).toBe(`Book ${name} ${time}`);
    }

    clickHard(cardButton('Thames', '13:00–14:00'));
    await s.settle();

    expect(creates().length, 'new POST /api/bookings requests while Kew’s is open').toBe(0);
    expect(kewPost.cancelled, 'Kew’s POST still open').toBe(false);

    kewPost.flush(PINNED.bookingClash, { status: 409, statusText: 'Conflict' });
    await s.settle();

    expect(words(card('Kew', '14:00–15:00'))).toContain('No longer free');
    for (const [name, time] of thamesAlternatives) {
      const other = cardButton(name, time);
      expect(other.disabled, `${name} ${time} enabled after Kew’s 409`).toBe(false);
      expect(other.getAttribute('aria-busy'), `${name} ${time} not busy`).toBeNull();
    }

    cardButton('Thames', '13:00–14:00').click();
    await s.settle();

    const second = creates();
    expect(second.length, 'POST /api/bookings requests after the second Thames 13:00–14:00 click').toBe(1);
    expect(bodyOf(second[0])).toStrictEqual({
      resourceId: thames.id, start: '2026-11-24T13:00:00.000Z', end: '2026-11-24T14:00:00.000Z', attendees: 6, title,
    });
    const key = second[0].request.headers.get('Idempotency-Key');
    expect(key, 'Thames 13:00–14:00 carries a key').toBeTruthy();
    expect(key, 'its own key, not Kew’s').not.toBe(kewKey);
  });

  it('UX-2 · Finding F4/9 · while Kew’s alternative books, the main Book Thames is disabled, a form submit sends nothing and the clash stays; after Kew’s 201 it stays disabled', async () => {
    await open();
    await bookAndClash();

    cardButton('Kew', '14:00–15:00').click();
    await s.settle();
    const first = creates();
    expect(first.length, 'POST /api/bookings requests after the Kew click').toBe(1);
    const kewPost = first[0];

    const main = bookButton();
    expect(main.disabled, 'Book Thames disabled while Kew books').toBe(true);
    expect(main.getAttribute('aria-busy'), 'Book Thames not busy').toBeNull();
    expect(words(main)).toBe('Book Thames');

    s.mustFind(form()?.querySelector('form'), 'the booking form').dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));
    await s.settle();

    expect(creates().length, 'new POST /api/bookings requests while Kew’s is open').toBe(0);
    expect(kewPost.cancelled, 'Kew’s POST still open').toBe(false);
    expect(clash(), 'the clash panel is still shown').not.toBeNull();
    expect(cardButton('Kew', '14:00–15:00').getAttribute('aria-busy'), 'Kew still busy').toBe('true');

    kewPost.flush(newBooking(kew, '2026-11-24T14:00:00Z', '2026-11-24T15:00:00Z'), { status: 201, statusText: 'Created' });
    await s.settle();

    expect(words(success()?.querySelector('[data-comp^="success-banner"]'))).toContain('Booked Kew');
    expect(bookButton().disabled, 'Book Thames stays disabled after the 201').toBe(true);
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

// Finding F11/1 (F11-1.2): Book is opened from Find's result link, which also hands over that result's Resource as
// router navigation state, `{ resource: Resource }` (Router extras state, read through the router or Location, not the
// global window.history). While GET /api/resources/<id> is held, a state resource whose id is the resourceId query
// parameter names the page header (the signed book · loading page draws Thames, 6 / 8, Room · London office · L4);
// any other state, or none, keeps 'Book'. The one GET is still sent and its answer is what the header shows after.
describe('Book · opened from Find with navigation state', () => {
  asAnEnUsBrowserInNewYork();

  const url = `/book?resourceId=${thames.id}&start=2026-11-24T15:00:00.000Z&end=2026-11-24T16:00:00.000Z&attendees=6`;

  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<unknown>>;

  /** Navigates to `url` as Find's link does, with `state` as the navigation's state (none when undefined). */
  async function openWithState(state?: Record<string, unknown>) {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: 'book', component: Book }, { path: '**', children: [] }], withComponentInputBinding()),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    const harness = await RouterTestingHarness.create();
    s = screenOf(harness.fixture);
    await TestBed.inject(Router).navigateByUrl(url, state === undefined ? {} : { state });
    await s.settle();
  }

  const header = () => s.mustFind(s.region('page-header'), 'the page-header region');
  const heading = () => words(header().querySelector('h1'));
  /** The fit's parts as read aloud, one space apart ("6", "/ 8", "people / seats"); '' when there is no fit. */
  const fit = () => [...(header().querySelector('.k-page-header__fit')?.children ?? [])].map((part) => words(part)).join(' ');
  const meta = () => words(header().querySelector('.k-page-header__meta'));
  const formBusy = () => s.mustFind(s.region('booking-form'), 'the booking-form region').getAttribute('aria-busy');
  const thamesReads = () => backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${thames.id}`);

  /** Exactly one GET /api/resources/<thames id> was sent; it is answered with the API's Thames. */
  async function answerTheOneRead() {
    const reads = thamesReads();
    expect(reads.length, `GET /api/resources/${thames.id} requests before the answer`).toBe(1);
    reads[0].flush(thames);
    for (const list of backend.match((r) => r.method === 'GET' && r.url === '/api/resources')) list.flush(page([resources.boardRoom, thames, kew]));
    await s.settle();
    expect(thamesReads().length, `GET /api/resources/${thames.id} requests after the answer`).toBe(0);
  }

  /** After the answer the header is the API's Thames: its name, 6 of its 8 seats and its type · location meta. */
  function expectTheApisThames() {
    expect(heading()).toBe('Thames');
    expect(fit()).toBe('6 / 8 people / seats');
    expect(meta().startsWith('Room · London office · L4')).toBe(true);
    expect(meta().endsWith('Times are UK time.')).toBe(true);
    expect(formBusy(), 'the booking form has loaded').toBeNull();
  }

  it('A11Y-1 · Finding F11/1 · opened with Find’s Thames as navigation state, the header reads Thames, 6 / 8 people / seats, Room · London office · L4 while its one GET is held', async () => {
    await openWithState({ resource: thames });

    expect(heading(), 'the h1 before the answer').toBe('Thames');
    expect(fit(), 'the fit before the answer').toBe('6 / 8 people / seats');
    expect(meta().startsWith('Room · London office · L4'), `the meta before the answer: "${meta()}"`).toBe(true);
    expect(formBusy(), 'the booking form still loading').toBe('true');

    await answerTheOneRead();
    expectTheApisThames();
  });

  it('A11Y-1 · Finding F11/1 · opened with Kew’s resource as navigation state for Thames’s id, the header reads Book until the one GET answers Thames', async () => {
    await openWithState({ resource: kew });

    expect(heading(), 'the h1 before the answer').toBe('Book');
    expect(words(header())).not.toContain('Kew');
    expect(meta(), 'the meta before the answer').toBe('Times are UK time.');
    expect(formBusy(), 'the booking form still loading').toBe('true');

    await answerTheOneRead();
    expectTheApisThames();
  });

  it('A11Y-1 · Finding F11/1 · opened with no navigation state, the header reads Book until the one GET answers Thames', async () => {
    await openWithState();

    expect(heading(), 'the h1 before the answer').toBe('Book');
    expect(meta(), 'the meta before the answer').toBe('Times are UK time.');
    expect(formBusy(), 'the booking form still loading').toBe('true');

    await answerTheOneRead();
    expectTheApisThames();
  });
});
