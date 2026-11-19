import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** The book screen (docs/design/screens/book): one resource and slot, opened from find as
 * `/book?resourceId=&start=&end=&attendees=` (UTC instants); a 409 shows the clash and its alternatives as one-click
 * bookings (BOOK-1, BOOK-9). Red shell (F4): renders nothing. */
@Component({
  selector: 'app-book',
  templateUrl: './book.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Book {
  /** Query parameter: the resource to book. */
  readonly resourceId = input('');
  /** Query parameter: the slot's start, a UTC instant. */
  readonly start = input('');
  /** Query parameter: the slot's end, a UTC instant. */
  readonly end = input('');
  /** Query parameter: how many people. */
  readonly attendees = input('');
}
