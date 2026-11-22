import { HttpTestingController } from '@angular/common/http/testing';
import { page, resources } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { allUsers, entries, ids } from '../../../../testing/f6-utilisation';
import { isGet, queryOf } from '../../../../testing/requests';
import { openRouted } from '../../../../testing/routed';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { Activity } from './activity';

// bug3 item 4 (AUDIT-2): Activity opened from a resource's page, /activity?entityId=<the Board Room's id> (the
// admin-resource page's "See every change to Board Room" link; api-contract C8.8). The API answers that resource's
// entries and its bookings' (ActivityRepository: entityId or resourceId), newest first, so the first entry may be one
// booking, labelled as the API labels a booking (EntityLabels: "Board Room 03/12/2026 10:00–12:00"). The filter chips
// must not name that one booking as the filter.
//
// The signed activity screen (docs/design/screens/activity) draws no chip for a record or a resource (its chips are
// User and Channel), so no words are pinned for the resource's chip; the tests check only that no chip names a
// booking (named in the red receipt's notes). Priya Shah (Admin) at the design now; the browser is en-US in New York.
const LIST = '/api/activity-entries';
const pageOf = (items: unknown[], totalCount = items.length) => ({ items, page: 1, pageSize: 25, totalCount });

/** Seed 820's created entry (968) as the API labels a booking. */
const boardMeetingEntry = { ...entries.forJordan, entityLabel: 'Board Room 03/12/2026 10:00–12:00' };
/** Seed 826 (Board Room, Tue 24/11/2026 13:00–16:00, Priya Shah's Supplier meeting): an older entry of another booking. */
const supplierEntry = {
  ...entries.forJordan, id: 941, at: '2026-11-22T10:00:00Z', onBehalfOf: null,
  entityId: '00000000-0000-4000-8000-400000000826', entityLabel: 'Board Room 24/11/2026 13:00–16:00',
  changes: [{ field: 'start', before: null, after: '2026-11-24T13:00:00Z' }, { field: 'end', before: null, after: '2026-11-24T16:00:00Z' }],
};
/** The Board Room's own entry: its seats changed by Priya Shah in the UI. */
const boardRoomEntry = {
  ...entries.forJordan, id: 902, at: '2026-11-16T09:00:00Z', onBehalfOf: null, action: 'resource.updated',
  entityType: 'Resource', entityId: ids.boardRoom, entityLabel: 'Board Room', changes: [{ field: 'seats', before: '10', after: '12' }],
};

