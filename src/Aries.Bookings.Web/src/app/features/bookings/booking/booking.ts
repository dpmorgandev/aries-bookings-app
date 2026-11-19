import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** The booking screen (docs/design/screens/booking): one booking, changed (BOOK-5) or cancelled (BOOK-4). Red shell
 * (F4): renders nothing. */
@Component({
  selector: 'app-booking',
  templateUrl: './booking.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BookingDetail {
  /** The `:id` route parameter (withComponentInputBinding). */
  readonly id = input('');
}
