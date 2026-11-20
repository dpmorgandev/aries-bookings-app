import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { cacheInterceptor } from '../cache/cache.interceptor';
import { IDEMPOTENCY_KEY, idempotencyInterceptor } from '../write/idempotency.interceptor';
import { writeAction } from '../write/write-action';
import { PINNED_PROBLEMS as PINNED } from '../../../testing/pinned-problems';
import { Resource, ResourceInput, ResourcesService } from './resources.service';

// api-contract C8.3 and C11, web-architecture C5a, testing C9. Rows are seed resources; the new room is variant
// resource-201 (Richmond).
const thames: Resource = {
  id: '00000000-0000-4000-8000-200000000002', name: 'Thames', type: 'Room', location: 'London office',
  description: 'L4, 8 seats', seats: 8, features: ['Screen', 'VideoConference'], plate: null, retired: false,
};
const hampstead = '00000000-0000-4000-8000-200000000004';
const richmond: ResourceInput = {
  name: 'Richmond', type: 'Room', location: 'London office', description: 'L2, 10 seats', seats: 10,
  features: ['Screen', 'Whiteboard'], plate: null,
};
const page = (items: Resource[]) => ({ items, page: 1, pageSize: 25, totalCount: items.length });

describe('ResourcesService', () => {
  let resources: ResourcesService;
  let backend: HttpTestingController;
  const quietly = { error: () => undefined };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    resources = TestBed.inject(ResourcesService);
    backend = TestBed.inject(HttpTestingController);
  });

  const isList = (r: HttpRequest<unknown>) => r.method === 'GET' && (r.url === '/api/resources' || r.url.startsWith('/api/resources?'));
  const lists = () => backend.match(isList);
  const creates = () => backend.match((r) => r.method === 'POST' && r.url === '/api/resources');

  it('UX-3 · the resources list is fetched once per session', () => {
    resources.list().subscribe(quietly);
    lists()[0].flush(page([thames]));

    let second: unknown;
    resources.list().subscribe({ next: (p) => (second = p), error: () => undefined });

    expect(lists().length).toBe(0);
    expect(second).toEqual(page([thames]));
  });

  it('UX-3 · after a resource is added the next list is fetched fresh', () => {
    resources.list().subscribe(quietly);
    lists()[0].flush(page([thames]));

    resources.create(richmond, '9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f').subscribe(quietly);
    creates()[0].flush({ id: '0193b2c3-0000-7000-8000-000000000401', ...richmond, retired: false }, { status: 201, statusText: 'Created' });
    resources.list().subscribe(quietly);

    expect(lists().length).toBe(1);
  });

  it('UX-3 · a refused create (409) keeps the cached list', () => {
    resources.list().subscribe(quietly);
    lists()[0].flush(page([thames]));

    resources.create({ ...richmond, name: 'Thames' }, 'b1c2d3e4-f5a6-4b7c-8d9e-0f1a2b3c4d5e').subscribe(quietly);
    creates()[0].flush({ status: 409, ruleId: 'RES-1', detail: 'A resource called Thames already exists. Choose another name.' },
      { status: 409, statusText: 'Conflict' });
    resources.list().subscribe(quietly);

    expect(lists().length).toBe(0);
  });

  it('RES-1 · create posts the name, type, location, seats, features and plate', () => {
    resources.create(richmond, '9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f').subscribe(quietly);

    expect(creates()[0].request.body).toMatchObject({
      name: 'Richmond', type: 'Room', location: 'London office', seats: 10, features: ['Screen', 'Whiteboard'], plate: null,
    });
  });

  it('API-5 · create carries the action key as the Idempotency-Key header', () => {
    resources.create(richmond, '9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f').subscribe(quietly);

    const req = creates()[0].request;
    expect(req.context.get(IDEMPOTENCY_KEY)).toBe('9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f');
    expect(req.headers.get('Idempotency-Key')).toBe('9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f');
  });

  it('API-5 · a retry of the same add-resource action after a network failure resends the same key', () => {
    const add = TestBed.runInInjectionContext(() => writeAction((key) => resources.create(richmond, key)));
    add.run().subscribe(quietly);
    const first = creates()[0];
    const key = first.request.headers.get('Idempotency-Key');
    first.error(new ProgressEvent('error'), { status: 0 });

    add.run().subscribe(quietly);

    expect(key).toBeTruthy();
    expect(creates()[0].request.headers.get('Idempotency-Key')).toBe(key);
  });

  it('RES-2 · retire posts the reason to /api/resources/{id}/retirement, with no Idempotency-Key', () => {
    resources.retire(hampstead, 'Floor L3 closing for refurbishment').subscribe(quietly);

    const req = backend.expectOne((r) => r.method === 'POST' && r.url === `/api/resources/${hampstead}/retirement`);
    expect(req.request.body).toEqual({ reason: 'Floor L3 closing for refurbishment' });
    expect(req.request.headers.has('Idempotency-Key')).toBe(false);
  });

  it('RES-1 · update puts the edited fields to /api/resources/{id}', () => {
    resources.update(hampstead, { ...richmond, name: 'Hampstead', seats: 4, features: ['Screen'] }).subscribe(quietly);

    const req = backend.expectOne((r) => r.method === 'PUT' && r.url === `/api/resources/${hampstead}`);
    expect(req.request.body).toMatchObject({ name: 'Hampstead', seats: 4, features: ['Screen'] });
  });
});

