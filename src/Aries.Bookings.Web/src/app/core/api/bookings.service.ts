import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { IDEMPOTENCY_KEY } from '../write/idempotency.interceptor';
import { Page } from './page';
import type { ResourceType } from './resources.service';

// api-contract C8.6, C8.6.1, C8.6.2, C9 (BOOK-1, BOOK-2, BOOK-4, BOOK-5, BOOK-6, BOOK-7, BOOK-8), C11 (API-5). Bookings are never cached (UX-3).

export type BookingKind = 'Booking' | 'Block';
export type BookingStatus = 'Active' | 'Pending' | 'Cancelled';

/** `{id, name}` of a user (api-contract C9: `bookedFor`, `bookedBy`, `cancelledBy`). */
export interface Person {
  id: string;
  name: string;
}

/** api-contract C9 `ResourceSummary`. */
export interface ResourceSummary {
  id: string;
  name: string;
  type: ResourceType;
  seats: number | null;
  plate: string | null;
}

/** api-contract C9 `Booking.catering`. */
export interface BookingCatering {
  itemId: string;
  itemName: string;
  headcount: number;
  notes: string | null;
  status: string;
}

/** api-contract C9 `Booking`. */
export interface Booking {
  id: string;
  kind: BookingKind;
  status: BookingStatus;
  resource: ResourceSummary;
  start: string;
  end: string;
  attendees: number | null;
  title: string | null;
  catering: BookingCatering | null;
  bookedFor: Person | null;
  bookedBy: Person | null;
  cancelledAt: string | null;
  cancelledBy: Person | null;
  cancelReason: string | null;
  createdAt: string;
  /** BOOK-7: set by the check-in, null otherwise (api-contract C9). */
  checkedInAt: string | null;
  /** BOOK-7: the instant the auto-release job released it, null otherwise. A released row's `status` is `Cancelled` (C8.6.1.4). */
  releasedAt: string | null;
}

/** `catering` of the create and change bodies (api-contract C8.6, RES-4): an add-on to a room booking. */
export interface CateringOrder {
  itemId: string;
  headcount: number;
  notes: string | null;
}

/** `POST /api/bookings` body (api-contract C8.6). `catering` (RES-4) and `forUserId` (BOOK-10, Admin only) are sent
 * only when the form sets them; absent, the body is the five fields alone. */
export interface BookingInput {
  resourceId: string;
  start: string;
  end: string;
  attendees: number;
  title: string;
  catering?: CateringOrder;
  forUserId?: string;
}

/** `PUT /api/bookings/{id}` body (api-contract C8.6): the create body minus `resourceId` and `forUserId`. */
export interface BookingChange {
  start: string;
  end: string;
  attendees: number;
  title: string;
}

/** `GET /api/bookings` query (api-contract C8.6); `from` and `to` are London office dates `YYYY-MM-DD` (C1.4). */
export interface BookingQuery {
  resourceId?: string;
  /** UTIL-2 (Admin): one user's bookings. */
  userId?: string;
  /** UTIL-2: one resource type. */
  type?: ResourceType;
  status?: BookingStatus;
  from?: string;
  to?: string;
  sort?: 'start' | '-start';
  page?: number;
  pageSize?: number;
}

@Injectable({ providedIn: 'root' })
export class BookingsService {
  private readonly http = inject(HttpClient);

  /** `GET /api/bookings?…`: the signed-in member's own (BOOK-6); never cached (UX-3). */
  list(query: BookingQuery): Observable<Page<Booking>> {
    let params = new HttpParams();
    for (const [name, value] of Object.entries(query)) {
      if (value !== undefined) params = params.set(name, String(value));
    }
    return this.http.get<Page<Booking>>('/api/bookings', { params });
  }

  /** `GET /api/bookings/{id}`. */
  get(id: string): Observable<Booking> {
    return this.http.get<Booking>(`/api/bookings/${id}`);
  }

  /** `POST /api/bookings` with `key` on the request's IDEMPOTENCY_KEY context (API-5). */
  create(body: BookingInput, key: string): Observable<Booking> {
    return this.http.post<Booking>('/api/bookings', body, { context: new HttpContext().set(IDEMPOTENCY_KEY, key) });
  }

  /** `PUT /api/bookings/{id}` (BOOK-5). */
  change(id: string, body: BookingChange): Observable<Booking> {
    return this.http.put<Booking>(`/api/bookings/${id}`, body);
  }

  /** `POST /api/bookings/{id}/cancellation` `{reason?}` (BOOK-4). */
  cancel(id: string, reason?: string): Observable<Booking> {
    return this.http.post<Booking>(`/api/bookings/${id}/cancellation`, reason ? { reason } : {});
  }

  /** `POST /api/bookings/{id}/approval` `{}` (CON-9, Admin). */
  approve(id: string): Observable<Booking> {
    return this.http.post<Booking>(`/api/bookings/${id}/approval`, {});
  }

  /** `POST /api/bookings/{id}/rejection` `{reason}` (CON-9, Admin). */
  reject(id: string, reason: string): Observable<Booking> {
    return this.http.post<Booking>(`/api/bookings/${id}/rejection`, { reason });
  }

  /** `POST /api/bookings/{id}/check-in`, no body (BOOK-7; not a C11 route, so no Idempotency-Key). */
  checkIn(id: string): Observable<Booking> {
    return this.http.post<Booking>(`/api/bookings/${id}/check-in`, null);
  }

  /** The route of the booking's calendar invite (api-contract C8.6.2); it needs the bearer token, so `invite` fetches it. */
  inviteHref(id: string): string {
    return `/api/bookings/${id}/calendar-invite`;
  }

  /** `GET /api/bookings/{id}/calendar-invite` (BOOK-8): the `.ics` text, through the app's client so the token rides. */
  invite(id: string): Observable<string> {
    return this.http.get(this.inviteHref(id), { responseType: 'text' });
  }
}
