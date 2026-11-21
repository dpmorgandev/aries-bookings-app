import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The admin-bookings screen (docs/design/screens/admin-bookings; UTIL-2, BOOK-4, CON-9, API-4). Red shell (F6): it
 * renders nothing until the web-builder builds it from the kit. */
@Component({
  selector: 'app-admin-bookings',
  templateUrl: './admin-bookings.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminBookings {}
