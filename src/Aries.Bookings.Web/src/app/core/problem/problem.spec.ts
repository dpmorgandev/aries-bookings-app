import { HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { toProblem } from './problem';

// web-architecture C7, testing C9. Bodies are api-contract C2's shapes; the words are the fixture variants'.
const json = new HttpHeaders({ 'Content-Type': 'application/problem+json' });

function refused(status: number, body: unknown, headers = json): HttpErrorResponse {
  return new HttpErrorResponse({ status, statusText: 'refused', url: '/api/users', error: body, headers });
}

describe('toProblem', () => {
  it('USER-1 · a 409 duplicate email keeps its status, ruleId, detail and traceId', () => {
    const problem = toProblem(refused(409, {
      type: '/problems/user-1', title: 'Email already used', status: 409,
      detail: 'maya.chen@example.com is already used by another user. Enter a different email.',
      instance: '/api/users', ruleId: 'USER-1', traceId: '00-user-409',
    }));

    expect(problem.status).toBe(409);
    expect(problem.ruleId).toBe('USER-1');
    expect(problem.detail).toBe('maya.chen@example.com is already used by another user. Enter a different email.');
    expect(problem.traceId).toBe('00-user-409');
  });

  it('RES-1 · a 409 duplicate name keeps the detail that names the resource', () => {
    const problem = toProblem(refused(409, {
      type: '/problems/res-1', title: 'Name already used', status: 409,
      detail: 'A resource called Thames already exists. Choose another name.', ruleId: 'RES-1', traceId: '00-res-409',
    }));

    expect(problem.ruleId).toBe('RES-1');
    expect(problem.detail).toContain('Thames');
  });

  it('RES-1 · a 422 keeps every violation in violations[], in order', () => {
    const problem = toProblem(refused(422, {
      type: '/problems/res-1', title: 'Resource is not valid', status: 422, detail: '2 rules failed.', ruleId: 'RES-1',
      violations: [
        { ruleId: 'RES-1', detail: 'A car needs a plate. Enter the plate, e.g. AR24 BKA.' },
        { ruleId: 'RES-1', detail: 'Cars have no features. Clear Screen.' },
      ],
      traceId: '00-res-422',
    }));

    expect(problem.status).toBe(422);
    expect(problem.violations).toEqual([
      { ruleId: 'RES-1', detail: 'A car needs a plate. Enter the plate, e.g. AR24 BKA.' },
      { ruleId: 'RES-1', detail: 'Cars have no features. Clear Screen.' },
    ]);
  });

  it('RES-1 · a 422 with one violation and no violations[] gets one built from ruleId and detail', () => {
    const problem = toProblem(refused(422, {
      type: '/problems/res-1', title: 'Resource is not valid', status: 422, ruleId: 'RES-1',
      detail: 'A car needs a plate. Enter the plate, e.g. AR24 BKA.', traceId: '00-res-422-one',
    }));

    expect(problem.violations).toEqual([{ ruleId: 'RES-1', detail: 'A car needs a plate. Enter the plate, e.g. AR24 BKA.' }]);
  });

  it('USER-3 · a 403 USER-3 (deactivated actor) keeps its detail for the screen to show', () => {
    const problem = toProblem(refused(403, {
      type: '/problems/user-3', title: 'Account deactivated', status: 403, ruleId: 'USER-3',
      detail: 'Your account is deactivated, so you cannot make changes. Ask an admin to reactivate it.', traceId: '00-u3',
    }));

    expect(problem.status).toBe(403);
    expect(problem.ruleId).toBe('USER-3');
    expect(problem.detail).toBe('Your account is deactivated, so you cannot make changes. Ask an admin to reactivate it.');
  });

  it('RES-2 · a 409 already retired keeps its ruleId and detail', () => {
    const problem = toProblem(refused(409, {
      type: '/problems/res-2', title: 'Already retired', status: 409, ruleId: 'RES-2',
      detail: 'Hampstead is already retired. Nothing changed.', traceId: '00-r2',
    }));

    expect(problem.ruleId).toBe('RES-2');
    expect(problem.detail).toBe('Hampstead is already retired. Nothing changed.');
  });

  it('missing violations, alternatives and errors become empty', () => {
    const problem = toProblem(refused(409, { title: 'Email already used', status: 409, ruleId: 'USER-1', detail: 'x' }));

    expect(problem.violations).toEqual([]);
    expect(problem.alternatives).toEqual([]);
    expect(problem.errors).toEqual({});
  });

  it('a 400 keeps errors{} keyed by JSON path', () => {
    const problem = toProblem(refused(400, {
      title: 'One or more fields are invalid.', status: 400,
      errors: { '$.email': ['Enter an email address.'] }, traceId: '00-400',
    }));

    expect(problem.errors).toEqual({ '$.email': ['Enter an email address.'] });
    expect(problem.ruleId).toBeUndefined();
  });

  it('a non-JSON body becomes Something went wrong with the status', () => {
    const problem = toProblem(refused(502, '<html>Bad gateway</html>', new HttpHeaders({ 'Content-Type': 'text/html' })));

    expect(problem.status).toBe(502);
    expect(problem.title).toBe('Something went wrong');
    expect(problem.violations).toEqual([]);
  });

  it('a network failure (status 0) becomes Something went wrong', () => {
    const problem = toProblem(new HttpErrorResponse({ status: 0, error: new ProgressEvent('error'), url: '/api/users' }));

    expect(problem.status).toBe(0);
    expect(problem.title).toBe('Something went wrong');
  });
});
