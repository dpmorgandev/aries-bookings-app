import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import * as f4 from '../../../../testing/f4-bookings';
import * as f5 from '../../../../testing/f5-constraints';
import * as f6 from '../../../../testing/f6-utilisation';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { isGet, queryOf } from '../../../../testing/requests';
import { asAnEnUsBrowserInNewYork, instant, screenOf } from '../../../../testing/screen-harness';
import { AdminResource } from './admin-resource';

// UX-2, RES-1, RES-2 on the admin-resource screen (docs/design/screens/admin-resource). The resource is seed.json's
// Hampstead; the retirement reason is variant retire-res2's. F3's seed has no bookings (they come with F4), so any
// read of Hampstead's future bookings is answered with an empty page here, except where a test answers it itself.
// Every refusal is an api-contract C2.8 row (F3/10), from the one shared constant.
const hampstead = {
  id: '00000000-0000-4000-8000-200000000004', name: 'Hampstead', type: 'Room', location: 'London office',
  description: 'L3, 4 seats', seats: 4, features: ['Screen'], plate: null, retired: false,
};
const reason = 'Floor L3 closing for refurbishment';
const page = <T>(items: T[]) => ({ items, page: 1, pageSize: 25, totalCount: items.length });
// Hampstead's two future bookings in seed.json (the two variant retire-res2 lists), as api-contract C9 Booking.
const hampsteadFuture = [
  {
    id: '00000000-0000-4000-8000-400000000819', kind: 'Booking', status: 'Active',
    resource: { id: hampstead.id, name: 'Hampstead', type: 'Room', seats: 4, plate: null },
    start: '2026-11-25T09:00:00Z', end: '2026-11-25T10:00:00Z', attendees: 2, title: '1:1', catering: null,
    bookedFor: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor' },
    bookedBy: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor' },
    cancelledAt: null, cancelledBy: null, cancelReason: null, createdAt: '2026-11-23T09:13:00Z',
  },
  {
    id: '00000000-0000-4000-8000-400000000830', kind: 'Booking', status: 'Active',
    resource: { id: hampstead.id, name: 'Hampstead', type: 'Room', seats: 4, plate: null },
    start: '2026-11-27T14:00:00Z', end: '2026-11-27T15:00:00Z', attendees: 3, title: 'Sprint planning', catering: null,
    bookedFor: { id: '00000000-0000-4000-8000-100000000005', name: 'Tom Hughes' },
    bookedBy: { id: '00000000-0000-4000-8000-100000000005', name: 'Tom Hughes' },
    cancelledAt: null, cancelledBy: null, cancelReason: null, createdAt: '2026-11-20T10:00:00Z',
  },
];

const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();

