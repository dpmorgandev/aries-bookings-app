// UX-1: the one place a date or time is formatted or parsed (web-architecture C2).

/** An instant as the API sends it (RFC 3339 with an offset) or a Date. */
export type Instant = string | Date;

/** An instant read in Europe/London: `date` as `yyyy-mm-dd`, `time` as 24-hour `HH:mm`. */
export interface LondonParts {
  date: string;
  time: string;
}

const LONDON = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'Europe/London',
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
  hour: '2-digit',
  minute: '2-digit',
  hourCycle: 'h23',
});

/** London's offset from UTC is never anything but these two (GMT, BST), in minutes; BST first so a repeated autumn
 * hour reads as the earlier instant. */
const LONDON_OFFSETS_MINUTES = [60, 0];

interface Fields {
  year: string;
  month: string;
  day: string;
  hour: string;
  minute: string;
}

function londonFields(instant: Instant): Fields {
  const date = typeof instant === 'string' ? new Date(instant) : instant;
  const fields: Record<string, string> = {};
  for (const part of LONDON.formatToParts(date)) fields[part.type] = part.value;
  // Some engines write midnight as 24 under a 24-hour clock.
  const hour = fields['hour'] === '24' ? '00' : (fields['hour'] ?? '');
  return { year: fields['year'] ?? '', month: fields['month'] ?? '', day: fields['day'] ?? '', hour, minute: fields['minute'] ?? '' };
}

/** `24/11/2026`, in Europe/London, whatever the browser's locale. */
export function formatDate(instant: Instant): string {
  const f = londonFields(instant);
  return `${f.day}/${f.month}/${f.year}`;
}

/** `14:00`, 24-hour, in Europe/London. */
export function formatTime(instant: Instant): string {
  const f = londonFields(instant);
  return `${f.hour}:${f.minute}`;
}

/** `24/11/2026 14:00`, in Europe/London. */
export function formatDateTime(instant: Instant): string {
  return `${formatDate(instant)} ${formatTime(instant)}`;
}

/** `'24/11/2026'` or `'24/11/26'` (00-99 are 2000-2099) → `'2026-11-24'`; anything that isn't a real day → `null`. */
export function parseUkDate(text: string): string | null {
  const match = /^(\d{1,2})\/(\d{1,2})\/(\d{2}|\d{4})$/.exec(text.trim());
  if (!match) return null;
  const yearText = match[3] ?? '';
  const year = yearText.length === 2 ? 2000 + Number(yearText) : Number(yearText);
  const [day, month] = [Number(match[1]), Number(match[2])];
  const check = new Date(Date.UTC(year, month - 1, day));
  const isRealDay = check.getUTCFullYear() === year && check.getUTCMonth() === month - 1 && check.getUTCDate() === day;
  if (!isRealDay) return null;
  return `${String(year).padStart(4, '0')}-${String(month).padStart(2, '0')}-${String(day).padStart(2, '0')}`;
}

const WEEKDAYS = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];

const MONTHS = [
  'January',
  'February',
  'March',
  'April',
  'May',
  'June',
  'July',
  'August',
  'September',
  'October',
  'November',
  'December',
];

const LONDON_DAY = /^(\d{4})-(\d{2})-(\d{2})$/;

/** A whole RFC 3339 date-time with an offset (`Z`, `+01:00`), seconds and fractions optional. */
const API_INSTANT = /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(:\d{2}(\.\d+)?)?(Z|[+-]\d{2}:\d{2})$/;

/** `Tue 24/11/2026`: the short English weekday and the date, for a London `yyyy-mm-dd` day or for an instant read in
 * Europe/London. Whatever the browser's locale. */
export function formatWeekdayDate(dayOrInstant: Instant): string {
  const day = typeof dayOrInstant === 'string' && LONDON_DAY.test(dayOrInstant) ? dayOrInstant : toLondonParts(dayOrInstant).date;
  const [year, month, date] = day.split('-').map(Number) as [number, number, number];
  const weekday = WEEKDAYS[new Date(Date.UTC(year, month - 1, date)).getUTCDay()] ?? '';
  return `${weekday} ${String(date).padStart(2, '0')}/${String(month).padStart(2, '0')}/${year}`;
}

/** `November 2026` for a London `yyyy-mm-dd` day: the English month name and the year; `''` if not a day. */
export function formatMonthHeading(day: string): string {
  const match = LONDON_DAY.exec(day);
  if (!match) return '';
  return `${MONTHS[Number(match[2]) - 1] ?? ''} ${match[1]}`;
}

/** `24/11/2026 14:00` (Europe/London) when `text` is an instant as the API sends it (RFC 3339, with an offset);
 * anything else (free text, a bare time, a number, a date-time with no offset) comes back unchanged. */
export function formatIfInstant(text: string): string {
  if (!API_INSTANT.test(text) || Number.isNaN(new Date(text).getTime())) return text;
  return formatDateTime(text);
}

/** The London date and time of an instant. */
export function toLondonParts(instant: Instant): LondonParts {
  const f = londonFields(instant);
  return { date: `${f.year}-${f.month}-${f.day}`, time: `${f.hour}:${f.minute}` };
}

/** A London office date (`yyyy-mm-dd`) and time (`HH:mm`) → a UTC instant with an explicit offset; `null` for a
 * London time that doesn't exist (the hour skipped in spring). */
export function toUtcInstant(date: string, time: string): string | null {
  const d = /^(\d{4})-(\d{2})-(\d{2})$/.exec(date);
  const t = /^(\d{2}):(\d{2})$/.exec(time);
  if (!d || !t) return null;
  const asIfUtc = Date.UTC(Number(d[1]), Number(d[2]) - 1, Number(d[3]), Number(t[1]), Number(t[2]));
  for (const offset of LONDON_OFFSETS_MINUTES) {
    const candidate = new Date(asIfUtc - offset * 60_000);
    const parts = toLondonParts(candidate);
    if (parts.date === date && parts.time === time) return candidate.toISOString();
  }
  return null;
}

/** A London `yyyy-mm-dd` day moved by `days` (negative for earlier days). */
export function shiftDay(day: string, days: number): string {
  const [year, month, date] = day.split('-').map(Number) as [number, number, number];
  return new Date(Date.UTC(year, month - 1, date + days)).toISOString().slice(0, 10);
}
