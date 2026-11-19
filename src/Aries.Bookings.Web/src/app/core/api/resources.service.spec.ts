import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { cacheInterceptor } from '../cache/cache.interceptor';
import { IDEMPOTENCY_KEY, idempotencyInterceptor } from '../write/idempotency.interceptor';
import { writeAction } from '../write/write-action';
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
