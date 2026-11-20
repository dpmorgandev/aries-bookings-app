import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import {
  boardRoomOwn, previewOfTwoHours, previewOfTwoHoursForEveryRoom, roomDefaults, rules as ruleWords,
} from '../../../testing/f5-constraints';
import { cacheInterceptor } from '../cache/cache.interceptor';
import { idempotencyInterceptor } from '../write/idempotency.interceptor';
import { ConstraintSet, ConstraintsService } from './constraints.service';

// api-contract C8.5 (CON-1..11), web-architecture C5a (UX-3), testing C9. Board Room and Thames are seed.json's; the
// rule words are derived.json's (the API's `text`); the 2 h preview is variant preview-con11's Board Room rows.
// Bodies are compared with exact equality (F3/8) against the red API tests' ConstraintSet wire:
// {maxDurationMinutes, minNoticeMinutes, horizonDays, availabilityWindow {days, opens, closes},
//  whoMayBook {allowedRoles, requiredFlag}, bufferMinutes, quota, requiresApproval}.
const boardRoom = '00000000-0000-4000-8000-200000000001';
const thames = '00000000-0000-4000-8000-200000000002';
const quietly = { error: () => undefined };

describe('ConstraintsService', () => {
  let constraints: ConstraintsService;
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor])), provideHttpClientTesting()],
    });
    constraints = TestBed.inject(ConstraintsService);
    backend = TestBed.inject(HttpTestingController);
  });

  const rulesOf = (id: string) => (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === `/api/resources/${id}/rules`;
  const ruleReads = (id: string) => backend.match(rulesOf(id));

  it('CON-10 · rules reads GET /api/resources/{id}/rules and gives the API’s words in the API’s order', () => {
    let got: unknown;
    constraints.rules(thames).subscribe((r) => (got = r));

    const reads = ruleReads(thames);
    expect(reads.length, 'GET …/rules requests').toBe(1);
    reads[0].flush(ruleWords.thames);
    expect(got).toStrictEqual(ruleWords.thames);
  });

  it('UX-3 · a second rules read for the same resource sends no request (session cache rules:<resourceId>)', () => {
    constraints.rules(thames).subscribe();
    ruleReads(thames).forEach((r) => r.flush(ruleWords.thames));
    let again: unknown;
    constraints.rules(thames).subscribe((r) => (again = r));

    expect(ruleReads(thames).length, 'GET …/rules requests on the second read').toBe(0);
    expect(again).toStrictEqual(ruleWords.thames);
  });

  it('UX-3 · each resource’s rules are cached under their own key: Board Room’s are read although Thames’s are held', () => {
    constraints.rules(thames).subscribe();
    ruleReads(thames).forEach((r) => r.flush(ruleWords.thames));
    constraints.rules(boardRoom).subscribe();

    expect(ruleReads(boardRoom).length, 'GET Board Room …/rules requests').toBe(1);
  });

  it('UX-3 · after a 2xx write (the rules saved) the next rules read is fetched fresh', () => {
    constraints.rules(boardRoom).subscribe();
    ruleReads(boardRoom).forEach((r) => r.flush(ruleWords.boardRoom));
    constraints.saveForResource(boardRoom, { ...boardRoomOwn, maxDurationMinutes: 120 }).subscribe();
    backend.expectOne((r) => r.method === 'PUT' && r.url === `/api/resources/${boardRoom}/constraints`).flush({ ...boardRoomOwn, maxDurationMinutes: 120 });
    constraints.rules(boardRoom).subscribe();

    expect(ruleReads(boardRoom).length, 'GET …/rules requests after the save').toBe(1);
  });

  it('UX-3 · a refused write (422) keeps the cached rules', () => {
    constraints.rules(boardRoom).subscribe();
    ruleReads(boardRoom).forEach((r) => r.flush(ruleWords.boardRoom));
    constraints.saveForResource(boardRoom, { ...boardRoomOwn, maxDurationMinutes: -30 }).subscribe(quietly);
    backend.expectOne((r) => r.method === 'PUT' && r.url === `/api/resources/${boardRoom}/constraints`)
      .flush({ status: 422, ruleId: 'CON-1' }, { status: 422, statusText: 'Unprocessable Entity' });
    constraints.rules(boardRoom).subscribe();

    expect(ruleReads(boardRoom).length, 'GET …/rules requests after the refused save').toBe(0);
  });

  it('UX-3 · a failed rules read is not kept: the next read asks again', () => {
    constraints.rules(thames).subscribe(quietly);
    ruleReads(thames).forEach((r) => r.flush({ status: 500 }, { status: 500, statusText: 'Server Error' }));
    constraints.rules(thames).subscribe(quietly);

    expect(ruleReads(thames).length, 'GET …/rules requests after the failure').toBe(1);
  });

  it('CON-1 · forResource reads GET /api/resources/{id}/constraints, fresh each time (a ConstraintSet is not a cached key)', () => {
    let got: unknown;
    constraints.forResource(boardRoom).subscribe((s) => (got = s));
    backend.expectOne((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom}/constraints`).flush(boardRoomOwn);
    constraints.forResource(boardRoom).subscribe();

    expect(got).toStrictEqual(boardRoomOwn);
    expect(backend.match((r) => r.method === 'GET' && r.url === `/api/resources/${boardRoom}/constraints`).length).toBe(1);
  });

  it('CON-4 · forType reads GET /api/resource-types/Room/constraints, the room defaults', () => {
    let got: unknown;
    constraints.forType('Room').subscribe((s) => (got = s));
    backend.expectOne((r) => r.method === 'GET' && r.url === '/api/resource-types/Room/constraints').flush(roomDefaults);

    expect(got).toStrictEqual(roomDefaults);
  });

  it('CON-1 · saveForResource PUTs exactly the ConstraintSet to /api/resources/{id}/constraints', () => {
    const set: ConstraintSet = { ...boardRoomOwn, maxDurationMinutes: 120 };
    constraints.saveForResource(boardRoom, set).subscribe();

    const put = backend.expectOne((r) => r.method === 'PUT' && r.url === `/api/resources/${boardRoom}/constraints`);
    expect(put.request.body).toStrictEqual({
      maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: null, availabilityWindow: null, whoMayBook: null,
      bufferMinutes: null, quota: null, requiresApproval: true,
    });
  });

  it('CON-6 · saveForType PUTs exactly the type’s set to /api/resource-types/Car/constraints', () => {
    const cars: ConstraintSet = {
      maxDurationMinutes: 4320, minNoticeMinutes: null, horizonDays: 60, availabilityWindow: null,
      whoMayBook: { allowedRoles: null, requiredFlag: 'driver' }, bufferMinutes: 30, quota: 2, requiresApproval: false,
    };
    constraints.saveForType('Car', cars).subscribe();

    const put = backend.expectOne((r) => r.method === 'PUT' && r.url === '/api/resource-types/Car/constraints');
    expect(put.request.body).toStrictEqual({
      maxDurationMinutes: 4320, minNoticeMinutes: null, horizonDays: 60, availabilityWindow: null,
      whoMayBook: { allowedRoles: null, requiredFlag: 'driver' }, bufferMinutes: 30, quota: 2, requiresApproval: false,
    });
  });

  it('CON-11 · preview POSTs exactly the proposed set to /api/resources/{id}/constraint-previews, with no Idempotency-Key, and gives the broken bookings', () => {
    let got: unknown;
    constraints.preview(boardRoom, { ...boardRoomOwn, maxDurationMinutes: 120 }).subscribe((p) => (got = p));

    const post = backend.expectOne((r) => r.method === 'POST' && r.url === `/api/resources/${boardRoom}/constraint-previews`);
    expect(post.request.body).toStrictEqual({
      maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: null, availabilityWindow: null, whoMayBook: null,
      bufferMinutes: null, quota: null, requiresApproval: true,
    });
    expect(post.request.headers.has('Idempotency-Key'), 'a preview is not a create (api-contract C11.1)').toBe(false);
    post.flush(previewOfTwoHours);
    expect(got).toStrictEqual(previewOfTwoHours);
  });

  // api-contract C8.5's type-level routes (F5, David 2026-11-20): the Room type's rules in words (find's out-of-hours
  // line) and the preview of a change to the Room defaults (admin-resource's Every room). The type rules are the red
  // API's for the seed's Room defaults (TypeRulesAndPreviewEndpointTests: CON-1, CON-3, CON-4); the preview rows are
  // variant preview-con11's three, in C2.8's words.
  const roomTypeRules = [
    { ruleId: 'CON-1', text: 'Max 4 h' }, { ruleId: 'CON-3', text: 'Book up to 60 days ahead' }, { ruleId: 'CON-4', text: 'Mon–Fri 08:00–19:00' },
  ];

  it('CON-10 · typeRules reads GET /api/resource-types/Room/rules and gives the API’s words in the API’s order', () => {
    let got: unknown;
    constraints.typeRules('Room').subscribe((r) => (got = r));

    const reads = backend.match((r) => r.method === 'GET' && r.url === '/api/resource-types/Room/rules');
    expect(reads.length, 'GET /api/resource-types/Room/rules requests').toBe(1);
    reads[0].flush(roomTypeRules);
    expect(got).toStrictEqual(roomTypeRules);
  });

  it('CON-11 · previewForType POSTs exactly the proposed Room defaults to /api/resource-types/Room/constraint-previews, never a resource’s route, with no Idempotency-Key, and gives the broken bookings', () => {
    let got: unknown;
    constraints.previewForType('Room', { ...roomDefaults, maxDurationMinutes: 120 }).subscribe((p) => (got = p));

    expect(backend.match((r) => r.url.endsWith('/constraint-previews') && r.url.startsWith('/api/resources/')).length,
      'POST /api/resources/{id}/constraint-previews requests').toBe(0);
    const post = backend.expectOne((r) => r.method === 'POST' && r.url === '/api/resource-types/Room/constraint-previews');
    expect(post.request.body).toStrictEqual({
      maxDurationMinutes: 120, minNoticeMinutes: null, horizonDays: 60,
      availabilityWindow: { days: [1, 2, 3, 4, 5], opens: '08:00', closes: '19:00' }, whoMayBook: null,
      bufferMinutes: null, quota: null, requiresApproval: false,
    });
    expect(post.request.headers.has('Idempotency-Key'), 'a preview is not a create (api-contract C11.1)').toBe(false);
    post.flush(previewOfTwoHoursForEveryRoom);
    expect(got).toStrictEqual(previewOfTwoHoursForEveryRoom);
  });
});
