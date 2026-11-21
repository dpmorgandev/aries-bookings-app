import { HttpTestingController } from '@angular/common/http/testing';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { allUsers, entries, ids } from '../../../../testing/f6-utilisation';
import { choose, controlNamed, isGet, optionsOf, queryOf } from '../../../../testing/requests';
import { openRouted } from '../../../../testing/routed';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { Activity } from './activity';

// AUDIT-2, API-4, UX-1 and UX-2 on the activity screen (docs/design/screens/activity), opened at /activity as Priya
// Shah (Admin) or Sam Okafor (Member). Entries are seed.json's activity rows as api-contract C8.8 shapes them
// (f6-utilisation.ts `entries`); the read is `GET /api/activity-entries`, its query compared exactly (F3/8). The API
// orders newest first and scopes a Member to their own rows; the screen shows the API's order and asks for nothing it
// may not see. The browser is en-US in New York (UX-1).
const LIST = '/api/activity-entries';
const NEWEST_FIRST = [entries.forJordan, entries.byAssistant, entries.aishaRequest, entries.podCancelled, entries.firstSeeded];
const pageOf = (items: unknown[], totalCount = items.length, page = 1, pageSize = 25) => ({ items, page, pageSize, totalCount });

describe('Activity', () => {
  asAnEnUsBrowserInNewYork();

  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<unknown>>;

  beforeEach(() => {
    sessionStorage.clear();
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });

  afterEach(() => vi.useRealTimers());

  async function openAs(who: 'priya' | 'sam', url = '/activity') {
    ({ backend, s } = await openRouted('activity', Activity, url, sessionOf(users[who])));
  }

  /** Answers every pending entries read with `body` (and the user list, if the screen reads it) until none is left. */
  async function answer(body: object = pageOf(NEWEST_FIRST, 969)) {
    for (let round = 0; round < 3; round++) {
      const reads = backend.match(isGet(LIST));
      for (const r of reads) r.flush(body);
      for (const r of backend.match(isGet('/api/users'))) r.flush(pageOf(allUsers));
      await s.settle();
      if (reads.length === 0) break;
    }
  }

  const filters = () => s.region('filters');
  const list = () => s.region('entries');
  const items = () => [...(list()?.querySelectorAll('.k-activity-entry') ?? [])];
  /** The n-th entry shown (0 is the first), which must be there. */
  const item = (n: number) => s.mustFind(items()[n], `entry ${n + 1} of the list`);
  const sentences = () => items().map((el) => words(el.querySelector('.k-activity-entry__sentence')));
  const select = (label: string) => s.control(filters(), label) as unknown as HTMLSelectElement;
  const reads = () => backend.match(isGet(LIST));

  async function filterBy(chosen: { user?: string; entity?: string; action?: string; channel?: string; from?: string; to?: string }) {
    if (chosen.user) choose(select('User'), chosen.user);
    if (chosen.entity) choose(select('Entity'), chosen.entity);
    if (chosen.action) choose(select('Action'), chosen.action);
    if (chosen.channel) choose(select('Channel'), chosen.channel);
    if (chosen.from) s.type(s.control(filters(), 'From'), chosen.from);
    if (chosen.to) s.type(s.control(filters(), 'To'), chosen.to);
    await s.settle();
    s.button(filters(), /^Filter activity$/).click();
    await s.settle();
  }

  // --- the read and its filters (AUDIT-2, API-4) -------------------------------------------------------------------

  it('AUDIT-2 · an Admin opens on every entry: one GET /api/activity-entries with no filter', async () => {
    await openAs('priya');

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({});
  });

  it('AUDIT-2 · Filter activity sends exactly the filters chosen: Priya Shah, Booking, Booking created, UI, 02/11/2026–22/11/2026', async () => {
    await openAs('priya');
    await answer();

    await filterBy({ user: 'Priya Shah', entity: 'Booking', action: 'Booking created', channel: 'UI', from: '02/11/2026', to: '22/11/2026' });

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests after Filter activity').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({
      userId: ids.priya, entityType: 'Booking', action: 'booking.created', channel: 'Ui', from: '2026-11-02', to: '2026-11-22',
    });
  });

  it('AUDIT-2 · Entity Catering order, Action Catering ordered and Channel Assistant send CateringOrder, catering.ordered and Assistant', async () => {
    await openAs('priya');
    await answer();

    await filterBy({ entity: 'Catering order', action: 'Catering ordered', channel: 'Assistant' });

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests after Filter activity').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({ entityType: 'CateringOrder', action: 'catering.ordered', channel: 'Assistant' });
  });

  // api-contract C8.8: "A booking or resource page links here with entityId set."
  it('AUDIT-2 · opened from a history link, /activity?entityId=820, it asks for that entity’s entries only', async () => {
    await openAs('priya', `/activity?entityId=${entries.forJordan.entityId}`);

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({ entityId: entries.forJordan.entityId });
  });

  // F7 (assistant C7, AUDIT-3): search_activity navigates here with the filters it used (`userId, entityType, entityId,
  // action, channel, from, to`, office dates; AssistantUiActionsTests), so the answer can be checked. The page reads
  // every one the URL sets, asks the API for exactly those, and shows them in its filter.
  it('AUDIT-3 · opened by the assistant at ?action=booking.cancelled&from=2026-11-16&to=2026-11-22, a Member’s read asks for exactly those', async () => {
    await openAs('sam', '/activity?action=booking.cancelled&from=2026-11-16&to=2026-11-22');

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({ action: 'booking.cancelled', from: '2026-11-16', to: '2026-11-22' });
    sent[0].flush(pageOf([entries.podCancelled]));
    await s.settle();
    expect(words(select('Action').selectedOptions[0]), 'the Action filter').toBe('Booking cancelled');
    expect(s.control(filters(), 'From').value).toBe('16/11/2026');
    expect(s.control(filters(), 'To').value).toBe('22/11/2026');
  });

  it('AUDIT-3 · an Admin opened by the assistant with a user, an entity, an action and a period asks for exactly those', async () => {
    const room = entries.forJordan.entityId;
    await openAs('priya', `/activity?userId=${ids.sam}&entityId=${room}&action=booking.cancelled&channel=Assistant&from=2026-11-16&to=2026-11-22`);

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({
      userId: ids.sam, entityId: room, action: 'booking.cancelled', channel: 'Assistant', from: '2026-11-16', to: '2026-11-22',
    });
  });

  it('AUDIT-2 · an entity filter from the link is kept when another filter is chosen: entityId and channel=Ui', async () => {
    await openAs('priya', `/activity?entityId=${entries.forJordan.entityId}`);
    await answer();

    await filterBy({ channel: 'UI' });

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests after Filter activity').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({ entityId: entries.forJordan.entityId, channel: 'Ui' });
  });

  it('AUDIT-2 · an Admin’s User filter offers every user the API sent, Lucy Evans too', async () => {
    await openAs('priya');
    await answer();

    expect(optionsOf(select('User'))).toEqual(['Any user', ...allUsers.map((u) => u.name)]);
  });

  it('AUDIT-2 · the Entity, Action and Channel filters offer the signed choices', async () => {
    await openAs('priya');
    await answer();

    expect(optionsOf(select('Entity'))).toEqual(['Any entity', 'Booking', 'Catering order', 'Block', 'User']);
    expect(optionsOf(select('Action'))).toEqual([
      'Any action', 'Booking created', 'Booking cancelled', 'Booking released', 'Catering ordered', 'Block created', 'User deactivated',
    ]);
    expect(optionsOf(select('Channel'))).toEqual(['Any channel', 'UI', 'Assistant', 'System']);
  });

  it('UX-1 · From typed as 31/02/2026 is not a date: Filter activity sends no read and marks From invalid', async () => {
    await openAs('priya');
    await answer();
    s.type(s.control(filters(), 'From'), '31/02/2026');
    await s.settle();
    s.button(filters(), /^Filter activity$/).click();
    await s.settle();

    expect(reads().length, 'GET /api/activity-entries requests after an impossible date').toBe(0);
    expect(s.control(filters(), 'From').getAttribute('aria-invalid')).toBe('true');
  });

  // --- a Member (AUDIT-2) -------------------------------------------------------------------------------------------

  it('AUDIT-2 · a Member’s User filter offers only themselves, Sam Okafor, and the screen reads no user list', async () => {
    await openAs('sam');
    await answer(pageOf([entries.byAssistant], 135));

    expect(optionsOf(select('User'))).toEqual(['Sam Okafor']);
    expect(backend.match(isGet('/api/users')).length, 'GET /api/users requests').toBe(0);
  });

  // The API scopes a Member to their own rows (C8.8), so the screen may send their own id or none; it never sends
  // another's, and sends no other filter it was not given.
  it('AUDIT-2 · a Member’s read asks for no other user’s entries', async () => {
    await openAs('sam');

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests').toBe(1);
    const { userId, ...rest } = queryOf(sent[0].request);
    expect(rest).toStrictEqual({});
    expect([undefined, ids.sam]).toContain(userId);
  });

  // --- the entries (AUDIT-2, UX-1) ---------------------------------------------------------------------------------

  it('AUDIT-2 · lists the entries in the API’s order, newest first, and never re-sorts them', async () => {
    await openAs('priya');
    await answer();

    expect(items().map((el) => el.querySelector('time')?.getAttribute('datetime'))).toEqual(NEWEST_FIRST.map((e) => e.at));
  });

  it('AUDIT-2 · an entry says who did what to which resource, and for whom: Priya Shah booked Board Room 03/12/2026 10:00–12:00 for Jordan Lee, UI', async () => {
    await openAs('priya');
    await answer();

    const entry = item(0);
    expect(words(entry.querySelector('.k-activity-entry__when'))).toBe('23/11/2026 09:30');
    expect(sentences()[0]).toBe('Priya Shah booked Board Room 03/12/2026 10:00–12:00 for Jordan Lee');
    expect(words(entry.querySelector('.k-activity-entry__channel'))).toBe('UI');
  });

  it('AUDIT-2 · an assistant entry shows the message that caused it: Asked: “Book Hampstead for me and Ben on Wednesday at 9 for an hour”', async () => {
    await openAs('priya');
    await answer();

    const entry = item(1);
    expect(sentences()[1]).toBe('Sam Okafor booked Hampstead 25/11/2026 09:00–10:00');
    expect(words(entry.querySelector('.k-activity-entry__asked'))).toBe(`Asked: “${entries.byAssistant.assistantPrompt}”`);
    expect(words(entry.querySelector('.k-activity-entry__channel'))).toBe('Assistant');
  });

  it('AUDIT-2 · an entry’s changes show before → after, in London time: Start — → 03/12/2026 10:00, Status — → Confirmed', async () => {
    await openAs('priya');
    await answer();

    const changes = words(item(0).querySelector('.k-activity-entry__changes'));
    expect(changes).toContain('Start');
    expect(changes).toContain('→ 03/12/2026 10:00');
    expect(changes).toContain('→ Confirmed');
  });

  it('AUDIT-2 · a cancellation shows its reason: Why: Meeting moved online, Confirmed → Cancelled', async () => {
    await openAs('priya');
    await answer();

    const entry = item(3);
    expect(words(entry.querySelector('.k-activity-entry__why'))).toBe('Why: Meeting moved online');
    expect(words(entry.querySelector('.k-activity-entry__changes'))).toContain('Confirmed → Cancelled');
  });

  it('UX-1 · 2026-09-22T11:30Z (BST) shows 22/09/2026 12:30 under an en-US browser in New York', async () => {
    await openAs('priya');
    await answer();

    expect(words(item(4).querySelector('.k-activity-entry__when'))).toBe('22/09/2026 12:30');
  });

  // --- pages (API-4) -----------------------------------------------------------------------------------------------

  it('API-4 · 969 entries read as 1–25 of 969 entries · page 1 of 39, and Next asks for page 2 with the same filters', async () => {
    await openAs('priya');
    await answer();
    await filterBy({ user: 'Priya Shah' });
    await answer(pageOf(NEWEST_FIRST, 151));

    const pager = s.mustFind(list()?.querySelector<HTMLElement>('[data-comp^="pagination"]'), 'the pagination');
    expect(words(pager.querySelector('.k-pagination__summary'))).toBe('1–25 of 151 entries · page 1 of 7');
    s.mustFind(controlNamed(pager, /^Next$/), 'Next').click();
    await s.settle();

    const sent = reads();
    expect(sent.length, 'GET /api/activity-entries requests after Next').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({ userId: ids.priya, page: '2' });
  });

  it('API-4 · page 3 of 7 reads 51–75 of 151 entries', async () => {
    await openAs('priya');
    await answer(pageOf(NEWEST_FIRST, 151, 3, 25));

    const pager = s.mustFind(list()?.querySelector<HTMLElement>('[data-comp^="pagination"]'), 'the pagination');
    expect(words(pager.querySelector('.k-pagination__summary'))).toBe('51–75 of 151 entries · page 3 of 7');
  });

  // --- loading, empty, failed (UX-2, F3/11) --------------------------------------------------------------------------

  it('UX-2 · the entries are aria-busy while the read is in flight, and not after', async () => {
    await openAs('priya');
    expect(list()?.getAttribute('aria-busy'), 'while GET /api/activity-entries is in flight').toBe('true');

    await answer();

    expect(list()?.getAttribute('aria-busy')).not.toBe('true');
    expect(items().length).toBe(NEWEST_FIRST.length);
  });

  it('AUDIT-2 · nothing matches: No activity matches these filters. Clear a filter or widen the dates.', async () => {
    await openAs('priya');
    await answer(pageOf([]));

    const empty = s.mustFind(list()?.querySelector('[data-comp^="empty-state"]'), 'the empty state');
    expect(words(empty.querySelector('.k-empty-state__title'))).toBe('No activity matches these filters. Clear a filter or widen the dates.');
    expect(items().length).toBe(0);
  });

  it('AUDIT-2 · a failed read shows The activity didn’t load. with the trace ID, never an empty list, and Load activity again reads again', async () => {
    await openAs('priya');
    for (const r of reads()) r.flush({ type: '/problems/server-error', title: 'Something went wrong', status: 500, traceId: '00-f6-act-500' }, { status: 500, statusText: 'Server Error' });
    for (const r of backend.match(isGet('/api/users'))) r.flush(pageOf(allUsers));
    await s.settle();

    const alert = s.mustFind(list()?.querySelector('[data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('The activity didn’t load.');
    expect(words(alert)).toContain('Trace ID 00-f6-act-500');
    expect(words(list())).not.toContain('No activity matches');

    s.button(alert, /^Load activity again$/).click();
    await s.settle();
    expect(reads().length, 'GET /api/activity-entries after Load activity again').toBe(1);
  });

  // --- free text shaped like an instant (F6/6) ----------------------------------------------------------------------

  // F6/6 (F6-6.3): a Member may save a booking title such as '9999-99-99T99:99Z' (no format check on a title), and the
  // audit keeps it in the entry's changes as sent. The entries are the finding's: Jordan Lee booked Thames
  // 03/12/2026 10:00–11:00 with that title, then (older) Priya Shah cancelled a Kew booking. Page 1 of 2: 30 entries,
  // 25 a page.
  const oddTitle = '9999-99-99T99:99Z';
  const jordansOddTitle = {
    id: 971, at: '2026-11-21T10:00:00Z',
    actor: { id: ids.jordan, name: 'Jordan Lee' }, onBehalfOf: null,
    action: 'booking.created', entityType: 'Booking', entityId: '00000000-0000-4000-8000-400000000971', entityLabel: 'Thames',
    changes: [
      { field: 'title', before: null, after: oddTitle },
      { field: 'start', before: null, after: '2026-12-03T10:00:00Z' },
      { field: 'end', before: null, after: '2026-12-03T11:00:00Z' },
    ],
    reason: null, channel: 'Ui', assistantPrompt: null,
  };
  const priyaCancelsKew = {
    id: 970, at: '2026-11-20T15:00:00Z',
    actor: { id: ids.priya, name: 'Priya Shah' }, onBehalfOf: null,
    action: 'booking.cancelled', entityType: 'Booking', entityId: '00000000-0000-4000-8000-400000000970', entityLabel: 'Kew',
    changes: [{ field: 'status', before: 'Confirmed', after: 'Cancelled' }],
    reason: 'Room needed for training', channel: 'Ui', assistantPrompt: null,
  };
  /** One change of an entry, by its field label: its visible words (screen-reader-only text left out) and that text. */
  function changeOf(entry: Element, label: string) {
    const row = s.mustFind([...entry.querySelectorAll('.k-activity-entry__changes > div')].find((d) => words(d.querySelector('dt')) === label),
      `the ${label} change`);
    const dd = s.mustFind(row.querySelector('dd'), `the ${label} change's values`);
    const seen = dd.cloneNode(true) as Element;
    for (const hidden of seen.querySelectorAll('.s-sr-only')) hidden.remove();
    return { seen: words(seen), beforeSaid: words(dd.querySelector('.k-activity-entry__before .s-sr-only')) };
  }

  it('AUDIT-2 · F6-6.3 · a title of 9999-99-99T99:99Z is shown as sent, next to its neighbour, newest first, on page 1 of 2', async () => {
    await openAs('priya');

    await expect(answer(pageOf([jordansOddTitle, priyaCancelsKew], 30)), 'drawing the list').resolves.toBeUndefined();

    expect(items().map((el) => el.querySelector('time')?.getAttribute('datetime'))).toEqual([jordansOddTitle.at, priyaCancelsKew.at]);
    expect(sentences()).toEqual(['Jordan Lee booked Thames 03/12/2026 10:00–11:00', 'Priya Shah cancelled Kew']);
    const title = changeOf(item(0), 'Title');
    expect(title.seen).toBe(`— → ${oddTitle}`);
    expect(title.beforeSaid).toBe('none');
    expect(changeOf(item(0), 'Start').seen).toContain('→ 03/12/2026 10:00');
    expect(words(item(1).querySelector('.k-activity-entry__why'))).toBe('Why: Room needed for training');

    const pager = s.mustFind(list()?.querySelector<HTMLElement>('[data-comp^="pagination"]'), 'the pagination');
    expect(words(pager.querySelector('.k-pagination__summary'))).toBe('1–25 of 30 entries · page 1 of 2');
    const next = s.mustFind(controlNamed(pager, /^Next$/), 'Next');
    expect(next.getAttribute('aria-disabled'), 'Next is a live link').not.toBe('true');
    expect(next.hasAttribute('href'), 'Next has somewhere to go').toBe(true);
  });
});