// F4: availability (RES-3, api-contract C8.4), blocks (RES-5, C8.3, C11) and the retire preview's read (RES-2, C8.6 with
// C1.4's office dates). The search is find's signed ready state: Room, Tue 24/11/2026 14:00–15:00, 6, Screen; the
// block is variant block-res5's (Board Room, Tue 24/11/2026 08:00–19:00, Projector replacement).
describe('ResourcesService · F4', () => {
  let resources: ResourcesService;
  let backend: HttpTestingController;
  const quietly = { error: () => undefined };
  const boardRoom = '00000000-0000-4000-8000-200000000001';
  const blocksUrl = `/api/resources/${boardRoom}/blocks`;
  const block = { start: '2026-11-24T08:00:00Z', end: '2026-11-24T19:00:00Z', reason: 'Projector replacement', cancelClashes: false };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor])), provideHttpClientTesting()],
    });
    resources = TestBed.inject(ResourcesService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.useRealTimers());

  const searches = () => backend.match((r) => r.method === 'GET' && r.url === '/api/availability');
  const blocks = () => backend.match((r) => r.method === 'POST' && r.url === blocksUrl);

  it('RES-3 · availability reads GET /api/availability with type, start, end, attendees and the features joined by commas', () => {
    resources.availability({
      type: 'Room', start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', attendees: 6, features: ['Screen', 'VideoConference'],
    }).subscribe(quietly);

    const sent = searches();
    expect(sent.length, 'GET /api/availability requests').toBe(1);
    const params = sent[0].request.params;
    expect(params.get('type')).toBe('Room');
    expect(params.get('start')).toBe('2026-11-24T14:00:00Z');
    expect(params.get('end')).toBe('2026-11-24T15:00:00Z');
    expect(params.get('attendees')).toBe('6');
    expect(params.get('features')).toBe('Screen,VideoConference');
  });

  it('UX-3 · availability is read fresh on every search, never from the session cache', () => {
    const query = { type: 'Room' as const, start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', attendees: 6, features: [] };
    resources.availability(query).subscribe(quietly);
    searches().forEach((r) => r.flush([]));
    resources.availability(query).subscribe(quietly);

    expect(searches().length, 'the second search is a second request').toBe(1);
  });

  it('RES-5 · block posts exactly {start, end, reason, cancelClashes} to /api/resources/{id}/blocks', () => {
    resources.block(boardRoom, block, '1f2e3d4c-5b6a-4978-8a9b-0c1d2e3f4a5b').subscribe(quietly);

    const sent = blocks();
    expect(sent.length, 'POST …/blocks requests').toBe(1);
    expect(sent[0].request.body).toStrictEqual(block);
  });

  it('API-5 · block carries the action key as the Idempotency-Key header', () => {
    resources.block(boardRoom, block, '1f2e3d4c-5b6a-4978-8a9b-0c1d2e3f4a5b').subscribe(quietly);

    expect(blocks()[0]?.request.headers.get('Idempotency-Key')).toBe('1f2e3d4c-5b6a-4978-8a9b-0c1d2e3f4a5b');
  });

  it('API-5 · a retry of the same block after a network failure resends the same key', () => {
    const save = TestBed.runInInjectionContext(() => writeAction((key) => resources.block(boardRoom, block, key)));
    save.run().subscribe(quietly);
    const first = blocks()[0];
    const key = first?.request.headers.get('Idempotency-Key');
    first?.error(new ProgressEvent('error'), { status: 0 });

    save.run().subscribe(quietly);

    expect(key, 'the first POST has a key').toBeTruthy();
    expect(blocks()[0]?.request.headers.get('Idempotency-Key')).toBe(key);
  });

  it('RES-2 · the retire preview reads the future bookings as starting after the API\'s now, with no from (api-contract C8.6, F4/10)', () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));

    resources.futureBookings(hampstead).subscribe(quietly);

    const reads = backend.match((r) => r.method === 'GET' && r.url === '/api/bookings');
    expect(reads.length, 'GET /api/bookings requests').toBe(1);
    expect(reads[0].request.params.get('resourceId')).toBe(hampstead);
    expect(reads[0].request.params.get('startsAfterNow')).toBe('true');
    expect(reads[0].request.params.has('from'), 'the preview sends no from').toBe(false);
  });
});

