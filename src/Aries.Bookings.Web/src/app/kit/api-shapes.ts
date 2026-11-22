// The API shapes the kit renders, as api-contract C9 (`Booking`) and C2.5 (BOOK-9 `alternatives[]`) give them.
// web-architecture C4 bars the kit from `app/core/api/**` and `app/core/problem/**`, so the kit states the shapes
// itself; `core/api`'s `Booking` and `core/problem`'s `Alternative` are the same shapes and pass in unchanged.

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
  type: string;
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

/** api-contract C9 `Booking`; `start`, `end`, `createdAt`, `cancelledAt`, `checkedInAt` and `releasedAt` are UTC
 * instants (ISO 8601). A released row's `status` is `Cancelled` on the wire, told apart by `releasedAt` (C8.6.1.4). */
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
  /** Set by `POST /api/bookings/{id}/check-in` (BOOK-7), null otherwise. Optional only until `core/api`'s `Booking`
   * carries it: the screens pass that one in. */
  checkedInAt?: string | null;
  /** The instant the auto-release job released it (BOOK-7), null otherwise. Optional as `checkedInAt`. */
  releasedAt?: string | null;
}

/** One item of a 409 or 422's `alternatives[]` (api-contract C2.5, BOOK-9); `start` and `end` are UTC instants. */
export interface Alternative {
  kind: 'SameResourceOtherTime' | 'OtherResourceSameTime';
  resourceId: string;
  resourceName: string;
  start: string;
  end: string;
  seats: number;
}

export type ProposalKind = 'CreateBooking' | 'ChangeBooking' | 'CancelBooking';
export type ProposalStatus = 'Pending' | 'Confirmed' | 'Rejected' | 'Failed' | 'Expired';

/** assistant C6 `Proposal` on the wire; `summary` is written by the server (C5.2); `start`, `end` and `expiresAt`
 * are UTC instants (ISO 8601). `core/api`'s `Proposal` is the same shape and passes in unchanged. */
export interface Proposal {
  id: string;
  kind: ProposalKind;
  summary: string;
  resourceId: string | null;
  start: string | null;
  end: string | null;
  attendees: number | null;
  bookingId: string | null;
  status: ProposalStatus;
  expiresAt: string;
}
