import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/** `ab-date-field` (design-system C7, C8, C14; UX-1): a text input that shows and takes dd/mm/yyyy whatever the
 * browser's locale, and a calendar button that opens a Monday-first month grid (`k-date-field__calendar`, a dialog).
 * Days before `min` and after `max` are disabled in the grid and refused when typed. Parses and formats only through
 * `core/time/london-time.ts`. Red shell (F4): renders nothing. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-date-field',
  template: '',
  host: { class: 'k-date-field' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DateField {
  /** The text input's `id`, so the field's `<label for>` names it. */
  readonly inputId = input.required<string>();
  /** The text input's `name`. */
  readonly name = input('date');
  /** The chosen London office date as `yyyy-mm-dd`, or null for none; shown as dd/mm/yyyy. */
  readonly value = input<string | null>(null);
  /** The first day that can be chosen, `yyyy-mm-dd` (inclusive; the screen gives today). */
  readonly min = input<string | null>(null);
  /** The last day that can be chosen, `yyyy-mm-dd` (inclusive; the screen gives the CON-3 horizon). */
  readonly max = input<string | null>(null);
  /** Today's London date, `yyyy-mm-dd`: the grid marks it `aria-current="date"`. */
  readonly today = input<string | null>(null);
  /** The calendar's foot line (`k-date-field__foot`), as the screen gives it; none when null. */
  readonly note = input<string | null>(null);
  /** Disables the input and the calendar button. */
  readonly disabled = input(false);
  /** An error from outside the field (a 400 `errors{}` entry for it): sets `aria-invalid="true"`. */
  readonly invalid = input(false);
  /** The id(s) of the hint and error the field links with `aria-describedby`. */
  readonly describedBy = input<string | null>(null);

  /** A typed or picked day as `yyyy-mm-dd`, or null when the text is not a day that can be chosen. */
  readonly valueChange = output<string | null>();
  /** The field's own error ("Enter a date as dd/mm/yyyy", or the out-of-range refusal), or null once it is valid. */
  readonly errorChange = output<string | null>();
}