describe('AdminResource', () => {
  let fixture: ComponentFixture<AdminResource>;
  let backend: HttpTestingController;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminResource],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResource);
    fixture.componentRef.setInput('id', hampstead.id);
    await settle();
  });

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  const host = () => fixture.nativeElement as HTMLElement;
  const region = (id: string) => host().querySelector<HTMLElement>(`[data-region="${id}"]`);
  const resourceUrl = `/api/resources/${hampstead.id}`;
  const retirementUrl = `/api/resources/${hampstead.id}/retirement`;
  const puts = () => backend.match((r) => r.method === 'PUT' && r.url === resourceUrl);
  const retirements = () => backend.match((r) => r.method === 'POST' && r.url === retirementUrl);
  const bookingReads = () => backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/bookings'));

  function mustFind<T>(found: T | null | undefined, what: string): T {
    expect(found, what).toBeTruthy();
    return found as T;
  }

  function findControl(root: ParentNode | null, label: string): HTMLInputElement | null {
    if (!root) return null;
    const tag = [...root.querySelectorAll('label')].find((l) => words(l).startsWith(label));
    if (!tag) return null;
    const forId = tag.getAttribute('for');
    return (forId ? host().querySelector(`#${CSS.escape(forId)}`) : tag.querySelector('input, select, textarea')) as HTMLInputElement | null;
  }

  const control = (root: ParentNode | null, label: string) => mustFind(findControl(root, label), `the control labelled "${label}"`);

  function button(root: ParentNode | null, name: RegExp): HTMLButtonElement {
    const scope = mustFind(root, `a region to find ${name} in`);
    return mustFind([...scope.querySelectorAll('button')].find((b) => name.test(words(b)) || name.test(b.getAttribute('aria-label') ?? '')),
      `a button ${name}`);
  }

  function type(el: HTMLInputElement, value: string) {
    el.value = value;
    el.dispatchEvent(new Event('input', { bubbles: true }));
    el.dispatchEvent(new Event('change', { bubbles: true }));
  }

  /** Answers the read of the resource, and any read of its future bookings (none in F3's seed). */
  async function answerReads(resource = hampstead) {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === resourceUrl)) read.flush(resource);
    for (const read of backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/bookings'))) read.flush(page([]));
    await settle();
  }

  const saveButton = () => mustFind(region('resource-form')?.querySelector<HTMLButtonElement>('button[type="submit"]'), 'the save button');

  /** Retire → (the future bookings, listed first) → the confirm dialog with its reason. */
  async function openRetireDialog() {
    button(region('resource-form'), /^Retire\b.*Hampstead/).click();
    await settle();
    await answerReads();
    if (!findControl(region('retire'), 'Reason')) {
      button(region('retire'), /^Retire\b.*Hampstead/).click();
      await settle();
    }
    type(control(region('retire'), 'Reason'), reason);
    await settle();
  }

  const confirmRetire = () => {
    const retire = region('retire');
    return button(retire?.querySelector('dialog') ?? retire, /^(Retire|Retiring)\b/);
  };
  const retiredTag = () => [...(region('resource-form')?.querySelectorAll('[data-comp^="status-tag"]') ?? [])].find((t) => words(t) === 'Retired');

  it('UX-2 · the resource form is aria-busy while the resource loads, and not after', async () => {
    expect(region('resource-form')?.getAttribute('aria-busy')).toBe('true');

    await answerReads();

    expect(region('resource-form')?.getAttribute('aria-busy')).not.toBe('true');
    expect(control(region('resource-form'), 'Name').value).toBe('Hampstead');
  });

  it('RES-1 · save puts the edited fields to /api/resources/{id}', async () => {
    await answerReads();
    type(control(region('resource-form'), 'Seats'), '6');
    await settle();

    saveButton().click();
    await settle();

    expect(puts()[0]?.request.body).toStrictEqual({
      name: 'Hampstead', location: 'London office', description: 'L3, 4 seats', seats: 6, features: ['Screen'], plate: null,
    });
  });

  // F3/8 (F3-8.1): api-contract C8.3 pins the PUT body; the type is set on create, so a `type` key is a 400 (C2.6).
  it('RES-2 · saving Hampstead with 6 seats sends one PUT whose body is exactly the C8.3 fields, with no type', async () => {
    await answerReads();
    type(control(region('resource-form'), 'Seats'), '6');
    await settle();

    saveButton().click();
    await settle();

    const sent = puts();
    expect(sent.length, 'PUT /api/resources/{id} requests').toBe(1);
    expect(Object.keys(sent[0].request.body as object)).not.toContain('type');
    expect(sent[0].request.body).toStrictEqual({
      name: 'Hampstead', location: 'London office', description: 'L3, 4 seats', seats: 6, features: ['Screen'], plate: null,
    });
  });

  it('UX-2 · save is disabled and aria-busy while the PUT is in flight, and a double click sends one', async () => {
    await answerReads();
    type(control(region('resource-form'), 'Seats'), '6');
    await settle();

    saveButton().click();
    saveButton().click();
    await settle();

    expect(saveButton().disabled).toBe(true);
    expect(saveButton().getAttribute('aria-busy')).toBe('true');
    expect(puts().length).toBe(1);
  });

  it('RES-1 · a 409 duplicate name on save shows the API words on the name field and keeps the old name', async () => {
    await answerReads();
    type(control(region('resource-form'), 'Name'), 'Thames');
    await settle();
    saveButton().click();
    await settle();

    mustFind(puts()[0], 'the PUT').flush({ ...PINNED.duplicateName, instance: resourceUrl }, { status: 409, statusText: 'Conflict' });
    await answerReads();

    const name = control(region('resource-form'), 'Name');
    expect(name.getAttribute('aria-invalid')).toBe('true');
    const describedBy = (name.getAttribute('aria-describedby') ?? '').split(/\s+/).filter(Boolean);
    expect(describedBy.map((id) => words(host().querySelector(`#${CSS.escape(id)}`))).join(' '))
      .toContain('A resource called Thames already exists. Choose another name.');
  });

  it('RES-2 · retire asks for a reason and posts it to /api/resources/{id}/retirement', async () => {
    await answerReads();
    await openRetireDialog();

    confirmRetire().click();
    await settle();

    expect(retirements()[0]?.request.body).toEqual({ reason });
  });

  it('UX-2 · the retire confirm is disabled and aria-busy while in flight, and a double click sends one', async () => {
    await answerReads();
    await openRetireDialog();

    confirmRetire().click();
    confirmRetire().click();
    await settle();

    expect(confirmRetire().disabled).toBe(true);
    expect(confirmRetire().getAttribute('aria-busy')).toBe('true');
    expect(retirements().length).toBe(1);
  });

  it('RES-2 · Hampstead shows Retired only after the server confirms', async () => {
    await answerReads();
    await openRetireDialog();
    confirmRetire().click();
    await settle();
    const post = mustFind(retirements()[0], 'the retirement POST');

    expect(retiredTag()).toBeUndefined();
    post.flush({ resource: { ...hampstead, retired: true }, affectedBookings: [] });
    await settle();
    await answerReads({ ...hampstead, retired: true });

    expect(retiredTag()).toBeTruthy();
  });

  // F6/8 (F6-8.1): api-contract C8.8, "A booking or resource page links here with entityId set". The retire banner's
  // history link is one of those links; the activity page reads entityId, and no other key, from the URL.
  it('AUDIT-2 · F6-8.1 · after Hampstead is retired, See every change to Hampstead opens /activity?entityId=<Hampstead> and nothing else', async () => {
    await answerReads();
    await openRetireDialog();
    confirmRetire().click();
    await settle();
    mustFind(retirements()[0], 'the retirement POST').flush({ resource: { ...hampstead, retired: true }, affectedBookings: [] });
    await settle();
    await answerReads({ ...hampstead, retired: true });

    const banner = mustFind(region('retire')?.querySelector('[data-comp^="success-banner"]'), 'the success banner');
    expect(words(banner.querySelector('.k-success-banner__text'))).toBe('Retired Hampstead. New bookings are refused; its history stays.');
    const link = mustFind([...banner.querySelectorAll('a')].find((a) => words(a) === 'See every change to Hampstead'),
      'the link See every change to Hampstead');
    const href = new URL(link.getAttribute('href') ?? '', 'http://localhost');
    expect(href.pathname).toBe('/activity');
    expect(Object.fromEntries(href.searchParams)).toStrictEqual({ entityId: '00000000-0000-4000-8000-200000000004' });
  });

  it('RES-2 · a 409 already retired shows the API words and does not show Retired', async () => {
    await answerReads();
    await openRetireDialog();
    confirmRetire().click();
    await settle();

    mustFind(retirements()[0], 'the retirement POST').flush(PINNED.alreadyRetired, { status: 409, statusText: 'Conflict' });
    await answerReads();

    expect(words(host())).toContain('Hampstead is already retired, so nothing changed. Pick a resource that is still active.');
    expect(retiredTag()).toBeUndefined();
  });

  // F3/11: the retire preview reads GET /api/bookings (api-contract C8.6, a later node's route; in F3 it answers 404).
  // A failed read is shown as failed, never as "0 affected"; the API's items and totalCount are shown as sent (C4.3);
  // and Retire stays reachable after a failed read (David, 2026-11-18).
  async function startRetiringHampstead() {
    await answerReads();
    button(region('resource-form'), /^Retire\b.*Hampstead/).click();
    await settle();
  }

  async function failTheFutureBookingsRead() {
    const reads = bookingReads();
    expect(reads.length, 'GET /api/bookings requests').toBe(1);
    reads[0].flush({ title: 'Not Found', status: 404, traceId: '00-f3-11-01' }, { status: 404, statusText: 'Not Found' });
    await settle();
  }

  it('RES-2 · a 404 on the future-bookings read shows The future bookings didn’t load, with Try again and the trace ID, never 0 affected', async () => {
    await startRetiringHampstead();
    await failTheFutureBookingsRead();

    const retire = mustFind(region('retire'), 'the retire region');
    expect(words(retire)).not.toContain('0 future bookings affected');
    expect(words(retire)).not.toContain('Nothing booked would break');
    const alert = mustFind(retire.querySelector('[role="alert"][data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('The future bookings didn’t load.');
    expect(button(alert, /^Try again$/)).toBeTruthy();
    expect(words(alert)).toContain('Trace ID 00-f3-11-01');
  });

  // F4/4 (criterion F4-4.4, David's ruling 2026-11-19): api-contract C8.6's `status` is a comma-separated list of C9
  // wire values, and the retire preview asks for `Active,Pending`, the same set the retirement's affectedBookings
  // lists. This changes F3-11.2's pinned `status=Active`. The params are checked with exact equality (F3/8).
  // F4/10 (criterion F4-10.3, effect changes, David's yes 2026-11-19): the preview's lower bound is the API's own
  // clock, `startsAfterNow=true`, the bound affectedBookings uses, and no `from` (api-contract C8.6). This changes
  // F4-4.4's pinned `from: ['2026-11-23']`. The browser clock stays at Mon 23/11/2026 10:00 London (GMT), so a `from`
  // built from the browser's date would show up here as that office date.
  it('RES-2 · F4/10 · retire reads GET /api/bookings once with exactly resourceId, status=Active,Pending, startsAfterNow=true, sort=start and pageSize=100 and no from, and the heading shows the API totalCount', async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
    try {
      await startRetiringHampstead();
    } finally {
      vi.useRealTimers();
    }

    const reads = bookingReads();
    expect(reads.length, 'GET /api/bookings requests').toBe(1);
    const params = reads[0].request.params;
    expect(params.has('from'), 'a from key on the preview read').toBe(false);
    expect(Object.fromEntries(params.keys().map((key) => [key, params.getAll(key)]))).toEqual({
      resourceId: [hampstead.id],
      status: ['Active,Pending'],
      startsAfterNow: ['true'],
      sort: ['start'],
      pageSize: ['100'],
    });
    reads[0].flush({ items: hampsteadFuture, page: 1, pageSize: 100, totalCount: 2 });
    await settle();

    const list = mustFind(region('retire')?.querySelector('[data-comp^="impact-list"]'), 'the impact list');
    expect(words(list.querySelector('.k-impact-list__title'))).toBe('2 future bookings on Hampstead');
    expect(list.querySelectorAll('tbody tr').length).toBe(2);
  });

  it('UX-1 · the retire impact list shows each future booking as dd/mm/yyyy and 24-hour London time', async () => {
    await startRetiringHampstead();
    mustFind(bookingReads()[0], 'the GET /api/bookings').flush({ items: hampsteadFuture, page: 1, pageSize: 100, totalCount: 2 });
    await settle();

    const rows = [...(region('retire')?.querySelectorAll('[data-comp^="impact-list"] tbody tr') ?? [])].map((tr) => ({
      date: words(tr.querySelector('.k-impact-list__date')),
      time: words(tr.querySelector('.k-impact-list__time')),
      who: words(tr.querySelector('.k-impact-list__who')),
      title: words(tr.querySelector('.k-impact-list__why')),
    }));
    expect(rows).toEqual([
      { date: '25/11/2026', time: '09:00–10:00', who: 'Sam Okafor', title: '1:1' },
      { date: '27/11/2026', time: '14:00–15:00', who: 'Tom Hughes', title: 'Sprint planning' },
    ]);
  });

  it('RES-2 · after a failed future-bookings read Retire Hampstead stays reachable, its confirm gives no count, and the retirement posts', async () => {
    await startRetiringHampstead();
    await failTheFutureBookingsRead();
    const retire = () => mustFind(region('retire'), 'the retire region');
    expect(words(retire().querySelector('.k-inline-alert__title')), 'the read is shown as failed').toBe('The future bookings didn’t load.');

    button(retire(), /^Retire\b.*Hampstead/).click();
    await settle();
    expect(words(retire().querySelector('#rs-dlg-body'))).toBe('New bookings on Hampstead are refused; its history stays.');
    type(control(retire(), 'Reason'), reason);
    await settle();
    confirmRetire().click();
    await settle();

    const sent = retirements();
    expect(sent.length, 'retirement POSTs').toBe(1);
    expect(sent[0].request.body).toEqual({ reason });
    sent[0].flush({ resource: { ...hampstead, retired: true }, affectedBookings: [] });
    await settle();
    await answerReads({ ...hampstead, retired: true });

    expect(words(retire().querySelector('[data-comp^="success-banner"] .k-success-banner__text')))
      .toBe('Retired Hampstead. New bookings are refused; its history stays.');
  });
});

