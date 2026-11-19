import { signal } from '@angular/core';
import { toUtcInstant } from '../time/london-time';

// The screens' own words for an empty date or time. A malformed or off-grid entry is the kit field's own error.
const ENTER_DATE = 'Enter a date as dd/mm/yyyy';
const ENTER_TIME = 'Enter a time as HH:mm, e.g. 14:00';
const NO_SUCH_TIME = 'That time does not exist in London on that day. Pick another time';

/** What a kit date or time field last sent (`value`, null while it holds no valid entry) and the error the screen
 * shows beside it (UX-1). */
export class FieldEntry {
  readonly value = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  constructor(initial: string | null = null) {
    this.value.set(initial);
  }

  /** Takes what the kit field sent (`valueChange`): a good value clears the error. */
  accept(value: string | null): void {
    this.value.set(value);
    if (value !== null) this.error.set(null);
  }

  /** Takes the kit field's own error (`errorChange`), null once the entry is fine. */
  fail(error: string | null): void {
    this.error.set(error);
  }

  /** Shows `words` beside the field unless it already shows an error. */
  require(words: string): void {
    if (this.value() === null && this.error() === null) this.error.set(words);
  }
}

/** The UTC instant of a London date entry (`yyyy-mm-dd`) and time entry (`HH:mm`); null, with the error shown beside
 * the field, when either is empty or invalid or the London time does not exist (the hour the clocks skip). */
export function resolveInstant(date: FieldEntry, time: FieldEntry): string | null {
  date.require(ENTER_DATE);
  time.require(ENTER_TIME);
  const [day, clock] = [date.value(), time.value()];
  if (day === null || clock === null) return null;
  const instant = toUtcInstant(day, clock);
  if (instant === null) time.error.set(NO_SUCH_TIME);
  return instant;
}