describe('Activity · bug3 · the filter chip for a resource (AUDIT-2)', () => {
  asAnEnUsBrowserInNewYork();

  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<unknown>>;

  beforeEach(() => {
    sessionStorage.clear();
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });

  afterEach(() => vi.useRealTimers());

  /** Answers every pending read: the entries with `body`, and the users and resources if the screen asks. */
  async function answer(body: object) {
    for (let round = 0; round < 3; round++) {
      const reads = backend.match(isGet(LIST));
      for (const r of reads) r.flush(body);
      for (const r of backend.match(isGet('/api/users'))) r.flush(pageOf(allUsers));
      for (const r of backend.match(isGet('/api/resources'))) r.flush(page([resources.boardRoom, resources.thames, resources.kew]));
      for (const r of backend.match(isGet(`/api/resources/${ids.boardRoom}`))) r.flush(resources.boardRoom);
      await s.settle();
      if (reads.length === 0) break;
    }
  }

  async function openForTheBoardRoom(body: object) {
    ({ backend, s } = await openRouted('activity', Activity, `/activity?entityId=${ids.boardRoom}`, sessionOf(users.priya)));
    const sent = backend.match(isGet(LIST));
    expect(sent.length, 'GET /api/activity-entries requests').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({ entityId: ids.boardRoom });
    sent[0].flush(body);
    await s.settle();
    await answer(body);
  }

  const chips = () => [...(s.region('filters')?.querySelectorAll('.k-filter-bar__chip') ?? [])].map((chip) => words(chip));

  /** No chip carries a booking's label, its date or its time. */
  function expectNoChipNamesABooking(...bookingEntries: { entityLabel: string }[]) {
    const shown = chips().join(' | ');
    for (const entry of bookingEntries) {
      expect(shown, 'the filter chips').not.toContain(entry.entityLabel);
      const [, date, time] = /^Board Room (\S+) (\S+)$/.exec(entry.entityLabel) ?? [];
      expect(shown, `the filter chips name ${date}`).not.toContain(date);
      expect(shown, `the filter chips name ${time}`).not.toContain(time);
    }
  }

  it('AUDIT-2 · opened for the Board Room, whose newest entry is booking 820’s, no filter chip names Board Room 03/12/2026 10:00–12:00', async () => {
    await openForTheBoardRoom(pageOf([boardMeetingEntry, supplierEntry]));

    expect(words(s.region('entries')), 'the entries still show 820’s').toContain('Board Room');
    expectNoChipNamesABooking(boardMeetingEntry, supplierEntry);
  });

  it('AUDIT-2 · opened for the Board Room, whose own resource.updated entry is listed below two bookings’, no filter chip names either booking', async () => {
    await openForTheBoardRoom(pageOf([boardMeetingEntry, supplierEntry, boardRoomEntry]));

    expectNoChipNamesABooking(boardMeetingEntry, supplierEntry);
  });

  // David's ruling, 2026-11-22: "\"Resource: Board Room\" (Recommended)". Opened with a resource's id as `entityId`,
  // the one filter chip reads exactly "Resource: <the resource's name>", in the chip style of the User and Channel chips
  // (`.k-filter-bar__chip`). The page makes no resources read of its own, so the name comes from the reference data
  // cache (UX-3, web-architecture C5a key `resources`): ResourcesService.list(), `GET /api/resources` with exactly
  // `includeRetired=true&pageSize=100`, read once (a retired resource's history still names it), and no read of the one
  // resource. The chip's accessible name is its aria-label when it has one, else its text; both must be the words.
  describe('David’s ruling: the chip reads Resource: Board Room', () => {
    const resourceReads = () => backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/resources'));

    /** Opens for the Board Room, answers the entries with `body`, and answers the reads of resources, which it returns. */
    async function openAndAnswer(body: object) {
      ({ backend, s } = await openRouted('activity', Activity, `/activity?entityId=${ids.boardRoom}`, sessionOf(users.priya)));
      const read: { url: string; query: Record<string, string> }[] = [];
      for (let round = 0; round < 3; round++) {
        const entryReads = backend.match(isGet(LIST));
        for (const r of entryReads) r.flush(body);
        for (const r of backend.match(isGet('/api/users'))) r.flush(pageOf(allUsers));
        const resourcesAsked = resourceReads();
        for (const r of resourcesAsked) {
          read.push({ url: r.request.url, query: queryOf(r.request) });
          r.flush(r.request.url === '/api/resources' ? page([resources.boardRoom, resources.thames, resources.kew]) : resources.boardRoom);
        }
        await s.settle();
        if (entryReads.length === 0 && resourcesAsked.length === 0) break;
      }
      return read;
    }

    const chipElements = () => [...(s.region('filters')?.querySelectorAll<HTMLElement>('.k-filter-bar__chip') ?? [])];

    it('AUDIT-2 · opened for the Board Room, the one filter chip’s text and accessible name are exactly Resource: Board Room', async () => {
      await openAndAnswer(pageOf([boardMeetingEntry, supplierEntry]));

      const all = chipElements();
      expect(all.map((chip) => words(chip)), 'the filter chips').toStrictEqual(['Resource: Board Room']);
      const chip = all[0];
      expect(chip.getAttribute('aria-label') ?? words(chip), 'the chip’s accessible name').toBe('Resource: Board Room');
      expectNoChipNamesABooking(boardMeetingEntry, supplierEntry);
    });

    it('AUDIT-2 · the Resource chip’s name comes from the cached resources list: one GET /api/resources?includeRetired=true&pageSize=100, no read of the one resource', async () => {
      const read = await openAndAnswer(pageOf([boardMeetingEntry, supplierEntry, boardRoomEntry]));

      expect(read, 'the reads of resources').toStrictEqual([{ url: '/api/resources', query: { includeRetired: 'true', pageSize: '100' } }]);
      expect(chipElements().map((chip) => words(chip)), 'the filter chips').toStrictEqual(['Resource: Board Room']);
    });
  });
});
