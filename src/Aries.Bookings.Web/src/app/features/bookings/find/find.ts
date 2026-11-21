import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, ElementRef, computed, effect, inject, input, signal, untracked, viewChild } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ConstraintsService } from '../../../core/api/constraints.service';
import { AvailabilityResult, ROOM_FEATURES, ResourceType, ResourcesService, RoomFeature } from '../../../core/api/resources.service';
import { FieldEntry, resolveInstant } from '../../../core/forms/field-entry';
import { UiFollowStore } from '../../../core/follow/ui-follow.store';
import { ApiProblem } from '../../../core/problem/problem';
import { formatTime, formatWeekdayDate, toLondonParts } from '../../../core/time/london-time';
import { DateField, TimeField } from '../../../kit';
import { OpenHours, stripHours } from './open-hours';

type SearchPhase = 'idle' | 'loading' | 'done' | 'failed';

/** The search as it was sent: what the filter chips and the empty message say, and what each result's Book link
 * carries to the book screen. */
interface AskedSlot {
  type: ResourceType;
  day: string;
  start: string;
  end: string;
  people: number;
  features: RoomFeature[];
}

/** The search the assistant ran, as it opens this screen: `/find?type=&start=&end=&attendees=&features=` (assistant C7). */
interface OpenedSearch {
  type: ResourceType;
  start: string;
  end: string;
  people: number;
  features: RoomFeature[];
}

/** The API's CON-4 verdict for an empty search: its words, and that day's hours (null on a closed day). */
interface OutOfHours {
  words: string;
  hours: OpenHours | null;
}

const NO_PEOPLE = 'Enter the number of people, 1 or more';
const SEARCH_TYPES: readonly string[] = ['Room', 'Car'];
const NAMES: Record<string, { singular: string; plural: string }> = { Room: { singular: 'room', plural: 'rooms' }, Car: { singular: 'car', plural: 'cars' } };

/** The find screen (docs/design/screens/find): search by type, slot, people and features; the results are only the
 * resources free and allowed for that slot, as the API sends them (RES-3). Dates and times are the kit's fields
 * (UX-1); the screen filters and ranks nothing itself (web-architecture C4.3). */
