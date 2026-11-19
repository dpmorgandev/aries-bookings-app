import {
  afterRenderEffect,
  ChangeDetectionStrategy,
  Component,
  computed,
  ElementRef,
  input,
  output,
  signal,
  untracked,
  viewChild,
  viewChildren,
} from '@angular/core';
import { formatDate, formatMonthHeading, formatWeekdayDate, parseUkDate, toLondonParts } from '../../core/time/london-time';

/** The field's own words (design-system C14); "Enter a date as dd/mm/yyyy" is pinned. */
const NOT_A_DATE = 'Enter a date as dd/mm/yyyy';

/** The grid's column heads, Monday first (C14). */
const WEEKDAYS = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];

// Calendar arithmetic on `yyyy-mm-dd` days. No text is parsed or formatted here (that is london-time.ts, C14); these
// only step through the Gregorian calendar, by UTC so no zone or locale can move a day.
const pad = (n: number) => String(n).padStart(2, '0');
const partsOf = (day: string) => day.split('-').map(Number) as [number, number, number];
const dayOf = (date: Date) => `${String(date.getUTCFullYear()).padStart(4, '0')}-${pad(date.getUTCMonth() + 1)}-${pad(date.getUTCDate())}`;
const daysInMonth = (y: number, m: number) => new Date(Date.UTC(y, m, 0)).getUTCDate();
const monthOf = (day: string) => `${day.slice(0, 7)}-01`;

function addDays(day: string, n: number): string {
  const [y, m, d] = partsOf(day);
  return dayOf(new Date(Date.UTC(y, m - 1, d + n)));
}

/** The same day of the month `n` months on, or that month's last day if it is shorter. */
function addMonths(day: string, n: number): string {
  const [y, m, d] = partsOf(day);
  const first = new Date(Date.UTC(y, m - 1 + n, 1));
  const last = daysInMonth(first.getUTCFullYear(), first.getUTCMonth() + 1);
  return dayOf(new Date(Date.UTC(first.getUTCFullYear(), first.getUTCMonth(), Math.min(d, last))));
}

/** Monday 0 … Sunday 6. */
function weekdayIndex(day: string): number {
  const [y, m, d] = partsOf(day);
  return (new Date(Date.UTC(y, m - 1, d)).getUTCDay() + 6) % 7;
}

interface DayCell {
  day: string;
  n: number;
  label: string;
  closed: boolean;
}

let nextId = 0;