// F3/8 (F3-8.2): a Car's PUT body is the same C8.3 fields, with its plate and no type. The resource is seed.json's
// Pool Car 1, saved with the values it loaded with.
describe('AdminResource · the PUT body of a Car', () => {
  const poolCar1 = {
    id: '00000000-0000-4000-8000-200000000007', name: 'Pool Car 1', type: 'Car', location: 'London office',
    description: '5 seats', seats: 5, features: null, plate: 'AR24 BKA', retired: false,
  };
  const poolCar1Url = `/api/resources/${poolCar1.id}`;

  let fixture: ComponentFixture<AdminResource>;
  let backend: HttpTestingController;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminResource],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResource);
    fixture.componentRef.setInput('id', poolCar1.id);
    await settle();
  });

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  const host = () => fixture.nativeElement as HTMLElement;

  it('RES-2 · saving Pool Car 1 unchanged sends one PUT with exactly name, location, description, seats, features and plate, and no type', async () => {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === poolCar1Url)) read.flush(poolCar1);
    await settle();
    const save = host().querySelector<HTMLButtonElement>('[data-region="resource-form"] button[type="submit"]');
    expect(save, 'the save button').toBeTruthy();

    save?.click();
    await settle();

    const sent = backend.match((r) => r.method === 'PUT' && r.url === poolCar1Url);
    expect(sent.length, 'PUT /api/resources/{id} requests').toBe(1);
    const body = sent[0].request.body as Record<string, unknown>;
    expect(Object.keys(body).sort()).toEqual(['description', 'features', 'location', 'name', 'plate', 'seats']);
    expect(body['plate']).toBe('AR24 BKA');
    expect(body).toMatchObject({ name: 'Pool Car 1', location: 'London office', description: '5 seats', seats: 5 });
  });
});

// F3/7 (F3-7.4): the signed admin-resource forbidden page (docs/design/screens/admin-resource/forbidden.html:33) says
// "Back to find" and links to /find; its other states say "Back to resources" and link to /admin/resources. A refused
// user sent to /admin/resources lands on a page that is admin-only too. The resource is seed.json's Board Room.
describe('AdminResource · the page header back link', () => {
  const boardRoom = {
    id: '00000000-0000-4000-8000-200000000001', name: 'Board Room', type: 'Room', location: 'London office',
    description: 'L5, 12 seats', seats: 12, features: ['Screen', 'VideoConference', 'Whiteboard'], plate: null, retired: false,
  };
  const boardRoomUrl = `/api/resources/${boardRoom.id}`;
  // The API's real role refusal (api-contract C2.8, F3/10).
  const forbidden = { ...PINNED.roleRefused, instance: boardRoomUrl };

  let fixture: ComponentFixture<AdminResource>;
  let backend: HttpTestingController;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminResource],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResource);
    fixture.componentRef.setInput('id', boardRoom.id);
    await settle();
  });

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  const host = () => fixture.nativeElement as HTMLElement;
  const region = (id: string) => host().querySelector<HTMLElement>(`[data-region="${id}"]`);
  const linksNamed = (root: ParentNode | null, name: string) => [...(root?.querySelectorAll('a') ?? [])].filter((a) => words(a) === name);
  const pathOf = (a: HTMLAnchorElement) => new URL(a.getAttribute('href') ?? '', 'http://localhost/').pathname;

  async function answerRead(status: number, body: object) {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === boardRoomUrl)) {
      read.flush(body, { status, statusText: status === 200 ? 'OK' : 'Forbidden' });
    }
    for (const read of backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/bookings'))) read.flush(page([]));
    await settle();
  }

  it('USER-2 · on a 403 the back link reads Back to find and goes to /find, and no Back to resources link is on the page', async () => {
    await answerRead(403, forbidden);
    expect(words(region('resource-form'))).toContain('You don’t have access to this.');

    const back = linksNamed(region('page-header'), 'Back to find');
    expect(back.length, 'links named "Back to find" in the page header').toBe(1);
    expect(pathOf(back[0])).toBe('/find');
    expect(linksNamed(host(), 'Back to resources')).toEqual([]);
  });

  it('USER-2 · in the ready state the back link still reads Back to resources and goes to /admin/resources', async () => {
    await answerRead(200, boardRoom);
    expect(words(region('page-header'))).toContain('Board Room');

    const back = linksNamed(region('page-header'), 'Back to resources');
    expect(back.length, 'links named "Back to resources" in the page header').toBe(1);
    expect(pathOf(back[0])).toBe('/admin/resources');
    expect(linksNamed(host(), 'Back to find')).toEqual([]);
  });
});

