import { HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { alreadyCancelled409, blockClash409 } from '../../../testing/f4-bookings';
import { PINNED_PROBLEMS as PINNED } from '../../../testing/pinned-problems';
import { toProblem } from './problem';

// web-architecture C7, testing C9. Bodies are api-contract C2's shapes; the words are api-contract C2.8's rows
// (F3/10), from the one shared constant.
const json = new HttpHeaders({ 'Content-Type': 'application/problem+json' });

function refused(status: number, body: unknown, headers = json): HttpErrorResponse {
  return new HttpErrorResponse({ status, statusText: 'refused', url: '/api/users', error: body, headers });
}

describe('toProblem', () => {
  it('USER-1 · a 409 duplicate email keeps its status, ruleId, detail and traceId', () => {
    const problem = toProblem(refused(409, PINNED.duplicateEmail));

    expect(problem.status).toBe(409);
    expect(problem.ruleId).toBe('USER-1');
    expect(problem.detail).toBe('maya.chen@example.com is already used by another user. Enter a different email.');
    expect(problem.traceId).toBe(PINNED.duplicateEmail.traceId);
  });

  it('RES-1 · a 409 duplicate name keeps the detail that names the resource', () => {
    const problem = toProblem(refused(409, PINNED.duplicateName));

    expect(problem.ruleId).toBe('RES-1');
    expect(problem.detail).toContain('Thames');
  });

  it('RES-1 · a 422 keeps every violation in violations[], in order', () => {
    const problem = toProblem(refused(422, PINNED.carAttributes));

    expect(problem.status).toBe(422);
    expect(problem.title).toBe('Rule not met');
    expect(problem.violations).toEqual([
      { ruleId: 'RES-1', detail: 'A Car has no features, but Screen was given. Remove the features.' },
      { ruleId: 'RES-1', detail: 'A Car needs a plate. Give its number plate.' },
    ]);
  });

  it('RES-1 · a 422 with one violation and no violations[] gets one built from ruleId and detail', () => {
    const { type, title, status, ruleId, detail, traceId } = PINNED.carNeedsPlate;
    const problem = toProblem(refused(422, { type, title, status, ruleId, detail, traceId }));

    expect(problem.violations).toEqual([{ ruleId: 'RES-1', detail: 'A Car needs a plate. Give its number plate.' }]);
  });

  it('USER-3 · a 403 USER-3 (deactivated actor) keeps its detail for the screen to show', () => {
    const problem = toProblem(refused(403, PINNED.deactivatedActor));

    expect(problem.status).toBe(403);
    expect(problem.ruleId).toBe('USER-3');
    expect(problem.detail).toBe("Your account is deactivated, so it can't make changes. Sign in with an active account to continue.");
  });

  it('RES-2 · a 409 already retired keeps its ruleId and detail', () => {
    const problem = toProblem(refused(409, PINNED.alreadyRetired));

    expect(problem.ruleId).toBe('RES-2');
    expect(problem.detail).toBe('Hampstead is already retired, so nothing changed. Pick a resource that is still active.');
  });

  it('missing violations, alternatives and errors become empty', () => {
    const problem = toProblem(refused(409, PINNED.duplicateEmail));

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

  // F4 (RES-5, api-contract C8.3): a block over bookings with cancelClashes false is 409 BOOK-1 listing
  // clashingBookings[] (Booking[]); the admin-resource block region lists them first, so the problem must keep them.
  it('RES-5 · a block 409 keeps its clashingBookings[] as the API sent them', () => {
    const problem = toProblem(refused(409, blockClash409)) as unknown as Record<string, unknown>;

    expect(problem['ruleId']).toBe('BOOK-1');
    expect(problem['clashingBookings']).toEqual(blockClash409.clashingBookings);
  });

  it('RES-5 · a problem with no clashingBookings gets an empty list, as alternatives does', () => {
    const problem = toProblem(refused(409, alreadyCancelled409)) as unknown as Record<string, unknown>;

    expect(problem['clashingBookings']).toEqual([]);
  });
});
