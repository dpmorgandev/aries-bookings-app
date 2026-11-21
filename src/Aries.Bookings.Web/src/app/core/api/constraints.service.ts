import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SessionCache } from '../cache/session-cache';
import type { Violation } from '../problem/problem';
import type { Booking } from './bookings.service';
import type { ResourceType, RuleText } from './resources.service';

// api-contract C8.5 (CON-1..11): the rules in words (CON-10), each resource's and each type's ConstraintSet, and the
// preview of a change (CON-11).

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

@Injectable({ providedIn: 'root' })
export class ConstraintsService {
  private readonly http = inject(HttpClient);
  private readonly cache = inject(SessionCache);

  /** `GET /api/resources/{id}/rules` through the session cache, key `rules:<resourceId>` (CON-10, UX-3). */
  rules(resourceId: string): Observable<RuleText[]> {
    return this.cache.get(`rules:${resourceId}`, () => this.http.get<RuleText[]>(`/api/resources/${resourceId}/rules`));
  }

  /** `GET /api/resource-types/{type}/rules` (Any): the type defaults in words (CON-10; find's out-of-hours line,
   * api-contract C8.5, F5 David 2026-11-20). With `slot` (UTC instants) its CON-4 item says whether the slot is outside
   * the window and that day's hours. */
  typeRules(type: ResourceType, slot?: { start: string; end: string }): Observable<RuleText[]> {
    const params = slot ? new HttpParams().set('start', slot.start).set('end', slot.end) : undefined;
    return this.http.get<RuleText[]>(`/api/resource-types/${type}/rules`, { params });
  }

  /** `GET /api/resources/{id}/constraints` (Admin): the resource's own set. */
  forResource(resourceId: string): Observable<ConstraintSet> {
    return this.http.get<ConstraintSet>(`/api/resources/${resourceId}/constraints`);
  }

  /** `GET /api/resource-types/{type}/constraints` (Admin): the type's defaults. */
  forType(type: ResourceType): Observable<ConstraintSet> {
    return this.http.get<ConstraintSet>(`/api/resource-types/${type}/constraints`);
  }

  /** `PUT /api/resources/{id}/constraints` with the whole set. */
  saveForResource(resourceId: string, set: ConstraintSet): Observable<ConstraintSet> {
    return this.http.put<ConstraintSet>(`/api/resources/${resourceId}/constraints`, set);
  }

  /** `PUT /api/resource-types/{type}/constraints` with the whole set. */
  saveForType(type: ResourceType, set: ConstraintSet): Observable<ConstraintSet> {
    return this.http.put<ConstraintSet>(`/api/resource-types/${type}/constraints`, set);
  }

  /** `POST /api/resources/{id}/constraint-previews` with the proposed set: the future active bookings it would break,
   * nothing saved (CON-11). */
  preview(resourceId: string, set: ConstraintSet): Observable<ConstraintPreview> {
    return this.http.post<ConstraintPreview>(`/api/resources/${resourceId}/constraint-previews`, set);
  }

  /** `POST /api/resource-types/{type}/constraint-previews` with the proposed type defaults: the future active bookings
   * on every resource of the type that takes a changed default, nothing saved (CON-11, api-contract C8.5, F5 David
   * 2026-11-20). */
  previewForType(type: ResourceType, set: ConstraintSet): Observable<ConstraintPreview> {
    return this.http.post<ConstraintPreview>(`/api/resource-types/${type}/constraint-previews`, set);
  }
}
