import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SessionCache } from '../cache/session-cache';
import { IDEMPOTENCY_KEY } from '../write/idempotency.interceptor';
import type { Booking, ResourceSummary } from './bookings.service';
import { Page } from './page';

// api-contract C8.3, C9 (RES-1, RES-2). The list is reference data, cached for the session (UX-3).

export type ResourceType = 'Room' | 'Car' | 'Catering';
export type RoomFeature = 'Screen' | 'VideoConference' | 'Whiteboard';

/** The room features in the order the forms list them, with the words people see for each (RES-1). */
export const ROOM_FEATURES: readonly { value: RoomFeature; label: string }[] = [
  { value: 'Screen', label: 'Screen' },
  { value: 'VideoConference', label: 'Video conference' },
  { value: 'Whiteboard', label: 'Whiteboard' },
];

/** api-contract C9 `Resource`: `features` rooms only, `plate` cars only, else null. */
export interface Resource {
  id: string;
  name: string;
  type: ResourceType;
  location: string;
  description: string;
  seats: number | null;
  features: RoomFeature[] | null;
  plate: string | null;
  retired: boolean;
}

/** `PUT /api/resources/{id}` body (api-contract C8.3): the editable fields. The type is set on create only. */
export interface ResourceUpdate {
  name: string;
  location: string;
  description: string;
  seats: number | null;
  features: RoomFeature[];
  plate: string | null;
}

/** `POST /api/resources` body (api-contract C8.3). */
export interface ResourceInput extends ResourceUpdate {
  type: ResourceType;
}

/** The part of api-contract C9 `Booking` the retire screen lists. */
export interface AffectedBooking {
  id: string;
  status: 'Active' | 'Pending' | 'Cancelled';
  resource: { id: string; name: string; seats: number | null };
  start: string;
  end: string;
  attendees: number;
  title: string;
  bookedFor: { id: string; name: string } | null;
}

/** `POST /api/resources/{id}/retirement` → 200. */
export interface ResourceRetirement {
  resource: Resource;
  affectedBookings: AffectedBooking[];
}

/** A resource's future bookings, as the retire preview lists them. */
export interface FutureBookings {
  items: AffectedBooking[];
  totalCount: number;
}

/** `GET /api/availability` query (api-contract C8.4, RES-3): `start` and `end` are UTC instants. */
export interface AvailabilityQuery {
  type: ResourceType;
  start: string;
  end: string;
  attendees: number;
  features: RoomFeature[];
}

/** api-contract C8.5 `RuleText`. */
export interface RuleText {
  ruleId: string;
  text: string;
  /** CON-4 on a type-rules read that carried a slot: the API's verdict that the slot is outside the window. */
  outside?: boolean;
  /** CON-4 with a slot: that day's opening and closing London `HH:mm`; both null on a closed day. */
  opens?: string | null;
  closes?: string | null;
}

/** api-contract C8.4 `AvailabilityResult`. */
export interface AvailabilityResult {
  resource: Resource;
  rules: RuleText[];
  smallerAlternative: ResourceSummary | null;
}

/** `POST /api/resources/{id}/blocks` body (api-contract C8.3, RES-5). */
export interface BlockInput {
  start: string;
  end: string;
  reason: string;
  cancelClashes: boolean;
}

/** `POST /api/resources/{id}/blocks` → 201. */
export interface BlockResult {
  block: Booking;
  clashingBookings: Booking[];
}

/** api-contract C9 amendment AC `CateringItem` (RES-4): an item of the catering menu. */
export interface CateringItem {
  id: string;
  name: string;
  description: string;
  retired: boolean;
}

/** `POST /api/catering-items` and `PUT /api/catering-items/{id}` body (RES-4). */
export interface CateringItemInput {
  name: string;
  description: string;
}

/** api-contract C4 (API-4): the largest page, so one read shows every resource the office has. */
const LARGEST_PAGE = 100;

@Injectable({ providedIn: 'root' })
export class ResourcesService {
  private readonly http = inject(HttpClient);
  private readonly cache = inject(SessionCache);