@Component({
  selector: 'app-find',
  imports: [DateField, TimeField, NgTemplateOutlet, RouterLink],
  templateUrl: './find.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Find {
  private readonly resources = inject(ResourcesService);
  private readonly constraints = inject(ConstraintsService);
  private readonly follow = inject(UiFollowStore);
  private readonly proposedFlag = viewChild<ElementRef<HTMLElement>>('proposedFlag');
  private searchNumber = 0;

  /** Query parameters of the assistant's `navigate /search` (type and slot as UTC instants): the screen fills its fields
   * from them and sends that search (AGENT-4). */
  readonly type = input<string>();
  readonly start = input<string>();
  readonly end = input<string>();
  readonly attendees = input<string>();
  readonly features = input<string | readonly string[]>();

  protected readonly roomFeatures = ROOM_FEATURES;
  protected readonly today = toLondonParts(new Date()).date;

  protected readonly typeChoice = signal<ResourceType>('Room');
  protected readonly date = new FieldEntry();
  protected readonly startAt = new FieldEntry();
  protected readonly endAt = new FieldEntry();
  protected readonly people = signal('');
  protected readonly peopleError = signal<string | null>(null);
  protected readonly chosen = signal<readonly RoomFeature[]>([]);

  protected readonly phase = signal<SearchPhase>('idle');
  protected readonly results = signal<AvailabilityResult[]>([]);
  protected readonly problem = signal<ApiProblem | null>(null);
  protected readonly asked = signal<AskedSlot | null>(null);
  /** Set only when a search found nothing and the API's CON-4 item says the slot is outside the window (CON-4). */
  protected readonly outOfHours = signal<OutOfHours | null>(null);
  /** The failed type-rules read (C7), shown beside the empty state. */
  protected readonly rulesProblem = signal<ApiProblem | null>(null);
  protected readonly strip = computed(() => {
    const hours = this.outOfHours()?.hours;
    const slot = this.asked();
    return hours && slot ? stripHours(hours, formatTime(slot.start), formatTime(slot.end)) : [];
  });

  /** The search the query asks for, or null when the screen was opened without one (or with one it cannot read). */
  private readonly openedSearch = computed<OpenedSearch | null>(() => {
    const [type, start, end, people] = [this.type() ?? '', this.start() ?? '', this.end() ?? '', Number(this.attendees() ?? '')];
    const readable = SEARCH_TYPES.includes(type) && !Number.isNaN(Date.parse(start)) && !Number.isNaN(Date.parse(end))
      && Number.isInteger(people) && people >= 1;
    if (!readable) return null;
    const named = [this.features() ?? []].flat().flatMap((feature) => feature.split(','));
    return { type: type as ResourceType, start, end, people, features: ROOM_FEATURES.map((f) => f.value).filter((f) => named.includes(f)) };
  });

  private readonly names = computed(() => NAMES[this.asked()?.type ?? this.typeChoice()] ?? { singular: 'resource', plural: 'resources' });
  protected readonly noun = computed(() => this.names().plural);
  protected readonly nounCapitalised = computed(() => this.noun().charAt(0).toUpperCase() + this.noun().slice(1));
  protected readonly singular = computed(() => this.names().singular);
  protected readonly featureWords = computed(() =>
    ROOM_FEATURES.filter((f) => this.asked()?.features.includes(f.value)).map((f) => f.label));
  protected readonly withoutLast = computed(() => this.asked()?.features.at(-1) ?? null);
  protected readonly withoutLastLabel = computed(() => ROOM_FEATURES.find((f) => f.value === this.withoutLast())?.label ?? null);

  protected readonly formatTime = formatTime;
  protected readonly formatWeekdayDate = formatWeekdayDate;

  constructor() {
    effect(() => {
      const opened = this.openedSearch();
      if (opened) untracked(() => this.openWith(opened));
    });
    effect(() => this.proposedFlag()?.nativeElement.scrollIntoView?.({ block: 'nearest' }));
  }

  /** AGENT-4 (web-architecture C8): the proposed slot, as "14:00–15:00", when the assistant's `highlightSlot` names this
   * result for the slot searched; null for every other card. The screen knows only the store's signal. */
  protected proposedSlot(result: AvailabilityResult): string | null {
    const [proposed, slot] = [this.follow.highlight(), this.asked()];
    if (!proposed || !slot || proposed.resourceId !== result.resource.id) return null;
    const same = Date.parse(proposed.start) === Date.parse(slot.start) && Date.parse(proposed.end) === Date.parse(slot.end);
    return same ? `${formatTime(proposed.start)}–${formatTime(proposed.end)}` : null;
  }

  /** "Room · London office · L4, 6 seats · Screen, Whiteboard": what the API says the resource is. */
  protected meta(result: AvailabilityResult): string {
    const { type, location, description, features, plate } = result.resource;
    const labels = ROOM_FEATURES.filter((f) => features?.includes(f.value)).map((f) => f.label);
    return [type, location, description, labels.join(', '), plate].filter((part) => part).join(' · ');
  }

  protected rulesText(result: AvailabilityResult): string {
    return result.rules.map((rule) => rule.text).join(' · ');
  }

  /** One box per person asked for, up to the seats; then one per seat left over (drawn only, the numbers say it). */
  protected personBoxes(result: AvailabilityResult): number[] {
    return Array.from({ length: Math.min(this.asked()?.people ?? 0, result.resource.seats ?? 0) }, (_, i) => i);
  }

  protected seatBoxes(result: AvailabilityResult): number[] {
    return Array.from({ length: Math.max(0, (result.resource.seats ?? 0) - (this.asked()?.people ?? 0)) }, (_, i) => i);
  }

  protected pickType(event: Event): void {
    this.typeChoice.set((event.target as HTMLSelectElement).value as ResourceType);
  }

  protected typePeople(event: Event): void {
    this.people.set((event.target as HTMLInputElement).value);
  }

  protected toggleFeature(feature: RoomFeature, event: Event): void {
    const ticked = (event.target as HTMLInputElement).checked;
    this.chosen.update((now) => (ticked ? [...now, feature] : now.filter((f) => f !== feature)));
  }

  protected has(feature: RoomFeature): boolean {
    return this.chosen().includes(feature);
  }

  protected submit(event: Event): void {
    event.preventDefault();
    this.search();
  }

  /** Searches again without the feature ticked last (the empty state's one-click way on). */
  protected searchWithoutLast(): void {
    const last = this.withoutLast();
    if (last === null) return;
    this.chosen.update((now) => now.filter((f) => f !== last));
    this.search();
  }

  /** Puts the opened search into the fields in UK form and sends it. */
  private openWith(opened: OpenedSearch): void {
    const [from, to] = [toLondonParts(opened.start), toLondonParts(opened.end)];
    this.typeChoice.set(opened.type);
    this.date.value.set(from.date);
    this.startAt.value.set(from.time);
    this.endAt.value.set(to.time);
    this.people.set(String(opened.people));
    this.chosen.set(opened.features);
    this.search();
  }

  protected search(): void {
    const start = resolveInstant(this.date, this.startAt);
    const end = resolveInstant(this.date, this.endAt);
    const people = Number(this.people());
    const peopleOk = this.people().trim() !== '' && Number.isInteger(people) && people >= 1;
    this.peopleError.set(peopleOk ? null : NO_PEOPLE);
    const day = this.date.value();
    if (start === null || end === null || !peopleOk || day === null) return;

    const type = this.typeChoice();
    const features = type === 'Room' ? ROOM_FEATURES.map((f) => f.value).filter((f) => this.has(f)) : [];
    const searchNumber = ++this.searchNumber;
    this.asked.set({ type, day, start, end, people, features });
    this.phase.set('loading');
    this.problem.set(null);
    this.outOfHours.set(null);
    this.rulesProblem.set(null);
    this.resources.availability({ type, start, end, attendees: people, features }).subscribe({
      next: (found) => {
        if (searchNumber !== this.searchNumber) return;
        this.results.set(found);
        this.phase.set('done');
        if (found.length === 0) this.readOpenHours(searchNumber, type, start, end);
      },
      error: (problem: ApiProblem) => {
        if (searchNumber !== this.searchNumber) return;
        this.problem.set(problem);
        this.phase.set('failed');
      },
    });
  }

  /** Nothing is free: the API's CON-4 item for the asked slot says whether it runs outside the window. A failed read is
   * shown (C7) beside the plain empty state. */
  private readOpenHours(searchNumber: number, type: ResourceType, start: string, end: string): void {
    this.constraints.typeRules(type, { start, end }).subscribe({
      next: (rules) => {
        const con4 = rules.find((rule) => rule.ruleId === 'CON-4');
        if (searchNumber !== this.searchNumber || !con4?.outside) return;
        const hours = con4.opens && con4.closes ? { opens: con4.opens, closes: con4.closes } : null;
        this.outOfHours.set({ words: con4.text, hours });
      },
      error: (problem: ApiProblem) => {
        if (searchNumber === this.searchNumber) this.rulesProblem.set(problem);
      },
    });
  }
}
