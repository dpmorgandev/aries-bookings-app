import { formatDate, formatDateTime, formatTime, parseUkDate, toLondonParts, toUtcInstant } from './london-time';

// testing C9 and design-system C14: GMT and BST, both 2027 clock-change days, the 01:30 that doesn't exist in spring.
// Every case runs with the default locale and zone switched to en-US / America/New_York, so a helper that leans
// on the browser's settings fails (UX-1: "whatever the browser's locale").
const RealDateTimeFormat = Intl.DateTimeFormat;

function usDefaultDateTimeFormat(locales?: string | string[], options?: Intl.DateTimeFormatOptions) {
  return new RealDateTimeFormat(locales ?? 'en-US', { timeZone: 'America/New_York', ...options });
}

beforeEach(() => {
  Object.assign(usDefaultDateTimeFormat, { supportedLocalesOf: RealDateTimeFormat.supportedLocalesOf });
  Object.defineProperty(Intl, 'DateTimeFormat', { value: usDefaultDateTimeFormat, configurable: true, writable: true });
});

afterEach(() => {
  Object.defineProperty(Intl, 'DateTimeFormat', { value: RealDateTimeFormat, configurable: true, writable: true });
});

describe('london-time', () => {
  it('the test harness really defaults to en-US in New York', () => {
    expect(new Intl.DateTimeFormat().resolvedOptions().timeZone).toBe('America/New_York');
    expect(new Intl.DateTimeFormat().resolvedOptions().locale).toBe('en-US');
  });

  it('UX-1 · formatDate shows a GMT instant as dd/mm/yyyy', () => {
    expect(formatDate('2026-11-24T14:00:00Z')).toBe('24/11/2026');
  });

  it('UX-1 · formatTime shows a GMT instant as 24-hour 14:00', () => {
    expect(formatTime('2026-11-24T14:00:00Z')).toBe('14:00');
  });

  it('UX-1 · formatDateTime joins the date and the 24-hour time', () => {
    expect(formatDateTime('2026-11-24T14:00:00Z')).toBe('24/11/2026 14:00');
  });

  it('UX-1 · formatTime shows five past midnight as 00:05, not 24:05 or 12:05 AM', () => {
    expect(formatTime('2026-11-24T00:05:00Z')).toBe('00:05');
  });

  it('UX-1 · formatTime accepts a Date as well as a string', () => {
    expect(formatTime(new Date('2026-11-24T09:45:00Z'))).toBe('09:45');
  });

  it('UX-1 · a BST instant shows in London time, one hour ahead of UTC', () => {
    expect(formatTime('2027-06-15T13:00:00Z')).toBe('14:00');
    expect(formatDate('2027-06-15T13:00:00Z')).toBe('15/06/2027');
  });

  it('UX-1 · a BST instant late in the UTC evening is already the next London day', () => {
    expect(formatDate('2027-06-15T23:30:00Z')).toBe('16/06/2027');
    expect(formatTime('2027-06-15T23:30:00Z')).toBe('00:30');
  });

  it('UX-1 · on the spring clock change 2027-03-28 London jumps from 00:59 to 02:00', () => {
    expect(formatTime('2027-03-28T00:59:00Z')).toBe('00:59');
    expect(formatTime('2027-03-28T01:00:00Z')).toBe('02:00');
  });

  it('UX-1 · on the autumn clock change 2027-10-31 London shows 01:30 twice', () => {
    expect(toLondonParts('2027-10-31T00:30:00Z')).toEqual({ date: '2027-10-31', time: '01:30' });
    expect(toLondonParts('2027-10-31T01:30:00Z')).toEqual({ date: '2027-10-31', time: '01:30' });
  });

  it('UX-1 · parseUkDate reads 24/11/2026 as 2026-11-24', () => {
    expect(parseUkDate('24/11/2026')).toBe('2026-11-24');
  });

  it('UX-1 · parseUkDate reads 13/01/2027 as 13 January', () => {
    expect(parseUkDate('13/01/2027')).toBe('2027-01-13');
  });

  it('UX-1 · parseUkDate refuses 31/02/2026, a day that does not exist', () => {
    expect(parseUkDate('31/02/2026')).toBeNull();
  });

  it('UX-1 · parseUkDate refuses the US order 11/24/2026', () => {
    expect(parseUkDate('11/24/2026')).toBeNull();
  });

  it('UX-1 · toUtcInstant turns a GMT London time into the same UTC instant, with an offset', () => {
    const instant = toUtcInstant('2026-11-24', '14:00');
    expect(instant).toMatch(/(Z|[+-]\d\d:\d\d)$/);
    expect(new Date(instant ?? '').toISOString()).toBe('2026-11-24T14:00:00.000Z');
  });

  it('UX-1 · toUtcInstant turns a BST London time into UTC one hour earlier', () => {
    expect(new Date(toUtcInstant('2027-06-15', '08:00') ?? '').toISOString()).toBe('2027-06-15T07:00:00.000Z');
  });

  it('UX-1 · toUtcInstant on 2027-03-28 maps 00:30 to GMT and 02:30 to BST', () => {
    expect(new Date(toUtcInstant('2027-03-28', '00:30') ?? '').toISOString()).toBe('2027-03-28T00:30:00.000Z');
    expect(new Date(toUtcInstant('2027-03-28', '02:30') ?? '').toISOString()).toBe('2027-03-28T01:30:00.000Z');
  });

  it('UX-1 · toUtcInstant refuses 01:30 on 2027-03-28, which London skips', () => {
    expect(toUtcInstant('2027-03-28', '01:30')).toBeNull();
  });

  it('UX-1 · toLondonParts reads an instant as a London date and 24-hour time', () => {
    expect(toLondonParts('2026-11-24T14:00:00Z')).toEqual({ date: '2026-11-24', time: '14:00' });
  });
});
