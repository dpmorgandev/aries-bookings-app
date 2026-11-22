import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, computed, effect, inject, input, signal, untracked, viewChild,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Booking, BookingInput, BookingsService, ResourceSummary } from '../../../core/api/bookings.service';
import { ConstraintsService } from '../../../core/api/constraints.service';
import { AvailabilityQuery, CateringItem, Resource, ResourcesService, RuleText } from '../../../core/api/resources.service';
import { UsersService } from '../../../core/api/users.service';
import { SessionStore, User } from '../../../core/auth/session.store';
import { FieldEntry, resolveInstant } from '../../../core/forms/field-entry';
import { Alternative, ApiProblem } from '../../../core/problem/problem';
import { FieldIssue, fieldIssues, goTo, isBookingClash } from '../../../core/problem/problem-issues';
import { formatTime, formatWeekdayDate, toLondonParts } from '../../../core/time/london-time';
import { WriteAction, writeAction } from '../../../core/write/write-action';
import { AlternativeCard, AlternativeState, BookingCard, DateField, TimeField } from '../../../kit';
import { BookCatering } from './book-catering/book-catering';
import { BookRules } from './book-rules/book-rules';
import { describedBy, errorId } from './field-ids';
import { BookingField, fieldOfViolation } from './violation-fields';

const NO_PEOPLE = 'Enter the number of people, 1 or more';
const NO_HEADCOUNT = 'Enter the catering headcount, 1 or more';

/** A line the error summary links to: a form field's message, or (with `ruleId`) one of a 422's violations. A violation
 * that sits beside no field links to the rules panel (`rules`). */
interface SummaryLine {
  field: string;
  message: string;
  ruleId?: string;
}

/** UTIL-4: the right-size suggestion the API made for the slot the screen was opened with (api-contract C8.4). */
interface Nudge {
  own: { name: string; seats: number | null };
  smaller: ResourceSummary;
  people: number;
  slot: string;
}

/** The form fields in the order the summary lists them. */
const FIELD_ORDER: readonly BookingField[] = ['date', 'start', 'end', 'people', 'title', 'cat-head'];

/** The book screen (docs/design/screens/book): one resource and slot, opened from find as
 * `/book?resourceId=&start=&end=&attendees=` (UTC instants); a 409 shows the clash and its alternatives as one-click
 * bookings (BOOK-1, BOOK-9). Every rule is the API's: the screen sends the request and shows what comes back. */