// F4 (RES-5, UX-1, UX-2, API-5): the block region of Board Room. The block is variant block-res5's: Tue 24/11/2026
// 08:00–19:00 London, "Projector replacement"; it clashes with Priya Shah's Supplier meeting 13:00–16:00 (seed 826).
// The clashing bookings are listed first (the API's 409 BOOK-1 with clashingBookings[]); only a confirm sends
// cancelClashes: true (api-contract C8.3, the body checked with exact equality, F3/8). The browser is en-US in New
// York (UX-1).
describe('AdminResource · block (RES-5)', () => {
  asAnEnUsBrowserInNewYork();

  const blocksUrl = `/api/resources/${f4.resources.boardRoom.id}/blocks`;
  const reason = 'Projector replacement';

  let fixture: ComponentFixture<AdminResource>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<AdminResource>>;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminResource],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResource);
    fixture.componentRef.setInput('id', f4.resources.boardRoom.id);
    s = screenOf(fixture);
    await s.settle();
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${f4.resources.boardRoom.id}`)) {
      read.flush(f4.resources.boardRoom);
    }
    await s.settle();
  });

  const block = () => s.region('block');
  const blocks = () => backend.match((r) => r.method === 'POST' && r.url === blocksUrl);
  const bodyOf = (sent: { request: { body: unknown } } | undefined) => {
    const body = s.mustFind(sent, 'a POST …/blocks').request.body as Record<string, unknown>;
    return { ...body, start: instant(body['start']), end: instant(body['end']) };
  };
  const blockButton = () => s.button(block(), /^(Block Board Room|Blocking…)$/);
  const confirmButton = () => s.button(block(), /^(Block Board Room and cancel 1 booking|Blocking…)$/);

  async function fillAndBlock() {
    s.type(s.control(block(), 'From date'), '24/11/2026');
    s.type(s.control(block(), 'From time'), '08:00');
    s.type(s.control(block(), 'To date'), '24/11/2026');
    s.type(s.control(block(), 'To time'), '19:00');
    s.type(s.control(block(), 'Reason'), reason);
    await s.settle();
    blockButton().click();
    await s.settle();
  }

  async function blockAndClash() {
    await fillAndBlock();
    s.mustFind(blocks()[0], 'the first block POST').flush(PINNED.blockClash, { status: 409, statusText: 'Conflict' });
    await s.settle();
  }

  it('RES-5 · Block Board Room posts exactly {start, end, reason, cancelClashes: false} from the London dates and times typed', async () => {
    await fillAndBlock();

    const sent = blocks();
    expect(sent.length, 'POST …/blocks requests').toBe(1);
    expect(Object.keys(sent[0].request.body as object).sort()).toEqual(['cancelClashes', 'end', 'reason', 'start']);
    expect(bodyOf(sent[0])).toStrictEqual({
      start: '2026-11-24T08:00:00.000Z', end: '2026-11-24T19:00:00.000Z', reason, cancelClashes: false,
    });
    expect(sent[0].request.headers.get('Idempotency-Key'), 'the block carries an Idempotency-Key').toBeTruthy();
  });

  it('RES-5 · a 409 lists the clashing booking first, with its date, time, who it is for and its title, and cancels nothing', async () => {
    await blockAndClash();

    const list = s.mustFind(block()?.querySelector('[data-comp^="impact-list"]'), 'the impact list');
    const rows = [...list.querySelectorAll('tbody tr')].map((tr) => words(tr));
    expect(rows.length, 'clashing bookings listed').toBe(1);
    expect(rows[0]).toContain('24/11/2026');
    expect(rows[0]).toContain('13:00–16:00');
    expect(rows[0]).toContain('Priya Shah');
    expect(rows[0]).toContain('Supplier meeting');
    expect(words(list)).toContain(PINNED.blockClash.detail);
    expect(confirmButton()).toBeTruthy();
    expect(blocks().length, 'no second POST before the confirm').toBe(0);
  });

  it('RES-5 · the confirm posts the same block with cancelClashes: true, as a new action with a new Idempotency-Key', async () => {
    await fillAndBlock();
    const first = s.mustFind(blocks()[0], 'the first block POST');
    const firstKey = first.request.headers.get('Idempotency-Key');
    first.flush(PINNED.blockClash, { status: 409, statusText: 'Conflict' });
    await s.settle();

    confirmButton().click();
    await s.settle();

    const sent = blocks();
    expect(sent.length, 'POST …/blocks requests after the confirm').toBe(1);
    expect(bodyOf(sent[0])).toStrictEqual({
      start: '2026-11-24T08:00:00.000Z', end: '2026-11-24T19:00:00.000Z', reason, cancelClashes: true,
    });
    expect(sent[0].request.headers.get('Idempotency-Key')).toBeTruthy();
    expect(sent[0].request.headers.get('Idempotency-Key'), 'a different body needs a different key (api-contract C11.5)').not.toBe(firstKey);
  });

  it('UX-2 · the confirm is disabled and aria-busy while the block is in flight, and a double click sends one', async () => {
    await blockAndClash();

    confirmButton().click();
    confirmButton().click();
    await s.settle();

    expect(confirmButton().disabled).toBe(true);
    expect(confirmButton().getAttribute('aria-busy')).toBe('true');
    expect(blocks().length, 'POST …/blocks requests').toBe(1);
  });

  it('UX-2 · Block Board Room is disabled and aria-busy while the first POST is in flight, and a double click sends one', async () => {
    s.type(s.control(block(), 'From date'), '24/11/2026');
    s.type(s.control(block(), 'From time'), '08:00');
    s.type(s.control(block(), 'To date'), '24/11/2026');
    s.type(s.control(block(), 'To time'), '19:00');
    s.type(s.control(block(), 'Reason'), reason);
    await s.settle();

    blockButton().click();
    blockButton().click();
    await s.settle();

    expect(blockButton().disabled).toBe(true);
    expect(blockButton().getAttribute('aria-busy')).toBe('true');
    expect(blocks().length, 'POST …/blocks requests').toBe(1);
  });

  it('RES-5 · the clashing booking stays listed as it was until the server’s 201', async () => {
    await blockAndClash();
    confirmButton().click();
    await s.settle();
    const post = s.mustFind(blocks()[0], 'the confirm POST');

    const list = () => block()?.querySelector('[data-comp^="impact-list"]');
    expect(words(list()), 'the clash is still listed while the confirm is in flight').toContain('Priya Shah');
    post.flush({ block: { ...f4.bookings.boardRoomSupplier, id: '00000000-0000-4000-8000-4000000f4b01', kind: 'Block' },
      clashingBookings: [{ ...f4.bookings.boardRoomSupplier, status: 'Cancelled', cancelReason: reason }] },
    { status: 201, statusText: 'Created' });
    await s.settle();

    expect(s.buttons(block(), /^Blocking…$/).length, 'no busy control after the 201').toBe(0);
    expect(s.buttons(block(), /^Block Board Room and cancel 1 booking$/).length, 'the done block is not offered again').toBe(0);
  });

  it('BOOK-2 · a 422 BOOK-2 on the block shows the API’s detail with its rule ID', async () => {
    await fillAndBlock();
    s.mustFind(blocks()[0], 'the block POST').flush(PINNED.blockEndsFirst, { status: 422, statusText: 'Unprocessable Entity' });
    await s.settle();

    expect(words(block())).toContain(PINNED.blockEndsFirst.detail);
    expect(words(block())).toContain('BOOK-2');
  });

  it('UX-1 · a From date typed as 31/02/2027 is refused with Enter a date as dd/mm/yyyy, and nothing is sent', async () => {
    s.type(s.control(block(), 'From date'), '31/02/2027');
    s.type(s.control(block(), 'From time'), '08:00');
    s.type(s.control(block(), 'To date'), '24/11/2026');
    s.type(s.control(block(), 'To time'), '19:00');
    s.type(s.control(block(), 'Reason'), reason);
    await s.settle();
    blockButton().click();
    await s.settle();

    const from = s.control(block(), 'From date');
    expect(from.getAttribute('aria-invalid')).toBe('true');
    expect(s.describedBy(from)).toContain('Enter a date as dd/mm/yyyy');
    expect(blocks().length, 'POST …/blocks requests').toBe(0);
  });
});

// F5 (CON-1..9, CON-10, CON-11, UX-2, UX-3): the constraints region of Board Room ("Rules", docs/design/screens/
// admin-resource ready and preview). The form shows the set as read: Board Room's own set
// (GET /api/resources/{id}/constraints: only CON-9's approval, seed constraint 012) over the Room defaults
// (GET /api/resource-types/Room/constraints: 4 h, 60 days, Mon–Fri 08:00–19:00). "Save the rules" first previews the
// change (POST …/constraint-previews, CON-11), which saves nothing; with broken bookings it lists them and waits for
// "Save the rules anyway" or "Cancel the change"; with none it saves at once. The save PUTs Board Room's own set back
// with only what the admin changed: a value shown from the Room default and left alone stays null in the set (it was
// not Board Room's own). Hours and days in the form are minutes and days on the wire. Bodies are compared with exact
// equality (F3/8) against the red API tests' ConstraintSet wire. The preview rows are variant preview-con11's Board
// Room rows (822, 826) in api-contract C2.8's CON-1 words with the proposed values (C2.8 "CON-11 preview
// violations"; the fixture's "rooms would allow" is the known difference). "Every room" (the Room defaults, the signed
// preview state) previews with POST /api/resource-types/Room/constraint-previews and saves with PUT
// /api/resource-types/Room/constraints (api-contract C8.5, F5 David 2026-11-20): the describe after this one.
describe('AdminResource · constraints and the preview (CON-1..11)', () => {
  asAnEnUsBrowserInNewYork();

  const boardRoom = f4.resources.boardRoom;
  const constraintsUrl = `/api/resources/${boardRoom.id}/constraints`;
  const previewUrl = `/api/resources/${boardRoom.id}/constraint-previews`;

  let fixture: ComponentFixture<AdminResource>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<AdminResource>>;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminResource],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResource);
    fixture.componentRef.setInput('id', boardRoom.id);
    s = screenOf(fixture);
    await s.settle();
  });

  const ownReads = () => backend.match((r) => r.method === 'GET' && r.url === constraintsUrl);
  const defaultReads = () => backend.match((r) => r.method === 'GET' && r.url === '/api/resource-types/Room/constraints');
  const ruleReads = () => backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}/rules`);
  const previews = () => backend.match((r) => r.method === 'POST' && r.url === previewUrl);
  const puts = () => backend.match((r) => r.method === 'PUT' && r.url === constraintsUrl);

  /** Answers Board Room, its own set, the Room defaults and its rules. */
  async function answerReads(ruleList = f5.rules.boardRoom) {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}`)) read.flush(boardRoom);
    for (const read of ownReads()) read.flush(f5.boardRoomOwn);
    for (const read of defaultReads()) read.flush(f5.roomDefaults);
    for (const read of ruleReads()) read.flush(ruleList);
    await s.settle();
  }

  const rules = () => s.mustFind(s.region('constraints'), 'the constraints region');
  const preview = () => s.region('constraint-preview');
  const field = (label: string) => s.control(rules(), label);
  const chosen = (label: string) => {
    const el = field(label) as unknown as HTMLSelectElement;
    return words(el.options[el.selectedIndex]);
  };
  function choose(label: string, text: string) {
    const el = field(label) as unknown as HTMLSelectElement;
    const option = s.mustFind([...el.options].find((o) => words(o) === text), `the option "${text}" of ${label}`);
    el.value = option.value;
    el.dispatchEvent(new Event('change', { bubbles: true }));
  }
  const saveButton = () => s.button(rules(), /^(Save the rules|Saving…|Checking…)$/);
  const anywayButton = () => s.button(preview(), /^(Save the rules anyway|Saving…)$/);

  /** Opens Board Room, lets `change` edit the form, presses Save the rules; returns the preview POSTs sent. */
  async function saveWith(change: () => void) {
    await answerReads();
    change();
    await s.settle();
    saveButton().click();
    await s.settle();
    return previews();
  }

  const twoHours = { ...f5.boardRoomOwn, maxDurationMinutes: 120 };

  it('CON-1 · the rules form shows Board Room’s set as read: 4 h, no notice, 60 days, Mon–Fri 08:00–19:00, everyone, no gap, no quota, approval on', async () => {
    expect(ownReads().map((r) => r.flush(f5.boardRoomOwn)).length, `GET ${constraintsUrl} requests`).toBe(1);
    expect(defaultReads().map((r) => r.flush(f5.roomDefaults)).length, 'GET /api/resource-types/Room/constraints requests').toBe(1);
    await answerReads();

    expect(chosen('Rules for')).toBe('Board Room only');
    expect(field('Max duration (h)').value).toBe('4');
    expect(field('Book at least (h ahead)').value).toBe('');
    expect(field('Book up to (days ahead)').value).toBe('60');
    expect(['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'].map((d) => field(d).checked)).toEqual([true, true, true, true, true, false, false]);
    expect(field('Opens').value).toBe('08:00');
    expect(field('Closes').value).toBe('19:00');
    expect(chosen('Who may book')).toBe('Everyone');
    expect(field('Gap after each booking (min)').value).toBe('');
    expect(field('Future bookings per person').value).toBe('');
    expect(field('Needs an admin’s approval').checked).toBe(true);
  });

  it('CON-10 · the form says what members see for Board Room in the API’s words, joined with " · "', async () => {
    expect(ruleReads().map((r) => r.flush(f5.rules.boardRoom)).length, 'GET …/rules requests').toBe(1);
    await answerReads();

    expect(words(rules())).toContain(`Members see, for Board Room: ${f5.rules.boardRoom.map((r) => r.text).join(' · ')}`);
  });

  it('CON-11 · Save the rules with Max duration 2 h first previews: one POST …/constraint-previews with exactly Board Room’s set and 120 min, and no PUT', async () => {
    const sent = await saveWith(() => s.type(field('Max duration (h)'), '2'));

    expect(sent.length, 'POST …/constraint-previews requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual({
      maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: null, availabilityWindow: null, whoMayBook: null,
      bufferMinutes: null, quota: null, requiresApproval: true,
    });
    expect(puts().length, 'PUT requests before the preview answers').toBe(0);
  });

  it('CON-11 · the preview lists each booking the change would break, with its day, time, booker and the API’s detail and rule ID, and saves nothing', async () => {
    const sent = await saveWith(() => s.type(field('Max duration (h)'), '2'));
    s.mustFind(sent[0], 'the preview POST').flush(f5.previewOfTwoHours);
    await s.settle();

    const region = s.mustFind(preview(), 'the constraint-preview region');
    expect(words(region)).toContain('2 future bookings would break this rule');
    const rows = [...region.querySelectorAll('tbody tr')].map((tr) => words(tr));
    expect(rows.length, 'one row per broken booking').toBe(2);
    expect(rows[0]).toContain('27/11/2026');
    expect(rows[0]).toContain('09:00–12:30');
    expect(rows[0]).toContain('Tom Hughes');
    expect(rows[0]).toContain('3.5 h asked; Board Room allows at most 2 h. Shorten the booking or pick another room. CON-1');
    expect(rows[1]).toContain('24/11/2026');
    expect(rows[1]).toContain('13:00–16:00');
    expect(rows[1]).toContain('Priya Shah');
    expect(rows[1]).toContain('3 h asked; Board Room allows at most 2 h. Shorten the booking or pick another room. CON-1');
    expect(puts().length, 'PUT requests while the preview is shown').toBe(0);
  });

  it('CON-11 · Save the rules anyway PUTs exactly the previewed set; after the 200 the preview closes and the form reads 2', async () => {
    const sent = await saveWith(() => s.type(field('Max duration (h)'), '2'));
    s.mustFind(sent[0], 'the preview POST').flush(f5.previewOfTwoHours);
    await s.settle();
    anywayButton().click();
    await s.settle();

    const saved = puts();
    expect(saved.length, `PUT ${constraintsUrl} requests`).toBe(1);
    expect(saved[0].request.body).toStrictEqual(twoHours);
    saved[0].flush(twoHours);
    await s.settle();
    expect(preview(), 'the preview closes after the save').toBeNull();
    expect(field('Max duration (h)').value).toBe('2');
  });

  it('CON-11 · Cancel the change sends no PUT, closes the preview and puts the 4 h read back', async () => {
    const sent = await saveWith(() => s.type(field('Max duration (h)'), '2'));
    s.mustFind(sent[0], 'the preview POST').flush(f5.previewOfTwoHours);
    await s.settle();
    s.button(preview(), /^Cancel the change$/).click();
    await s.settle();

    expect(puts().length, 'PUT requests after Cancel the change').toBe(0);
    expect(preview(), 'the preview closes').toBeNull();
    expect(field('Max duration (h)').value).toBe('4');
  });

  it('CON-11 · a preview that breaks nothing saves at once, with the same set', async () => {
    const sent = await saveWith(() => s.type(field('Max duration (h)'), '3'));
    s.mustFind(sent[0], 'the preview POST').flush({ brokenBookings: [] });
    await s.settle();

    const saved = puts();
    expect(saved.length, `PUT ${constraintsUrl} requests`).toBe(1);
    expect(saved[0].request.body).toStrictEqual({ ...f5.boardRoomOwn, maxDurationMinutes: 180 });
  });

  it('CON-2 · Book at least 24 h ahead is sent as minNoticeMinutes 1440', async () => {
    const sent = await saveWith(() => s.type(field('Book at least (h ahead)'), '24'));
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({ ...f5.boardRoomOwn, minNoticeMinutes: 1440 });
  });

  it('CON-3 · Book up to 30 days ahead is sent as horizonDays 30', async () => {
    const sent = await saveWith(() => s.type(field('Book up to (days ahead)'), '30'));
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({ ...f5.boardRoomOwn, horizonDays: 30 });
  });

  it('CON-4 · Friday unticked and Closes 18:00 are sent as the whole window: days 1–4, 08:00, 18:00', async () => {
    const sent = await saveWith(() => {
      field('Fri').click();
      s.type(field('Closes'), '18:00');
    });
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({
      ...f5.boardRoomOwn, availabilityWindow: { days: [1, 2, 3, 4], opens: '08:00', closes: '18:00' },
    });
  });

  it('CON-6 · Who may book Drivers only is sent as whoMayBook {allowedRoles: null, requiredFlag: driver}', async () => {
    const sent = await saveWith(() => choose('Who may book', 'Drivers only'));
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({
      ...f5.boardRoomOwn, whoMayBook: { allowedRoles: null, requiredFlag: 'driver' },
    });
  });

  it('CON-6 · Who may book Admins only is sent as whoMayBook {allowedRoles: [Admin], requiredFlag: null}', async () => {
    const sent = await saveWith(() => choose('Who may book', 'Admins only'));
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({
      ...f5.boardRoomOwn, whoMayBook: { allowedRoles: ['Admin'], requiredFlag: null },
    });
  });

  it('CON-7 · a 30 min gap after each booking is sent as bufferMinutes 30', async () => {
    const sent = await saveWith(() => s.type(field('Gap after each booking (min)'), '30'));
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({ ...f5.boardRoomOwn, bufferMinutes: 30 });
  });

  it('CON-8 · 2 future bookings per person is sent as quota 2', async () => {
    const sent = await saveWith(() => s.type(field('Future bookings per person'), '2'));
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({ ...f5.boardRoomOwn, quota: 2 });
  });

  it('CON-9 · approval unticked is sent as requiresApproval false', async () => {
    const sent = await saveWith(() => field('Needs an admin’s approval').click());
    expect(s.mustFind(sent[0], 'the preview POST').request.body).toStrictEqual({ ...f5.boardRoomOwn, requiresApproval: false });
  });

  it('UX-2 · Save the rules is disabled and aria-busy while the preview is in flight, and a double click sends one preview', async () => {
    await answerReads();
    s.type(field('Max duration (h)'), '2');
    await s.settle();
    saveButton().click();
    saveButton().click();
    await s.settle();

    expect(previews().length, 'POST …/constraint-previews requests for a double click').toBe(1);
    expect(saveButton().disabled).toBe(true);
    expect(saveButton().getAttribute('aria-busy')).toBe('true');
  });

  it('UX-2 · Save the rules anyway is disabled and aria-busy while the PUT is in flight, and a double click sends one PUT', async () => {
    const sent = await saveWith(() => s.type(field('Max duration (h)'), '2'));
    s.mustFind(sent[0], 'the preview POST').flush(f5.previewOfTwoHours);
    await s.settle();
    anywayButton().click();
    anywayButton().click();
    await s.settle();

    expect(puts().length, 'PUT requests for a double click').toBe(1);
    expect(anywayButton().disabled).toBe(true);
    expect(anywayButton().getAttribute('aria-busy')).toBe('true');
  });

  it('UX-3 · after the rules are saved, what members see is read again from the API and shows its new words', async () => {
    const sent = await saveWith(() => s.type(field('Max duration (h)'), '2'));
    s.mustFind(sent[0], 'the preview POST').flush(f5.previewOfTwoHours);
    await s.settle();
    anywayButton().click();
    await s.settle();
    s.mustFind(puts()[0], 'the PUT').flush(twoHours);
    await s.settle();
    const fresh = [{ ruleId: 'CON-1', text: 'Max 2 h' }, ...f5.rules.boardRoom.slice(1)];
    const reads = ruleReads();
    expect(reads.length, 'GET …/rules requests after the save').toBe(1);
    reads[0].flush(fresh);
    await s.settle();

    expect(words(rules())).toContain(`Members see, for Board Room: ${fresh.map((r) => r.text).join(' · ')}`);
  });
});

// F5, "Every room" (CON-11, CON-1; api-contract C8.5's type-level routes, F5 David 2026-11-20): the signed preview
// state, docs/design/screens/admin-resource/preview.html. On Board Room's page the admin chooses Rules for: Every room;
// the form then shows the Room defaults as GET /api/resource-types/Room/constraints read them (seed constraints
// 001–003), and Save the rules previews the proposed defaults with POST /api/resource-types/Room/constraint-previews,
// never Board Room's own preview route, and saves with PUT /api/resource-types/Room/constraints. The preview rows are
// variant preview-con11's three (822, 826 on Board Room; 831 on Thames), each in C2.8's CON-1 words naming its own
// resource. Bodies are compared with exact equality (F3/8).
describe('AdminResource · Every room: the Room defaults and their preview (CON-11)', () => {
  asAnEnUsBrowserInNewYork();

  const boardRoom = f4.resources.boardRoom;
  const typePreviewUrl = '/api/resource-types/Room/constraint-previews';
  const typeConstraintsUrl = '/api/resource-types/Room/constraints';
  const roomDefaultsAtTwoHours = {
    maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: 60,
    availabilityWindow: { days: [1, 2, 3, 4, 5], opens: '08:00', closes: '19:00' }, whoMayBook: null,
    bufferMinutes: null, quota: null, requiresApproval: false,
  };

  let fixture: ComponentFixture<AdminResource>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<AdminResource>>;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminResource],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResource);
    fixture.componentRef.setInput('id', boardRoom.id);
    s = screenOf(fixture);
    await s.settle();
  });

  const typeDefaultReads = () => backend.match((r) => r.method === 'GET' && r.url === typeConstraintsUrl);
  const typePreviews = () => backend.match((r) => r.method === 'POST' && r.url === typePreviewUrl);
  const typePuts = () => backend.match((r) => r.method === 'PUT' && r.url === typeConstraintsUrl);
  const boardRoomWrites = () => backend.match((r) => r.method !== 'GET' && r.url.startsWith(`/api/resources/${boardRoom.id}/constraint`));

  /** Answers Board Room, its own set, the Room defaults (each time they are read) and its rules. */
  async function answerReads() {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}`)) read.flush(boardRoom);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}/constraints`)) read.flush(f5.boardRoomOwn);
    for (const read of typeDefaultReads()) read.flush(f5.roomDefaults);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}/rules`)) read.flush(f5.rules.boardRoom);
    await s.settle();
  }

  const rules = () => s.mustFind(s.region('constraints'), 'the constraints region');
  const preview = () => s.region('constraint-preview');
  const field = (label: string) => s.control(rules(), label);
  const chosen = (label: string) => {
    const el = field(label) as unknown as HTMLSelectElement;
    return words(el.options[el.selectedIndex]);
  };
  function choose(label: string, text: string) {
    const el = field(label) as unknown as HTMLSelectElement;
    const option = s.mustFind([...el.options].find((o) => words(o) === text), `the option "${text}" of ${label}`);
    el.value = option.value;
    el.dispatchEvent(new Event('change', { bubbles: true }));
  }
  const saveButton = () => s.button(rules(), /^(Save the rules|Saving…|Checking…)$/);
  const anywayButton = () => s.button(preview(), /^(Save the rules anyway|Saving…)$/);

  /** Board Room's page, Rules for: Every room, the Room defaults answered. */
  async function everyRoom() {
    await answerReads();
    choose('Rules for', 'Every room');
    await s.settle();
    await answerReads();
  }

  /** … Max duration 2 h, Save the rules pressed; returns the type preview POSTs sent. */
  async function previewTwoHoursForEveryRoom() {
    await everyRoom();
    s.type(field('Max duration (h)'), '2');
    await s.settle();
    saveButton().click();
    await s.settle();
    return typePreviews();
  }

  it('CON-11 · Rules for Every room shows the Room defaults as read: 4 h, no notice, 60 days, Mon–Fri 08:00–19:00, Everyone, no gap, no quota, approval unticked', async () => {
    await everyRoom();

    expect(chosen('Rules for')).toBe('Every room');
    expect(field('Max duration (h)').value).toBe('4');
    expect(field('Book at least (h ahead)').value).toBe('');
    expect(field('Book up to (days ahead)').value).toBe('60');
    expect(['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'].map((d) => field(d).checked)).toEqual([true, true, true, true, true, false, false]);
    expect(field('Opens').value).toBe('08:00');
    expect(field('Closes').value).toBe('19:00');
    expect(chosen('Who may book')).toBe('Everyone');
    expect(field('Gap after each booking (min)').value).toBe('');
    expect(field('Future bookings per person').value).toBe('');
    expect(field('Needs an admin’s approval').checked, 'the Room defaults need no approval').toBe(false);
  });

  it('CON-11 · Every room at Max 2 h: Save the rules sends one POST /api/resource-types/Room/constraint-previews with exactly the Room defaults at 120 min, and nothing to Board Room’s preview or save', async () => {
    const sent = await previewTwoHoursForEveryRoom();

    expect(sent.length, `POST ${typePreviewUrl} requests`).toBe(1);
    expect(sent[0].request.body).toStrictEqual(roomDefaultsAtTwoHours);
    expect(sent[0].request.headers.has('Idempotency-Key'), 'a preview is not a create (api-contract C11.1)').toBe(false);
    expect(boardRoomWrites().map((r) => `${r.request.method} ${r.request.url}`), 'Board Room’s own constraint routes').toEqual([]);
    expect(typePuts().length, 'PUT requests before the preview answers').toBe(0);
  });

  it('CON-11 · the Every room preview lists 822, 826 and 831, each with its day, time, resource, booker and the API’s detail and rule ID, and saves nothing', async () => {
    const sent = await previewTwoHoursForEveryRoom();
    s.mustFind(sent[0], 'the type preview POST').flush(f5.previewOfTwoHoursForEveryRoom);
    await s.settle();

    const region = s.mustFind(preview(), 'the constraint-preview region');
    expect(words(region)).toContain('3 future bookings would break this rule');
    const rows = [...region.querySelectorAll('tbody tr')].map((tr) => words(tr));
    expect(rows.length, 'one row per broken booking').toBe(3);
    const expected = [
      ['27/11/2026', '09:00–12:30', 'Board Room', 'Tom Hughes'],
      ['24/11/2026', '13:00–16:00', 'Board Room', 'Priya Shah'],
      ['30/11/2026', '10:00–14:00', 'Thames', 'Aisha Rahman'],
    ];
    for (const [n, row] of f5.previewOfTwoHoursForEveryRoom.brokenBookings.entries()) {
      for (const part of expected[n]) expect(rows[n], `row ${n + 1}`).toContain(part);
      for (const v of row.violations) expect(rows[n], `row ${n + 1}`).toContain(`${v.detail} ${v.ruleId}`);
    }
    expect(rows[2]).toContain('4 h asked; Thames allows at most 2 h. Shorten the booking or pick another room. CON-1');
    expect(typePuts().length, 'PUT requests while the preview is shown').toBe(0);
  });

  it('CON-11 · Save the rules anyway for Every room PUTs exactly the previewed defaults to /api/resource-types/Room/constraints, and nothing to Board Room’s', async () => {
    const sent = await previewTwoHoursForEveryRoom();
    s.mustFind(sent[0], 'the type preview POST').flush(f5.previewOfTwoHoursForEveryRoom);
    await s.settle();
    anywayButton().click();
    await s.settle();

    const saved = typePuts();
    expect(saved.length, `PUT ${typeConstraintsUrl} requests`).toBe(1);
    expect(saved[0].request.body).toStrictEqual(roomDefaultsAtTwoHours);
    expect(boardRoomWrites().map((r) => `${r.request.method} ${r.request.url}`), 'Board Room’s own constraint routes').toEqual([]);
    saved[0].flush(roomDefaultsAtTwoHours);
    await s.settle();
    expect(preview(), 'the preview closes after the save').toBeNull();
    expect(field('Max duration (h)').value).toBe('2');
  });
});

