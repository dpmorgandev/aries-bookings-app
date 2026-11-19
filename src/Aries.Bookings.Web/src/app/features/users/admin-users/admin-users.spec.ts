import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
import { AdminUsers } from './admin-users';

// UX-2, USER-1, USER-3 on the admin-users screen (docs/design/screens/admin-users). Users are seed.json's eight; the
// new user is variant user-201, the duplicate user-409, the deactivation deactivate-ben. Controls are found the
// way a person finds them: by their label or their words, inside the signed region. Every refusal is an api-contract
// C2.8 row (F3/10), from the one shared constant.
const seedUsers = [
  { id: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
  { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
  { id: '00000000-0000-4000-8000-100000000003', name: 'Maya Chen', email: 'maya.chen@example.com', role: 'Member', isDriver: true, active: true },
  { id: '00000000-0000-4000-8000-100000000004', name: 'Jordan Lee', email: 'jordan.lee@example.com', role: 'Member', isDriver: false, active: true },
  { id: '00000000-0000-4000-8000-100000000005', name: 'Tom Hughes', email: 'tom.hughes@example.com', role: 'Member', isDriver: false, active: true },
  { id: '00000000-0000-4000-8000-100000000006', name: 'Aisha Rahman', email: 'aisha.rahman@example.com', role: 'Member', isDriver: false, active: true },
  { id: '00000000-0000-4000-8000-100000000007', name: 'Ben Carter', email: 'ben.carter@example.com', role: 'Member', isDriver: false, active: true },
  { id: '00000000-0000-4000-8000-100000000008', name: 'Lucy Evans', email: 'lucy.evans@example.com', role: 'Member', isDriver: false, active: false },
];
const priya = seedUsers[0];
const ben = seedUsers[6];
const grace = { id: '0193b2c3-0000-7000-8000-000000000301', name: 'Grace Owusu', email: 'grace.owusu@example.com', role: 'Member', isDriver: false, active: true };
const duplicateEmail = PINNED.duplicateEmail;
const page = <T>(items: T[]) => ({ items, page: 1, pageSize: 25, totalCount: items.length });

const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();

describe('AdminUsers', () => {
  let fixture: ComponentFixture<AdminUsers>;
  let backend: HttpTestingController;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [AdminUsers],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AdminUsers);
    await settle();
  });

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  const host = () => fixture.nativeElement as HTMLElement;
  const region = (id: string) => host().querySelector<HTMLElement>(`[data-region="${id}"]`);
  const isListRead = (r: HttpRequest<unknown>) => r.method === 'GET' && (r.url === '/api/users' || r.url.startsWith('/api/users?'));
  const posts = (url = '/api/users') => backend.match((r) => r.method === 'POST' && r.url === url);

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

  function choose(el: HTMLInputElement, optionText: string) {
    const select = el as unknown as HTMLSelectElement;
    const option = mustFind([...select.options].find((o) => words(o) === optionText), `an option "${optionText}"`);
    select.selectedIndex = option.index;
    select.dispatchEvent(new Event('change', { bubbles: true }));
  }

  /** Answers every pending read of the user list (a screen may append the response or read the list again). */
  async function answerListReads(users: unknown[]) {
    for (const read of backend.match(isListRead)) read.flush(page(users));
    await settle();
  }

  async function fillAddUser(name: string, email: string) {
    const form = region('add-user');
    type(control(form, 'Name'), name);
    type(control(form, 'Email'), email);
    choose(control(form, 'Role'), 'Member');
    await settle();
  }

  const addButton = () => mustFind(region('add-user')?.querySelector<HTMLButtonElement>('button[type="submit"]'), 'the add-user submit button');

  async function openDeactivateBen() {
    button(region('user-table'), /^Deactivate\b.*Ben Carter/).click();
    await settle();
    type(control(region('deactivate'), 'Reason'), 'Left the company');
    await settle();
  }

  const confirmDeactivate = () => button(region('deactivate'), /^(Deactivate|Deactivating)\b.*Ben Carter/);
  const benRow = () => mustFind([...(region('user-table')?.querySelectorAll('tr') ?? [])].find((tr) => words(tr).includes('ben.carter@example.com')), "Ben Carter's row");

  it('UX-2 · the user table is aria-busy while the list loads, and not after', async () => {
    expect(region('user-table')?.getAttribute('aria-busy')).toBe('true');

    await answerListReads(seedUsers);

    expect(region('user-table')?.getAttribute('aria-busy')).not.toBe('true');
    expect(words(region('user-table'))).toContain('maya.chen@example.com');
  });

  it('USER-1 · add user posts the name, email, role and driver flag from the form', async () => {
    await answerListReads(seedUsers);
    await fillAddUser('Grace Owusu', 'grace.owusu@example.com');

    addButton().click();
    await settle();

    expect(posts()[0]?.request.body).toEqual({ name: 'Grace Owusu', email: 'grace.owusu@example.com', role: 'Member', isDriver: false });
  });

  it('UX-2 · add user is disabled and aria-busy while POST /api/users is in flight', async () => {
    await answerListReads(seedUsers);
    await fillAddUser('Grace Owusu', 'grace.owusu@example.com');

    addButton().click();
    await settle();

    expect(addButton().disabled).toBe(true);
    expect(addButton().getAttribute('aria-busy')).toBe('true');
    const [post] = posts();
    post.flush(grace, { status: 201, statusText: 'Created' });
    await answerListReads([...seedUsers, grace]);
    expect(addButton().getAttribute('aria-busy')).not.toBe('true');
  });

  it('UX-2 · a double click on add user sends one POST /api/users', async () => {
    await answerListReads(seedUsers);
    await fillAddUser('Grace Owusu', 'grace.owusu@example.com');

    addButton().click();
    addButton().click();
    await settle();
    addButton().click();
    await settle();

    expect(posts().length).toBe(1);
  });

  it('UX-2 · the new user shows in the user table only after the 201', async () => {
    await answerListReads(seedUsers);
    await fillAddUser('Grace Owusu', 'grace.owusu@example.com');
    addButton().click();
    await settle();
    const post: TestRequest = mustFind(posts()[0], 'the POST /api/users');

    expect(words(region('user-table'))).not.toContain('grace.owusu@example.com');
    post.flush(grace, { status: 201, statusText: 'Created' });
    await answerListReads([...seedUsers, grace]);

    expect(words(region('user-table'))).toContain('grace.owusu@example.com');
  });

  it('USER-1 · a 409 duplicate email adds no row and shows the API words on the email field', async () => {
    await answerListReads(seedUsers);
    await fillAddUser('Grace Owusu', 'maya.chen@example.com');
    addButton().click();
    await settle();

    mustFind(posts()[0], 'the POST /api/users').flush(duplicateEmail, { status: 409, statusText: 'Conflict' });
    await answerListReads(seedUsers);

    expect(words(region('user-table'))).not.toContain('Grace Owusu');
    const email = control(region('add-user'), 'Email');
    expect(email.getAttribute('aria-invalid')).toBe('true');
    const describedBy = (email.getAttribute('aria-describedby') ?? '').split(/\s+/).filter(Boolean);
    expect(describedBy.map((id) => words(host().querySelector(`#${CSS.escape(id)}`))).join(' ')).toContain(duplicateEmail.detail);
  });

  it('USER-1 · after the 409 the error summary names the problem and takes focus', async () => {
    await answerListReads(seedUsers);
    await fillAddUser('Grace Owusu', 'maya.chen@example.com');
    addButton().click();
    await settle();

    mustFind(posts()[0], 'the POST /api/users').flush(duplicateEmail, { status: 409, statusText: 'Conflict' });
    await answerListReads(seedUsers);

    const summary = mustFind(region('add-user')?.querySelector('[data-comp^="error-summary"]'), 'the error summary');
    expect(words(summary)).toContain(duplicateEmail.detail);
    expect(summary.contains(document.activeElement)).toBe(true);
  });

  it('USER-3 · deactivate asks for a reason and posts it to /api/users/{id}/deactivation', async () => {
    await answerListReads(seedUsers);
    await openDeactivateBen();

    confirmDeactivate().click();
    await settle();

    expect(posts(`/api/users/${ben.id}/deactivation`)[0]?.request.body).toEqual({ reason: 'Left the company' });
  });

  it('UX-2 · the deactivate confirm is disabled and aria-busy while in flight, and a double click sends one', async () => {
    await answerListReads(seedUsers);
    await openDeactivateBen();

    confirmDeactivate().click();
    confirmDeactivate().click();
    await settle();

    expect(confirmDeactivate().disabled).toBe(true);
    expect(confirmDeactivate().getAttribute('aria-busy')).toBe('true');
    expect(posts(`/api/users/${ben.id}/deactivation`).length).toBe(1);
  });

  it('USER-3 · Ben shows Deactivated only after the server confirms', async () => {
    await answerListReads(seedUsers);
    await openDeactivateBen();
    confirmDeactivate().click();
    await settle();
    const post = mustFind(posts(`/api/users/${ben.id}/deactivation`)[0], 'the deactivation POST');

    expect(words(benRow())).not.toContain('Deactivated');
    post.flush({ ...ben, active: false });
    await answerListReads(seedUsers.map((u) => (u.id === ben.id ? { ...u, active: false } : u)));

    expect(words(benRow())).toContain('Deactivated');
  });

  it('USER-3 · a 409 already deactivated shows the API words and leaves the row as it was', async () => {
    await answerListReads(seedUsers);
    await openDeactivateBen();
    confirmDeactivate().click();
    await settle();

    mustFind(posts(`/api/users/${ben.id}/deactivation`)[0], 'the deactivation POST').flush(
      PINNED.alreadyDeactivated, { status: 409, statusText: 'Conflict' });
    await answerListReads(seedUsers);

    expect(words(host())).toContain('Ben Carter is already deactivated, so nothing changed. Pick an active user to deactivate.');
    expect(words(benRow())).not.toContain('Deactivated');
  });

  it('USER-3 · a 403 USER-3 (the admin was deactivated) shows the API words and adds no row', async () => {
    await answerListReads(seedUsers);
    await fillAddUser('Grace Owusu', 'grace.owusu@example.com');
    addButton().click();
    await settle();

    mustFind(posts()[0], 'the POST /api/users').flush(PINNED.deactivatedActor, { status: 403, statusText: 'Forbidden' });
    await answerListReads(seedUsers);

    expect(words(host())).toContain("Your account is deactivated, so it can't make changes. Sign in with an active account to continue.");
    expect(words(region('user-table'))).not.toContain('Grace Owusu');
  });

  // F3/9 (F3-9.6): api-contract C8.2 and C2.8 refuse an admin's own deactivation with 422 USER-3. No signed page draws
  // this refusal, so the words are the API's: the catalog title and the pinned detail, in the dialog's inline alert.
  it('USER-3 · Priya Shah deactivating herself is refused 422: the dialog stays open with Rule not met and the API words, her row stays Active', async () => {
    await answerListReads(seedUsers);
    button(region('user-table'), /^Deactivate\b.*Priya Shah/).click();
    await settle();
    type(control(region('deactivate'), 'Reason'), 'Leaving the company');
    await settle();
    const confirm = () => button(region('deactivate'), /^(Deactivate|Deactivating)\b.*Priya Shah/);
    confirm().click();
    await settle();

    mustFind(posts(`/api/users/${priya.id}/deactivation`)[0], 'the deactivation POST').flush(
      PINNED.ownDeactivation, { status: 422, statusText: 'Unprocessable Entity' });
    await answerListReads(seedUsers);

    const deactivate = mustFind(region('deactivate'), 'the deactivate region');
    expect(deactivate.querySelector('dialog'), 'the dialog is still open').toBeTruthy();
    const alert = mustFind(deactivate.querySelector('[role="alert"][data-comp^="inline-alert"]'), 'the inline alert');
    expect(words(alert.querySelector('.k-inline-alert__title'))).toBe('Rule not met');
    expect(words(alert.querySelector('.k-inline-alert__text'))).toBe("You can't deactivate your own account, Priya Shah. Ask another admin to deactivate it.");
    expect(deactivate.querySelector('[data-comp^="success-banner"]'), 'no Deactivated banner').toBeNull();
    expect(words(deactivate)).not.toContain('Deactivated');
    const priyaRow = mustFind([...(region('user-table')?.querySelectorAll('tr') ?? [])].find((tr) => words(tr).includes('priya.shah@example.com')), "Priya Shah's row");
    expect(words(priyaRow)).toContain('Active');
    expect(words(priyaRow)).not.toContain('Deactivated');
    expect(confirm().disabled, 'the confirm button is enabled again').toBe(false);
    expect(button(region('deactivate'), /^Keep Priya Shah active/).disabled, 'the keep button is enabled again').toBe(false);
  });
});
