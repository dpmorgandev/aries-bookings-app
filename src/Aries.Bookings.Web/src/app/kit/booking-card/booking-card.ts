import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { formatDateTime, formatTime, formatWeekdayDate, toLondonParts } from '../../core/time/london-time';
import type { Booking } from '../api-shapes';

/** The sink's states (docs/design/components.md). */
type CardState = 'upcoming' | 'past' | 'cancelled' | 'released' | 'pending' | 'block';

let nextId = 0;

/** `ab-booking-card` (design-system C7, C8; BOOK-6, BOOK-4, BOOK-7, RES-5): one `Booking` as the sink's `article`, its
 * state read from the booking (`releasedAt` set → released, before `status` Cancelled → cancelled, since a released
 * row's wire status is Cancelled; `kind` Block → block, Pending → pending) and `past`; times
 * in London through `core/time/london-time.ts` (UX-1). The resource name links to `href`; a plain click emits
 * `opened` so the screen navigates (the kit reads no router). The host is the article (`role="article"`); the signed
 * parts are docs/design/stylekit/components/booking-card/*.html. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-booking-card',
  templateUrl: './booking-card.html',
  host: {
    class: 'k-booking-card',
    role: 'article',
    '[attr.aria-labelledby]': 'headingId',
    '[attr.data-comp]': 'dataComp()',
    '[class.k-booking-card--past]': "state() === 'past'",
    '[class.k-booking-card--cancelled]': "state() === 'cancelled'",
    '[class.k-booking-card--released]': "state() === 'released'",
    '[class.k-booking-card--block]': "state() === 'block'",
  },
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

  protected readonly headingId = `k-booking-card-${++nextId}`;

  protected readonly state = computed<CardState>(() => {
    const b = this.booking();
    if (b.releasedAt) return 'released';
    if (b.status === 'Cancelled') return 'cancelled';
    if (b.kind === 'Block') return 'block';
    if (b.status === 'Pending') return 'pending';
    return this.past() ? 'past' : 'upcoming';
  });

  protected readonly dataComp = computed(() => `booking-card · pattern · ${this.state()}`);

  /** A block, or a booking that ends on another London day, names both ends in full. */
  private readonly spansDays = computed(() => {
    const b = this.booking();
    return b.kind === 'Block' || toLondonParts(b.start).date !== toLondonParts(b.end).date;
  });
  protected readonly date = computed(() => {
    const b = this.booking();
    return this.spansDays() ? `${formatWeekdayDate(b.start)} ${formatTime(b.start)}` : formatWeekdayDate(b.start);
  });
  protected readonly time = computed(() => {
    const b = this.booking();
    return this.spansDays() ? `to ${formatWeekdayDate(b.end)} ${formatTime(b.end)}` : `${formatTime(b.start)}–${formatTime(b.end)}`;
  });

  protected readonly people = computed(() => {
    const b = this.booking();
    return b.kind === 'Block' || b.attendees === null ? '–' : String(b.attendees);
  });
  protected readonly seats = computed(() => this.booking().resource.seats);

  /** "For Sam Okafor · AR24 BKB" for a booking; "by Priya Shah" for a block. */
  protected readonly meta = computed(() => {
    const b = this.booking();
    if (b.kind === 'Block') return b.bookedBy ? `by ${b.bookedBy.name}` : null;
    const parts = [b.bookedFor ? `For ${b.bookedFor.name}` : null, b.resource.plate];
    return parts.filter((p) => p).join(' · ') || null;
  });

  /** "Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online", in London time. */
  protected readonly cancelledNote = computed(() => {
    const b = this.booking();
    if (b.releasedAt || b.status !== 'Cancelled') return null;
    const when = b.cancelledAt ? ` ${formatDateTime(b.cancelledAt)}` : '';
    const who = b.cancelledBy ? ` by ${b.cancelledBy.name}` : '';
    const why = b.cancelReason ? `: ${b.cancelReason}` : '';
    return `Cancelled${when}${who}${why}`;
  });

  /** "Released 10:30: not checked in.", the release time in London (BOOK-7, UX-1). */
  protected readonly releasedNote = computed(() => {
    const at = this.booking().releasedAt;
    return at ? `Released ${formatTime(at)}: not checked in.` : null;
  });

  /** A plain left click lets the screen navigate; a modified or middle click is the browser's (a new tab). */
  protected onLink(event: MouseEvent): void {
    if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
    event.preventDefault();
    this.opened.emit(this.booking().id);
  }
}
