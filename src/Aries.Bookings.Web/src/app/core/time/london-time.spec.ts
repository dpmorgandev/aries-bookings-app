import { formatDate, formatDateTime, formatIfInstant, formatTime, parseUkDate, toLondonParts, toUtcInstant } from './london-time';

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

// F6/2 (F6-2.3): telling an API instant from other text is core/time's job, not a feature's (web-architecture C2). An
// activity change's before and after values are instants or plain text; only an instant with its offset is shown in
// London time. The 2026 clock changes are 29/03/2026 (01:00 GMT becomes 02:00 BST) and 25/10/2026 (01:00 BST becomes
// 01:00 GMT, so London reads 01:30 twice).
describe('london-time · formatIfInstant', () => {
  it('AUDIT-2 · F6-2.3 · formatIfInstant shows a GMT instant, 2026-12-03T10:00:00Z, as 03/12/2026 10:00', () => {
    expect(formatIfInstant('2026-12-03T10:00:00Z')).toBe('03/12/2026 10:00');
  });

  it('AUDIT-2 · F6-2.3 · formatIfInstant shows a BST instant, 2026-07-01T09:15:00Z, as 01/07/2026 10:15', () => {
    expect(formatIfInstant('2026-07-01T09:15:00Z')).toBe('01/07/2026 10:15');
  });

  it('AUDIT-2 · F6-2.3 · formatIfInstant reads an instant written with +00:00, +01:00 or fractional seconds the same way', () => {
    expect(formatIfInstant('2026-12-03T10:00:00+00:00')).toBe('03/12/2026 10:00');
    expect(formatIfInstant('2026-07-01T10:15:00+01:00')).toBe('01/07/2026 10:15');
    expect(formatIfInstant('2026-12-03T10:00:00.000Z')).toBe('03/12/2026 10:00');
  });

  it('AUDIT-2 · F6-2.3 · formatIfInstant on 29/03/2026 shows 00:59Z as 00:59 GMT, then 01:00Z as 02:00 BST', () => {
    expect(formatIfInstant('2026-03-29T00:59:00Z')).toBe('29/03/2026 00:59');
    expect(formatIfInstant('2026-03-29T01:00:00Z')).toBe('29/03/2026 02:00');
  });

  it('AUDIT-2 · F6-2.3 · formatIfInstant on 25/10/2026 shows both 00:30Z (BST) and 01:30Z (GMT) as 01:30', () => {
    expect(formatIfInstant('2026-10-25T00:30:00Z')).toBe('25/10/2026 01:30');
    expect(formatIfInstant('2026-10-25T01:30:00Z')).toBe('25/10/2026 01:30');
  });

  it('AUDIT-2 · F6-2.3 · formatIfInstant gives other text back unchanged: Refit: new screen, 10:00, 6 and the empty text', () => {
    expect(formatIfInstant('Refit: new screen')).toBe('Refit: new screen');
    expect(formatIfInstant('10:00')).toBe('10:00');
    expect(formatIfInstant('6')).toBe('6');
    expect(formatIfInstant('')).toBe('');
  });

  // With no offset the text names no instant; reading it would lean on the browser's own zone (UX-1).
  it('AUDIT-2 · F6-2.3 · formatIfInstant gives a date-time with no offset, 2026-12-03T10:00:00, back unchanged', () => {
    expect(formatIfInstant('2026-12-03T10:00:00')).toBe('2026-12-03T10:00:00');
  });

  it('AUDIT-2 · F6-2.3 · formatIfInstant gives text that only starts with an instant back unchanged', () => {
    expect(formatIfInstant('2026-12-03T10:00:00Z, moved to Thames')).toBe('2026-12-03T10:00:00Z, moved to Thames');
  });
});

// F6/6 (F6-6.1): text shaped like an API instant but naming no real date (day 99, month 13, hour 25) is not an
// instant. A booking title or a reason is free text a Member types (the audit keeps it in the changes as sent), so
// '9999-99-99T99:99Z' can reach the activity list; formatIfInstant gives it back unchanged and never throws.
describe('london-time · formatIfInstant on text shaped like an instant that is no real date', () => {
  it('AUDIT-2 · F6-6.1 · formatIfInstant gives 9999-99-99T99:99Z back unchanged and does not throw', () => {
    let shown: string | undefined;
    expect(() => (shown = formatIfInstant('9999-99-99T99:99Z'))).not.toThrow();
    expect(shown).toBe('9999-99-99T99:99Z');
  });

  it('AUDIT-2 · F6-6.1 · formatIfInstant gives 2026-13-01T10:00:00Z (month 13) back unchanged and does not throw', () => {
    let shown: string | undefined;
    expect(() => (shown = formatIfInstant('2026-13-01T10:00:00Z'))).not.toThrow();
    expect(shown).toBe('2026-13-01T10:00:00Z');
  });

  it('AUDIT-2 · F6-6.1 · formatIfInstant gives 2026-12-03T25:00:00+01:00 (hour 25) back unchanged and does not throw', () => {
    let shown: string | undefined;
    expect(() => (shown = formatIfInstant('2026-12-03T25:00:00+01:00'))).not.toThrow();
    expect(shown).toBe('2026-12-03T25:00:00+01:00');
  });

  // Guards: checking for a real date must not stop a real instant being shown in London time.
  it('AUDIT-2 · F6-6.1 · formatIfInstant still shows the GMT instant 2026-12-03T10:00:00Z as 03/12/2026 10:00', () => {
    expect(formatIfInstant('2026-12-03T10:00:00Z')).toBe('03/12/2026 10:00');
  });

  it('AUDIT-2 · F6-6.1 · formatIfInstant still shows the BST instant 2026-07-01T09:15:00Z as 01/07/2026 10:15', () => {
    expect(formatIfInstant('2026-07-01T09:15:00Z')).toBe('01/07/2026 10:15');
  });
});
