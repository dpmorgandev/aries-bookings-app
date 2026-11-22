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
});
