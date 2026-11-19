import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/** `ab-time-field` (design-system C7, C8, C14; UX-1, BOOK-2): 24-hour `HH:mm` only, offered on the 15-minute grid as
 * a listbox between `min` and `max` (the CON-4 window the screen gives). Typing `1400` or `14:00` is accepted; an
 * off-grid time is invalid with "Times are on the quarter hour, e.g. 14:15". Red shell (F4): renders nothing. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-time-field',
  template: '',
  host: { class: 'k-time-field' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TimeField {
  /** The text input's `id`, so the field's `<label for>` names it. */
  readonly inputId = input.required<string>();
  /** The text input's `name`. */
  readonly name = input('start');
  /** The chosen London time as 24-hour `HH:mm`, or null for none. */
  readonly value = input<string | null>(null);
  /** The first time offered, `HH:mm` (inclusive): the CON-4 window's open, as the screen gives it. */
  readonly min = input<string | null>(null);
  /** The last time offered, `HH:mm` (inclusive): the CON-4 window's close, as the screen gives it. */
  readonly max = input<string | null>(null);
  /** Disables the input and its listbox. */
  readonly disabled = input(false);
  /** An error from outside the field (a 400 `errors{}` entry for it): sets `aria-invalid="true"`. */
  readonly invalid = input(false);
  /** The id(s) of the hint and error the field links with `aria-describedby`. */
  readonly describedBy = input<string | null>(null);

  /** A typed or picked time as `HH:mm`, or null when the text is not a quarter-hour time in the window. */
  readonly valueChange = output<string | null>();
  /** The field's own error ("Times are on the quarter hour, e.g. 14:15", or the out-of-window refusal), or null
   * once it is valid. */
  readonly errorChange = output<string | null>();
}
