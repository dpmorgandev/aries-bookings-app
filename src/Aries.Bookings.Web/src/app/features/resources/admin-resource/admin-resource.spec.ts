import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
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

  it('RES-2 · retire reads GET /api/bookings once with resourceId and status=Active, and the heading shows the API totalCount', async () => {
    await startRetiringHampstead();

    const reads = bookingReads();
    expect(reads.length, 'GET /api/bookings requests').toBe(1);
    expect(reads[0].request.params.get('resourceId')).toBe(hampstead.id);
    expect(reads[0].request.params.get('status')).toBe('Active');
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
