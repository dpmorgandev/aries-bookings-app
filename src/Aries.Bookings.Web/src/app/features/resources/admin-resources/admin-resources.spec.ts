import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { AdminResources } from './admin-resources';

// UX-2, UX-3, RES-1 on the admin-resources screen (docs/design/screens/admin-resources). Rows are seed.json's nine
// resources; the new room is variant resource-201 (Richmond), the duplicate resource-409 (Thames).
const room = (n: number, name: string, description: string, seats: number, features: string[]) => ({
  id: `00000000-0000-4000-8000-20000000000${n}`, name, type: 'Room', location: 'London office', description, seats, features, plate: null, retired: false,
});
const car = (n: number, name: string, description: string, seats: number, plate: string) => ({
  id: `00000000-0000-4000-8000-20000000000${n}`, name, type: 'Car', location: 'London office', description, seats, features: null, plate, retired: false,
});
const seedResources = [
  room(1, 'Board Room', 'L5, 12 seats', 12, ['Screen', 'VideoConference', 'Whiteboard']),
  room(2, 'Thames', 'L4, 8 seats', 8, ['Screen', 'VideoConference']),
  room(3, 'Kew', 'L4, 6 seats', 6, ['Screen', 'Whiteboard']),
  room(4, 'Hampstead', 'L3, 4 seats', 4, ['Screen']),
  room(5, 'Focus Pod 1', 'L3, 2 seats', 2, []),
  room(6, 'Focus Pod 2', 'L3, 2 seats', 2, []),
  car(7, 'Pool Car 1', '5 seats', 5, 'AR24 BKA'),
  car(8, 'Pool Car 2', '5 seats', 5, 'AR24 BKB'),
  car(9, 'Van', '3 seats', 3, 'AR73 VAN'),
];
const richmond = {
  id: '0193b2c3-0000-7000-8000-000000000401', name: 'Richmond', type: 'Room', location: 'London office', description: '',
  seats: 10, features: ['Screen', 'Whiteboard'], plate: null, retired: false,
};
const duplicateName = {
  type: '/problems/res-1', title: 'Name already used', status: 409,
  detail: 'A resource called Thames already exists. Choose another name.', instance: '/api/resources', ruleId: 'RES-1', traceId: '00-res-409',
};
const page = <T>(items: T[]) => ({ items, page: 1, pageSize: 25, totalCount: items.length });
// F3/7: the list read refused for the role, as the signed forbidden page and the UI check's forbidden state have it.
const forbidden = {
  type: '/problems/user-2', title: "You don't have access to this", status: 403,
  detail: 'Only admins can see and change resources.', instance: '/api/resources', ruleId: 'USER-2', traceId: '00-design-fixture',
};

const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();

