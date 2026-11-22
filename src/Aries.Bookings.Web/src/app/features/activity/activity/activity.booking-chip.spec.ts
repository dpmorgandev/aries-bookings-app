import { HttpTestingController } from '@angular/common/http/testing';
import { page, resources } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import { allUsers, entries } from '../../../../testing/f6-utilisation';
import { isGet, queryOf } from '../../../../testing/requests';
import { openRouted } from '../../../../testing/routed';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { Activity } from './activity';

// bug3 finding R4 (review round 1, AUDIT-2): Activity opened from a booking's history link, /activity?entityId=<the
// booking's id> (the booking page's history-link region; api-contract C8.8). Every entry listed is that booking's, so the
// one filter chip names it again as main's activity page did: "Record" with the first listed entry's `entityLabel`. With
// no entry to name it by (an empty page), the chip reads "Record one record". The resource case ("Resource: Board Room",
// David's ruling) stays in activity.resource-chip.spec.ts. Priya Shah (Admin) at the design now; en-US in New York.
const LIST = '/api/activity-entries';
const pageOf = (items: unknown[], totalCount = items.length) => ({ items, page: 1, pageSize: 25, totalCount });

/** Seed booking 820 (Board Room, Thu 03/12/2026 10:00–12:00), whose id is not in the resources list. */
const booking820 = '00000000-0000-4000-8000-400000000820';
/** Seed 820's created entry (968) as the API labels a booking. */
const boardMeetingEntry = { ...entries.forJordan, entityLabel: 'Board Room 03/12/2026 10:00–12:00' };
/** Seed booking 838 (Focus Pod 1): neither a resource nor, in this test, the subject of any entry. */
const booking838 = '00000000-0000-4000-8000-400000000838';

describe('Activity · bug3 · the filter chip for a booking (AUDIT-2)', () => {
  asAnEnUsBrowserInNewYork();

  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<unknown>>;

  beforeEach(() => {
    sessionStorage.clear();
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
  });

  afterEach(() => vi.useRealTimers());

  /** Opens for `entityId`, checks the one entries read asks for it alone, and answers every read: the entries with `body`,
   * the users, and the resources list (which does not hold the id). */
  async function openFor(entityId: string, body: object) {
    ({ backend, s } = await openRouted('activity', Activity, `/activity?entityId=${entityId}`, sessionOf(users.priya)));
    const sent = backend.match(isGet(LIST));
    expect(sent.length, 'GET /api/activity-entries requests').toBe(1);
    expect(queryOf(sent[0].request)).toStrictEqual({ entityId });
    sent[0].flush(body);
    await s.settle();
    for (let round = 0; round < 3; round++) {
      const reads = backend.match(isGet(LIST));
      for (const r of reads) r.flush(body);
      for (const r of backend.match(isGet('/api/users'))) r.flush(pageOf(allUsers));
      const resourceReads = backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/resources'));
      for (const r of resourceReads) r.flush(page([resources.boardRoom, resources.thames, resources.kew]));
      await s.settle();
      if (reads.length === 0 && resourceReads.length === 0) break;
    }
  }

  const chipElements = () => [...(s.region('filters')?.querySelectorAll<HTMLElement>('.k-filter-bar__chip') ?? [])];

  /** The one chip's text and its accessible name (its aria-label when it has one, else its text) are exactly `expected`. */
  function expectTheOneChip(expected: string) {
    const all = chipElements();
    expect(all.map((chip) => words(chip)), 'the filter chips').toStrictEqual([expected]);
    const chip = all[0];
    expect(chip.getAttribute('aria-label') ?? words(chip), 'the chip’s accessible name').toBe(expected);
  }

  it('AUDIT-2 · opened for booking 820, the one filter chip’s text and accessible name are exactly Record Board Room 03/12/2026 10:00–12:00', async () => {
    await openFor(booking820, pageOf([boardMeetingEntry]));

    expectTheOneChip('Record Board Room 03/12/2026 10:00–12:00');
  });

  it('AUDIT-2 · opened for an id that is no resource and has no entry, the one filter chip reads exactly Record one record', async () => {
    await openFor(booking838, pageOf([]));

    expectTheOneChip('Record one record');
  });
});
