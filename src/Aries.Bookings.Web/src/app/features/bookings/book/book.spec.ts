import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { ApiResource, fields400, newBooking, page, resources, serverError } from '../../../../testing/f4-bookings';
import {
  DESIGN_NOW, activeUsers, cateredThames, cateringItems, driversOnly, menu, pendingBoardRoom, poolCar2, rules as f5Rules, sessionOf,
  thamesForJordan, twoRulesBroken, users,
} from '../../../../testing/f5-constraints';
import { allResources, ids as f6ids } from '../../../../testing/f6-utilisation';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { isGet, queryOf } from '../../../../testing/requests';
import { asAnEnUsBrowserInNewYork, instant, screenOf, words } from '../../../../testing/screen-harness';
import { SessionStore } from '../../../core/auth/session.store';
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

// F5 on the book screen (docs/design/screens/book): the rules panel (CON-10), every violation of one 422 (BOOK-3), the
// catering add-on (RES-4), booking for someone else (BOOK-10, Admin only) and a booking that waits for approval
// (CON-9). The rule words are the API's `RuleText[]` from GET /api/resources/{id}/rules (derived.json's words); the
// screen shows them and never words of its own. The 422s are variants violations-422 and car-422 as api-contract
// C2.8's rows word them (pinned-problems.ts; car-422's one violation is its own top-level detail). The
// session is seed.json's Sam Okafor (Member) or Priya Shah (Admin) at the design now, Mon 23/11/2026 10:00 London.
// Bodies are api-contract C8.6's, compared with exact equality (F3/8). The screen keeps the F4 behaviour its earlier
// tests above prove: with no catering and nobody else chosen, the body is the five F4 fields alone.
describe('Book · F5 rules, violations, catering, book-for and approval', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<Book>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<Book>>;

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(DESIGN_NOW));
    sessionStorage.clear();
  });
  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  type Who = 'Admin' | 'Member';
  interface Opening { resource?: ApiResource; start?: string; end?: string; attendees?: string; as?: Who }

  function configure(as: Who) {
    TestBed.configureTestingModule({
      imports: [Book],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    TestBed.inject(SessionStore).set(sessionOf(as === 'Admin' ? users.priya : users.sam));
    backend = TestBed.inject(HttpTestingController);
  }

  /** A Book screen for `resource` and the slot (Thames, Tue 24/11/2026 14:00–15:00, 6 people unless given). */
  async function mount(o: Opening = {}) {
    fixture = TestBed.createComponent(Book);
    fixture.componentRef.setInput('resourceId', (o.resource ?? thames).id);
    fixture.componentRef.setInput('start', o.start ?? '2026-11-24T14:00:00Z');
    fixture.componentRef.setInput('end', o.end ?? '2026-11-24T15:00:00Z');
    fixture.componentRef.setInput('attendees', o.attendees ?? '6');
    s = screenOf(fixture);
    await s.settle();
  }

  async function open(o: Opening = {}) {
    configure(o.as ?? 'Member');
    await mount(o);
  }

  const rulesUrl = (id: string) => `/api/resources/${id}/rules`;
  const ruleReads = (id: string) => backend.match((r) => r.method === 'GET' && r.url === rulesUrl(id));
  const menuReads = () => backend.match((r) => r.method === 'GET' && r.url === '/api/catering-items');
  const userReads = () => backend.match((r) => r.method === 'GET' && r.url === '/api/users');

  /** Answers every read the screen has sent: the resource, the session's resource list, its rules, the catering menu
   * and (for an Admin) the users. */
  async function answerReads(resource: ApiResource = thames, ruleList: readonly { ruleId: string; text: string }[] = f5Rules.thames) {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${resource.id}`)) read.flush(resource);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === '/api/resources')) read.flush(page([resources.boardRoom, thames, kew]));
    for (const read of ruleReads(resource.id)) read.flush(ruleList);
    for (const read of menuReads()) read.flush(menu);
    for (const read of userReads()) read.flush(page(activeUsers));
    await s.settle();
  }

  const form = () => s.region('booking-form');
  const panel = () => s.mustFind(s.region('rules-panel'), 'the rules-panel region');
  const catering = () => s.mustFind(s.region('catering'), 'the catering region');
  const success = () => s.region('success');
  const creates = (): TestRequest[] => backend.match((r) => r.method === 'POST' && r.url === '/api/bookings');
  const bookButton = (name = 'Thames') => s.button(form(), new RegExp(`^(Book ${name}|Booking…)$`));
  const select = (root: ParentNode | null, label: string) => s.control(root, label) as unknown as HTMLSelectElement;
  const optionTexts = (el: HTMLSelectElement) => [...el.options].map((o) => words(o));
  const items = (root: ParentNode | null) => [...(root?.querySelectorAll('li') ?? [])].map((li) => words(li));

  /** Picks the option a person reads as `text`, whatever its value. */
  function choose(el: HTMLSelectElement, text: string) {
    const option = s.mustFind([...el.options].find((o) => words(o) === text), `the option "${text}"`);
    el.value = option.value;
    el.dispatchEvent(new Event('input', { bubbles: true }));
    el.dispatchEvent(new Event('change', { bubbles: true }));
  }

  /** The POST body with its instants in one spelling. */
  const bodyOf = (sent: TestRequest | undefined) => {
    const body = s.mustFind(sent, 'a POST /api/bookings').request.body as Record<string, unknown>;
    return { ...body, start: instant(body['start']), end: instant(body['end']) };
  };

  async function titleAndBook(title = 'Team workshop', name = 'Thames') {
    s.type(s.control(form(), 'Title'), title);
    await s.settle();
    bookButton(name).click();
    await s.settle();
  }

  it('CON-10 · the rules panel reads GET /api/resources/{id}/rules once and shows Rules for Thames: the API’s five words, each with its rule ID, in the API’s order', async () => {
    await open();
    const reads = ruleReads(thames.id);
    expect(reads.length, `GET ${rulesUrl(thames.id)} requests`).toBe(1);
    reads[0].flush(f5Rules.thames);
    await answerReads();

    expect(words(panel())).toContain('Rules for Thames');
    expect(words(panel())).toContain('5 rules apply');
    expect(items(panel())).toEqual(f5Rules.thames.map((r) => `${r.text} ${r.ruleId}`));
  });

  it('CON-10 · the panel shows what the API sends for the resource: Kew’s rules say Up to 6 people, and no word of Thames’s', async () => {
    await open({ resource: kew });
    await answerReads(kew, f5Rules.kew);

    expect(words(panel())).toContain('Rules for Kew');
    expect(items(panel())).toEqual(f5Rules.kew.map((r) => `${r.text} ${r.ruleId}`));
    expect(words(panel())).not.toContain('Up to 8 people');
  });

  it('CON-10 · the rules read failing shows the signed line in the booking form, with its trace ID', async () => {
    await open();
    for (const read of ruleReads(thames.id)) read.flush(serverError('00-f5-rules-500'), { status: 500, statusText: 'Server Error' });
    await answerReads();

    expect(words(form())).toContain('The rules for Thames did not load, so this booking can’t be checked yet. Reload the page to try again.');
    expect(words(form())).toContain('00-f5-rules-500');
  });

  it('BOOK-3 · one 422 lists both violations at once: the summary and the violation list show each detail then its rule ID, the summary takes focus, and the rules panel marks CON-1 and CON-4 as failing', async () => {
    await open();
    await answerReads();
    s.type(s.control(form(), 'Date'), '25/11/2026');
    s.type(s.control(form(), 'Start'), '16:00');
    s.type(s.control(form(), 'End'), '21:00');
    await titleAndBook('Offsite prep');
    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    expect(bodyOf(sent[0])).toStrictEqual({
      resourceId: thames.id, start: '2026-11-25T16:00:00.000Z', end: '2026-11-25T21:00:00.000Z', attendees: 6, title: 'Offsite prep',
    });
    sent[0].flush(twoRulesBroken, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();

    const expected = twoRulesBroken.violations.map((v) => `${v.detail} ${v.ruleId}`);
    const summary = s.mustFind(s.region('error-summary'), 'the error-summary region');
    expect(items(summary), 'the error summary lists every violation').toEqual(expected);
    expect(items(s.region('violation-list')), 'the violation list lists every violation').toEqual(expected);
    expect(summary.contains(document.activeElement), 'the error summary has focus after the refused submit').toBe(true);
    expect(words(panel())).toContain('5 rules apply · 2 fail');
    const marked = [...panel().querySelectorAll('li')].map((li) => ({ rule: words(li).split(' ').pop(), fails: words(li).startsWith('Fails ') }));
    expect(marked).toEqual([
      { rule: 'CON-1', fails: true }, { rule: 'CON-2', fails: false }, { rule: 'CON-3', fails: false },
      { rule: 'CON-4', fails: true }, { rule: 'CON-5', fails: false },
    ]);
    expect(success()?.querySelector('[data-comp^="success-banner"]') ?? null, 'nothing booked').toBeNull();
  });

  it('BOOK-3 · a 422 with one violation (car-422, CON-6) lists it in the summary and the violation list, naming Jordan Lee and the rule', async () => {
    await open({ resource: poolCar2 as unknown as ApiResource, start: '2026-11-24T09:00:00Z', end: '2026-11-24T13:00:00Z', attendees: '2' });
    await answerReads(poolCar2 as unknown as ApiResource, []);
    await titleAndBook('Client visit', 'Pool Car 2');
    s.mustFind(creates()[0], 'the POST').flush(driversOnly, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();

    const expected = [`${driversOnly.violations[0].detail} CON-6`];
    expect(items(s.region('error-summary'))).toEqual(expected);
    expect(items(s.region('violation-list'))).toEqual(expected);
  });

  it('RES-4 · the catering add-on offers No catering and the API’s menu, with the rules that apply to it in the API’s words', async () => {
    await open();
    const reads = menuReads();
    expect(reads.length, 'GET /api/catering-items requests').toBe(1);
    reads[0].flush(menu);
    await answerReads();

    expect(optionTexts(select(catering(), 'Item'))).toEqual(['No catering', ...menu.map((i) => i.name)]);
    expect(words(catering())).toContain('Catering: order 24 h ahead · Up to 8 people');
    expect(words(catering())).toContain('Thames seats 8');
  });

  it('RES-4 · with Sandwich platter for 6 chosen, Book Thames posts exactly C8.6’s body with catering {itemId, headcount, notes: null}, and the 201 shows Sandwich platter · 6 on the booking', async () => {
    await open();
    await answerReads();
    choose(select(catering(), 'Item'), 'Sandwich platter');
    s.type(s.control(catering(), 'Headcount'), '6');
    await titleAndBook();

    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    expect(bodyOf(sent[0])).toStrictEqual({
      resourceId: thames.id, start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: 6, title: 'Team workshop',
      catering: { itemId: cateringItems.sandwiches.id, headcount: 6, notes: null },
    });
    sent[0].flush(cateredThames, { status: 201, statusText: 'Created' });
    await s.settle();
    expect(words(success()?.querySelector('[data-comp^="booking-card"]'))).toContain('Sandwich platter · 6');
  });

  it('UX-2 · with catering chosen, Book Thames is disabled and aria-busy while the POST is in flight, and a double click sends one', async () => {
    await open();
    await answerReads();
    choose(select(catering(), 'Item'), 'Coffee and tea');
    s.type(s.control(catering(), 'Headcount'), '6');
    s.type(s.control(form(), 'Title'), 'Team workshop');
    await s.settle();
    bookButton().click();
    bookButton().click();
    await s.settle();

    expect(creates().length, 'POST /api/bookings requests for a double click').toBe(1);
    expect(bookButton().disabled).toBe(true);
    expect(bookButton().getAttribute('aria-busy')).toBe('true');
  });

  it('UX-3 · the rules and the menu are read once per session: a second Book screen for Thames sends neither read and still shows them', async () => {
    await open();
    expect(ruleReads(thames.id).map((r) => r.flush(f5Rules.thames)).length, 'the first screen’s rules reads').toBe(1);
    expect(menuReads().map((r) => r.flush(menu)).length, 'the first screen’s menu reads').toBe(1);
    await answerReads();
    fixture.destroy();
    await mount();
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${thames.id}`)) read.flush(thames);
    await s.settle();

    expect(ruleReads(thames.id).length, 'rules reads on the second screen').toBe(0);
    expect(menuReads().length, 'menu reads on the second screen').toBe(0);
    expect(items(panel())).toEqual(f5Rules.thames.map((r) => `${r.text} ${r.ruleId}`));
    expect(optionTexts(select(catering(), 'Item'))).toEqual(['No catering', ...menu.map((i) => i.name)]);
  });

  it('UX-3 · a booking made (201) clears the cache: the next Book screen reads the rules and the menu again', async () => {
    await open();
    expect(ruleReads(thames.id).map((r) => r.flush(f5Rules.thames)).length, 'the first screen’s rules reads').toBe(1);
    await answerReads();
    await titleAndBook();
    s.mustFind(creates()[0], 'the POST').flush(newBooking(thames, '2026-11-24T14:00:00Z', '2026-11-24T15:00:00Z'), { status: 201, statusText: 'Created' });
    await s.settle();
    fixture.destroy();
    await mount();

    expect(ruleReads(thames.id).length, 'rules reads after the write').toBe(1);
    expect(menuReads().length, 'menu reads after the write').toBe(1);
  });

  it('BOOK-10 · for an Admin, Book for reads GET /api/users?active=true and offers the seven active users; choosing Jordan Lee posts forUserId with exactly C8.6’s body', async () => {
    await open({ as: 'Admin' });
    const reads = userReads();
    expect(reads.length, 'GET /api/users requests').toBe(1);
    expect(reads[0].request.params.get('active'), 'only active users are offered (the API filters, C4.3)').toBe('true');
    reads[0].flush(page(activeUsers));
    await answerReads();

    const forWhom = select(s.mustFind(s.region('book-for'), 'the book-for region'), 'Book for');
    expect(optionTexts(forWhom)).toEqual(activeUsers.map((u) => u.name));
    choose(forWhom, 'Jordan Lee');
    await titleAndBook();

    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    expect(bodyOf(sent[0])).toStrictEqual({
      resourceId: thames.id, start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: 6, title: 'Team workshop',
      forUserId: users.jordan.id,
    });
    sent[0].flush(thamesForJordan, { status: 201, statusText: 'Created' });
    await s.settle();
    expect(words(success()?.querySelector('[data-comp^="booking-card"]'))).toContain('For Jordan Lee');
  });

  it('BOOK-10 · for a Member the screen shows the rules and the catering add-on but no Book for, and reads no users', async () => {
    await open({ as: 'Member' });
    await answerReads();

    expect(items(panel())).toEqual(f5Rules.thames.map((r) => `${r.text} ${r.ruleId}`));
    expect(catering()).toBeTruthy();
    expect(s.region('book-for'), 'no book-for region for a Member').toBeNull();
    expect(userReads().length, 'GET /api/users requests').toBe(0);
  });

  it('CON-9 · a 201 with status Pending reads as Sent for approval, says an admin approves it before it is confirmed, and the card says Pending, never Booked', async () => {
    await open({ resource: resources.boardRoom, start: '2026-11-24T10:00:00Z', end: '2026-11-24T11:00:00Z', attendees: '2' });
    await answerReads(resources.boardRoom, f5Rules.boardRoom);
    await titleAndBook('Team workshop', 'Board Room');
    s.mustFind(creates()[0], 'the POST').flush(pendingBoardRoom, { status: 201, statusText: 'Created' });
    await s.settle();

    const banner = s.mustFind(success()?.querySelector('[data-comp^="success-banner"]'), 'the success banner');
    expect(words(banner.querySelector('.k-success-banner__word'))).toBe('Sent for approval');
    expect(words(banner)).toContain('An admin approves it before it is confirmed.');
    expect(words(banner)).not.toContain('Booked');
    const card = s.mustFind(success()?.querySelector('[data-comp^="booking-card"]'), 'the booking card');
    expect(words(card)).toContain('Pending');
    expect(words(card)).toContain('Needs an admin’s approval CON-9');
  });
});

