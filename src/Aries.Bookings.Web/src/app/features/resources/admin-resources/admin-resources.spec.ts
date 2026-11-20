import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import * as f5 from '../../../../testing/f5-constraints';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { screenOf } from '../../../../testing/screen-harness';
import { AdminResources } from './admin-resources';

// UX-2, UX-3, RES-1 on the admin-resources screen (docs/design/screens/admin-resources). Rows are seed.json's nine
// resources; the new room is variant resource-201 (Richmond), the duplicate resource-409 (Thames). Every refusal is an
// api-contract C2.8 row (F3/10), from the one shared constant.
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
const duplicateName = PINNED.duplicateName;
const page = <T>(items: T[]) => ({ items, page: 1, pageSize: 25, totalCount: items.length });
// F3/7: the list read refused for the role, with the API's real role refusal (api-contract C2.8, F3/10).
const forbidden = PINNED.roleRefused;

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

    mustFind(posts()[0], 'the POST /api/resources').flush(PINNED.roomAttributes, { status: 422, statusText: 'Unprocessable Entity' });
    await answerListReads(seedResources);

    const form = words(region('add-resource'));
    expect(form).toContain('A Room needs at least 1 seat; none was given. Give its seats as a whole number of 1 or more.');
    expect(form).toContain('A Room has no plate, but "AR24 BKA" was given. Remove the plate.');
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

