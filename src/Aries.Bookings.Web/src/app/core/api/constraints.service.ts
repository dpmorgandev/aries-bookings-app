import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import type { Violation } from '../problem/problem';
import type { Booking } from './bookings.service';
import type { ResourceType, RuleText } from './resources.service';

// api-contract C8.5 (CON-1..11): the rules in words (CON-10), each resource's and each type's ConstraintSet, and the
// preview of a change (CON-11). Red shell (F5): every method throws until green builds it.

export type { RuleText } from './resources.service';

/** CON-4's window: ISO weekdays (Mon = 1 … Sun = 7) and London `HH:mm` times. */
export interface AvailabilityWindow {
  days: number[];
  opens: string;
  closes: string;
}

/** CON-6: the roles that may book, or the user flag they need (`driver`). */
export interface WhoMayBook {
  allowedRoles: string[] | null;
  requiredFlag: string | null;
}

/** data-model's `ConstraintSet` on the wire (api-contract C8.5): one optional field per CON rule; null means "not
 * set here". */
export interface ConstraintSet {
  maxDurationMinutes: number | null;
  minNoticeMinutes: number | null;
  horizonDays: number | null;
  availabilityWindow: AvailabilityWindow | null;
  whoMayBook: WhoMayBook | null;
  bufferMinutes: number | null;
  quota: number | null;
  requiresApproval: boolean;
}

/** One future booking a proposed set would break, and how (CON-11). */
export interface BrokenBooking {
  booking: Booking;
  violations: Violation[];
}

/** `POST /api/resources/{id}/constraint-previews` and `POST /api/resource-types/{type}/constraint-previews` → 200:
 * nothing is saved. */
export interface ConstraintPreview {
  brokenBookings: BrokenBooking[];
}

function notBuilt(method: string, ...args: unknown[]): never {
  throw new Error(`ConstraintsService.${method} (${args.length} arguments) is a red shell; F5 green builds it`);
}

@Injectable({ providedIn: 'root' })
export class ConstraintsService {
  /** `GET /api/resources/{id}/rules` through the session cache, key `rules:<resourceId>` (CON-10, UX-3). */
  rules(resourceId: string): Observable<RuleText[]> {
    return notBuilt('rules', resourceId);
  }

  /** `GET /api/resource-types/{type}/rules` (Any): the type defaults in words (CON-10; find's out-of-hours line,
   * api-contract C8.5, F5 David 2026-11-20). */
  typeRules(type: ResourceType): Observable<RuleText[]> {
    return notBuilt('typeRules', type);
  }

  /** `GET /api/resources/{id}/constraints` (Admin): the resource's own set. */
  forResource(resourceId: string): Observable<ConstraintSet> {
    return notBuilt('forResource', resourceId);
  }

  /** `GET /api/resource-types/{type}/constraints` (Admin): the type's defaults. */
  forType(type: ResourceType): Observable<ConstraintSet> {
    return notBuilt('forType', type);
  }

  /** `PUT /api/resources/{id}/constraints` with the whole set. */
  saveForResource(resourceId: string, set: ConstraintSet): Observable<ConstraintSet> {
    return notBuilt('saveForResource', resourceId, set);
  }

  /** `PUT /api/resource-types/{type}/constraints` with the whole set. */
  saveForType(type: ResourceType, set: ConstraintSet): Observable<ConstraintSet> {
    return notBuilt('saveForType', type, set);
  }

  /** `POST /api/resources/{id}/constraint-previews` with the proposed set: the future active bookings it would break,
   * nothing saved (CON-11). */
  preview(resourceId: string, set: ConstraintSet): Observable<ConstraintPreview> {
    return notBuilt('preview', resourceId, set);
  }

  /** `POST /api/resource-types/{type}/constraint-previews` with the proposed type defaults: the future active bookings
   * on every resource of the type that takes a changed default, nothing saved (CON-11, api-contract C8.5, F5 David
   * 2026-11-20). */
  previewForType(type: ResourceType, set: ConstraintSet): Observable<ConstraintPreview> {
    return notBuilt('previewForType', type, set);
  }
}
