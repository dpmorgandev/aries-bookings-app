import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { AdminResource } from './admin-resource';

// UX-2, RES-1, RES-2 on the admin-resource screen (docs/design/screens/admin-resource). The resource is seed.json's
// Hampstead; the retirement reason is variant retire-res2's. F3's seed has no bookings (they come with F4), so any
// read of Hampstead's future bookings is answered with an empty page here.
const hampstead = {
  id: '00000000-0000-4000-8000-200000000004', name: 'Hampstead', type: 'Room', location: 'London office',
  description: 'L3, 4 seats', seats: 4, features: ['Screen'], plate: null, retired: false,
};
const reason = 'Floor L3 closing for refurbishment';
const page = <T>(items: T[]) => ({ items, page: 1, pageSize: 25, totalCount: items.length });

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

    expect(puts()[0]?.request.body).toMatchObject({ name: 'Hampstead', seats: 6, location: 'London office', features: ['Screen'] });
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

    mustFind(puts()[0], 'the PUT').flush({
      type: '/problems/res-1', title: 'Name already used', status: 409, ruleId: 'RES-1',
      detail: 'A resource called Thames already exists. Choose another name.', traceId: '00-res-409',
    }, { status: 409, statusText: 'Conflict' });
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

    mustFind(retirements()[0], 'the retirement POST').flush({
      type: '/problems/res-2', title: 'Already retired', status: 409, ruleId: 'RES-2',
      detail: 'Hampstead is already retired. Nothing changed.', traceId: '00-r2-409',
    }, { status: 409, statusText: 'Conflict' });
    await answerReads();

    expect(words(host())).toContain('Hampstead is already retired. Nothing changed.');
    expect(retiredTag()).toBeUndefined();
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
  const forbidden = {
    type: '/problems/user-2', title: "You don't have access to this", status: 403,
    detail: 'Resource settings are for admins.', instance: boardRoomUrl, ruleId: 'USER-2', traceId: '00-design-fixture',
  };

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