// F5 (RES-4, UX-2, UX-3): the catering menu (docs/design/screens/admin-resources, region catering-items, "Catering
// menu"). Items are seed.json's five (api-contract C9 `CateringItem`); variant catering-retire retires Fruit bowl.
// The signed region draws the list with each item's status and a Retire button per active item, and one "New menu
// item" field with "Add menu item"; it draws no rename control and no reason for a retirement (the tester's receipt
// names both: PUT /api/catering-items/{id} is covered at the service, and the API asks a retirement for a reason).
// The add body is the red API tests' `{name, description}`, compared with exact equality (F3/8); an item added by name
// alone carries that name as its description, as each seed item does. The fixture has no row for an added item, so
// the red API tests' Cheese board stands in.
describe('AdminResources · the catering menu (RES-4)', () => {
  let fixture: ComponentFixture<AdminResources>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<AdminResources>>;
  const cheeseBoard = { id: '00000000-0000-4000-8000-3000000f5001', name: 'Cheese board', description: 'Cheese board', retired: false };
  const withFruitRetired = f5.menu.map((item) => (item.id === f5.fruitBowlRetired.id ? f5.fruitBowlRetired : item));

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
    s = screenOf(fixture);
    await s.settle();
    for (const read of backend.match((r) => r.method === 'GET' && (r.url === '/api/resources' || r.url.startsWith('/api/resources?')))) {
      read.flush(page(seedResources));
    }
    await s.settle();
  });

  const menuReads = () => backend.match((r) => r.method === 'GET' && r.url === '/api/catering-items');
  const adds = () => backend.match((r) => r.method === 'POST' && r.url === '/api/catering-items');
  const retirements = () => backend.match((r) => r.method === 'POST' && r.url === `/api/catering-items/${f5.cateringItems.fruit.id}/retirement`);
  const menuRegion = () => s.mustFind(s.region('catering-items'), 'the catering-items region');
  /** Each row as [item, status]. */
  const rows = () => [...menuRegion().querySelectorAll('tbody tr')].map((tr) => [words(tr.querySelector('th')), words(tr.querySelector('td'))]);
  const addButton = () => s.button(menuRegion(), /^(Add menu item|Adding…)$/);

  async function answerMenu(items: unknown[] = f5.menu) {
    for (const read of menuReads()) read.flush(items);
    await s.settle();
  }

  it('RES-4 · the menu reads GET /api/catering-items once and lists each item with its status, a Retire button for each active one', async () => {
    const reads = menuReads();
    expect(reads.length, 'GET /api/catering-items requests').toBe(1);
    reads[0].flush(withFruitRetired);
    await s.settle();

    expect(rows()).toEqual([
      ['Coffee and tea', 'Active'], ['Breakfast pastries', 'Active'], ['Sandwich platter', 'Active'], ['Fruit bowl', 'Retired'], ['Vegan lunch box', 'Active'],
    ]);
    expect(s.buttons(menuRegion(), /^Retire /).map((b) => words(b))).toEqual([
      'Retire Coffee and tea', 'Retire Breakfast pastries', 'Retire Sandwich platter', 'Retire Vegan lunch box',
    ]);
  });

  it('RES-4 · Add menu item posts exactly {name, description} and lists Cheese board only after the 201', async () => {
    await answerMenu();
    s.type(s.control(menuRegion(), 'New menu item'), 'Cheese board');
    await s.settle();
    addButton().click();
    await s.settle();

    const sent = adds();
    expect(sent.length, 'POST /api/catering-items requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual({ name: 'Cheese board', description: 'Cheese board' });
    expect(rows().map(([name]) => name), 'nothing listed before the 201').not.toContain('Cheese board');
    sent[0].flush(cheeseBoard, { status: 201, statusText: 'Created' });
    await s.settle();
    await answerMenu([...f5.menu, cheeseBoard]);

    expect(rows()).toContainEqual(['Cheese board', 'Active']);
  });

  it('UX-2 · Add menu item is disabled and aria-busy while the POST is in flight, and a double click sends one', async () => {
    await answerMenu();
    s.type(s.control(menuRegion(), 'New menu item'), 'Cheese board');
    await s.settle();
    addButton().click();
    addButton().click();
    await s.settle();

    expect(adds().length, 'POST /api/catering-items requests for a double click').toBe(1);
    expect(addButton().disabled).toBe(true);
    expect(addButton().getAttribute('aria-busy')).toBe('true');
  });

  it('RES-4 · Retire Fruit bowl posts one …/retirement and the row reads Retired only after the 200', async () => {
    await answerMenu();
    s.button(menuRegion(), /^Retire Fruit bowl$/).click();
    await s.settle();
    // A confirm step with a reason, if the screen asks for one, is answered with the red API tests' reason.
    const reasonField = s.findControl(menuRegion(), 'Reason');
    if (reasonField) {
      s.type(reasonField, 'Supplier stopped making them');
      await s.settle();
      const confirm = s.buttons(menuRegion(), /^(Retire Fruit bowl|Retiring…)$/);
      confirm[confirm.length - 1].click();
      await s.settle();
    }

    const sent = retirements();
    expect(sent.length, 'POST …/retirement requests').toBe(1);
    expect(rows().find(([name]) => name === 'Fruit bowl')?.[1], 'still Active before the 200').toBe('Active');
    sent[0].flush(f5.fruitBowlRetired);
    await s.settle();
    await answerMenu(withFruitRetired);

    expect(rows().find(([name]) => name === 'Fruit bowl')?.[1]).toBe('Retired');
    expect(s.buttons(menuRegion(), /^Retire Fruit bowl$/), 'no Retire button for a retired item').toEqual([]);
  });

  it('UX-2 · Retire Fruit bowl is disabled and aria-busy while its POST is in flight, and a double click sends one', async () => {
    await answerMenu();
    const retire = s.button(menuRegion(), /^Retire Fruit bowl$/);
    retire.click();
    retire.click();
    await s.settle();
    const reasonField = s.findControl(menuRegion(), 'Reason');
    if (reasonField) {
      s.type(reasonField, 'Supplier stopped making them');
      await s.settle();
      const confirm = s.buttons(menuRegion(), /^(Retire Fruit bowl|Retiring…)$/);
      confirm[confirm.length - 1].click();
      confirm[confirm.length - 1].click();
      await s.settle();
    }

    expect(retirements().length, 'POST …/retirement requests for a double click').toBe(1);
    const busy = s.buttons(menuRegion(), /^(Retire Fruit bowl|Retiring…)$/).filter((b) => b.getAttribute('aria-busy') === 'true');
    expect(busy.length, 'the retire control is aria-busy').toBe(1);
    expect(busy[0].disabled).toBe(true);
  });

  it('UX-3 · the menu is held for the session: a second Resources screen shows it with no second GET', async () => {
    await answerMenu();
    fixture.destroy();
    fixture = TestBed.createComponent(AdminResources);
    s = screenOf(fixture);
    await s.settle();
    for (const read of backend.match((r) => r.method === 'GET' && (r.url === '/api/resources' || r.url.startsWith('/api/resources?')))) {
      read.flush(page(seedResources));
    }
    await s.settle();

    expect(menuReads().length, 'GET /api/catering-items on the second screen').toBe(0);
    expect(rows().map(([name]) => name)).toEqual(f5.menu.map((i) => i.name));
  });
});
