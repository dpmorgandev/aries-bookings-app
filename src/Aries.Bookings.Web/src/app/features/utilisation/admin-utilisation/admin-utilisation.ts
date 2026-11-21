import { LowerCasePipe, NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ResourcesService } from '../../../core/api/resources.service';
import { ConstraintsService, RuleText } from '../../../core/api/constraints.service';
import { PeakHour, UtilisationInsights, UtilisationRow, UtilisationService } from '../../../core/api/utilisation.service';
import { percent } from '../../../core/format/percent';
import { UiFollowStore } from '../../../core/follow/ui-follow.store';
import { ApiProblem } from '../../../core/problem/problem';
import { formatDate } from '../../../core/time/london-time';
import { LondonDatePipe } from '../../../core/time/london-date.pipe';
import { DateField } from '../../../kit';
import { lastFourWeeks } from '../../../core/time/last-four-weeks';

type TypeChoice = '' | 'Room' | 'Car';

interface Period {
  from: string;
  to: string;
  type: TypeChoice;
}

/** One weekday column of the peak-hours grid: ISO number and its short name. */
const WEEKDAYS: readonly { iso: number; name: string }[] = [
  { iso: 1, name: 'Mon' }, { iso: 2, name: 'Tue' }, { iso: 3, name: 'Wed' }, { iso: 4, name: 'Thu' },
  { iso: 5, name: 'Fri' }, { iso: 6, name: 'Sat' }, { iso: 7, name: 'Sun' },
];
const OFFICE_DAYS = 5;
const NOT_A_DATE = 'Enter a date as dd/mm/yyyy';
const OFFICE_DATE = /^\d{4}-\d{2}-\d{2}$/;
/** What the ask-assistant question names for the period's type. */
const ASKED_ABOUT: Readonly<Record<TypeChoice, string>> = { '': 'rooms and cars', Room: 'rooms', Car: 'cars' };
const NO_WINDOW_WORDS = '24 h';

/** One cell of the peak-hours grid: the API's booked hours and the boxes that draw them (one per whole hour, an
 * outlined box for a part of one). */
interface HourCell {
  hours: number;
  whole: number[];
  part: boolean;
}

/** The admin utilisation screen (docs/design/screens/admin-utilisation; UTIL-1, UTIL-3, UTIL-4): a period, the figures
 * of each resource and the room insights, every figure the API's (web-architecture C4.3). */
