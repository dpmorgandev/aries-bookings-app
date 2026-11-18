// UX-1: the one place a date or time is formatted or parsed (web-architecture C2). Shell: green fills it in.

/** An instant as the API sends it (RFC 3339 with an offset) or a Date. */
export type Instant = string | Date;

/** An instant read in Europe/London: `date` as `yyyy-mm-dd`, `time` as 24-hour `HH:mm`. */
export interface LondonParts {
  date: string;
  time: string;
}

/** `24/11/2026`, in Europe/London, whatever the browser's locale. */
export function formatDate(instant: Instant): string {
  throw new Error(`Not implemented: formatDate(${String(instant)})`);
}

/** `14:00`, 24-hour, in Europe/London. */
export function formatTime(instant: Instant): string {
  throw new Error(`Not implemented: formatTime(${String(instant)})`);
}

/** `24/11/2026 14:00`, in Europe/London. */
export function formatDateTime(instant: Instant): string {
  throw new Error(`Not implemented: formatDateTime(${String(instant)})`);
}

/** `'24/11/2026'` → `'2026-11-24'`; anything that isn't a real dd/mm/yyyy day → `null`. */
export function parseUkDate(text: string): string | null {
  throw new Error(`Not implemented: parseUkDate(${text})`);
}

/** A London office date (`yyyy-mm-dd`) and time (`HH:mm`) → a UTC instant with an explicit offset; `null` for a
 * London time that doesn't exist (the hour skipped in spring). */
export function toUtcInstant(date: string, time: string): string | null {
  throw new Error(`Not implemented: toUtcInstant(${date}, ${time})`);
}

/** The London date and time of an instant. */
export function toLondonParts(instant: Instant): LondonParts {
  throw new Error(`Not implemented: toLondonParts(${String(instant)})`);
}