// F5: the catering menu (RES-4, api-contract C8.3, C9 amendment AC `CateringItem`), reference data through the session
// cache under `catering-items` (UX-3, web-architecture C5a). Items are seed.json's; the retirement is variant
// catering-retire's (Fruit bowl). The create and rename bodies are the red API tests' (CateringItemsEndpointTests:
// `{name, description}`), compared with exact equality (F3/8). The retirement body is `{}`: api-contract C8.3's
// `{reason?}` makes the reason optional and the signed catering-items region has no reason field (F5, David
// 2026-11-20). The fixture has no row for an added item, so the red API tests' own values stand in. The refused
// retirement is C2.8's 409 RES-4 row, word for word. A catering-item write is not one of api-contract C11.1's
// creates: no Idempotency-Key.
describe('ResourcesService · F5 catering menu', () => {
  let resources: ResourcesService;
  let backend: HttpTestingController;
  const quietly = { error: () => undefined };
  const fruitBowl = { id: '00000000-0000-4000-8000-300000000004', name: 'Fruit bowl', description: 'Fruit bowl', retired: false };
  const coffee = { id: '00000000-0000-4000-8000-300000000001', name: 'Coffee and tea', description: 'Coffee and tea', retired: false };
  const cheeseBoard = { id: '00000000-0000-4000-8000-3000000f5001', name: 'Cheese board', description: 'Cheese board', retired: false };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor])), provideHttpClientTesting()],
    });
    resources = TestBed.inject(ResourcesService);
    backend = TestBed.inject(HttpTestingController);
  });

  const menuReads = () => backend.match((r) => r.method === 'GET' && r.url === '/api/catering-items');

  it('RES-4 · cateringItems reads GET /api/catering-items and gives the API’s items as sent', () => {
    let got: unknown;
    resources.cateringItems().subscribe((items) => (got = items));

    const reads = menuReads();
    expect(reads.length, 'GET /api/catering-items requests').toBe(1);
    reads[0].flush([coffee, fruitBowl]);
    expect(got).toStrictEqual([coffee, fruitBowl]);
  });

  it('UX-3 · the catering menu is read once per session: a second read sends no request', () => {
    resources.cateringItems().subscribe(quietly);
    menuReads().forEach((r) => r.flush([coffee, fruitBowl]));
    let again: unknown;
    resources.cateringItems().subscribe((items) => (again = items));

    expect(menuReads().length, 'GET /api/catering-items on the second read').toBe(0);
    expect(again).toStrictEqual([coffee, fruitBowl]);
  });

  it('UX-3 · after an item is added (201) the next menu read is fetched fresh', () => {
    resources.cateringItems().subscribe(quietly);
    menuReads().forEach((r) => r.flush([coffee, fruitBowl]));
    resources.addCateringItem({ name: 'Cheese board', description: 'Cheese board' }).subscribe(quietly);
    backend.expectOne((r) => r.method === 'POST' && r.url === '/api/catering-items').flush(cheeseBoard, { status: 201, statusText: 'Created' });
    resources.cateringItems().subscribe(quietly);

    expect(menuReads().length, 'GET /api/catering-items after the add').toBe(1);
  });

  it('UX-3 · a refused retirement (409 RES-4) keeps the cached menu', () => {
    resources.cateringItems().subscribe(quietly);
    menuReads().forEach((r) => r.flush([coffee, fruitBowl]));
    resources.retireCateringItem(fruitBowl.id).subscribe(quietly);
    backend.expectOne((r) => r.method === 'POST' && r.url === `/api/catering-items/${fruitBowl.id}/retirement`)
      .flush(PINNED.cateringItemAlreadyRetired, { status: 409, statusText: 'Conflict' });
    resources.cateringItems().subscribe(quietly);

    expect(menuReads().length, 'GET /api/catering-items after the refused retirement').toBe(0);
  });

  it('RES-4 · addCateringItem posts exactly {name, description} to /api/catering-items, with no Idempotency-Key', () => {
    resources.addCateringItem({ name: 'Cheese board', description: 'Cheese board' }).subscribe(quietly);

    const post = backend.expectOne((r) => r.method === 'POST' && r.url === '/api/catering-items');
    expect(post.request.body).toStrictEqual({ name: 'Cheese board', description: 'Cheese board' });
    expect(post.request.headers.has('Idempotency-Key'), 'not an api-contract C11.1 create').toBe(false);
  });

  it('RES-4 · renameCateringItem puts exactly {name, description} to /api/catering-items/{id}', () => {
    resources.renameCateringItem(fruitBowl.id, { name: 'Deli wraps', description: 'Mixed deli wraps' }).subscribe(quietly);

    const put = backend.expectOne((r) => r.method === 'PUT' && r.url === `/api/catering-items/${fruitBowl.id}`);
    expect(put.request.body).toStrictEqual({ name: 'Deli wraps', description: 'Mixed deli wraps' });
  });

  it('RES-4 · retireCateringItem posts exactly {} to /api/catering-items/{id}/retirement (C8.3: the reason is optional, the signed region asks none) and gives the retired item', () => {
    let got: unknown;
    resources.retireCateringItem(fruitBowl.id).subscribe((item) => (got = item));

    const post = backend.expectOne((r) => r.method === 'POST' && r.url === `/api/catering-items/${fruitBowl.id}/retirement`);
    expect(post.request.body).toStrictEqual({});
    post.flush({ ...fruitBowl, retired: true });
    expect(got).toStrictEqual({ ...fruitBowl, retired: true });
  });
});
