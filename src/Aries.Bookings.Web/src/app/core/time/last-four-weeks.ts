import { shiftDay, toLondonParts } from './london-time';

const DAYS_IN_FOUR_WEEKS = 28;
const SUNDAY = 7;

/** ISO weekday of a London `yyyy-mm-dd`: 1 = Mon … 7 = Sun. */
function isoWeekday(day: string): number {
  const [year, month, date] = day.split('-').map(Number) as [number, number, number];
  return new Date(Date.UTC(year, month - 1, date)).getUTCDay() || SUNDAY;
}

/** UTIL-1's opening period: the last 4 full Monday–Sunday weeks before London's today, both days inclusive. */
export function lastFourWeeks(now: Date): { from: string; to: string } {
  const today = toLondonParts(now).date;
  const to = shiftDay(today, -isoWeekday(today));
  return { from: shiftDay(to, 1 - DAYS_IN_FOUR_WEEKS), to };
}
