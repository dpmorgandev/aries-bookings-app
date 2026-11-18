import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, map, of, throwError } from 'rxjs';
import { SessionCache } from '../cache/session-cache';
import { IDEMPOTENCY_KEY } from '../write/idempotency.interceptor';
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

/** `POST /api/resources` and `PUT /api/resources/{id}` body. */
export interface ResourceInput {
  name: string;
  type: ResourceType;
  location: string;
  description: string;
  seats: number | null;
  features: RoomFeature[];
  plate: string | null;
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
  update(id: string, body: ResourceInput): Observable<Resource> {
    return this.http.put<Resource>(`/api/resources/${id}`, body);
  }

  /** `POST /api/resources/{id}/retirement` `{ reason }`. */
  retire(id: string, reason: string): Observable<ResourceRetirement> {
    return this.http.post<ResourceRetirement>(`/api/resources/${id}/retirement`, { reason });
  }

  /** `GET /api/bookings?resourceId=` from now on, cancelled ones left out (api-contract C8.6, the bookings node's
   * route). Where the API has no bookings route yet (404), the resource has none to list. */
  futureBookings(resourceId: string): Observable<FutureBookings> {
    const from = new Date().toISOString();
    return this.http.get<Page<AffectedBooking>>('/api/bookings', { params: { resourceId, from, sort: 'start', pageSize: LARGEST_PAGE } }).pipe(
      map((page) => {
        const items = page.items.filter((booking) => booking.status !== 'Cancelled');
        return { items, totalCount: page.totalCount - (page.items.length - items.length) };
      }),
      catchError((problem: { status?: number }) =>
        problem.status === 404 ? of({ items: [], totalCount: 0 }) : throwError(() => problem)),
    );
  }
}