@Component({
  selector: 'app-book',
  imports: [AlternativeCard, BookCatering, BookingCard, BookRules, DateField, NgTemplateOutlet, RouterLink, TimeField],
  templateUrl: './book.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Book {
  private readonly bookings = inject(BookingsService);
  private readonly resources = inject(ResourcesService);
  private readonly constraints = inject(ConstraintsService);
  private readonly users = inject(UsersService);
  private readonly session = inject(SessionStore);
  private readonly router = inject(Router);
  private readonly injector = inject(Injector);
  private readonly summaryEl = viewChild<ElementRef<HTMLElement>>('summaryBox');
  private readonly actions = new Map<string, WriteAction<Booking>>();
  private loadNumber = 0;
  private nudgeLoad = 0;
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
  protected readonly errorId = errorId;
  protected readonly describedBy = describedBy;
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

  /** CON-10: the words the API sent for this resource, null while they are read. */
  protected readonly rules = signal<RuleText[] | null>(null);
  protected readonly rulesProblem = signal<ApiProblem | null>(null);
  /** RES-4: the catering menu and what the form asks of it. */
  protected readonly menu = signal<CateringItem[]>([]);
  protected readonly menuProblem = signal<ApiProblem | null>(null);
  protected readonly cateringItem = signal('');
  protected readonly headcount = signal('');
  protected readonly notes = signal('');
  protected readonly headcountError = signal<string | null>(null);
  /** BOOK-10 (Admin): the active users the API sent, and the one chosen. */
  protected readonly userChoices = signal<User[]>([]);
  protected readonly usersProblem = signal<ApiProblem | null>(null);
  protected readonly forUser = signal<string | null>(null);
  protected readonly isAdmin = computed(() => this.session.user()?.role === 'Admin');
  private readonly cateringAsked = signal(false);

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

  /** UTIL-4: the smaller free resource the API named for this one, until it is kept or the booking is made. */
  protected readonly nudge = signal<Nudge | null>(null);
  protected readonly nudgeProblem = signal<ApiProblem | null>(null);
  protected readonly nudgeKept = signal(false);
  /** The availability read the nudge comes from, as one string so a change to the resource that leaves it the same
   * reads nothing again. The type is the resource's own; until the resource is known the slot is asked for as a Room. */
  private readonly nudgeAsk = computed(() => {
    const type = this.resource()?.type ?? 'Room';
    const [start, end, people] = [this.start(), this.end(), Number(this.attendees())];
    const known = this.resourceId() !== '' && !Number.isNaN(Date.parse(start)) && !Number.isNaN(Date.parse(end));
    if (!known || type === 'Catering' || !Number.isInteger(people) || people < 1) return '';
    return JSON.stringify({ type, start, end, attendees: people, features: [] } satisfies AvailabilityQuery);
  });
  /** The signed book screen lists the nudge region only in its nudge state: never while a write is in flight, beside the
   * error summary or a refusal, or after the booking (F6/10). */
  private readonly isNudgeState = computed(() => this.booked() === null && this.problem() === null && !this.isWriting() && !this.showSummary());
  protected readonly isNudging = computed(() => this.isNudgeState() && this.nudge() !== null && !this.nudgeKept());
  /** The nudge's own failed read is shown in the same state and no other. */
  protected readonly nudgeFailure = computed(() => (this.isNudgeState() ? this.nudgeProblem() : null));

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
  /** The rules are not known, so the booking cannot be checked: the form is held (CON-10). */
  protected readonly locked = computed(() => this.rulesProblem() !== null);
  protected readonly isRoom = computed(() => this.resource()?.type === 'Room');
  /** What tells this resource apart in the header: a car's plate, else the API's description (a room's floor and seats). */
  protected readonly identity = computed(() => this.resource()?.plate || this.resource()?.description || '');

  private readonly violationLines = computed<SummaryLine[]>(() => {
    const refused = this.refusedRules();
    const withCatering = this.cateringAsked();
    return (refused?.violations ?? []).map((violation) => ({
      field: fieldOfViolation(violation, withCatering) ?? 'rules', message: violation.detail, ruleId: violation.ruleId,
    }));
  });
  /** What the form itself found (shape checks) and the API's 400 `errors{}`, by field. */
  private readonly shapeMessages = computed<Record<BookingField, string[]>>(() => ({
    date: this.messagesOf(this.date.error()),
    start: this.messagesOf(this.startAt.error(), this.issuesOf('start')),
    end: this.messagesOf(this.endAt.error(), this.issuesOf('end')),
    people: this.messagesOf(this.peopleError(), this.issuesOf('attendees')),
    title: this.messagesOf(null, this.issuesOf('title')),
    'cat-item': [],
    'cat-head': this.messagesOf(this.headcountError()),
  }));
  private readonly fieldMessages = (field: BookingField) => computed(() =>
    [...this.shapeMessages()[field], ...this.violationLines().filter((line) => line.field === field).map((line) => line.message)]);
  protected readonly dateMessages = this.fieldMessages('date');
  protected readonly startMessages = this.fieldMessages('start');
  protected readonly endMessages = this.fieldMessages('end');
  protected readonly peopleMessages = this.fieldMessages('people');
  protected readonly titleMessages = this.fieldMessages('title');
  protected readonly itemMessages = this.fieldMessages('cat-item');
  protected readonly headcountMessages = this.fieldMessages('cat-head');
  protected readonly itemViolations = computed(() => this.violationLines().filter((line) => line.field === 'cat-item'));

  protected readonly summary = computed<SummaryLine[]>(() => {
    const shape = this.shapeMessages();
    const own = FIELD_ORDER.flatMap((field) => shape[field].map((message) => ({ field, message })));
    const covered = new Set(['start', 'end', 'attendees', 'title']);
    const others = this.issues().filter((issue) => !covered.has(issue.field)).map((issue) => ({ field: issue.field, message: issue.message }));
    return [...own, ...others, ...this.violationLines()];
  });
  /** "2 fields to fix", or "1 rule stops this booking" when a rule sits beside no field. */
  protected readonly summaryTitle = computed(() => {
    const lines = this.summary();
    if (lines.some((line) => line.field === 'rules')) {
      return { count: lines.length, words: lines.length === 1 ? 'rule stops this booking' : 'rules stop this booking' };
    }
    const count = new Set(lines.map((line) => line.field)).size;
    return { count, words: count === 1 ? 'field to fix' : 'fields to fix' };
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
    effect(() => {
      const ask = this.nudgeAsk();
      untracked(() => this.loadNudge(ask));
    });
    this.loadMenu();
    if (this.isAdmin()) this.loadUsers();
  }

  protected reload(): void {
    this.load(this.resourceId());
  }

  private issuesOf(field: string): string[] {
    return this.issues().filter((issue) => issue.field === field).map((issue) => issue.message);
  }

  private messagesOf(own: string | null, issues: readonly string[] = []): string[] {
    return own === null ? [...issues] : [own, ...issues];
  }

  /** The kit state of a field: held while the rules are unknown, invalid with messages, else default. */
  protected fieldState(messages: readonly string[]): 'disabled' | 'invalid' | 'default' {
    if (this.locked()) return 'disabled';
    return messages.length > 0 ? 'invalid' : 'default';
  }

  protected typePeople(event: Event): void {
    this.people.set((event.target as HTMLInputElement).value);
  }

  protected typeTitle(event: Event): void {
    this.title.set((event.target as HTMLInputElement).value);
  }

  protected pickForUser(event: Event): void {
    this.forUser.set((event.target as HTMLSelectElement).value);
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
    this.addOtherUser(body);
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

  /** The create body (api-contract C8.6) from the form, or null (the reasons are then shown beside the fields). With no
   * catering and nobody else chosen it is the five fields alone. */
  private requestBody(): BookingInput | null {
    const resourceId = this.resourceId();
    const start = resolveInstant(this.date, this.startAt);
    const end = resolveInstant(this.date, this.endAt);
    const people = this.peopleCount();
    const wantsCatering = this.cateringItem() !== '' && this.isRoom();
    const headcount = wantsCatering ? this.cateringHeadcount() : null;
    this.peopleError.set(people === null ? NO_PEOPLE : null);
    this.headcountError.set(wantsCatering && headcount === null ? NO_HEADCOUNT : null);
    if (start === null || end === null || people === null || (wantsCatering && headcount === null)) return null;
    const body: BookingInput = { resourceId, start, end, attendees: people, title: this.title().trim() };
    if (wantsCatering && headcount !== null) body.catering = { itemId: this.cateringItem(), headcount, notes: this.notes().trim() || null };
    this.addOtherUser(body);
    return body;
  }

  private cateringHeadcount(): number | null {
    const headcount = Number(this.headcount());
    return this.headcount().trim() !== '' && Number.isInteger(headcount) && headcount >= 1 ? headcount : null;
  }

  /** BOOK-10: `forUserId` goes only when an Admin chose someone other than themselves. */
  private addOtherUser(body: BookingInput): void {
    const chosen = this.forUser();
    if (this.isAdmin() && chosen && chosen !== this.session.user()?.id) body.forUserId = chosen;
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
        this.refused(problem, body, alternative);
      },
    });
  }

  private refused(problem: ApiProblem, body: BookingInput, alternative?: string): void {
    if (alternative && isBookingClash(problem)) {
      this.goneAlternatives.update((gone) => [...gone, alternative]);
      return;
    }
    const listed = problem.status === 400 || (problem.status === 422 && problem.violations.length > 0);
    this.cateringAsked.set(body.catering !== undefined);
    this.problem.set(problem);
    this.showSummary.set(listed);
    if (listed) this.focusSummary();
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
    this.loadRules(id, thisLoad);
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

  /** UTIL-4: the API's `smallerAlternative` for this resource in the slot's availability; nothing is worked out here. */
  private loadNudge(ask: string): void {
    const thisLoad = ++this.nudgeLoad;
    this.nudge.set(null);
    this.nudgeProblem.set(null);
    this.nudgeKept.set(false);
    if (ask === '') return;
    const query = JSON.parse(ask) as AvailabilityQuery;
    this.resources.availability(query).subscribe({
      next: (results) => {
        if (thisLoad !== this.nudgeLoad) return;
        const own = results.find((result) => result.resource.id === this.resourceId());
        if (!own?.smallerAlternative) return;
        const slot = `${formatTime(query.start)}–${formatTime(query.end)}`;
        this.nudge.set({ own: { name: own.resource.name, seats: own.resource.seats }, smaller: own.smallerAlternative, people: query.attendees, slot });
      },
      error: (problem: ApiProblem) => {
        if (thisLoad === this.nudgeLoad) this.nudgeProblem.set(problem);
      },
    });
  }

  protected keepResource(): void {
    this.nudgeKept.set(true);
  }

  /** Switch moves the screen to the smaller resource with the slot and people it was opened with; nothing is booked. */
  protected switchResource(smaller: ResourceSummary): void {
    void this.router.navigate(['/book'], {
      queryParams: { resourceId: smaller.id, start: this.start(), end: this.end(), attendees: this.attendees() },
    });
  }

  protected boxes(count: number): number[] {
    return Array.from({ length: Math.max(0, count) }, (_, i) => i);
  }

  /** CON-10: the rules in the API's words, through the session cache (UX-3). A failure holds the form (`locked`). */
  private loadRules(id: string, thisLoad: number): void {
    this.rules.set(null);
    this.rulesProblem.set(null);
    this.constraints.rules(id).subscribe({
      next: (rules) => {
        if (thisLoad === this.loadNumber) this.rules.set(rules);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad === this.loadNumber) this.rulesProblem.set(problem);
      },
    });
  }

  /** RES-4: the catering menu, through the session cache (UX-3). */
  private loadMenu(): void {
    this.resources.cateringItems().subscribe({
      next: (items) => this.menu.set(items),
      error: (problem: ApiProblem) => this.menuProblem.set(problem),
    });
  }

  /** BOOK-10: the active users the API sends, with the signed-in admin chosen until another is. */
  private loadUsers(): void {
    this.users.listActive().subscribe({
      next: (page) => {
        this.userChoices.set(page.items);
        this.forUser.set(this.session.user()?.id ?? page.items[0]?.id ?? null);
      },
      error: (problem: ApiProblem) => this.usersProblem.set(problem),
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
