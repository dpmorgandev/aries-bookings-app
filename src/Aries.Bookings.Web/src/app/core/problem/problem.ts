import { HttpErrorResponse } from '@angular/common/http';
import type { Booking } from '../api/bookings.service';

// web-architecture C7: the one shape every refused call reaches a screen in.

export interface Violation {
  ruleId: string;
  detail: string;
}

export interface Alternative {
  kind: 'SameResourceOtherTime' | 'OtherResourceSameTime';
  resourceId: string;
  resourceName: string;
  start: string;
  end: string;
  seats: number;
}

export interface ApiProblem {
  status: number;
  title: string;
  detail?: string;
  ruleId?: string;
  traceId?: string;
  violations: Violation[];
  conflict?: { start: string; end: string };
  alternatives: Alternative[];
  /** A block's 409 (api-contract C8.3): the bookings the block would cancel. */
  clashingBookings: Booking[];
  errors: Record<string, string[]>;
}

type Body = Record<string, unknown>;

const NOT_A_PROBLEM = 'Something went wrong';

/** A parsed JSON object; a string body (HTML from a proxy) and a failed network call's ProgressEvent are not. */
function isJsonObject(body: unknown): body is Body {
  return typeof body === 'object' && body !== null && !(body instanceof Event) && !Array.isArray(body);
}

const text = (value: unknown): string | undefined => (typeof value === 'string' ? value : undefined);

function violationsOf(body: Body, status: number): Violation[] {
  const listed = Array.isArray(body['violations']) ? body['violations'] : [];
  const violations = listed.filter(isJsonObject).map((v) => ({ ruleId: text(v['ruleId']) ?? '', detail: text(v['detail']) ?? '' }));
  const ruleId = text(body['ruleId']);
  const detail = text(body['detail']);
  if (violations.length === 0 && status === 422 && ruleId && detail) return [{ ruleId, detail }];
  return violations;
}

function errorsOf(body: Body): Record<string, string[]> {
  const raw = body['errors'];
  if (!isJsonObject(raw)) return {};
  const errors: Record<string, string[]> = {};
  for (const [path, messages] of Object.entries(raw)) {
    errors[path] = Array.isArray(messages) ? messages.filter((m): m is string => typeof m === 'string') : [];
  }
  return errors;
}

function conflictOf(body: Body): ApiProblem['conflict'] {
  const raw = body['conflict'];
  if (!isJsonObject(raw)) return undefined;
  const [start, end] = [text(raw['start']), text(raw['end'])];
  return start && end ? { start, end } : undefined;
}

/** Missing arrays (`alternatives`, `clashingBookings`) and maps become empty; a 422 with one violation and no `violations[]` gets one built from the
 * top-level `ruleId` and `detail`; a non-JSON body becomes `{ status, title: 'Something went wrong' }`. */
export function toProblem(err: HttpErrorResponse): ApiProblem {
  const body: unknown = err.error;
  if (!isJsonObject(body)) return { status: err.status, title: NOT_A_PROBLEM, violations: [], alternatives: [], clashingBookings: [], errors: {} };

  const problem: ApiProblem = {
    status: err.status,
    title: text(body['title']) ?? NOT_A_PROBLEM,
    violations: violationsOf(body, err.status),
    alternatives: Array.isArray(body['alternatives']) ? (body['alternatives'] as Alternative[]) : [],
    clashingBookings: Array.isArray(body['clashingBookings']) ? (body['clashingBookings'] as Booking[]) : [],
    errors: errorsOf(body),
  };
  const [detail, ruleId, traceId, conflict] = [text(body['detail']), text(body['ruleId']), text(body['traceId']), conflictOf(body)];
  if (detail !== undefined) problem.detail = detail;
  if (ruleId !== undefined) problem.ruleId = ruleId;
  if (traceId !== undefined) problem.traceId = traceId;
  if (conflict !== undefined) problem.conflict = conflict;
  return problem;
}
