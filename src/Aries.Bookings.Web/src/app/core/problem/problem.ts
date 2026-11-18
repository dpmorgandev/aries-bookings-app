import { HttpErrorResponse } from '@angular/common/http';

// web-architecture C7: the one shape every refused call reaches a screen in. Shell: green fills in toProblem.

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
  errors: Record<string, string[]>;
}

/** Missing arrays and maps become empty; a 422 with one violation and no `violations[]` gets one built from the
 * top-level `ruleId` and `detail`; a non-JSON body becomes `{ status, title: 'Something went wrong' }`. */
export function toProblem(err: HttpErrorResponse): ApiProblem {
  throw new Error(`Not implemented: toProblem(${err.status})`);
}