/** `ab-date-field` (design-system C7, C8, C14; UX-1): a text input that shows and takes dd/mm/yyyy whatever the
 * browser's locale, and a calendar button that opens a Monday-first month grid (`k-date-field__calendar`, a dialog).
 * Days before `min` and after `max` are disabled in the grid and refused when typed. Parses and formats only through
 * `core/time/london-time.ts`. The signed parts are docs/design/stylekit/components/date-field/*.html. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-date-field',
  templateUrl: './date-field.html',
  host: {
    class: 'k-date-field',
    '(document:pointerdown)': 'onDocumentPointer($event)',
  },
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

  protected readonly weekdays = WEEKDAYS;
  private readonly uid = `k-date-field-${++nextId}`;
  protected readonly calendarId = computed(() => `${this.inputId() || this.uid}-cal`);
  protected readonly monthId = computed(() => `${this.inputId() || this.uid}-month`);

  /** What the person last typed or picked, and the day it was sent as; it shows while the screen's value is that day. */
  private readonly typed = signal<{ text: string; day: string | null } | null>(null);
  private readonly ownError = signal<string | null>(null);

  protected readonly text = computed(() => {
    const typed = this.typed();
    const value = this.value();
    if (typed && typed.day === value) return typed.text;
    return value ? formatDate(value) : '';
  });
  protected readonly ariaInvalid = computed(() => this.invalid() || this.ownError() !== null);

  protected readonly open = signal(false);
  protected readonly isOpen = computed(() => this.open() && !this.disabled());
  /** The first of the month the grid shows, `yyyy-mm-01`. */
  private readonly viewMonth = signal('');
  /** The day that holds the grid's one tab stop (roving tabindex). */
  protected readonly focusDay = signal('');
  private readonly focusRequest = signal(0);

  /** The day the text names, if it can be chosen: the grid marks its cell `aria-selected`. */
  protected readonly selectedDay = computed(() => {
    const day = parseUkDate(this.text());
    return day && this.inRange(day) ? day : null;
  });

  protected readonly monthHeading = computed(() => formatMonthHeading(this.viewMonth()));
  protected readonly canGoBack = computed(() => {
    const min = this.min();
    return !min || this.viewMonth() > monthOf(min);
  });
  protected readonly canGoOn = computed(() => {
    const max = this.max();
    return !max || this.viewMonth() < monthOf(max);
  });

  /** The month as weeks of seven cells, Monday first; null for the days of other months. */
  protected readonly weeks = computed<(DayCell | null)[][]>(() => {
    const first = this.viewMonth();
    if (!first) return [];
    const [y, m] = partsOf(first);
    const cells: (DayCell | null)[] = Array.from({ length: weekdayIndex(first) }, () => null);
    for (let n = 1; n <= daysInMonth(y, m); n++) {
      const day = `${first.slice(0, 8)}${pad(n)}`;
      cells.push({ day, n, label: formatWeekdayDate(day), closed: !this.inRange(day) });
    }
    while (cells.length % 7) cells.push(null);
    return Array.from({ length: cells.length / 7 }, (_, w) => cells.slice(w * 7, w * 7 + 7));
  });

  private readonly inputEl = viewChild.required<ElementRef<HTMLInputElement>>('field');
  private readonly openButton = viewChild.required<ElementRef<HTMLButtonElement>>('opener');
  private readonly calendarEl = viewChild<ElementRef<HTMLElement>>('calendar');
  private readonly dayButtons = viewChildren<ElementRef<HTMLButtonElement>>('dayButton');

  constructor() {
    // Moves focus to the grid's tab stop once the grid it asks for has rendered.
    afterRenderEffect(() => {
      if (this.focusRequest() === 0) return;
      untracked(() => this.dayButtons().find((b) => b.nativeElement.tabIndex === 0)?.nativeElement.focus());
    });
  }

  // --- typing ------------------------------------------------------------------------------------------------------

  protected onChange(event: Event): void {
    this.commit((event.target as HTMLInputElement).value);
  }

  private commit(raw: string): void {
    const text = raw.trim();
    if (text === '') return this.settle('', null, null);
    const day = parseUkDate(text);
    if (!day) return this.settle(raw, null, NOT_A_DATE);
    if (!this.inRange(day)) return this.settle(raw, null, this.closedWords());
    this.settle(formatDate(day), day, null);
  }

  /** Shows `text`, sends `day` and the field's own error. */
  private settle(text: string, day: string | null, error: string | null): void {
    this.typed.set({ text, day });
    this.inputEl().nativeElement.value = text;
    if (this.ownError() !== error) {
      this.ownError.set(error);
      this.errorChange.emit(error);
    }
    this.valueChange.emit(day);
  }

  private inRange(day: string): boolean {
    const min = this.min();
    const max = this.max();
    return !(min && day < min) && !(max && day > max);
  }

  private closedWords(): string {
    const min = this.min();
    const max = this.max();
    if (min && max) return `That day is closed. Pick a day from ${formatDate(min)} to ${formatDate(max)}`;
    if (min) return `That day is closed. Pick ${formatDate(min)} or later`;
    if (max) return `That day is closed. Pick ${formatDate(max)} or earlier`;
    return NOT_A_DATE;
  }

  // --- the calendar ------------------------------------------------------------------------------------------------

  protected toggle(): void {
    if (this.isOpen()) this.close(true);
    else this.openCalendar();
  }

  private openCalendar(): void {
    const start = this.clamp(this.selectedDay() ?? this.today() ?? this.min() ?? this.max() ?? toLondonParts(new Date()).date);
    this.focusDay.set(start);
    this.viewMonth.set(monthOf(start));
    this.open.set(true);
    this.focusRequest.update((n) => n + 1);
  }

  private close(returnFocus: boolean): void {
    this.open.set(false);
    if (returnFocus) this.openButton().nativeElement.focus();
  }

  protected pick(cell: DayCell): void {
    if (cell.closed || !this.inRange(cell.day)) return;
    this.settle(formatDate(cell.day), cell.day, null);
    this.close(true);
  }

  protected step(months: number): void {
    const day = this.clamp(addMonths(this.focusDay(), months));
    this.focusDay.set(day);
    this.viewMonth.set(monthOf(day));
    // A step button that this step disabled would drop focus to the page; the grid's tab stop takes it instead.
    if ((months < 0 && !this.canGoBack()) || (months > 0 && !this.canGoOn())) this.focusRequest.update((n) => n + 1);
  }

  private moveTo(day: string): void {
    const next = this.clamp(day);
    this.focusDay.set(next);
    this.viewMonth.set(monthOf(next));
    this.focusRequest.update((n) => n + 1);
  }

  private clamp(day: string): string {
    const min = this.min();
    const max = this.max();
    if (min && day < min) return min;
    if (max && day > max) return max;
    return day;
  }

  protected onCalendarKey(event: KeyboardEvent): void {
    if (event.key === 'Escape') {
      event.preventDefault();
      event.stopPropagation();
      this.close(true);
      return;
    }
    const onDay = (event.target as HTMLElement | null)?.classList.contains('k-date-field__day') ?? false;
    if (!onDay) return;
    const day = this.focusDay();
    const moves: Record<string, () => string> = {
      ArrowLeft: () => addDays(day, -1),
      ArrowRight: () => addDays(day, 1),
      ArrowUp: () => addDays(day, -7),
      ArrowDown: () => addDays(day, 7),
      Home: () => addDays(day, -weekdayIndex(day)),
      End: () => addDays(day, 6 - weekdayIndex(day)),
      PageUp: () => addMonths(day, -1),
      PageDown: () => addMonths(day, 1),
    };
    const move = moves[event.key];
    if (!move) return;
    event.preventDefault();
    this.moveTo(move());
  }

  protected onDocumentPointer(event: Event): void {
    if (!this.isOpen()) return;
    const path = event.composedPath();
    const inside = [this.calendarEl()?.nativeElement, this.openButton().nativeElement].some((el) => el && path.includes(el));
    if (!inside) this.close(false);
  }
}
