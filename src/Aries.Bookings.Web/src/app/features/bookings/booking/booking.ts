import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, computed, effect, inject, input, signal, untracked, viewChild,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { Booking, BookingChange, BookingsService } from '../../../core/api/bookings.service';
import { SessionStore } from '../../../core/auth/session.store';
import { UiFollowStore } from '../../../core/follow/ui-follow.store';
import { saveTextFile } from '../../../core/download/save-text-file';
import { FieldEntry, resolveInstant } from '../../../core/forms/field-entry';
import { Alternative, ApiProblem } from '../../../core/problem/problem';
import { fieldIssues, isBookingClash } from '../../../core/problem/problem-issues';
import { formatDateTime, formatTime, formatWeekdayDate, toLondonParts } from '../../../core/time/london-time';
import { writeAction } from '../../../core/write/write-action';
import { DateField, TimeField } from '../../../kit';

const NO_PEOPLE = 'Enter the number of people, 1 or more';
const NO_REASON = 'Enter a reason';

/** What the booking card looks like: the sink's `booking-card` states a single booking can be in. */
type CardState = 'upcoming' | 'cancelled' | 'released' | 'pending' | 'block';

/** A line the page shows above the booking after a write or a stale read: the API's own words or the screen's signed
 * words for the outcome. */
interface Notice {
  title: string;
  text: string;
}

/** The booking screen (docs/design/screens/booking): one booking, changed (BOOK-5) or cancelled (BOOK-4). The booking
 * on screen changes only from the server's answer (UX-2); every rule is the API's. */