describe('AdminResources', () => {
  let fixture: ComponentFixture<AdminResources>;
  let backend: HttpTestingController;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminResources],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminResources);
    await settle();
  });

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  const host = () => fixture.nativeElement as HTMLElement;
  const region = (id: string) => host().querySelector<HTMLElement>(`[data-region="${id}"]`);
  const isListRead = (r: HttpRequest<unknown>) => r.method === 'GET' && (r.url === '/api/resources' || r.url.startsWith('/api/resources?'));
  const posts = () => backend.match((r) => r.method === 'POST' && r.url === '/api/resources');

  function mustFind<T>(found: T | null | undefined, what: string): T {
    expect(found, what).toBeTruthy();
    return found as T;
  }

  function control(root: ParentNode | null, label: string): HTMLInputElement {
    const scope = mustFind(root, `a region to find "${label}" in`);
    const tag = mustFind([...scope.querySelectorAll('label')].find((l) => words(l).startsWith(label)), `a label "${label}"`);
    const forId = tag.getAttribute('for');
    const el = forId ? host().querySelector(`#${CSS.escape(forId)}`) : tag.querySelector('input, select, textarea');
    return mustFind(el as HTMLInputElement | null, `the control labelled "${label}"`);
  }

  function type(el: HTMLInputElement, value: string) {
    el.value = value;
    el.dispatchEvent(new Event('input', { bubbles: true }));
    el.dispatchEvent(new Event('change', { bubbles: true }));
  }

  function choose(el: HTMLInputElement, optionText: string) {
    const select = el as unknown as HTMLSelectElement;
    const option = mustFind([...select.options].find((o) => words(o) === optionText), `an option "${optionText}"`);
    select.selectedIndex = option.index;
    select.dispatchEvent(new Event('change', { bubbles: true }));
  }

  function tick(el: HTMLInputElement) {
    if (!el.checked) el.click();
  }

  async function answerListReads(items: unknown[]) {
    for (const read of backend.match(isListRead)) read.flush(page(items));
    await settle();
  }

  async function fillRoom(name: string) {
    const form = region('add-resource');
    type(control(form, 'Name'), name);
    choose(control(form, 'Type'), 'Room');
    await settle();
    type(control(form, 'Seats'), '10');
    type(control(form, 'Location'), 'London office');
    tick(control(form, 'Screen'));
    tick(control(form, 'Whiteboard'));
    await settle();
  }

  const addButton = () => mustFind(region('add-resource')?.querySelector<HTMLButtonElement>('button[type="submit"]'), 'the add-resource submit button');

  it('UX-2 · the resource table is aria-busy while the list loads, and not after', async () => {
    expect(region('resource-table')?.getAttribute('aria-busy')).toBe('true');

    await answerListReads(seedResources);

    expect(region('resource-table')?.getAttribute('aria-busy')).not.toBe('true');
    expect(words(region('resource-table'))).toContain('AR24 BKA');
  });

  it('RES-1 · add resource posts the name, type, seats, location and features from the form', async () => {
    await answerListReads(seedResources);
    await fillRoom('Richmond');

    addButton().click();
    await settle();

    expect(posts()[0]?.request.body).toMatchObject({
      name: 'Richmond', type: 'Room', seats: 10, location: 'London office', features: ['Screen', 'Whiteboard'],
    });
  });

  it('UX-2 · add resource is disabled and aria-busy while POST /api/resources is in flight', async () => {
    await answerListReads(seedResources);
    await fillRoom('Richmond');

    addButton().click();
    await settle();

    expect(addButton().disabled).toBe(true);
    expect(addButton().getAttribute('aria-busy')).toBe('true');
  });

  it('UX-2 · a double click on add resource sends one POST /api/resources', async () => {
    await answerListReads(seedResources);
    await fillRoom('Richmond');

    addButton().click();
    addButton().click();
    await settle();
    addButton().click();
    await settle();

    expect(posts().length).toBe(1);
  });

  it('UX-2 · Richmond shows in the resource table only after the 201', async () => {
    await answerListReads(seedResources);
    await fillRoom('Richmond');
    addButton().click();
    await settle();
    const post = mustFind(posts()[0], 'the POST /api/resources');

    expect(words(region('resource-table'))).not.toContain('Richmond');
    post.flush(richmond, { status: 201, statusText: 'Created' });
    await answerListReads([...seedResources, richmond]);

    expect(words(region('resource-table'))).toContain('Richmond');
  });

  it('UX-3 · after the 201 the list is read fresh from the API, not from the session cache', async () => {
    await answerListReads(seedResources);
    await fillRoom('Richmond');
    addButton().click();
    await settle();

    mustFind(posts()[0], 'the POST /api/resources').flush(richmond, { status: 201, statusText: 'Created' });
    await settle();
    const reads = backend.match(isListRead);
    for (const read of reads) read.flush(page([...seedResources, richmond]));
    await settle();

    // Either the screen shows the 201's body, or it reads the list again and the cache (cleared by the 201) must not
    // answer that read: a stale cached list would hide Richmond.
    expect(words(region('resource-table'))).toContain('Richmond');
    expect(words(region('resource-table'))).toContain('Board Room');
  });

  it('RES-1 · a 409 duplicate name adds no row and shows the API words on the name field', async () => {
    await answerListReads(seedResources);
    await fillRoom('Thames');
    addButton().click();
    await settle();

    mustFind(posts()[0], 'the POST /api/resources').flush(duplicateName, { status: 409, statusText: 'Conflict' });
    await answerListReads(seedResources);

    const rows = [...(region('resource-table')?.querySelectorAll('tr') ?? [])].filter((tr) => words(tr).startsWith('Thames'));
    expect(rows.length).toBe(1);
    const name = control(region('add-resource'), 'Name');
    expect(name.getAttribute('aria-invalid')).toBe('true');
    const describedBy = (name.getAttribute('aria-describedby') ?? '').split(/\s+/).filter(Boolean);
    expect(describedBy.map((id) => words(host().querySelector(`#${CSS.escape(id)}`))).join(' ')).toContain(duplicateName.detail);
  });

  it('RES-1 · a 422 lists every violation with its words and rule ID, and adds no row', async () => {
    await answerListReads(seedResources);
    await fillRoom('Richmond');
    addButton().click();
    await settle();

    mustFind(posts()[0], 'the POST /api/resources').flush({
      type: '/problems/res-1', title: 'Resource is not valid', status: 422, detail: '2 rules failed.', ruleId: 'RES-1',
      violations: [
        { ruleId: 'RES-1', detail: 'Richmond needs a description. Say where it is and what it is for.' },
        { ruleId: 'RES-1', detail: 'Rooms have no plate. Clear the plate field.' },
      ],
      traceId: '00-res-422',
    }, { status: 422, statusText: 'Unprocessable Entity' });
    await answerListReads(seedResources);

    const form = words(region('add-resource'));
    expect(form).toContain('Richmond needs a description. Say where it is and what it is for.');
    expect(form).toContain('Rooms have no plate. Clear the plate field.');
    expect(form).toContain('RES-1');
    expect(words(region('resource-table'))).not.toContain('Richmond');
  });

  // F3/7 (F3-7.1): docs/design/screens/admin-resources/forbidden.html:33 draws a "Back to find" link to /find at the top
  // of the page header, before the title row. Without it a refused page has nothing a keyboard can reach.
  it('A11Y-1 · on a 403 the page header has one Back to find link to /find before the h1, and no add controls', async () => {
    for (const read of backend.match(isListRead)) read.flush(forbidden, { status: 403, statusText: 'Forbidden' });
    await settle();
    expect(words(region('resource-table'))).toContain('You don’t have access to this.');

    // The controls the signed forbidden page leaves out stay out.
    const links = [...host().querySelectorAll('a')];
    expect(links.filter((a) => words(a) === 'Add a resource')).toEqual([]);
    expect([...host().querySelectorAll('button')].filter((b) => words(b) === 'Load resources again')).toEqual([]);
    expect(region('add-resource')).toBeNull();

    const header = mustFind(region('page-header'), 'the page-header region');
    const back = [...header.querySelectorAll('a')].filter((a) => words(a) === 'Back to find');
    expect(back.length, 'links named "Back to find" in the page header').toBe(1);
    expect(new URL(back[0].getAttribute('href') ?? '', 'http://localhost/').pathname).toBe('/find');
    const h1 = mustFind(header.querySelector('h1'), 'the h1');
    expect(words(h1)).toBe('Resources');
    expect(back[0].compareDocumentPosition(h1) & Node.DOCUMENT_POSITION_FOLLOWING, 'the link comes before the h1').toBeTruthy();
  });
});
