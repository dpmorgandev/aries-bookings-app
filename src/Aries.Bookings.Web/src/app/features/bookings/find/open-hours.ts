// The hours bar, drawn from the `opens` and `closes` the API sends with its CON-4 verdict (api-contract C8.5). Drawing
// only; the API decides what is outside the window (web-architecture C4.3).

export interface OpenHours {
  opens: string;
  closes: string;
}

export type QuarterKind = 'open' | 'ask' | 'clash' | 'shut';

export interface StripHour {
  tick: string;
  quarters: QuarterKind[];
}

const minutesOf = (time: string): number => {
  const [hours, minutes] = time.split(':').map(Number) as [number, number];
  return hours * 60 + minutes;
};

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
