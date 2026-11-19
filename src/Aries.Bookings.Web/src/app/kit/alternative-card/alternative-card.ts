import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import type { Alternative } from '../api-shapes';

/** What became of an alternative after the user chose it: still offered, booked for them, or taken by someone first. */
export type AlternativeState = 'default' | 'booked' | 'gone';

/** `tr[ab-alternative-card]` (design-system C7, C8, C15; BOOK-9): one alternative as a row of the clash panel's
 * table, so the host is the `<tr>` and carries `k-alternative-card`. Its button books it in one click: `book` emits
 * the alternative once; while `busy` the button is `disabled` with `aria-busy="true"`, the spinner and "Booking…",
 * and a second click emits nothing (UX-2). Red shell (F4): renders nothing. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` elements so far.
  // An attribute on `tr` keeps the table's rows (the kit's CSS and the row header's scope need a real `<tr>`).
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'tr[ab-alternative-card]',
  template: '',
  host: { class: 'k-alternative-card' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AlternativeCard {
  /** The alternative, as the API's `alternatives[]` gives it (api-contract C2.5). */
  readonly alternative = input.required<Alternative>();
  /** The people asked for, drawn against the alternative's `seats`. */
  readonly attendees = input.required<number>();
  /** True while its booking write is in flight (C15). */
  readonly busy = input(false);
  /** `booked` after the server confirms it, `gone` after a 409 says it was taken (no optimistic state). */
  readonly state = input<AlternativeState>('default');
  /** The new booking's page, on the booked state's "Open booking" link. */
  readonly href = input<string | null>(null);

  /** The alternative, on a click of its book button when not busy. */
  readonly book = output<Alternative>();
  /** A plain click of the booked state's "Open booking" link, so the screen navigates. */
  readonly opened = output<void>();
}
