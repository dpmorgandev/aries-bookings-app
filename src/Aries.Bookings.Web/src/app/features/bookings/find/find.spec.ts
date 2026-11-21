import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { resources, serverError } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { DESIGN_NOW, kewHighlight } from '../../../../testing/f7-assistant';
import { isGet, queryOf } from '../../../../testing/requests';
import { openRouted } from '../../../../testing/routed';
import { asAnEnUsBrowserInNewYork, instant, screenOf, words } from '../../../../testing/screen-harness';
import type { UiAction } from '../../../core/api/assistant.service';
import { UiFollowStore } from '../../../core/follow/ui-follow.store';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { Find } from './find';

// RES-3, UX-1, UX-2 on the find screen (docs/design/screens/find). The search is the signed ready state's: Room,
// Tue 24/11/2026 14:00–15:00, 6 people, Screen. The results are seed.json's Kew and Thames as api-contract C8.4
// `AvailabilityResult`s; the screen shows what the API returns and filters nothing itself (web-architecture C4.3).
// The browser is en-US in New York (UX-1: whatever the browser's locale).
const result = (resource: typeof resources.kew) => ({ resource, rules: [], smallerAlternative: null });

describe('Find', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<Find>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<Find>>;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [Find],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Find);
    s = screenOf(fixture);
    await s.settle();
  });

  const form = () => s.region('search-form');
  const results = () => s.region('results');
  const searches = () => backend.match((r) => r.method === 'GET' && r.url === '/api/availability');
  const cards = () => [...(results()?.querySelectorAll('[data-comp^="resource-card"]') ?? [])];

  /** Fills the search form as a person does and presses Find rooms. */
  async function search(slot: { date: string; start: string; end: string; people: string; features?: string[] }) {
    const type = s.control(form(), 'Type') as unknown as HTMLSelectElement;
    s.type(type, 'Room');
    s.type(s.control(form(), 'Date'), slot.date);
    s.type(s.control(form(), 'Start'), slot.start);
    s.type(s.control(form(), 'End'), slot.end);
    s.type(s.control(form(), 'People'), slot.people);
    for (const box of [...(form()?.querySelectorAll<HTMLInputElement>('input[type="checkbox"]') ?? [])]) {
      if (box.checked !== (slot.features ?? []).includes(box.value)) box.click();
    }
    await s.settle();
    s.button(form(), /^Find rooms$/).click();
    await s.settle();
  }

  const tomorrowAt2 = { date: '24/11/2026', start: '14:00', end: '15:00', people: '6', features: ['Screen'] };

  it('RES-3 · Find rooms sends one GET /api/availability with Room, the London slot as UTC instants, 6 and Screen', async () => {
    await search(tomorrowAt2);

    const sent = searches();
    expect(sent.length, 'GET /api/availability requests').toBe(1);
    const params = sent[0].request.params;
    expect(params.get('type')).toBe('Room');
    expect(instant(params.get('start'))).toBe('2026-11-24T14:00:00.000Z');
    expect(instant(params.get('end'))).toBe('2026-11-24T15:00:00.000Z');
    expect(params.get('attendees')).toBe('6');
    expect(params.get('features')).toBe('Screen');
  });

  it('UX-1 · a June slot typed as 15/06/2027 14:00–15:00 is sent as 13:00Z–14:00Z (British Summer Time)', async () => {
    await search({ ...tomorrowAt2, date: '15/06/2027' });

    const params = searches()[0]?.request.params;
    expect(instant(params?.get('start'))).toBe('2027-06-15T13:00:00.000Z');
    expect(instant(params?.get('end'))).toBe('2027-06-15T14:00:00.000Z');
  });

  it('UX-1 · a date typed as 13/01/2027 is 13 January, not 1 of a thirteenth month', async () => {
    await search({ ...tomorrowAt2, date: '13/01/2027' });

    expect(instant(searches()[0]?.request.params.get('start'))).toBe('2027-01-13T14:00:00.000Z');
  });

  it('UX-1 · a date typed as 24/11/26 is taken as 24/11/2026', async () => {
    await search({ ...tomorrowAt2, date: '24/11/26' });

    expect(instant(searches()[0]?.request.params.get('start'))).toBe('2026-11-24T14:00:00.000Z');
  });

  it('UX-1 · a start typed as 1400 is taken as 14:00', async () => {
    await search({ ...tomorrowAt2, start: '1400' });

    expect(instant(searches()[0]?.request.params.get('start'))).toBe('2026-11-24T14:00:00.000Z');
  });

  it('UX-1 · a date typed as 31/02/2027 is refused with Enter a date as dd/mm/yyyy, and no search is sent', async () => {
    await search({ ...tomorrowAt2, date: '31/02/2027' });

    const date = s.control(form(), 'Date');
    expect(date.getAttribute('aria-invalid')).toBe('true');
    expect(s.describedBy(date)).toContain('Enter a date as dd/mm/yyyy');
    expect(searches().length, 'GET /api/availability requests').toBe(0);
  });

  it('UX-1 · a start typed as 14:10 is refused with Times are on the quarter hour, e.g. 14:15, and no search is sent', async () => {
    await search({ ...tomorrowAt2, start: '14:10' });

    const start = s.control(form(), 'Start');
    expect(start.getAttribute('aria-invalid')).toBe('true');
    expect(s.describedBy(start)).toContain('Times are on the quarter hour, e.g. 14:15');
    expect(searches().length, 'GET /api/availability requests').toBe(0);
  });

  it('UX-2 · the results region is aria-busy while the search is in flight, and not after', async () => {
    await search(tomorrowAt2);
    expect(results()?.getAttribute('aria-busy')).toBe('true');

    s.mustFind(searches()[0], 'the search').flush([result(resources.kew)]);
    await s.settle();

    expect(results()?.getAttribute('aria-busy')).not.toBe('true');
  });

  it('RES-3 · the results are exactly the resources the API returned, in its order, each with its seats', async () => {
    await search({ ...tomorrowAt2, start: '15:00', end: '16:00' });
    s.mustFind(searches()[0], 'the search').flush([result(resources.kew), result(resources.thames)]);
    await s.settle();

    expect(cards().length, 'resource cards').toBe(2);
    expect(words(cards()[0])).toContain('Kew');
    expect(words(cards()[0])).toContain('6');
    expect(words(cards()[1])).toContain('Thames');
    expect(words(cards()[1])).toContain('8');
  });

  it('RES-3 · each result offers Book <name> that opens /book for that resource, the slot as UTC instants, and the people', async () => {
    await search(tomorrowAt2);
    s.mustFind(searches()[0], 'the search').flush([result(resources.kew)]);
    await s.settle();

    const book = s.mustFind(s.links(results(), /^Book Kew\b/)[0], 'the Book Kew link');
    const href = new URL(book.getAttribute('href') ?? '', 'http://localhost/');
    expect(href.pathname).toBe('/book');
    expect(href.searchParams.get('resourceId')).toBe(resources.kew.id);
    expect(instant(href.searchParams.get('start'))).toBe('2026-11-24T14:00:00.000Z');
    expect(instant(href.searchParams.get('end'))).toBe('2026-11-24T15:00:00.000Z');
    expect(href.searchParams.get('attendees')).toBe('6');
  });

  it('RES-3 · no free room shows the empty state, not a list', async () => {
    await search({ ...tomorrowAt2, features: ['Screen', 'VideoConference'] });
    s.mustFind(searches()[0], 'the search').flush([]);
    await s.settle();

    expect(cards().length).toBe(0);
    expect(results()?.querySelector('[data-comp^="empty-state"]'), 'the empty state').toBeTruthy();
  });

  // Finding F4/11 (F4-11.1, F4-11.2): the empty state names a feature by its display label (ROOM_FEATURES), never the
  // wire value, word for word as the signed docs/design/screens/find/empty.html.
  const emptyState = () => results()?.querySelector('[data-comp^="empty-state"]');
  async function noRoomWithScreenAndVideoConference() {
    await search({ ...tomorrowAt2, features: ['Screen', 'VideoConference'] });
    s.mustFind(searches()[0], 'the search').flush([]);
    await s.settle();
    return s.mustFind(emptyState(), 'the empty state');
  }

  it('RES-3 · Finding F4/11 · the empty state’s button reads Find rooms without Video conference, and no VideoConference shows', async () => {
    const empty = await noRoomWithScreenAndVideoConference();

    expect(words(empty.querySelector('button, a.k-button')), 'the empty-state button').toBe('Find rooms without Video conference');
    expect(words(empty), 'the empty state’s text').not.toContain('VideoConference');
  });

  it('RES-3 · Finding F4/11 · the empty state’s heading reads No room with Screen and Video conference is free 14:00–15:00 for 6. Untick Video conference or try another time.', async () => {
    const empty = await noRoomWithScreenAndVideoConference();

    expect(words(empty.querySelector('.k-empty-state__title')), 'the empty-state heading')
      .toBe('No room with Screen and Video conference is free 14:00–15:00 for 6. Untick Video conference or try another time.');
  });

  // F3/11: a failed read is shown as failed, with its trace ID, never as "0 rooms free".
  it('RES-3 · a failed search shows The free rooms didn’t load. with the trace ID and Search again, never an empty result', async () => {
    await search(tomorrowAt2);
    s.mustFind(searches()[0], 'the search').flush(serverError('00-f4-find-500'), { status: 500, statusText: 'Server Error' });
    await s.settle();

    const alert = s.mustFind(results()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('The free rooms didn’t load.');
    expect(words(alert)).toContain('Trace ID 00-f4-find-500');
    expect(s.button(alert, /^Search again$/)).toBeTruthy();
    expect(results()?.querySelector('[data-comp^="empty-state"]')).toBeNull();
  });

  // F5 (CON-4, CON-10): the signed out-of-hours state (docs/design/screens/find/out-of-hours.html, variant
  // find-out-of-hours: Room, Tue 24/11/2026 18:00–20:00 for 6 with Screen, no result). Its window words are the API's:
  // GET /api/resource-types/Room/rules, the Room defaults in words (api-contract C8.5, F5 David 2026-11-20), here the
  // red API's words for the seed's Room defaults (TypeRulesAndPreviewEndpointTests). The screen holds no window of its
  // own (CON-10: never words of the web's own).
  // Finding F5/4 (api-contract C8.5 as changed by David, 2026-11-20): the read carries the asked `start` and `end`, and
  // its CON-4 item answers whether that slot is outside the window (`outside`) and that day's `opens` and `closes`
  // (London HH:mm, null on a closed day). The screen decides nothing from the words (web-architecture C4.3).
  interface Con4Verdict { outside: boolean; opens: string | null; closes: string | null }
  const roomTypeRules = (verdict: Con4Verdict) => [
    { ruleId: 'CON-1', text: 'Max 4 h' }, { ruleId: 'CON-3', text: 'Book up to 60 days ahead' },
    { ruleId: 'CON-4', text: 'Mon–Fri 08:00–19:00', ...verdict },
  ];
  const TYPE_RULES_PATH = '/api/resource-types/Room/rules';
  /** Every GET of the Room type rules, with or without a query (in HttpParams or in the URL itself). */
  const typeRuleReads = () => backend.match((r) => r.method === 'GET' && new URL(r.urlWithParams, 'http://localhost/').pathname === TYPE_RULES_PATH);
  /** The query a type-rules read carried, its instants as UTC ISO strings. */
  const queryOf = (read: { request: { urlWithParams: string } }) => {
    const query = new URL(read.request.urlWithParams, 'http://localhost/').searchParams;
    return { start: instant(query.get('start')), end: instant(query.get('end')) };
  };
  /** The type-rules reads that carry the asked slot (api-contract C8.5 `?start=&end=`). */
  const typeRuleReadsFor = (start: string, end: string) =>
    typeRuleReads().filter((read) => queryOf(read).start === start && queryOf(read).end === end);
  const outOfHoursStrip = () => results()?.querySelector('[data-comp="availability-strip · pattern · out-of-hours"]') ?? null;

  it('CON-10 · no room 18:00–20:00 reads GET /api/resource-types/Room/rules and words the out-of-hours line with the CON-4 text the API sent, naming CON-4', async () => {
    await search({ ...tomorrowAt2, start: '18:00', end: '20:00' });
    s.mustFind(searches()[0], 'the search').flush([]);
    await s.settle();

    const reads = typeRuleReadsFor('2026-11-24T18:00:00.000Z', '2026-11-24T20:00:00.000Z');
    expect(reads.length, 'GET /api/resource-types/Room/rules?start=2026-11-24T18:00:00.000Z&end=2026-11-24T20:00:00.000Z requests').toBe(1);
    expect(words(results()), 'no window words before the API sent them').not.toContain('Mon–Fri 08:00–19:00');
    reads[0].flush(roomTypeRules({ outside: true, opens: '08:00', closes: '19:00' }));
    await s.settle();

    expect(words(results())).toContain('No room can be booked 18:00–20:00.');
    expect(words(results())).toContain('Rooms can be booked Mon–Fri 08:00–19:00; 18:00–20:00 runs outside it. Move it inside those hours.');
    expect(words(results())).toContain('CON-4');
    expect(cards().length, 'resource cards').toBe(0);
  });

  // F5-4.6: a closed day. Saturday 28/11/2026 10:00–11:00 sits inside 08:00–19:00 by the clock, so only the API's
  // verdict can say it is outside. With opens and closes null there are no hours to draw: no strip bar, no sub-line.
  it('CON-4 · F5-4.6 · Saturday 28/11/2026 10:00–11:00 sends the asked instants on the rules read and, with CON-4 outside, shows the out-of-hours line naming CON-4 and no strip bar', async () => {
    await search({ ...tomorrowAt2, date: '28/11/2026', start: '10:00', end: '11:00' });
    s.mustFind(searches()[0], 'the search').flush([]);
    await s.settle();

    const read = s.mustFind(typeRuleReads()[0], 'the GET /api/resource-types/Room/rules read');
    const query = queryOf(read);
    read.flush(roomTypeRules({ outside: true, opens: null, closes: null }));
    await s.settle();

    expect(query, 'the rules read carries the asked slot as UTC instants').toEqual({ start: '2026-11-28T10:00:00.000Z', end: '2026-11-28T11:00:00.000Z' });
    expect(words(results())).toContain('No room can be booked 10:00–11:00.');
    expect(words(results())).toContain('Rooms can be booked Mon–Fri 08:00–19:00; 10:00–11:00 runs outside it. Move it inside those hours.');
    expect(words(results())).toContain('CON-4');
    expect(results()?.querySelector('.k-availability-strip__bar'), 'the strip bar on a closed day').toBeNull();
    expect(words(results()), 'opening hours on a closed day').not.toContain('rooms open');
    expect(results()?.querySelector('[data-comp^="empty-state"]'), 'the plain empty state').toBeNull();
    expect(cards().length, 'resource cards').toBe(0);
  });

  // F5-4.7: the words alone never decide. 18:00–20:00 reads as past 19:00 by the words, but the API says it is not
  // outside, so the screen shows the plain empty state and no out-of-hours line.
  it('CON-4 · F5-4.7 · Tuesday 24/11/2026 18:00–20:00 with CON-4 outside false shows the plain empty state and no out-of-hours line or strip', async () => {
    await search({ ...tomorrowAt2, start: '18:00', end: '20:00' });
    s.mustFind(searches()[0], 'the search').flush([]);
    await s.settle();

    s.mustFind(typeRuleReads()[0], 'the GET /api/resource-types/Room/rules read')
      .flush(roomTypeRules({ outside: false, opens: '08:00', closes: '19:00' }));
    await s.settle();

    const empty = s.mustFind(results()?.querySelector('[data-comp^="empty-state"]'), 'the plain empty state');
    expect(words(empty.querySelector('.k-empty-state__title')), 'the empty-state heading')
      .toBe('No room with Screen is free 18:00–20:00 for 6. Untick Screen or try another time.');
    expect(words(results()), 'the out-of-hours line').not.toContain('can be booked');
    expect(words(results()), 'the out-of-hours line').not.toContain('runs outside it');
    expect(outOfHoursStrip(), 'the out-of-hours strip').toBeNull();
  });

  // Reviewer R3 (docs/trace/F5/verdicts/1-reviewer.json; web-architecture C7; lesson F3/11): a failed rules read is
  // shown as failed, with the API's trace ID, never swallowed into the plain empty state as if nothing were wrong. No
  // signed screen words this failure's title, so only the C7 treatment (an error alert carrying the trace ID) is
  // checked, not its words.
  it('CON-10 · F5/R3 · a failed GET /api/resource-types/Room/rules shows an error alert with the trace ID, not only the plain empty state', async () => {
    await search({ ...tomorrowAt2, start: '18:00', end: '20:00' });
    s.mustFind(searches()[0], 'the search').flush([]);
    await s.settle();

    s.mustFind(typeRuleReads()[0], 'the GET /api/resource-types/Room/rules read')
      .flush(serverError('00-f5-type-rules-500'), { status: 500, statusText: 'Server Error' });
    await s.settle();

    const alert = s.mustFind(results()?.querySelector('[data-comp="inline-alert · pattern · error"]'), 'the error alert');
    expect(alert.getAttribute('role'), 'the alert is announced').toBe('alert');
    expect(words(alert)).toContain('Trace ID 00-f5-type-rules-500');
    expect(outOfHoursStrip(), 'the out-of-hours strip').toBeNull();
  });
});

