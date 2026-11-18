import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { IDEMPOTENCY_KEY, idempotencyInterceptor } from '../write/idempotency.interceptor';
import { writeAction } from '../write/write-action';
import { UserInput, UsersService } from './users.service';

// api-contract C8.2 and C11, web-architecture C5a, testing C9. Bodies are variants user-201 and deactivate-ben.
const grace: UserInput = { name: 'Grace Owusu', email: 'grace.owusu@example.com', role: 'Member', isDriver: false };
const ben = '00000000-0000-4000-8000-100000000007';

describe('UsersService', () => {
  let users: UsersService;
  let backend: HttpTestingController;
  const quietly = { error: () => undefined };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([idempotencyInterceptor])), provideHttpClientTesting()],
    });
    users = TestBed.inject(UsersService);
    backend = TestBed.inject(HttpTestingController);
  });

  const creates = () => backend.match((r) => r.method === 'POST' && r.url === '/api/users');

  it('USER-1 · create posts name, email, role and the driver flag to /api/users', () => {
    users.create(grace, '3d6f4a2e-8b1c-4e5f-9a0b-1c2d3e4f5a6b').subscribe(quietly);

    expect(creates()[0].request.body).toEqual(grace);
  });

  it('API-5 · create puts the action key on the IDEMPOTENCY_KEY context and the Idempotency-Key header', () => {
    users.create(grace, '3d6f4a2e-8b1c-4e5f-9a0b-1c2d3e4f5a6b').subscribe(quietly);

    const req = creates()[0].request;
    expect(req.context.get(IDEMPOTENCY_KEY)).toBe('3d6f4a2e-8b1c-4e5f-9a0b-1c2d3e4f5a6b');
    expect(req.headers.get('Idempotency-Key')).toBe('3d6f4a2e-8b1c-4e5f-9a0b-1c2d3e4f5a6b');
  });

  it('API-5 · a retry of the same add-user action after a 503 resends the same Idempotency-Key', () => {
    const add = TestBed.runInInjectionContext(() => writeAction((key) => users.create(grace, key)));
    add.run().subscribe(quietly);
    const first = creates()[0];
    const key = first.request.headers.get('Idempotency-Key');
    first.flush({ status: 503, title: 'Service unavailable' }, { status: 503, statusText: 'Service Unavailable' });

    add.run().subscribe(quietly);

    expect(key).toBeTruthy();
    expect(creates()[0].request.headers.get('Idempotency-Key')).toBe(key);
  });

  it('USER-3 · deactivate posts the reason to /api/users/{id}/deactivation', () => {
    users.deactivate(ben, 'Left the company').subscribe(quietly);

    const req = backend.expectOne((r) => r.method === 'POST' && r.url === `/api/users/${ben}/deactivation`);
    expect(req.request.body).toEqual({ reason: 'Left the company' });
    expect(req.request.headers.has('Idempotency-Key')).toBe(false);
  });

  it('UX-3 · the user list is never cached: each list() asks the API', () => {
    users.list().subscribe(quietly);
    backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/users'))[0]
      .flush({ items: [], page: 1, pageSize: 25, totalCount: 0 });
    users.list().subscribe(quietly);

    expect(backend.match((r) => r.method === 'GET' && r.url.startsWith('/api/users')).length).toBe(1);
  });
});