  /** `GET /api/resources` (retired included for admins) through the session cache, key `resources`. */
  list(): Observable<Page<Resource>> {
    return this.cache.get('resources', () =>
      this.http.get<Page<Resource>>('/api/resources', { params: { includeRetired: true, pageSize: LARGEST_PAGE } }));
  }

  /** `GET /api/resources/{id}`. */
  get(id: string): Observable<Resource> {
    return this.http.get<Resource>(`/api/resources/${id}`);
  }

  /** `POST /api/resources` with `key` on the request's IDEMPOTENCY_KEY context (API-5). */
  create(body: ResourceInput, key: string): Observable<Resource> {
    return this.http.post<Resource>('/api/resources', body, { context: new HttpContext().set(IDEMPOTENCY_KEY, key) });
  }

  /** `PUT /api/resources/{id}`. */
  update(id: string, body: ResourceUpdate): Observable<Resource> {
    return this.http.put<Resource>(`/api/resources/${id}`, body);
  }

  /** `POST /api/resources/{id}/retirement` `{ reason }`. */
  retire(id: string, reason: string): Observable<ResourceRetirement> {
    return this.http.post<ResourceRetirement>(`/api/resources/${id}/retirement`, { reason });
  }

  /** `GET /api/bookings?resourceId=&status=Active,Pending&startsAfterNow=true&sort=start`: the bookings starting after
   * the API's now, the same set the retirement returns (api-contract C8.6, F4/10). The page as the API sends it, its
   * `totalCount` included (web-architecture C4.3). Every error reaches the screen (C7). */
  futureBookings(resourceId: string): Observable<FutureBookings> {
    return this.http.get<Page<AffectedBooking>>('/api/bookings', {
      params: { resourceId, status: 'Active,Pending', startsAfterNow: 'true', sort: 'start', pageSize: LARGEST_PAGE },
    });
  }

  /** `GET /api/availability?type=&start=&end=&attendees=&features=` (RES-3): only resources free and allowed for
   * the slot, as the API sends them; never cached (UX-3). */
  availability(query: AvailabilityQuery): Observable<AvailabilityResult[]> {
    let params = new HttpParams()
      .set('type', query.type)
      .set('start', query.start)
      .set('end', query.end)
      .set('attendees', query.attendees);
    if (query.features.length > 0) params = params.set('features', query.features.join(','));
    return this.http.get<AvailabilityResult[]>('/api/availability', { params });
  }

  /** `POST /api/resources/{id}/blocks` with `key` on the request's IDEMPOTENCY_KEY context (RES-5, API-5). */
  block(id: string, body: BlockInput, key: string): Observable<BlockResult> {
    return this.http.post<BlockResult>(`/api/resources/${id}/blocks`, body, { context: new HttpContext().set(IDEMPOTENCY_KEY, key) });
  }

  // --- RES-4, the catering menu (api-contract C8.3). ---------------------------------------------------------------

  /** `GET /api/catering-items` through the session cache, key `catering-items` (UX-3). */
  cateringItems(): Observable<CateringItem[]> {
    return this.cache.get('catering-items', () => this.http.get<CateringItem[]>('/api/catering-items'));
  }

  /** `POST /api/catering-items` `{name, description}` (Admin). */
  addCateringItem(body: CateringItemInput): Observable<CateringItem> {
    return this.http.post<CateringItem>('/api/catering-items', body);
  }

  /** `PUT /api/catering-items/{id}` `{name, description}` (Admin). */
  renameCateringItem(id: string, body: CateringItemInput): Observable<CateringItem> {
    return this.http.put<CateringItem>(`/api/catering-items/${id}`, body);
  }

  /** `POST /api/catering-items/{id}/retirement` `{}` (Admin). api-contract C8.3's body is `{reason?}`, the reason
   * optional; the signed catering-items region has no reason field, so none is sent (F5, David 2026-11-20). */
  retireCateringItem(id: string): Observable<CateringItem> {
    return this.http.post<CateringItem>(`/api/catering-items/${id}/retirement`, {});
  }
}