// F7 (assistant C7, web-architecture C8; AGENT-4): the assistant's `navigate /search` opens this screen with the
// search it ran as the query (type, start and end as UTC instants, attendees, features), and the screen shows those
// results: it fills its fields from the query and sends that search itself. A `highlightSlot` from the follow store
// outlines the proposed resource's card (the signed assistant proposal state: `resource-card · pattern · highlighted`,
// "Proposed by the assistant: 14:00–15:00"); the screen reads the store's signal and knows nothing else of the
// assistant. Sam Okafor at the design now; the results are seed.json's Kew and Thames.
describe('Find, opened by the assistant', () => {
  asAnEnUsBrowserInNewYork();

  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<unknown>>;

  beforeEach(() => {
    sessionStorage.clear();
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(DESIGN_NOW));
  });

  afterEach(() => vi.useRealTimers());

  const ASSISTANT_SEARCH = '/find?type=Room&start=2026-11-24T14:00:00Z&end=2026-11-24T15:00:00Z&attendees=6&features=Screen';

  async function open(url = ASSISTANT_SEARCH) {
    ({ backend, s } = await openRouted('find', Find, url, sessionOf(users.sam)));
  }

  const form = () => s.region('search-form');
  const results = () => s.region('results');
  const searches = () => backend.match(isGet('/api/availability'));
  const cardOf = (name: string) => [...(results()?.querySelectorAll('[data-comp^="resource-card"]') ?? [])]
    .find((card) => words(card.querySelector('.k-resource-card__name')) === name) ?? null;

  async function answerWithKewAndThames() {
    const sent = searches();
    s.mustFind(sent[0], 'the search the query asks for').flush([result(resources.kew), result(resources.thames)]);
    for (const extra of sent.slice(1)) extra.flush([]);
    await s.settle();
  }

  it('AGENT-4 · /find with the assistant’s query sends that search: one GET /api/availability with exactly its type, instants, attendees and features', async () => {
    await open();

    const sent = searches();
    expect(sent.length, 'GET /api/availability requests').toBe(1);
    const query = queryOf(sent[0].request);
    expect({ ...query, start: instant(query['start']), end: instant(query['end']) }).toStrictEqual({
      type: 'Room', start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: '6', features: 'Screen',
    });
    sent[0].flush([result(resources.kew)]);
  });

  it('AGENT-4 · /find with the assistant’s query fills the fields with it in UK form: Room, 24/11/2026, 14:00, 15:00, 6, Screen ticked', async () => {
    await open();
    await answerWithKewAndThames();

    expect((s.control(form(), 'Type') as unknown as HTMLSelectElement).value).toBe('Room');
    expect(s.control(form(), 'Date').value).toBe('24/11/2026');
    expect(s.control(form(), 'Start').value).toBe('14:00');
    expect(s.control(form(), 'End').value).toBe('15:00');
    expect(s.control(form(), 'People').value).toBe('6');
    const ticked = [...(form()?.querySelectorAll<HTMLInputElement>('input[type="checkbox"]') ?? [])].filter((box) => box.checked).map((box) => box.value);
    expect(ticked).toStrictEqual(['Screen']);
  });

  it('AGENT-4 · the follow store’s highlight outlines the proposed card, Kew, as "Proposed by the assistant: 14:00–15:00", and no other', async () => {
    await open();
    await answerWithKewAndThames();

    TestBed.inject(UiFollowStore).apply([kewHighlight as unknown as UiAction]);
    await s.settle();

    const kew = s.mustFind(cardOf('Kew'), 'Kew’s card');
    expect(kew.getAttribute('data-comp')).toBe('resource-card · pattern · highlighted');
    expect(kew.classList.contains('k-resource-card--highlighted'), 'Kew’s card class').toBe(true);
    expect(words(kew)).toContain('Proposed by the assistant: 14:00–15:00');
    const thames = s.mustFind(cardOf('Thames'), 'Thames’s card');
    expect(thames.getAttribute('data-comp')).toBe('resource-card · pattern · default');
    expect(words(thames)).not.toContain('Proposed by the assistant');
  });
});
