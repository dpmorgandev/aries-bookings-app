import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The my-bookings screen (docs/design/screens/my-bookings): the signed-in user's upcoming and past bookings,
 * cancelled ones included (BOOK-6). Red shell (F4): renders nothing. */
@Component({
  selector: 'app-my-bookings',
  templateUrl: './my-bookings.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MyBookings {}