// UTIL-4 on the book screen's nudge region (docs/design/screens/book, state nudge): Sam Okafor opens the Board Room
// (12 seats) for 2 people on Tue 24/11/2026 10:00–11:00. The screen asks the API, `GET /api/availability` for that
// slot (api-contract C8.4), and shows its own resource's `smallerAlternative`, Focus Pod 2, never one it works out
// (web-architecture C4.3). The nudge only offers: Book Board Room still books the Board Room, with or without Keep.
describe('Book · F6 right-size nudge', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<Book>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<Book>>;

  const boardRoom = resources.boardRoom;
  const focusPod2: ApiResource = { ...(allResources.find((r) => r.id === f6ids.focusPod2) as ApiResource), features: [] };
  const summaryOf = (r: ApiResource) => ({ id: r.id, name: r.name, type: r.type, seats: r.seats, plate: r.plate });
  const SLOT = { start: '2026-11-24T10:00:00Z', end: '2026-11-24T11:00:00Z' };
  /** The API's answer for Rooms, 24/11/2026 10:00–11:00, 2 people: seats ascending, the Board Room's row naming Focus
   * Pod 2 as its smaller alternative (C8.4). */
  const availableForTwo = [
    { resource: focusPod2, rules: [], smallerAlternative: null },
    { resource: resources.kew, rules: f5Rules.kew, smallerAlternative: summaryOf(focusPod2) },
    { resource: boardRoom, rules: f5Rules.boardRoom, smallerAlternative: summaryOf(focusPod2) },
  ];

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(DESIGN_NOW));
    sessionStorage.clear();
  });
  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  async function open(resource: ApiResource = boardRoom, attendees = '2') {
    TestBed.configureTestingModule({
      imports: [Book],
      providers: [
        provideRouter([{ path: '**', children: [] }], withComponentInputBinding()),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    TestBed.inject(SessionStore).set(sessionOf(users.sam));
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Book);
    fixture.componentRef.setInput('resourceId', resource.id);
    fixture.componentRef.setInput('start', SLOT.start);
    fixture.componentRef.setInput('end', SLOT.end);
    fixture.componentRef.setInput('attendees', attendees);
    s = screenOf(fixture);
    await s.settle();
  }

  const availabilityReads = () => backend.match(isGet('/api/availability'));

  /** Answers every read the screen has sent, the availability one with `available`. */
  async function answerReads(resource: ApiResource = boardRoom, available: object = availableForTwo) {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${resource.id}`)) read.flush(resource);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === '/api/resources')) read.flush(page([boardRoom, resources.thames, resources.kew]));
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${resource.id}/rules`)) read.flush(resource.id === boardRoom.id ? f5Rules.boardRoom : f5Rules.thames);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === '/api/catering-items')) read.flush(menu);
    for (const read of availabilityReads()) read.flush(available);
    await s.settle();
  }

  const nudge = () => s.region('nudge');
  const form = () => s.region('booking-form');
  const creates = (): TestRequest[] => backend.match((r) => r.method === 'POST' && r.url === '/api/bookings');

  it('UTIL-4 · the Board Room for 2 asks GET /api/availability for exactly its slot: type Room, 10:00Z–11:00Z, attendees 2', async () => {
    await open();

    const reads = availabilityReads();
    expect(reads.length, 'GET /api/availability requests').toBe(1);
    const query = queryOf(reads[0].request);
    expect({ ...query, start: instant(query['start']), end: instant(query['end']) }).toStrictEqual({
      type: 'Room', start: '2026-11-24T10:00:00.000Z', end: '2026-11-24T11:00:00.000Z', attendees: '2',
    });
  });

  it('UTIL-4 · the nudge shows the API’s smallerAlternative: Focus Pod 2 fits your 2 and is free 10:00–11:00', async () => {
    await open();
    await answerReads();

    const shown = s.mustFind(nudge()?.querySelector('[data-comp^="nudge"]'), 'the nudge');
    expect(words(shown.querySelector('.k-nudge__title'))).toBe('Focus Pod 2 fits your 2 and is free 10:00–11:00');
    expect(words(shown.querySelectorAll('.k-nudge__row')[0]?.querySelector('.k-nudge__name'))).toBe('Board Room');
    expect(words(shown.querySelectorAll('.k-nudge__row')[0]?.querySelector('.k-nudge__fit'))).toBe('2/ 12');
    expect(words(shown.querySelectorAll('.k-nudge__row')[1]?.querySelector('.k-nudge__name'))).toBe('Focus Pod 2');
    expect(words(shown.querySelectorAll('.k-nudge__row')[1]?.querySelector('.k-nudge__fit'))).toBe('2/ 2');
    expect(s.button(shown, /^Switch to Focus Pod 2$/)).toBeTruthy();
    expect(s.button(shown, /^Keep Board Room$/)).toBeTruthy();
  });

  it('UTIL-4 · no smallerAlternative from the API, no nudge: Thames for 6 shows none', async () => {
    await open(resources.thames, '6');
    await answerReads(resources.thames, [{ resource: resources.thames, rules: f5Rules.thames, smallerAlternative: null }]);

    expect(nudge()?.querySelector('[data-comp^="nudge"]') ?? null, 'a nudge').toBeNull();
    expect(s.button(form(), /^Book Thames$/)).toBeTruthy();
  });

  it('UTIL-4 · the nudge can be ignored: Book Board Room, nudge untouched, posts the Board Room for 2', async () => {
    await open();
    await answerReads();

    s.type(s.control(form(), 'Title'), 'Design sync');
    await s.settle();
    s.button(form(), /^Book Board Room$/).click();
    await s.settle();

    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    const body = sent[0].request.body as Record<string, unknown>;
    expect(body['resourceId']).toBe(boardRoom.id);
    expect(body['attendees']).toBe(2);
  });

  it('UTIL-4 · Keep Board Room puts the nudge away and keeps the form on the Board Room', async () => {
    await open();
    await answerReads();

    s.button(nudge(), /^Keep Board Room$/).click();
    await s.settle();

    expect(nudge()?.querySelector('[data-comp^="nudge"]') ?? null, 'the nudge after Keep').toBeNull();
    expect(s.button(form(), /^Book Board Room$/)).toBeTruthy();
    expect(creates().length, 'POST /api/bookings requests after Keep').toBe(0);
  });

  // Switching may open Focus Pod 2's own book page or swap the resource in place; either way the slot and the people
  // stay and nothing is booked until the person books.
  it('UTIL-4 · Switch to Focus Pod 2 moves the booking to Focus Pod 2 with the same slot and 2 people, and books nothing', async () => {
    await open();
    await answerReads();

    s.button(nudge(), /^Switch to Focus Pod 2$/).click();
    await s.settle();
    await fixture.whenStable();

    const url = new URL(TestBed.inject(Router).url, 'http://localhost');
    const navigated = url.searchParams.get('resourceId') === focusPod2.id;
    if (navigated) {
      expect(instant(url.searchParams.get('start'))).toBe('2026-11-24T10:00:00.000Z');
      expect(instant(url.searchParams.get('end'))).toBe('2026-11-24T11:00:00.000Z');
      expect(url.searchParams.get('attendees')).toBe('2');
    } else {
      await answerReads(focusPod2);
      expect(s.button(form(), /^Book Focus Pod 2$/), 'the form on Focus Pod 2').toBeTruthy();
      expect(s.control(form(), 'People').value).toBe('2');
      expect(s.control(form(), 'Start').value).toBe('10:00');
    }
    expect(creates().length, 'POST /api/bookings requests after Switch').toBe(0);
  });

  // Finding F6/10 (F6-10.2): the signed book screen lists the nudge region only in its nudge state
  // (docs/design/screens/book/screen.json). The same Board Room for 2, whose availability names Focus Pod 2, keeps
  // the nudge before any submit; once the POST is refused, the refusal is on screen and the nudge is not. The 422 is
  // C2.8's BOOK-2 start-in-the-past row and the 409 is C2.8's one POST /api/bookings BOOK-1 row (pinned-problems.ts):
  // the signed words have no Board Room refusal of their own, and the screen shows whatever the API sends.
  const nudgeRegions = () => s.host().querySelectorAll('[data-region="nudge"]').length;

  async function bookBoardRoomAnswered(problem: object, status: number, statusText: string) {
    await open();
    await answerReads();
    expect(nudgeRegions(), 'the nudge region before the submit (the data triggers it)').toBe(1);
    s.type(s.control(form(), 'Title'), 'Team workshop');
    await s.settle();
    s.button(form(), /^Book Board Room$/).click();
    await s.settle();
    const sent = creates();
    expect(sent.length, 'POST /api/bookings requests').toBe(1);
    sent[0].flush(problem, { status, statusText });
    await s.settle();
  }

  it('UTIL-4 · F6-10.2 · before any submit the Board Room for 2 shows the nudge, with Switch to Focus Pod 2 and Keep Board Room', async () => {
    await open();
    await answerReads();

    expect(nudgeRegions(), '[data-region="nudge"] elements').toBe(1);
    const shown = s.mustFind(nudge()?.querySelector('[data-comp^="nudge"]'), 'the nudge');
    expect(s.button(shown, /^Switch to Focus Pod 2$/)).toBeTruthy();
    expect(s.button(shown, /^Keep Board Room$/)).toBeTruthy();
  });

  it('UTIL-4 · F6-10.2 · after Book Board Room is refused with a 422 and its violations, no nudge is rendered and the violation list is shown', async () => {
    await bookBoardRoomAnswered(PINNED.startInPast, 422, 'Unprocessable Entity');

    const list = s.mustFind(s.region('violation-list'), 'the violation-list region');
    expect(words(list)).toContain(`${PINNED.startInPast.detail} BOOK-2`);
    expect(nudgeRegions(), '[data-region="nudge"] elements after the 422').toBe(0);
  });

  it('UTIL-4 · F6-10.2 · after Book Board Room is refused with a 409 BOOK-1 and its alternatives, no nudge is rendered and the clash panel is shown', async () => {
    await bookBoardRoomAnswered(PINNED.bookingClash, 409, 'Conflict');

    const panel = s.mustFind(s.region('clash-panel')?.querySelector('[data-comp^="clash-panel"]'), 'the clash panel');
    expect(words(panel)).toContain('BOOK-1');
    expect(s.region('clash-panel')?.querySelectorAll('[data-comp^="alternative-card"]').length, 'the alternatives offered').toBe(PINNED.bookingClash.alternatives.length);
    expect(nudgeRegions(), '[data-region="nudge"] elements after the 409').toBe(0);
  });
});
