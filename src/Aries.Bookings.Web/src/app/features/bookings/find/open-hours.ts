// CON-4's window as the API words it ("Mon–Fri 08:00–19:00"): the screen draws the hours the words name and never holds
// a window of its own (CON-10). Drawing only; the API decides what is allowed (web-architecture C4.3).

export interface OpenHours {
  /** The API's CON-4 words, shown as sent. */
  words: string;
  opens: string;
  closes: string;
}

export type QuarterKind = 'open' | 'ask' | 'clash' | 'shut';

export interface StripHour {
  tick: string;
  quarters: QuarterKind[];
}

const HOURS_IN_WORDS = /(\d{2}:\d{2})–(\d{2}:\d{2})/;

const minutesOf = (time: string): number => {
  const [hours, minutes] = time.split(':').map(Number) as [number, number];
  return hours * 60 + minutes;
};

/** The opening and closing times the CON-4 words name, or null when they name none. */
export function openHoursOf(words: string): OpenHours | null {
  const match = HOURS_IN_WORDS.exec(words);
  return match ? { words, opens: match[1] as string, closes: match[2] as string } : null;
}

/** Whether London times `start`–`end` (`HH:mm`) are not inside the hours. */
export function runsOutside(hours: OpenHours, start: string, end: string): boolean {
  return start < hours.opens || end > hours.closes;
}

/** The quarter-hour cells of the hours bar, from the opening hour to the hour the asked slot or the closing ends. */
export function stripHours(hours: OpenHours, start: string, end: string): StripHour[] {
  const opens = minutesOf(hours.opens);
  const closes = minutesOf(hours.closes);
  const askFrom = minutesOf(start);
  const askTo = minutesOf(end);
  const first = Math.floor(Math.min(opens, askFrom) / 60);
  const last = Math.ceil(Math.max(closes, askTo) / 60);
  const kindAt = (minute: number): QuarterKind => {
    const isOpen = minute >= opens && minute < closes;
    if (minute >= askFrom && minute < askTo) return isOpen ? 'ask' : 'clash';
    return isOpen ? 'open' : 'shut';
  };
  return Array.from({ length: last - first }, (_, i) => {
    const hour = first + i;
    return {
      tick: `${String(hour).padStart(2, '0')}:00`,
      quarters: [0, 15, 30, 45].map((quarter) => kindAt(hour * 60 + quarter)),
    };
  });
}
