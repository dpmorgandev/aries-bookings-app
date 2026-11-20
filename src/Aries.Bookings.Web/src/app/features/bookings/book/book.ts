import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, computed, effect, inject, input, signal, untracked, viewChild,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Booking, BookingInput, BookingsService } from '../../../core/api/bookings.service';
import { Resource, ResourcesService } from '../../../core/api/resources.service';
import { FieldEntry, resolveInstant } from '../../../core/forms/field-entry';
import { Alternative, ApiProblem } from '../../../core/problem/problem';
import { FieldIssue, fieldIssues, goTo, isBookingClash } from '../../../core/problem/problem-issues';
import { formatTime, formatWeekdayDate, toLondonParts } from '../../../core/time/london-time';
import { WriteAction, writeAction } from '../../../core/write/write-action';
import { AlternativeCard, AlternativeState, BookingCard, DateField, TimeField } from '../../../kit';

const NO_PEOPLE = 'Enter the number of people, 1 or more';

/** A form line the error summary links to. */
interface SummaryLine {
  field: string;
  message: string;
}

/** The book screen (docs/design/screens/book): one resource and slot, opened from find as
 * `/book?resourceId=&start=&end=&attendees=` (UTC instants); a 409 shows the clash and its alternatives as one-click
 * bookings (BOOK-1, BOOK-9). Every rule is the API's: the screen sends the request and shows what comes back. */
