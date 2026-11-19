import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Page } from './page';
import type { ResourceType } from './resources.service';

// api-contract C8.6, C9 (BOOK-1, BOOK-2, BOOK-4, BOOK-5, BOOK-6), C11 (API-5). Red shell (F4): every method throws
// until green builds it.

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
}

/** `POST /api/bookings` body (api-contract C8.6), without the optional `catering` and `forUserId`. */
export interface BookingInput {
  resourceId: string;
  start: string;
  end: string;
  attendees: number;
  title: string;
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
  status?: BookingStatus;
  from?: string;
  to?: string;
  sort?: 'start' | '-start';
  page?: number;
  pageSize?: number;
}

function notBuilt(method: string, ...args: unknown[]): never {
  throw new Error(`BookingsService.${method} (${args.length} arguments) is a red shell; F4 green builds it`);
}

@Injectable({ providedIn: 'root' })
export class BookingsService {
  /** `GET /api/bookings?…`: the signed-in member's own (BOOK-6); never cached (UX-3). */
  list(query: BookingQuery): Observable<Page<Booking>> {
    return notBuilt('list', query);
  }

  /** `GET /api/bookings/{id}`. */
  get(id: string): Observable<Booking> {
    return notBuilt('get', id);
  }

  /** `POST /api/bookings` with `key` on the request's IDEMPOTENCY_KEY context (API-5). */
  create(body: BookingInput, key: string): Observable<Booking> {
    return notBuilt('create', body, key);
  }

  /** `PUT /api/bookings/{id}` (BOOK-5). */
  change(id: string, body: BookingChange): Observable<Booking> {
    return notBuilt('change', id, body);
  }

  /** `POST /api/bookings/{id}/cancellation` `{reason?}` (BOOK-4). */
  cancel(id: string, reason?: string): Observable<Booking> {
    return notBuilt('cancel', id, reason);
  }
}
