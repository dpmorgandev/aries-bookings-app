import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { formatTime } from '../../core/time/london-time';
import type { Alternative } from '../api-shapes';

/** What became of an alternative after the user chose it: still offered, booked for them, or taken by someone first. */
export type AlternativeState = 'default' | 'booked' | 'gone';

/** `tr[ab-alternative-card]` (design-system C7, C8, C15; BOOK-9): one alternative as a row of the clash panel's
 * table, so the host is the `<tr>` and carries `k-alternative-card`. Its button books it in one click: `book` emits
 * the alternative once; while `busy` the button is `disabled` with `aria-busy="true"`, the spinner and "Booking…",
 * and a second click emits nothing (UX-2). While `disabled` (another write for the same request is in flight) the
 * button is `disabled` with its usual label and emits nothing. The signed parts are docs/design/stylekit/components/alternative-card/*.html. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` elements so far.
  // An attribute on `tr` keeps the table's rows (the kit's CSS and the row header's scope need a real `<tr>`).
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'tr[ab-alternative-card]',
  templateUrl: './alternative-card.html',
  host: {
    class: 'k-alternative-card',
    '[attr.data-comp]': 'dataComp()',
    '[class.k-alternative-card--booked]': "state() === 'booked'",
    '[class.k-alternative-card--gone]': "state() === 'gone'",
  },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AlternativeCard {
  /** The alternative, as the API's `alternatives[]` gives it (api-contract C2.5). */
  readonly alternative = input.required<Alternative>();
  /** The people asked for, drawn against the alternative's `seats`. */
  readonly attendees = input.required<number>();
  /** True while its booking write is in flight (C15). */
  readonly busy = input(false);
  /** True while another write for the same request is in flight (another card or the screen's main submit): the
   * button is `disabled` but not busy, so no `aria-busy`, no spinner and its usual label (UX-2, finding F4/9). */
  readonly disabled = input(false);
  /** `booked` after the server confirms it, `gone` after a 409 says it was taken (no optimistic state). */
  readonly state = input<AlternativeState>('default');
  /** The new booking's page, on the booked state's "Open booking" link. */
  readonly href = input<string | null>(null);

  /** The alternative, on a click of its book button when not busy. */
  readonly book = output<Alternative>();
  /** A plain click of the booked state's "Open booking" link, so the screen navigates. */
  readonly opened = output<void>();

  protected readonly dataComp = computed(() => {
    const state = this.state();
    return `alternative-card · pattern · ${state === 'default' && this.busy() ? 'busy' : state}`;
  });

  /** `13:00–14:00`, in London time (UX-1). */
  protected readonly time = computed(() => `${formatTime(this.alternative().start)}–${formatTime(this.alternative().end)}`);

  /** One box per person asked for, then one per seat left over (drawn, aria-hidden; the numbers say it). */
  protected readonly personBoxes = computed(() => Array.from({ length: Math.max(0, Math.min(this.attendees(), this.alternative().seats)) }));
  protected readonly seatBoxes = computed(() => Array.from({ length: Math.max(0, this.alternative().seats - this.attendees()) }));

  protected onBook(): void {
    if (this.busy() || this.disabled() || this.state() !== 'default') return;
    this.book.emit(this.alternative());
  }

  /** A plain left click lets the screen navigate; a modified or middle click is the browser's (a new tab). */
  protected onOpen(event: MouseEvent): void {
    if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
    event.preventDefault();
    this.opened.emit();
  }
}