@Component({
  selector: 'app-admin-utilisation',
  imports: [NgTemplateOutlet, LowerCasePipe, RouterLink, DateField, LondonDatePipe],
  templateUrl: './admin-utilisation.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminUtilisation {
  private readonly utilisation = inject(UtilisationService);
  private readonly resources = inject(ResourcesService);
  private readonly constraints = inject(ConstraintsService);
  private readonly follow = inject(UiFollowStore);
  private tableLoad = 0;
  private insightsLoad = 0;

  /** Query parameters of the assistant's `navigate /utilisation` (office dates, AGENT-5): the period and type to show. */
  readonly from = input<string>();
  readonly to = input<string>();
  readonly type = input<string>();

  protected readonly percent = percent;
  protected readonly skeletonRows = [1, 2, 3, 4, 5];
  protected readonly skeletonLines = [1, 2, 3, 4];

  /** The period the figures on screen are for. */
  protected readonly period = signal<Period>({ ...lastFourWeeks(new Date()), type: '' });

  // The filter's own fields: a day is null while its text is not a date.
  protected readonly fromDay = signal<string | null>(this.period().from);
  protected readonly toDay = signal<string | null>(this.period().to);
  protected readonly typeChoice = signal<TypeChoice>('');
  protected readonly fromError = signal<string | null>(null);
  protected readonly toError = signal<string | null>(null);

  protected readonly rows = signal<UtilisationRow[] | null>(null);
  protected readonly tableProblem = signal<ApiProblem | null>(null);
  protected readonly insights = signal<UtilisationInsights | null>(null);
  protected readonly insightsProblem = signal<ApiProblem | null>(null);

  /** Seats by resource id: the table's Seats column is reference data (UX-3), not part of the utilisation rows. */
  private readonly seats = signal<ReadonlyMap<string, number | null>>(new Map());

  protected readonly insightsType = computed(() => this.period().type || 'Room');
  protected readonly nothingBooked = computed(() => this.rows()?.every((row) => row.bookingCount === 0) ?? false);
  protected readonly hourRows = computed(() => this.hourRowsOf(this.insights()?.peakHours ?? []));
  protected readonly weekdays = computed(() => {
    const peaks = this.insights()?.peakHours ?? [];
    return WEEKDAYS.filter((day) => day.iso <= OFFICE_DAYS || peaks.some((peak) => peak.dayOfWeek === day.iso));
  });
  protected readonly roomHours = signal<string | null>(null);
  protected readonly carHours = signal<string>(NO_WINDOW_WORDS);

  /** The figures are on screen: the table has rows with bookings and the insights have come (the signed ready state). */
  protected readonly isReady = computed(() => this.rows() !== null && !this.nothingBooked() && this.insights() !== null && !this.tableProblem());

  constructor() {
    effect(() => {
      const [from, to, type] = [this.from() ?? '', this.to() ?? '', this.type() ?? ''];
      untracked(() => this.openAt(from, to, type));
    });
    this.loadOpenHours();
  }

  /** AGENT-5: a question about the period on screen, put in the assistant's message box, not sent. */
  protected askAssistant(): void {
    const { from, to, type } = this.period();
    this.follow.openPanel(`Which ${ASKED_ABOUT[type]} sat half empty from ${formatDate(from)} to ${formatDate(to)}?`);
  }

  /** Shows the period the page was opened with, or the last four weeks when the query names none. */
  private openAt(from: string, to: string, type: string): void {
    if (OFFICE_DATE.test(from) && OFFICE_DATE.test(to)) {
      const chosen: TypeChoice = type === 'Room' || type === 'Car' ? type : '';
      this.period.set({ from, to, type: chosen });
      this.fromDay.set(from);
      this.toDay.set(to);
      this.typeChoice.set(chosen);
    }
    this.reload();
  }

  protected setFrom(day: string | null): void {
    this.fromDay.set(day);
  }

  protected setTo(day: string | null): void {
    this.toDay.set(day);
  }

  protected chooseType(event: Event): void {
    this.typeChoice.set((event.target as HTMLSelectElement).value as TypeChoice);
  }

  protected changePeriod(event: Event): void {
    event.preventDefault();
    const [from, to] = [this.fromDay(), this.toDay()];
    this.fromError.set(from === null ? (this.fromError() ?? NOT_A_DATE) : null);
    this.toError.set(to === null ? (this.toError() ?? NOT_A_DATE) : null);
    if (from === null || to === null) return;
    this.period.set({ from, to, type: this.typeChoice() });
    this.reload();
  }

  protected showLastFourWeeks(): void {
    const { from, to } = lastFourWeeks(new Date());
    this.fromDay.set(from);
    this.toDay.set(to);
    this.typeChoice.set('');
    this.fromError.set(null);
    this.toError.set(null);
    this.period.set({ from, to, type: '' });
    this.reload();
  }

  protected reload(): void {
    this.loadTable();
    this.loadSeats();
    this.loadInsights();
  }

  protected seatsOf(row: UtilisationRow): number | string {
    return this.seats().get(row.resourceId) ?? '—';
  }

  protected loadTable(): void {
    const thisLoad = ++this.tableLoad;
    const { from, to, type } = this.period();
    this.rows.set(null);
    this.tableProblem.set(null);
    this.utilisation.list({ from, to, ...(type ? { type } : {}) }).subscribe({
      next: (rows) => {
        if (thisLoad === this.tableLoad) this.rows.set(rows);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad === this.tableLoad) this.tableProblem.set(problem);
      },
    });
  }

  private loadSeats(): void {
    this.resources.list().subscribe({
      next: (page) => this.seats.set(new Map(page.items.map((resource) => [resource.id, resource.seats]))),
      error: (problem: ApiProblem) => this.tableProblem.set(problem),
    });
  }

  protected loadInsights(): void {
    const thisLoad = ++this.insightsLoad;
    const { from, to } = this.period();
    this.insights.set(null);
    this.insightsProblem.set(null);
    this.utilisation.insights({ from, to, type: this.insightsType() }).subscribe({
      next: (insights) => {
        if (thisLoad === this.insightsLoad) this.insights.set(insights);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad === this.insightsLoad) this.insightsProblem.set(problem);
      },
    });
  }

  /** The window's own words for the table's caption (CON-4, CON-10), from the type defaults the API holds. */
  private loadOpenHours(): void {
    this.constraints.typeRules('Room').subscribe({ next: (rules) => this.roomHours.set(this.windowOf(rules)) });
    this.constraints.typeRules('Car').subscribe({ next: (rules) => this.carHours.set(this.windowOf(rules) ?? NO_WINDOW_WORDS) });
  }

  private windowOf(rules: RuleText[]): string | null {
    return rules.find((rule) => rule.ruleId === 'CON-4')?.text ?? null;
  }

  /** The grid's hour rows (London hours, earliest first) with one cell per weekday column, placed by day and hour
   * whatever order the API sent them in; a day and hour the API sent nothing for is 0. */
  private hourRowsOf(peaks: PeakHour[]): { label: string; cells: HourCell[] }[] {
    if (peaks.length === 0) return [];
    const hours = peaks.map((peak) => peak.hour);
    const [first, last] = [Math.min(...hours), Math.max(...hours)];
    const days = this.weekdays();
    return Array.from({ length: last - first + 1 }, (_, n) => {
      const hour = first + n;
      return {
        label: `${String(hour).padStart(2, '0')}:00`,
        cells: days.map((day) => this.cellOf(peaks.find((peak) => peak.dayOfWeek === day.iso && peak.hour === hour)?.bookedHours ?? 0)),
      };
    });
  }

  private cellOf(hours: number): HourCell {
    const whole = Math.floor(hours);
    return { hours, whole: Array.from({ length: whole }, (_, n) => n), part: hours > whole };
  }
}