// UTIL-1 and AUDIT-2 on admin-resource's utilisation-summary and history-link regions: Board Room at the design now
// (Mon 23/11/2026 10:00 London). The summary is the API's row for this one resource over the last 4 full weeks
// (api-contract C8.7, `resourceId` set), derived.json's figures; the screen shows them and computes none. The history
// link opens activity filtered to this resource, as C8.8 says ("A booking or resource page links here with entityId
// set").
describe('AdminResource · F6 use and history (UTIL-1, AUDIT-2)', () => {
  asAnEnUsBrowserInNewYork();

  const boardRoom = f4.resources.boardRoom;
  const boardRow = f6.utilisation.find((row) => row.resourceId === boardRoom.id);

  let fixture: ComponentFixture<AdminResource>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<AdminResource>>;

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(f5.DESIGN_NOW));
    TestBed.configureTestingModule({
      imports: [AdminResource],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResource);
    fixture.componentRef.setInput('id', boardRoom.id);
    s = screenOf(fixture);
    await s.settle();
  });

  afterEach(() => vi.useRealTimers());

  const utilisationReads = () => backend.match(isGet('/api/utilisation'));

  /** Answers Board Room, its rules and constraints, any bookings read, and the utilisation read with `rows`. */
  async function answerReads(rows: object = [boardRow]) {
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}`)) read.flush(boardRoom);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}/constraints`)) read.flush(f5.boardRoomOwn);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === '/api/resource-types/Room/constraints')) read.flush(f5.roomDefaults);
    for (const read of backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom.id}/rules`)) read.flush(f5.rules.boardRoom);
    for (const read of backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/bookings'))) read.flush(page([]));
    for (const read of utilisationReads()) read.flush(rows);
    await s.settle();
  }

  const summary = () => s.region('utilisation-summary');

  it('UTIL-1 · reads this resource’s use over the last 4 full weeks: GET /api/utilisation?from=2026-10-26&to=2026-11-22&resourceId=Board Room', async () => {
    const reads = utilisationReads();
    expect(reads.length, 'GET /api/utilisation requests').toBe(1);
    expect(queryOf(reads[0].request)).toStrictEqual({ from: f6.PERIOD.from, to: f6.PERIOD.to, resourceId: boardRoom.id });
  });

  it('UTIL-1 · shows the API’s figures for Board Room: Use 26/10/2026–22/11/2026, 56%, 122.5 of 220 open hours · 27% of seats used · 63 bookings', async () => {
    await answerReads();

    const shown = s.mustFind(summary(), 'the utilisation-summary region');
    expect(words(shown.querySelector('h2'))).toBe('Use 26/10/2026–22/11/2026');
    expect(words(shown.querySelector('.k-meter__label'))).toBe('Board Room · booked');
    expect(words(shown.querySelector('.k-meter__figure'))).toBe('56%');
    expect(words(shown.querySelector('.k-meter__detail'))).toBe('122.5 of 220 open hours · 27% of seats used · 63 bookings');
  });

  it('UTIL-1 · a null utilisation shows —, never 0% or NaN', async () => {
    await answerReads([{ ...boardRow, availableHours: 0, bookedHours: 0, utilisation: null, seatUtilisation: null, bookingCount: 0 }]);

    const shown = s.mustFind(summary(), 'the utilisation-summary region');
    expect(words(shown.querySelector('.k-meter__figure'))).toBe('—');
    expect(words(shown)).not.toMatch(/NaN|null|undefined/);
  });

  it('AUDIT-2 · See every change to Board Room in Activity opens /activity?entityId=<Board Room>', async () => {
    await answerReads();

    const link = s.mustFind(s.links(s.region('history-link'), /^See every change to Board Room in Activity$/)[0], 'the history link');
    const href = new URL(link.getAttribute('href') ?? '', 'http://localhost');
    expect(href.pathname).toBe('/activity');
    expect(Object.fromEntries(href.searchParams)).toStrictEqual({ entityId: boardRoom.id });
  });
});
