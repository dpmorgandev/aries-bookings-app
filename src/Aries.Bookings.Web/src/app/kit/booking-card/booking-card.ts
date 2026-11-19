import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import type { Booking } from '../api-shapes';

/** `ab-booking-card` (design-system C7, C8; BOOK-6, BOOK-4, RES-5): one `Booking` as the sink's `article`, its state
 * read from the booking (`kind` Block → block, `status` Cancelled → cancelled, Pending → pending) and `past`; times
 * in London through `core/time/london-time.ts` (UX-1). The resource name links to `href`; a plain click emits
 * `opened` so the screen navigates (the kit reads no router). Red shell (F4): renders nothing. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-booking-card',
  template: '',
  host: { class: 'k-booking-card' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BookingCard {
  /** The booking, as the API returns it (api-contract C9). */
  readonly booking = input.required<Booking>();
  /** The booking page's address, on the resource name's link. */
  readonly href = input.required<string>();
  /** True when the screen lists it among past bookings (BOOK-6): the `k-booking-card--past` variant. */
  readonly past = input(false);

  /** The booking's id, on a plain click of the resource name's link. */
  readonly opened = output<string>();
}
