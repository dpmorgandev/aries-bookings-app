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
} from '@angular/core';

/** The field's own words (design-system C14); the quarter-hour words are pinned. */
const OFF_GRID = 'Times are on the quarter hour, e.g. 14:15';
const NOT_A_TIME = 'Enter a time as HH:mm, e.g. 14:00';

// 24-hour `HH:mm` in minutes after midnight. london-time.ts has no time-of-day reader yet (a note in the F4 receipt):
// these read only the two typed forms C14 names (`1400`, `14:00`), with no zone and no locale.
const pad = (n: number) => String(n).padStart(2, '0');
const asText = (minutes: number) => `${pad(Math.floor(minutes / 60))}:${pad(minutes % 60)}`;

/** `14:00`, `1400`, `9:15` or `915` → minutes after midnight; anything else → null. */
function readTime(text: string): number | null {
  const match = /^(\d{1,2}):(\d{2})$/.exec(text) ?? /^(\d{1,2})(\d{2})$/.exec(text);
  if (!match) return null;
  const [hours, minutes] = [Number(match[1]), Number(match[2])];
  return hours < 24 && minutes < 60 ? hours * 60 + minutes : null;
}

let nextId = 0;

/** `ab-time-field` (design-system C7, C8, C14; UX-1, BOOK-2): 24-hour `HH:mm` only, offered on the 15-minute grid as
 * a listbox between `min` and `max` (the CON-4 window the screen gives). Typing `1400` or `14:00` is accepted; an
 * off-grid time is invalid with "Times are on the quarter hour, e.g. 14:15". The input is an editable combobox
 * (list autocomplete): Down or Up opens the list, the arrows move through it, Enter picks, Escape closes. The signed
 * parts are docs/design/stylekit/components/time-field/*.html. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-time-field',
  templateUrl: './time-field.html',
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

  private readonly uid = `k-time-field-${++nextId}`;
  protected readonly listId = computed(() => `${this.inputId() || this.uid}-list`);

  /** What the person last typed or picked, and the time it was sent as; it shows while the screen's value is that. */
  private readonly typed = signal<{ text: string; time: string | null } | null>(null);
  private readonly ownError = signal<string | null>(null);

  protected readonly text = computed(() => {
    const typed = this.typed();
    const value = this.value();
    if (typed && typed.time === value) return typed.text;
    return value ?? '';
  });
  protected readonly ariaInvalid = computed(() => this.invalid() || this.ownError() !== null);

  private readonly window = computed(() => {
    const from = readTime(this.min() ?? '') ?? 0;
    const to = readTime(this.max() ?? '') ?? 23 * 60 + 45;
    return { from: Math.ceil(from / 15) * 15, to };
  });
  /** Every quarter hour from `min` to `max`, both included (BOOK-2). */
  private readonly quarterHours = computed(() => {
    const { from, to } = this.window();
    const times: string[] = [];
    for (let m = from; m <= to; m += 15) times.push(asText(m));
    return times;
  });

  /** What the person has typed since the list last closed: the list shows only the times it starts. */
  private readonly filter = signal('');
  protected readonly options = computed(() => {
    const filter = this.filter().trim();
    if (filter === '') return this.quarterHours();
    const digits = filter.replace(':', '');
    return this.quarterHours().filter((t) => t.startsWith(filter) || t.replace(':', '').startsWith(digits) || t.startsWith(`0${filter}`));
  });

  private readonly open = signal(false);
  protected readonly isOpen = computed(() => this.open() && !this.disabled() && this.options().length > 0);
  /** The option the arrows are on (`aria-activedescendant`); selection follows it, as the APG combobox does. */
  protected readonly active = signal<string | null>(null);
  protected readonly activeId = computed(() => {
    const active = this.active();
    return this.isOpen() && active && this.options().includes(active) ? this.optionId(active) : null;
  });

  private readonly inputEl = viewChild.required<ElementRef<HTMLInputElement>>('field');
  private readonly listEl = viewChild<ElementRef<HTMLElement>>('list');

  constructor() {
    // Keeps the active option in view inside the list's scroll.
    afterRenderEffect(() => {
      const id = this.activeId();
      if (!id) return;
      untracked(() => {
        const option = this.listEl()?.nativeElement.querySelector<HTMLElement>(`#${CSS.escape(id)}`);
        option?.scrollIntoView?.({ block: 'nearest' });
      });
    });
  }

  protected optionId(time: string): string {
    return `${this.listId()}-${time.replace(':', '')}`;
  }

  // --- typing ------------------------------------------------------------------------------------------------------

  protected onInput(event: Event): void {
    this.filter.set((event.target as HTMLInputElement).value);
    this.active.set(null);
    this.open.set(true);
  }

  protected onChange(event: Event): void {
    this.commit((event.target as HTMLInputElement).value);
  }

  protected onBlur(): void {
    this.closeList();
  }

  private commit(raw: string): void {
    const text = raw.trim();
    if (text === '') return this.settle('', null, null);
    const minutes = readTime(text);
    if (minutes === null) return this.settle(raw, null, NOT_A_TIME);
    if (minutes % 15 !== 0) return this.settle(raw, null, OFF_GRID);
    const { from, to } = this.window();
    if (minutes < from || minutes > to) return this.settle(raw, null, `That time is closed. Pick a time from ${asText(from)} to ${asText(to)}`);
    const time = asText(minutes);
    this.settle(time, time, null);
  }

  /** Shows `text`, sends `time` and the field's own error. */
  private settle(text: string, time: string | null, error: string | null): void {
    this.typed.set({ text, time });
    this.inputEl().nativeElement.value = text;
    if (this.ownError() !== error) {
      this.ownError.set(error);
      this.errorChange.emit(error);
    }
    this.valueChange.emit(time);
  }

  // --- the listbox -------------------------------------------------------------------------------------------------

  protected onKey(event: KeyboardEvent): void {
    const options = this.options();
    switch (event.key) {
      case 'ArrowDown':
      case 'ArrowUp': {
        event.preventDefault();
        const down = event.key === 'ArrowDown';
        if (!this.isOpen()) {
          this.open.set(true);
          const chosen = this.text();
          this.active.set(options.includes(chosen) ? chosen : ((down ? options[0] : options.at(-1)) ?? null));
          return;
        }
        if (event.altKey) return;
        const at = options.indexOf(this.active() ?? '');
        const next = at < 0 ? (down ? 0 : options.length - 1) : Math.min(Math.max(at + (down ? 1 : -1), 0), options.length - 1);
        this.active.set(options[next] ?? null);
        return;
      }
      case 'Enter': {
        const active = this.activeId() ? this.active() : null;
        if (!active) return;
        event.preventDefault();
        this.pick(active);
        return;
      }
      case 'Escape':
        if (!this.isOpen()) return;
        event.preventDefault();
        event.stopPropagation();
        this.closeList();
        return;
    }
  }

  /** Keeps focus in the input while an option is pressed, so the list does not close under the pointer. */
  protected keepFocus(event: Event): void {
    event.preventDefault();
  }

  protected pick(time: string): void {
    this.settle(time, time, null);
    this.closeList();
  }

  private closeList(): void {
    this.open.set(false);
    this.filter.set('');
    this.active.set(null);
  }
}
