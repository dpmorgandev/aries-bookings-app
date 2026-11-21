import { HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { UiFollowStore } from '../../../core/follow/ui-follow.store';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { PERIOD, allResources, ids, roomInsights, utilisation, weekendInsights, weekendRows } from '../../../../testing/f6-utilisation';
import { cellOf, choose, controlNamed, isGet, queryOf, rowNames } from '../../../../testing/requests';
import { openRouted } from '../../../../testing/routed';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { AdminUtilisation } from './admin-utilisation';

// UTIL-1, UTIL-3, UTIL-4 and UX-1 on the admin-utilisation screen (docs/design/screens/admin-utilisation), opened as
// Priya Shah at /admin/utilisation. "Now" is the design now, Mon 23/11/2026 10:00 London, so the screen opens on the
// last 4 full weeks, 26/10/2026–22/11/2026, as the signed ready page and derived.json's period do. The API's answers
// are derived.json's figures (api-contract C8.7); the screen shows them and computes none (web-architecture C4.3): a
// ratio is shown as a whole percentage, a null as —. Queries are compared exactly (F3/8). The browser is en-US in New
// York (UX-1).
const TABLE = '/api/utilisation';
const INSIGHTS = '/api/utilisation/insights';

describe('AdminUtilisation', () => {
  asAnEnUsBrowserInNewYork();

  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<unknown>>;

  beforeEach(() => {
    sessionStorage.clear();
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });

  afterEach(() => vi.useRealTimers());

  async function open(url = '/admin/utilisation') {
    ({ backend, s } = await openRouted('admin/utilisation', AdminUtilisation, url, sessionOf(users.priya)));
  }

  /** Answers every pending utilisation and insights read (and the resources list, if the screen reads it). */
  async function answer(rows: object = utilisation, insights: object = roomInsights) {
    for (const r of backend.match(isGet(TABLE))) r.flush(rows);
    for (const r of backend.match(isGet(INSIGHTS))) r.flush(insights);
    for (const r of backend.match(isGet('/api/resources'))) r.flush({ items: allResources, page: 1, pageSize: 100, totalCount: allResources.length });
    await s.settle();
  }

  const filter = () => s.region('period-filter');
  const tableRegion = () => s.region('utilisation-table');
  const table = () => tableRegion()?.querySelector('table') ?? null;
  const insights = () => s.region('insights');
  /** One of the insight lists (the kit's ranking-list), by its title. */
  const ranking = (title: string) => s.mustFind(
    [...(insights()?.querySelectorAll('[data-comp^="ranking-list"]') ?? [])].find((el) => words(el.querySelector('.k-ranking-list__title')) === title),
    `the ${title} list`,
  );
  const itemsOf = (list: Element) => [...list.querySelectorAll('.k-ranking-list__item')];
  const namesOf = (list: Element) => itemsOf(list).map((item) => words(item.querySelector('.k-ranking-list__name')));

  async function changePeriod(from: string, to: string, type?: string) {
    s.type(s.control(filter(), 'From'), from);
    s.type(s.control(filter(), 'To'), to);
    if (type) choose(s.control(filter(), 'Type') as unknown as HTMLSelectElement, type);
    await s.settle();
    s.button(filter(), /^Change period$/).click();
    await s.settle();
  }

  it('UTIL-1 · opens on the last 4 full weeks: one GET /api/utilisation?from=2026-10-26&to=2026-11-22, no type', async () => {
    await open();

    const reads = backend.match(isGet(TABLE));
    expect(reads.length, 'GET /api/utilisation requests').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ from: PERIOD.from, to: PERIOD.to });
  });

  it('UTIL-3 · reads the room insights of the same period: GET /api/utilisation/insights?from=2026-10-26&to=2026-11-22&type=Room', async () => {
    await open();

    const reads = backend.match(isGet(INSIGHTS));
    expect(reads.length, 'GET /api/utilisation/insights requests').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ from: PERIOD.from, to: PERIOD.to, type: 'Room' });
  });

  it('UX-1 · the period filter shows From 26/10/2026 and To 22/11/2026 under an en-US browser in New York', async () => {
    await open();
    await answer();

    expect(s.control(filter(), 'From').value).toBe(PERIOD.fromShown);
    expect(s.control(filter(), 'To').value).toBe(PERIOD.toShown);
  });

  // London's date, not the UTC one: 23:30Z on Sun 13/06/2027 is already Mon 14/06/2027 00:30 in London (BST), so the
  // last 4 full weeks end on Sun 13/06/2027, the same Monday rule as the design now.
  it('UTIL-1 · on Mon 14/06/2027 00:30 London (23:30Z on the Sunday, BST) it opens on 17/05/2027–13/06/2027', async () => {
    vi.setSystemTime(new Date('2027-06-13T23:30:00Z'));
    await open();

    const reads = backend.match(isGet(TABLE));
    expect(reads.length, 'GET /api/utilisation requests').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ from: '2027-05-17', to: '2027-06-13' });
  });

  it('UTIL-1 · lists every resource the API sent, in the API’s order', async () => {
    await open();
    await answer();

    expect(rowNames(table())).toEqual(utilisation.map((row) => row.resourceName));
  });

  it('UTIL-1 · Board Room shows the API’s figures: 122.5 booked h of 220 open h, 56% booked, 63 bookings', async () => {
    await open();
    await answer();

    const board = { name: 'Board Room' };
    expect(cellOf(table(), board, 'Booked h')).toBe('122.5');
    expect(cellOf(table(), board, 'Open h')).toBe('220');
    expect(cellOf(table(), board, 'Booked')).toBe('56%');
    expect(cellOf(table(), board, 'Bookings')).toBe('63');
  });

  it('UTIL-4 · seats used is the API’s seatUtilisation as a percentage: Board Room 27%, Focus Pod 1 76%, Hampstead 70%, Van 67%', async () => {
    await open();
    await answer();

    expect(cellOf(table(), { name: 'Board Room' }, 'Seats used')).toBe('27%');
    expect(cellOf(table(), { name: 'Focus Pod 1' }, 'Seats used')).toBe('76%');
    expect(cellOf(table(), { name: 'Hampstead' }, 'Seats used')).toBe('70%');
    expect(cellOf(table(), { name: 'Van' }, 'Seats used')).toBe('67%');
  });

  it('UTIL-1 · the cars’ open hours are the API’s 672, never a room’s window: Pool Car 1 6% booked of 672 h', async () => {
    await open();
    await answer();

    expect(cellOf(table(), { name: 'Pool Car 1' }, 'Open h')).toBe('672');
    expect(cellOf(table(), { name: 'Pool Car 1' }, 'Booked')).toBe('6%');
  });

  // DT-33: a null is a dash, never 0%, NaN or "null". Hampstead's weekend row has no open hours (rooms are Mon–Fri) and
  // no bookings, so the API sends both ratios null.
  it('UTIL-4 · a null utilisation or seatUtilisation shows —, never 0%, NaN or null', async () => {
    await open();
    const hampsteadWeekend = weekendRows.find((row) => row.resourceId === ids.hampstead);
    await answer(utilisation.map((row) => (row.resourceId === ids.hampstead ? hampsteadWeekend : row)));

    const hampstead = { name: 'Hampstead' };
    expect(cellOf(table(), hampstead, 'Booked')).toBe('—');
    expect(cellOf(table(), hampstead, 'Seats used')).toBe('—');
    expect(words(table())).not.toMatch(/NaN|null|undefined/);
  });

  it('UTIL-1 · Change period sends exactly from, to and type: 02/11/2026–15/11/2026, Room, to both reads', async () => {
    await open();
    await answer();

    await changePeriod('02/11/2026', '15/11/2026', 'Room');

    const tableReads = backend.match(isGet(TABLE));
    const insight = backend.match(isGet(INSIGHTS));
    expect(tableReads.length, 'GET /api/utilisation requests after Change period').toBe(1);
    expect(queryOf(tableReads[0].request)).toStrictEqual({ from: '2026-11-02', to: '2026-11-15', type: 'Room' });
    expect(insight.length, 'GET /api/utilisation/insights requests after Change period').toBe(1);
    expect(queryOf(insight[0].request)).toStrictEqual({ from: '2026-11-02', to: '2026-11-15', type: 'Room' });
  });

  it('UTIL-1 · Type Car asks the API for the cars of the same period: from, to and type=Car', async () => {
    await open();
    await answer();

    await changePeriod(PERIOD.fromShown, PERIOD.toShown, 'Car');

    const reads = backend.match(isGet(TABLE));
    expect(reads.length, 'GET /api/utilisation requests after Change period').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ from: PERIOD.from, to: PERIOD.to, type: 'Car' });
  });

  it('UTIL-1 · the period read again after Change period is sent fresh, never from a cache (UX-3)', async () => {
    await open();
    await answer();

    await changePeriod(PERIOD.fromShown, PERIOD.toShown);

    const reads = backend.match(isGet(TABLE));
    expect(reads.length, 'a second GET /api/utilisation for the same period').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ from: PERIOD.from, to: PERIOD.to });
  });

  it('UX-1 · From typed as 31/02/2026 is not a date: Change period sends no read', async () => {
    await open();
    await answer();
    s.type(s.control(filter(), 'From'), '31/02/2026');
    await s.settle();
    s.button(filter(), /^Change period$/).click();
    await s.settle();

    expect(backend.match(isGet(TABLE)).length, 'GET /api/utilisation requests after an impossible date').toBe(0);
    expect(s.control(filter(), 'From').getAttribute('aria-invalid')).toBe('true');
  });

  it('UX-2 · the utilisation table is aria-busy while its read is in flight, and not after', async () => {
    await open();
    expect(tableRegion()?.getAttribute('aria-busy'), 'while GET /api/utilisation is in flight').toBe('true');

    await answer();

    expect(tableRegion()?.getAttribute('aria-busy')).not.toBe('true');
    expect(rowNames(table()).length, 'rows once the read answered').toBe(utilisation.length);
  });

  it('UTIL-1 · nothing booked in the period (Sat 21/11–Sun 22/11/2026): No bookings in this period. Choose another period., no table of 0%', async () => {
    await open();
    await answer(weekendRows, weekendInsights);

    const empty = s.mustFind(tableRegion()?.querySelector('[data-comp^="empty-state"]'), 'the empty state');
    expect(words(empty.querySelector('.k-empty-state__title'))).toBe('No bookings in this period. Choose another period.');
    expect(table(), 'a table of zeros').toBeFalsy();
    expect(controlNamed(empty, /^Show the last 4 weeks$/), 'the empty state’s way back').toBeTruthy();
  });

  // F3/11: a failed read is shown as failed, with its trace ID, never as an empty period.
  it('UTIL-1 · a failed read shows The utilisation figures didn’t load. with the trace ID, and Load utilisation again reads again', async () => {
    await open();
    for (const r of backend.match(isGet(TABLE))) r.flush({ type: '/problems/server-error', title: 'Something went wrong', status: 500, traceId: '00-f6-util-500' }, { status: 500, statusText: 'Server Error' });
    for (const r of backend.match(isGet(INSIGHTS))) r.flush(roomInsights);
    await s.settle();

    const alert = s.mustFind(tableRegion()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('The utilisation figures didn’t load.');
    expect(words(alert)).toContain('Trace ID 00-f6-util-500');
    expect(words(tableRegion())).not.toContain('No bookings in this period.');

    s.button(alert, /^Load utilisation again$/).click();
    await s.settle();
    expect(backend.match(isGet(TABLE)).length, 'GET /api/utilisation after Load utilisation again').toBe(1);
  });

  it('UTIL-3 · Most used lists the API’s mostUsed in its order, each with its % booked, hours and seats used', async () => {
    await open();
    await answer();

    const most = ranking('Most used');
    expect(namesOf(most)).toEqual(roomInsights.mostUsed.map((row) => row.resourceName));
    const first = words(itemsOf(most)[0]);
    expect(first).toContain('66% booked');
    expect(first).toContain('145 / 220 h');
    expect(first).toContain('76% seats used');
  });

  it('UTIL-3 · Least used lists the API’s leastUsed in its order: Hampstead first at 7% booked', async () => {
    await open();
    await answer();

    const least = ranking('Least used');
    expect(namesOf(least)).toEqual(['Hampstead', 'Kew', 'Thames', 'Board Room', 'Focus Pod 2']);
    expect(words(itemsOf(least)[0])).toContain('7% booked');
  });

  it('UTIL-4 · Booked, half empty lists the API’s halfEmpty: Board Room, 56% booked, 122.5 / 220 h, 27% seats used', async () => {
    await open();
    await answer();

    const half = ranking('Booked, half empty');
    expect(namesOf(half)).toEqual(['Board Room']);
    const board = words(itemsOf(half)[0]);
    expect(board).toContain('56% booked');
    expect(board).toContain('122.5 / 220 h');
    expect(board).toContain('27% seats used');
  });

  // The red Api.Tests read dayOfWeek as ISO (1 = Mon … 7 = Sun) and pin no order, so the answer here is sent in reverse
  // and each figure must still land in its own weekday column and London hour row.
  it('UTIL-3 · peak hours put each booked-hours figure in its weekday column and hour row, whatever order the API sends: Thu 11:00 16.75, Mon 08:00 4', async () => {
    await open();
    await answer(utilisation, { ...roomInsights, peakHours: [...roomInsights.peakHours].reverse() });

    const bars = s.mustFind(insights()?.querySelector('[data-comp^="hour-bars"] table'), 'the peak hours table');
    expect(cellOf(bars, { name: '11:00' }, 'Thu')).toBe('16.75');
    expect(cellOf(bars, { name: '08:00' }, 'Mon')).toBe('4');
    expect(cellOf(bars, { name: '11:00' }, 'Wed')).toBe('15');
  });

  // --- F7: AGENT-5 (assistant C7; the signed ready state's ask-assistant region) -------------------------------------
  // The assistant's utilisation tools navigate here with `?from=&to=&type=` (office dates, AssistantUiActionsTests), and
  // the screen reads that period. The ask-assistant region ("Ask the assistant about this period") is signed in ready
  // only (F6/10): not while the figures load, not on a failed read, not for an empty period. Pressed, it hands the
  // follow store a question naming the period on screen, in UK form, and opens the panel; it sends nothing itself.
  const askRegion = () => s.region('ask-assistant');
  const ASK = /^Ask the assistant about this period$/;

  it('AGENT-5 · opened by the assistant at ?from=2026-11-02&to=2026-11-29&type=Room, both reads ask for exactly that period and type', async () => {
    await open('/admin/utilisation?from=2026-11-02&to=2026-11-29&type=Room');

    const tableReads = backend.match(isGet(TABLE));
    const insightReads = backend.match(isGet(INSIGHTS));
    expect(tableReads.length, 'GET /api/utilisation requests').toBe(1);
    expect(queryOf(tableReads[0].request)).toStrictEqual({ from: '2026-11-02', to: '2026-11-29', type: 'Room' });
    expect(insightReads.length, 'GET /api/utilisation/insights requests').toBe(1);
    expect(queryOf(insightReads[0].request)).toStrictEqual({ from: '2026-11-02', to: '2026-11-29', type: 'Room' });
    tableReads.forEach((r) => r.flush(utilisation));
    insightReads.forEach((r) => r.flush(roomInsights));
    await s.settle();
    expect(s.control(filter(), 'From').value).toBe('02/11/2026');
    expect(s.control(filter(), 'To').value).toBe('29/11/2026');
  });

  it('AGENT-5 · Ask the assistant about this period opens the panel with a question naming 26/10/2026 and 22/11/2026, and sends nothing', async () => {
    await open();
    await answer();

    s.button(askRegion(), ASK).click();
    await s.settle();

    const follow = TestBed.inject(UiFollowStore);
    expect(follow.panelOpen(), 'the panel').toBe(true);
    const question = follow.draft() ?? '';
    expect(question, 'the question').toContain(PERIOD.fromShown);
    expect(question, 'the question').toContain(PERIOD.toShown);
    expect(backend.match((r) => r.url.startsWith('/api/assistant/')).length, 'assistant calls').toBe(0);
  });

  it('AGENT-5 · F6/10 · ask-assistant is not drawn while the figures load, and is once they are in', async () => {
    await open();
    expect(askRegion(), 'ask-assistant while loading').toBeNull();

    await answer();

    expect(s.buttons(askRegion(), ASK).length, 'ask-assistant once ready').toBe(1);
  });

  it('AGENT-5 · F6/10 · ask-assistant is not drawn for a failed read, and is once Load utilisation again brings the figures', async () => {
    await open();
    for (const r of backend.match(isGet(TABLE))) r.flush({ type: '/problems/server-error', title: 'Something went wrong', status: 500, traceId: '00-f6-util-500' }, { status: 500, statusText: 'Server Error' });
    for (const r of backend.match(isGet(INSIGHTS))) r.flush(roomInsights);
    await s.settle();
    expect(askRegion(), 'ask-assistant on a failed read').toBeNull();

    s.button(tableRegion(), /^Load utilisation again$/).click();
    await s.settle();
    await answer();

    expect(s.buttons(askRegion(), ASK).length, 'ask-assistant once ready').toBe(1);
  });

  it('AGENT-5 · F6/10 · ask-assistant is not drawn for an empty period (21/11–22/11/2026), and is once a period with figures is shown', async () => {
    await open();
    await answer();
    await changePeriod('21/11/2026', '22/11/2026');
    await answer(weekendRows, weekendInsights);
    expect(askRegion(), 'ask-assistant for an empty period').toBeNull();

    await changePeriod(PERIOD.fromShown, PERIOD.toShown);
    await answer();

    expect(s.buttons(askRegion(), ASK).length, 'ask-assistant once ready').toBe(1);
  });
});