@Component({
  selector: 'app-book',
  imports: [AlternativeCard, BookingCard, DateField, NgTemplateOutlet, RouterLink, TimeField],
  templateUrl: './book.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Book {
  private readonly bookings = inject(BookingsService);
  private readonly resources = inject(ResourcesService);
  private readonly router = inject(Router);
  private readonly injector = inject(Injector);
  private readonly summaryEl = viewChild<ElementRef<HTMLElement>>('summaryBox');
  private readonly actions = new Map<string, WriteAction<Booking>>();
  private loadNumber = 0;
  /** Find's result for the slot, handed over as navigation state: names the header while the one read is held. */
  private seed: unknown = this.router.currentNavigation()?.extras.state?.['resource'];

  /** Query parameter: the resource to book. */
  readonly resourceId = input('');
  /** Query parameter: the slot's start, a UTC instant. */
  readonly start = input('');
  /** Query parameter: the slot's end, a UTC instant. */
  readonly end = input('');
  /** Query parameter: how many people. */
  readonly attendees = input('');

  protected readonly goTo = goTo;
  protected readonly formatTime = formatTime;
  protected readonly formatWeekdayDate = formatWeekdayDate;
  protected readonly today = toLondonParts(new Date()).date;

  protected readonly resource = signal<Resource | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly loadProblem = signal<ApiProblem | null>(null);

  protected readonly date = new FieldEntry();
  protected readonly startAt = new FieldEntry();
  protected readonly endAt = new FieldEntry();
  protected readonly people = signal('');
  protected readonly title = signal('');
  protected readonly peopleError = signal<string | null>(null);

  /** The last refusal: a 400's `errors{}`, a 422's violations, a 409's clash and alternatives, or anything else. */
  protected readonly problem = signal<ApiProblem | null>(null);
  protected readonly showSummary = signal(false);
  protected readonly booked = signal<Booking | null>(null);
  protected readonly isBooking = signal(false);
  private readonly pendingAlternative = signal<string | null>(null);
  private readonly bookedAlternative = signal<string | null>(null);
  private readonly goneAlternatives = signal<readonly string[]>([]);

  /** UX-2: one write at a time, the main Book or one alternative's. */
  protected readonly isWriting = computed(() => this.isBooking() || this.pendingAlternative() !== null);

  protected readonly clash = computed(() => {
    const problem = this.problem();
    return problem && isBookingClash(problem) ? problem : null;
  });
  protected readonly issues = computed<FieldIssue[]>(() => {
    const problem = this.problem();
    return problem ? fieldIssues(problem, {}) : [];
  });
  /** A 422's rules (API-2, BOOK-3), every one at once. */
  protected readonly refusedRules = computed(() => {
    const problem = this.problem();
    return problem && problem.status === 422 && problem.violations.length > 0 ? problem : null;
  });
  /** Any other refusal (a 403, a 5xx, a 409 for another rule): the API's words and the trace ID. */
  protected readonly banner = computed(() => {
    const problem = this.problem();
    const shown = this.clash() !== null || this.refusedRules() !== null || this.issues().length > 0;
    return problem && !shown ? problem : null;
  });
  protected readonly dateError = computed(() => this.date.error());
  protected readonly startError = computed(() => this.startAt.error() ?? this.issueOf('start'));
  protected readonly endError = computed(() => this.endAt.error() ?? this.issueOf('end'));
  protected readonly peopleWords = computed(() => this.peopleError() ?? this.issueOf('attendees'));
  protected readonly titleError = computed(() => this.issueOf('title'));
  protected readonly summary = computed<SummaryLine[]>(() => {
    const own: SummaryLine[] = [
      { field: 'date', message: this.dateError() ?? '' },
      { field: 'start', message: this.startError() ?? '' },
      { field: 'end', message: this.endError() ?? '' },
      { field: 'people', message: this.peopleWords() ?? '' },
      { field: 'title', message: this.titleError() ?? '' },
    ].filter((line) => line.message !== '');
    const covered = new Set(['start', 'end', 'attendees', 'title']);
    return [...own, ...this.issues().filter((issue) => !covered.has(issue.field)).map((issue) => ({ field: issue.field, message: issue.message }))];
  });

  constructor() {
    effect(() => {
      const id = this.resourceId();
      untracked(() => this.load(id));
    });
    effect(() => {
      const [start, end, people] = [this.start(), this.end(), this.attendees()];
      untracked(() => this.openWith(start, end, people));
    });
  }

  protected reload(): void {
    this.load(this.resourceId());
  }

  protected issueOf(field: string): string | null {
    return this.issues().find((issue) => issue.field === field)?.message ?? null;
  }

  protected typePeople(event: Event): void {
    this.people.set((event.target as HTMLInputElement).value);
  }

  protected typeTitle(event: Event): void {
    this.title.set((event.target as HTMLInputElement).value);
  }

  protected open(id: string): void {
    void this.router.navigate(['/bookings', id]);
  }

  protected submit(event: Event): void {
    event.preventDefault();
    if (this.isWriting()) return;
    const body = this.requestBody();
    this.problem.set(null);
    this.showSummary.set(body === null);
    if (body === null) {
      this.focusSummary();
      return;
    }
    this.send(body, () => this.isBooking.set(true), () => this.isBooking.set(false));
  }

  /** One click on an alternative: the same request with that resource and slot (BOOK-9), as its own action. */
  protected bookAlternative(alternative: Alternative): void {
    if (this.isWriting()) return;
    const people = this.peopleCount();
    this.peopleError.set(people === null ? NO_PEOPLE : null);
    if (people === null) return;
    const body: BookingInput = { resourceId: alternative.resourceId, start: alternative.start, end: alternative.end, attendees: people, title: this.title().trim() };
    const key = this.alternativeKey(alternative);
    this.send(body, () => this.pendingAlternative.set(key), () => this.pendingAlternative.set(null), key);
  }

  protected alternativeKey(alternative: Alternative): string {
    return `${alternative.resourceId}|${alternative.start}|${alternative.end}`;
  }

  protected isPending(alternative: Alternative): boolean {
    return this.pendingAlternative() === this.alternativeKey(alternative);
  }

  protected isOtherWriting(alternative: Alternative): boolean {
    return this.isWriting() && !this.isPending(alternative);
  }

  protected stateOf(alternative: Alternative): AlternativeState {
    const key = this.alternativeKey(alternative);
    if (this.bookedAlternative() === key) return 'booked';
    return this.goneAlternatives().includes(key) ? 'gone' : 'default';
  }

  protected hrefOf(alternative: Alternative): string | null {
    const made = this.booked();
    return made && this.bookedAlternative() === this.alternativeKey(alternative) ? `/bookings/${made.id}` : null;
  }

  protected personBoxes(seats: number | null): number[] {
    return Array.from({ length: Math.min(this.peopleCount() ?? 0, seats ?? 0) }, (_, i) => i);
  }

  protected seatBoxes(seats: number | null): number[] {
    return Array.from({ length: Math.max(0, (seats ?? 0) - (this.peopleCount() ?? 0)) }, (_, i) => i);
  }

  /** The day and time the clash panel's "asked for" row names: the clashing slot the API gave (C7), else the form's. */
  protected clashDay(clash: ApiProblem): string {
    return clash.conflict ? formatWeekdayDate(clash.conflict.start) : formatWeekdayDate(this.date.value() ?? this.today);
  }

  protected clashTime(clash: ApiProblem): string {
    return clash.conflict
      ? `${formatTime(clash.conflict.start)}–${formatTime(clash.conflict.end)}`
      : `${this.startAt.value() ?? ''}–${this.endAt.value() ?? ''}`;
  }

  protected peopleCount(): number | null {
    const people = Number(this.people());
    return this.people().trim() !== '' && Number.isInteger(people) && people >= 1 ? people : null;
  }

  /** The create body (api-contract C8.6) from the form, or null (the reasons are then shown beside the fields). */
  private requestBody(): BookingInput | null {
    const resourceId = this.resourceId();
    const start = resolveInstant(this.date, this.startAt);
    const end = resolveInstant(this.date, this.endAt);
    const people = this.peopleCount();
    this.peopleError.set(people === null ? NO_PEOPLE : null);
    if (start === null || end === null || people === null) return null;
    return { resourceId, start, end, attendees: people, title: this.title().trim() };
  }

  /** Sends `body` as its own write action: one key for the same body, kept after a gateway failure (API-5). The screen
   * shows the booking only from the server's 201 (UX-2). */
  private send(body: BookingInput, begin: () => void, end: () => void, alternative?: string): void {
    const signature = JSON.stringify(body);
    let action = this.actions.get(signature);
    if (!action) {
      action = writeAction((key) => this.bookings.create(body, key));
      this.actions.set(signature, action);
    }
    if (action.busy()) return;
    begin();
    action.run().subscribe({
      next: (made) => {
        end();
        this.booked.set(made);
        this.bookedAlternative.set(alternative ?? null);
        this.problem.set(null);
      },
      error: (problem: ApiProblem) => {
        end();
        this.refused(problem, alternative);
      },
    });
  }

  private refused(problem: ApiProblem, alternative?: string): void {
    if (alternative && isBookingClash(problem)) {
      this.goneAlternatives.update((gone) => [...gone, alternative]);
      return;
    }
    this.problem.set(problem);
    this.showSummary.set(problem.status === 400);
    if (problem.status === 400) this.focusSummary();
  }

  /** Puts the slot the screen was opened with into the form. */
  private openWith(start: string, end: string, people: string): void {
    const [from, to] = [this.partsOf(start), this.partsOf(end)];
    this.date.value.set(from?.date ?? null);
    this.startAt.value.set(from?.time ?? null);
    this.endAt.value.set(to?.time ?? null);
    this.people.set(people);
  }

  private partsOf(instant: string) {
    return Number.isNaN(Date.parse(instant)) ? null : toLondonParts(instant);
  }

  private load(id: string): void {
    const thisLoad = ++this.loadNumber;
    this.seedHeader(id);
    this.isLoading.set(true);
    this.loadProblem.set(null);
    this.resources.get(id).subscribe({
      next: (resource) => {
        if (thisLoad !== this.loadNumber) return;
        this.resource.set(resource);
        this.isLoading.set(false);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.loadProblem.set(problem);
        this.isLoading.set(false);
      },
    });
  }

  /** Shows Find's resource for this id until the API's own answer replaces it; any other state is ignored. */
  private seedHeader(id: string): void {
    const seed = this.seed as Resource | undefined;
    this.seed = undefined;
    if (seed && typeof seed === 'object' && seed.id === id) this.resource.set(seed);
  }

  private focusSummary(): void {
    afterNextRender(() => this.summaryEl()?.nativeElement.focus(), { injector: this.injector });
  }
}
