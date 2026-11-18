import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { errorInterceptor } from '../../../core/problem/error.interceptor';
import { SignIn } from './sign-in';

// USER-2, USER-3, UX-2 on the sign-in screen (docs/design/screens/sign-in). Demo accounts are seed.json's demo users
// (Sam Okafor, Member; Priya Shah, Admin); Lucy Evans is the seed's deactivated user. The 401 body is the same for a
// wrong password and a deactivated account (api-contract C3.5). What is typed in the password field is a value the
// mocked API never checks, not anyone's password.
const sam = { userId: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', role: 'Member' };
const priya = { userId: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', role: 'Admin' };
const samSession = {
  accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: sam.userId, name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
};
// The API's real 401 body (api-contract C3.5, ProblemCatalog.Unauthenticated): the same for an unknown email, a wrong
// password and a deactivated user, except that every request has its own traceId (F3/4).
const notRecognised = (traceId: string) => ({
  type: '/problems/unauthenticated', title: 'Not signed in', status: 401, ruleId: 'USER-2',
  detail: 'Email or password not recognised', instance: '/api/sessions', traceId,
});
const badCredentialsTrace = '00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-00';
const deactivatedTrace = '00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-00';
const typedInTheForm = 'typed-in-the-form';

const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();

describe('SignIn', () => {
  let fixture: ComponentFixture<SignIn>;
  let backend: HttpTestingController;

  beforeEach(async () => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      imports: [SignIn],
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(SignIn);
    await settle();
  });

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  const host = () => fixture.nativeElement as HTMLElement;
  const region = (id: string) => host().querySelector<HTMLElement>(`[data-region="${id}"]`);
  const demoPosts = () => backend.match((r) => r.method === 'POST' && r.url === '/api/demo-sessions');
  const sessionPosts = () => backend.match((r) => r.method === 'POST' && r.url === '/api/sessions');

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
    return mustFind([...scope.querySelectorAll('button')].find((b) => name.test(words(b))), `a button ${name}`);
  }

  function type(el: HTMLInputElement, value: string) {
    el.value = value;
    el.dispatchEvent(new Event('input', { bubbles: true }));
    el.dispatchEvent(new Event('change', { bubbles: true }));
  }

  async function answerDemoAccounts() {
    backend.match('/api/demo-accounts').forEach((r) => r.flush([sam, priya]));
    await settle();
  }

  const memberButton = () => button(region('demo-picker'), /(Sign in as Member|Signing in).*Sam Okafor/);
  const submit = () => mustFind(region('sign-in-form')?.querySelector<HTMLButtonElement>('button[type="submit"]'), 'the sign-in submit button');

  async function submitForm(email: string) {
    const form = region('sign-in-form');
    type(control(form, 'Email'), email);
    type(control(form, 'Password'), typedInTheForm);
    await settle();
    submit().click();
    await settle();
  }

  it('USER-2 · the demo picker shows a one-click button for each demo account', async () => {
    await answerDemoAccounts();

    const picker = words(region('demo-picker'));
    expect(picker).toContain('Sign in as Member');
    expect(picker).toContain('Sam Okafor');
    expect(picker).toContain('Sign in as Admin');
    expect(picker).toContain('Priya Shah');
  });

  it('USER-2 · Sign in as Member posts only Sam’s userId to /api/demo-sessions', async () => {
    await answerDemoAccounts();

    memberButton().click();
    await settle();

    expect(demoPosts()[0]?.request.body).toEqual({ userId: sam.userId });
  });

  it('UX-2 · the demo button is disabled and aria-busy while its sign-in is in flight, and a double click sends one', async () => {
    await answerDemoAccounts();

    memberButton().click();
    memberButton().click();
    await settle();

    expect(memberButton().disabled).toBe(true);
    expect(memberButton().getAttribute('aria-busy')).toBe('true');
    expect(demoPosts().length).toBe(1);
  });

  it('USER-2 · a demo sign-in stores the session the API returned', async () => {
    await answerDemoAccounts();
    memberButton().click();
    await settle();

    mustFind(demoPosts()[0], 'the demo-sessions POST').flush(samSession, { status: 201, statusText: 'Created' });
    await settle();

    expect(sessionStorage.getItem('aries.session')).toContain('token-for-sam');
  });

  it('USER-2 · when demo accounts return 404 the picker is hidden and the email form still works', async () => {
    backend.expectOne('/api/demo-accounts').flush({ status: 404, title: 'Not found' }, { status: 404, statusText: 'Not Found' });
    await settle();

    expect(region('demo-picker')).toBeNull();
    await submitForm('maya.chen@example.com');
    expect(sessionPosts()[0]?.request.body).toEqual({ email: 'maya.chen@example.com', password: typedInTheForm });
  });

  it('UX-2 · Sign in with email is disabled and aria-busy while POST /api/sessions is in flight', async () => {
    await answerDemoAccounts();

    await submitForm('maya.chen@example.com');

    expect(submit().disabled).toBe(true);
    expect(submit().getAttribute('aria-busy')).toBe('true');
    expect(sessionPosts().length).toBe(1);
  });

  it('USER-3 · a deactivated account sees the same message as a wrong password, and focus moves to it', async () => {
    await answerDemoAccounts();
    await submitForm('maya.chen@example.com');
    mustFind(sessionPosts()[0], 'the first sign-in POST').flush(notRecognised(badCredentialsTrace), { status: 401, statusText: 'Unauthorized' });
    await settle();
    const wrongPassword = words(region('sign-in-form')?.querySelector('[data-comp^="error-summary"]'));

    await submitForm('lucy.evans@example.com');
    mustFind(sessionPosts()[0], 'the second sign-in POST').flush(notRecognised(deactivatedTrace), { status: 401, statusText: 'Unauthorized' });
    await settle();
    const summary = mustFind(region('sign-in-form')?.querySelector('[data-comp^="error-summary"]'), 'the error summary');

    expect(wrongPassword).not.toBe('');
    expect(words(summary)).toBe(wrongPassword);
    expect(words(summary)).not.toContain('lucy.evans@example.com');
    expect(summary.contains(document.activeElement)).toBe(true);
  });

  it('USER-2 · a 401 from POST /api/sessions shows the API detail as the summary title, the line to check and retry, and no trace ID', async () => {
    await answerDemoAccounts();
    await submitForm('maya.chen@example.com');
    mustFind(sessionPosts()[0], 'the sign-in POST').flush(notRecognised(badCredentialsTrace), { status: 401, statusText: 'Unauthorized' });
    await settle();
    const summary = mustFind(region('sign-in-form')?.querySelector<HTMLElement>('[data-comp^="error-summary"]'), 'the error summary');

    expect(words(summary.querySelector('#signin-summary-title'))).toBe('Email or password not recognised');
    expect(words(summary.querySelector('.k-error-summary__list'))).toBe('Check your email and password, then sign in again');
    expect(words(summary)).not.toContain(badCredentialsTrace);
    expect(words(summary)).not.toMatch(/trace id/i);
  });
});