@Component({
  selector: 'app-booking',
  imports: [DateField, NgTemplateOutlet, RouterLink, TimeField],
  templateUrl: './booking.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BookingDetail {
  private readonly bookings = inject(BookingsService);
  private readonly injector = inject(Injector);
  private readonly follow = inject(UiFollowStore);
  private readonly reasonEl = viewChild<ElementRef<HTMLElement>>('reasonField');
  private loadNumber = 0;

  /** The `:id` route parameter (withComponentInputBinding). */
  readonly id = input('');

  private readonly session = inject(SessionStore);
  protected readonly isAdmin = computed(() => this.session.user()?.role === 'Admin');
  protected readonly today = toLondonParts(new Date()).date;
  protected readonly formatTime = formatTime;
  protected readonly formatWeekdayDate = formatWeekdayDate;

  protected readonly booking = signal<Booking | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly loadProblem = signal<ApiProblem | null>(null);
  protected readonly notice = signal<Notice | null>(null);

  // The change form.
  protected readonly date = new FieldEntry();
  protected readonly startAt = new FieldEntry();
  protected readonly endAt = new FieldEntry();
  protected readonly people = signal('');
  protected readonly peopleError = signal<string | null>(null);
  protected readonly changeProblem = signal<ApiProblem | null>(null);
  protected readonly isSaving = signal(false);
  protected readonly isMoving = signal<string | null>(null);

  // Cancel.
  protected readonly isAsking = signal(false);
  protected readonly needsReason = signal(false);
  protected readonly reason = signal('');
  protected readonly reasonError = signal<string | null>(null);
  protected readonly cancelProblem = signal<ApiProblem | null>(null);
  protected readonly isCancelling = signal(false);

  protected readonly clash = computed(() => {
    const problem = this.changeProblem();
    return problem && isBookingClash(problem) ? problem : null;
  });
  protected readonly refusedRules = computed(() => {
    const problem = this.changeProblem();
    return problem && problem.status === 422 && problem.violations.length > 0 ? problem : null;
  });
  protected readonly issues = computed(() => {
    const problem = this.changeProblem();
    return problem ? fieldIssues(problem, {}) : [];
  });
  protected readonly banner = computed(() => {
    const problem = this.changeProblem();
    const shown = this.clash() !== null || this.refusedRules() !== null || this.issues().length > 0;
    return problem && !shown ? problem : null;
  });
  protected readonly startError = computed(() => this.startAt.error() ?? this.issueOf('start'));
  protected readonly endError = computed(() => this.endAt.error() ?? this.issueOf('end'));
  protected readonly peopleWords = computed(() => this.peopleError() ?? this.issueOf('attendees'));

  protected readonly state = computed<CardState>(() => {
    const current = this.booking();
    if (current?.releasedAt) return 'released';
    if (current?.status === 'Cancelled') return 'cancelled';
    if (current?.kind === 'Block') return 'block';
    return current?.status === 'Pending' ? 'pending' : 'upcoming';
  });
  protected readonly isActive = computed(() => this.booking() !== null && this.state() !== 'cancelled' && this.state() !== 'released');
  /** BOOK-8: the invite is for a Booking that is not cancelled or released; a Block has no invitee (api-contract C8.6.2). */
  protected readonly hasInvite = computed(
    () => this.isActive() && this.booking()?.kind !== 'Block' && !this.isLoading() && this.loadProblem() === null);
  /** BOOK-5: a maintenance block (RES-5) is cancelled, never changed. */
  protected readonly isChangeable = computed(() => this.isActive() && this.booking()?.kind !== 'Block');
  protected readonly cateringCancelled = computed(() => this.booking()?.catering?.status === 'Cancelled');

  protected readonly save = writeAction(() => this.bookings.change(this.id(), this.pendingChange));
  protected readonly cancellation = writeAction(() => this.bookings.cancel(this.id(), this.needsReason() ? this.reason().trim() : undefined));
  protected readonly inviteProblem = signal<ApiProblem | null>(null);
  private pendingChange: BookingChange = { start: '', end: '', attendees: 0, title: '' };

  constructor() {
    effect(() => {
      const id = this.id();
      untracked(() => this.load(id));
    });
    this.followConfirmations();
  }

  /** AGENT-4: a proposal the assistant confirmed for this booking shows here as the server returned it, with no reload.
   * One confirmed before the page opened is not shown again: the page's own read is newer. */
  private followConfirmations(): void {
    let seen = this.follow.confirmedBooking();
    effect(() => {
      const confirmed = this.follow.confirmedBooking();
      if (confirmed === null || confirmed === seen) return;
      seen = confirmed;
      if (confirmed.id === untracked(() => this.id())) untracked(() => this.shown(confirmed));
    });
  }

  protected reload(): void {
    this.load(this.id());
  }

  protected issueOf(field: string): string | null {
    return this.issues().find((issue) => issue.field === field)?.message ?? null;
  }

  protected typePeople(event: Event): void {
    this.people.set((event.target as HTMLInputElement).value);
  }

  protected typeReason(event: Event): void {
    this.reason.set((event.target as HTMLTextAreaElement).value);
  }

  // --- the booking's words ------------------------------------------------------------------------------------------

  protected when(current: Booking): { date: string; time: string } {
    return { date: formatWeekdayDate(current.start), time: `${formatTime(current.start)}–${formatTime(current.end)}` };
  }

  /** "For Jordan Lee · booked by Priya Shah · AR24 BKB"; "by Priya Shah" for a block. */
  protected meta(current: Booking): string {
    if (current.kind === 'Block') return current.bookedBy ? `by ${current.bookedBy.name}` : '';
    const bookedBy = current.bookedBy && current.bookedBy.id !== current.bookedFor?.id ? `booked by ${current.bookedBy.name}` : null;
    const parts = [current.bookedFor ? `For ${current.bookedFor.name}` : null, bookedBy, current.resource.plate];
    return parts.filter((part) => part).join(' · ');
  }

  /** "Released 10:30: not checked in.", the release time in London (BOOK-7, UX-1). */
  protected releasedNote(current: Booking): string {
    return `Released ${formatTime(current.releasedAt ?? '')}: not checked in.`;
  }

  /** "Cancelled 23/11/2026 10:00 by Jordan Lee: reason", in London time. */
  protected cancelledNote(current: Booking): string {
    const when = current.cancelledAt ? ` ${formatDateTime(current.cancelledAt)}` : '';
    const who = current.cancelledBy ? ` by ${current.cancelledBy.name}` : '';
    const why = current.cancelReason ? `: ${current.cancelReason}` : '';
    return `Cancelled${when}${who}${why}`;
  }

  /** "Board Room, Thu 03/12/2026, 10:00–12:00, for 10": the booking named in the cancel dialog. */
  protected named(current: Booking): string {
    const { date, time } = this.when(current);
    const people = current.attendees === null ? '' : `, for ${current.attendees}`;
    return `${current.resource.name}, ${date}, ${time}${people}`;
  }

  /** "Board Room goes back on the board for that time, and the Sandwich platter for 10 is cancelled with it." */
  protected freed(current: Booking, tense: 'goes' | 'is'): string {
    const catering = current.catering;
    const back = tense === 'goes' ? `${current.resource.name} goes back on the board for that time` : `${current.resource.name} is back on the board for that time`;
    // After the cancel the order's own status is Cancelled; before it, a cancelled order is not mentioned.
    if (!catering || (tense === 'goes' && catering.status === 'Cancelled')) return `${back}.`;
    const order = `the ${catering.itemName} for ${catering.headcount}`;
    return `${back}, and ${order} ${tense === 'goes' ? 'is' : 'was'} cancelled with it.`;
  }

  protected personBoxes(seats: number | null, people: number | null): number[] {
    return Array.from({ length: Math.min(people ?? 0, seats ?? 0) }, (_, i) => i);
  }

  protected seatBoxes(seats: number | null, people: number | null): number[] {
    return Array.from({ length: Math.max(0, (seats ?? 0) - (people ?? 0)) }, (_, i) => i);
  }

  protected clashTime(clash: ApiProblem): string {
    return clash.conflict
      ? `${formatTime(clash.conflict.start)}–${formatTime(clash.conflict.end)}`
      : `${this.startAt.value() ?? ''}–${this.endAt.value() ?? ''}`;
  }

  protected clashDay(clash: ApiProblem): string {
    return clash.conflict ? formatWeekdayDate(clash.conflict.start) : formatWeekdayDate(this.date.value() ?? this.today);
  }

  protected peopleCount(): number | null {
    const people = Number(this.people());
    return this.people().trim() !== '' && Number.isInteger(people) && people >= 1 ? people : null;
  }

  // --- alternatives (BOOK-9) -----------------------------------------------------------------------------------------

  protected isSameResource(alternative: Alternative, current: Booking): boolean {
    return alternative.kind === 'SameResourceOtherTime' && alternative.resourceId === current.resource.id;
  }

  protected alternativeKey(alternative: Alternative): string {
    return `${alternative.start}|${alternative.end}`;
  }

  protected bookQuery(alternative: Alternative): Record<string, string | number> {
    return { resourceId: alternative.resourceId, start: alternative.start, end: alternative.end, attendees: this.peopleCount() ?? 0 };
  }

  // --- change (BOOK-5) -----------------------------------------------------------------------------------------------

  protected submitChange(event: Event): void {
    event.preventDefault();
    const current = this.booking();
    if (!current || this.isSaving()) return;
    const start = resolveInstant(this.date, this.startAt);
    const end = resolveInstant(this.date, this.endAt);
    const people = this.peopleCount();
    this.peopleError.set(people === null ? NO_PEOPLE : null);
    if (start === null || end === null || people === null) return;
    this.change(current, { start, end, attendees: people, title: current.title ?? '' }, null);
  }

  /** One click on an alternative on the same resource: the same change at that slot. */
  protected moveTo(alternative: Alternative): void {
    const current = this.booking();
    const people = this.peopleCount();
    this.peopleError.set(people === null ? NO_PEOPLE : null);
    if (!current || people === null || this.isSaving()) return;
    this.change(current, { start: alternative.start, end: alternative.end, attendees: people, title: current.title ?? '' }, this.alternativeKey(alternative));
  }

  private change(before: Booking, body: BookingChange, alternative: string | null): void {
    this.changeProblem.set(null);
    this.pendingChange = body;
    this.isSaving.set(true);
    this.isMoving.set(alternative);
    this.save.run().subscribe({
      next: (changed) => {
        this.isSaving.set(false);
        this.isMoving.set(null);
        this.shown(changed);
        this.notice.set({ title: 'Booking changed', text: this.changedWords(before, changed) });
      },
      error: (problem: ApiProblem) => {
        this.isSaving.set(false);
        this.isMoving.set(null);
        this.changeProblem.set(problem);
      },
    });
  }

  /** "Thames, Tue 24/11/2026, 13:00–14:00, for 6. Wed 25/11/2026, 15:00–17:00 is free again." */
  private changedWords(before: Booking, after: Booking): string {
    const now = `${after.resource.name}, ${formatWeekdayDate(after.start)}, ${formatTime(after.start)}–${formatTime(after.end)}, for ${after.attendees}.`;
    const moved = before.start !== after.start || before.end !== after.end;
    return moved ? `${now} ${formatWeekdayDate(before.start)}, ${formatTime(before.start)}–${formatTime(before.end)} is free again.` : now;
  }

  // --- cancel (BOOK-4) -----------------------------------------------------------------------------------------------

  protected askToCancel(): void {
    this.isAsking.set(true);
    this.needsReason.set(false);
    this.cancelProblem.set(null);
    this.reasonError.set(null);
    this.reason.set('');
  }

  protected keepBooking(): void {
    this.isAsking.set(false);
  }

  protected confirmCancel(): void {
    const current = this.booking();
    if (!current || this.isCancelling()) return;
    if (this.needsReason() && this.reason().trim() === '') {
      this.reasonError.set(NO_REASON);
      return;
    }
    this.reasonError.set(null);
    this.cancelProblem.set(null);
    this.isCancelling.set(true);
    this.cancellation.run().subscribe({
      next: (cancelled) => {
        this.isCancelling.set(false);
        this.isAsking.set(false);
        this.shown(cancelled);
        this.notice.set({ title: 'Booking cancelled', text: this.freed(cancelled, 'is') });
      },
      error: (problem: ApiProblem) => {
        this.isCancelling.set(false);
        this.cancelled(problem);
      },
    });
  }

  private cancelled(problem: ApiProblem): void {
    if (problem.status === 409 && problem.ruleId === 'BOOK-4') {
      this.isAsking.set(false);
      this.notice.set({ title: problem.title, text: problem.detail ?? '' });
      this.refresh();
      return;
    }
    if (problem.status === 422 && problem.ruleId === 'BOOK-4') {
      this.needsReason.set(true);
      afterNextRender(() => this.reasonEl()?.nativeElement.focus(), { injector: this.injector });
    }
    this.cancelProblem.set(problem);
  }

  // --- calendar invite (BOOK-8) -----------------------------------------------------------------------------------------

  protected inviteHref(current: Booking): string {
    return this.bookings.inviteHref(current.id);
  }

  /** The route needs the bearer token, which only the app's own client sends (web-architecture C6): fetch the `.ics`
   * through it and save it, instead of letting the browser navigate to the link. */
  protected downloadInvite(event: Event, current: Booking): void {
    event.preventDefault();
    this.inviteProblem.set(null);
    this.bookings.invite(current.id).subscribe({
      next: (calendar) => saveTextFile(calendar, `aries-booking-${current.id}.ics`, 'text/calendar'),
      error: (problem: ApiProblem) => this.inviteProblem.set(problem),
    });
  }

  // --- reading ---------------------------------------------------------------------------------------------------------

  /** What the server says the booking is: the card and the change form both follow it. */
  private shown(current: Booking): void {
    const [from, to] = [toLondonParts(current.start), toLondonParts(current.end)];
    this.booking.set(current);
    this.date.value.set(from.date);
    this.date.error.set(null);
    this.startAt.value.set(from.time);
    this.startAt.error.set(null);
    this.endAt.value.set(to.time);
    this.endAt.error.set(null);
    this.people.set(current.attendees === null ? '' : String(current.attendees));
    this.peopleError.set(null);
    this.changeProblem.set(null);
    this.inviteProblem.set(null);
  }

  /** Reads the booking again after a refusal that says it changed under us, keeping the notice on screen. */
  private refresh(): void {
    this.bookings.get(this.id()).subscribe({
      next: (current) => this.shown(current),
      error: (problem: ApiProblem) => this.loadProblem.set(problem),
    });
  }

  /** A read for another booking starts from nothing: the card, its notice and the cancel dialog of the one before go (BOOK-6). */
  private forgetBooking(): void {
    this.booking.set(null);
    this.notice.set(null);
    this.isAsking.set(false);
    this.needsReason.set(false);
    this.reason.set('');
    this.reasonError.set(null);
    this.cancelProblem.set(null);
  }

  private load(id: string): void {
    const thisLoad = ++this.loadNumber;
    this.isLoading.set(true);
    this.loadProblem.set(null);
    this.forgetBooking();
    this.bookings.get(id).subscribe({
      next: (current) => {
        if (thisLoad !== this.loadNumber) return;
        this.shown(current);
        this.isLoading.set(false);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.loadProblem.set(problem);
        this.isLoading.set(false);
      },
    });
  }
}
