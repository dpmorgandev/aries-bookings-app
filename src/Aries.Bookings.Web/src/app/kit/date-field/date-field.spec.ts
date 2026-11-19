import { ComponentFixture, TestBed } from '@angular/core/testing';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../testing/screen-harness';
import { DateField } from './date-field';

// design-system C8, C14 (UX-1): the date field shows and takes dd/mm/yyyy whatever the browser's locale; past days and
// days beyond the CON-3 horizon are disabled in its Monday-first grid and refused when typed. The window is the
// fixture's (seed.json: now Mon 23/11/2026 10:00, horizon 60 days, so 23/11/2026 to 22/01/2027). The signed parts are
// docs/design/stylekit/components/date-field/*.html.

const today = '2026-11-23';
const max = '2027-01-22';
const weekdays = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
/** Monday 0 … Sunday 6, by plain calendar arithmetic (not the app's helper). */
const weekdayOf = (y: number, m: number, d: number) => (new Date(Date.UTC(y, m - 1, d)).getUTCDay() + 6) % 7;
const pad = (n: number) => String(n).padStart(2, '0');
/** A day button's signed aria-label: `Tue 24/11/2026`. */
const labelOf = (y: number, m: number, d: number) => `${weekdays[weekdayOf(y, m, d)]} ${pad(d)}/${pad(m)}/${y}`;

describe('ab-date-field', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<DateField>;
  let s: ReturnType<typeof screenOf<DateField>>;
  let values: (string | null)[];
  let errors: (string | null)[];

  async function mount(inputs: Record<string, unknown> = {}) {
    fixture = TestBed.createComponent(DateField);
    const all: Record<string, unknown> = { inputId: 'bk-date', value: '2026-11-24', min: today, max, today, ...inputs };
    for (const [name, value] of Object.entries(all)) fixture.componentRef.setInput(name, value);
    s = screenOf(fixture);
    values = [];
    errors = [];
    fixture.componentInstance.valueChange.subscribe((v) => values.push(v));
    fixture.componentInstance.errorChange.subscribe((e) => errors.push(e));
    await s.settle();
  }

  const input = () => s.mustFind(s.host().querySelector<HTMLInputElement>('input.k-date-field__input'), 'the text input');
  const openButton = () => s.mustFind(s.host().querySelector<HTMLButtonElement>('button.k-date-field__open'), 'the calendar button');
  const calendar = () => s.host().querySelector<HTMLElement>('.k-date-field__calendar');
  const month = () => words(calendar()?.querySelector('.k-date-field__month'));
  const days = () => [...(calendar()?.querySelectorAll<HTMLButtonElement>('button.k-date-field__day') ?? [])];
  const day = (label: string) => s.mustFind(days().find((d) => d.getAttribute('aria-label') === label), `the day ${label}`);
  const step = (name: string) => s.mustFind(calendar()?.querySelector<HTMLButtonElement>(`.k-date-field__step[aria-label="${name}"]`), name);
  const focused = () => document.activeElement?.getAttribute('aria-label') ?? null;

  async function typeDate(text: string) {
    s.type(input(), text);
    await s.settle();
  }

  async function open() {
    openButton().click();
    await s.settle();
  }

  async function press(key: string) {
    const target = document.activeElement ?? s.host();
    target.dispatchEvent(new KeyboardEvent('keydown', { key, bubbles: true, cancelable: true }));
    await s.settle();
    await s.settle();
  }

  // --- the default state -------------------------------------------------------------------------------------------

  it('UX-1 · shows 2026-11-24 as 24/11/2026 in a text input under an en-US browser in New York', async () => {
    await mount();

    const el = input();
    expect(el.value).toBe('24/11/2026');
    expect(el.type).toBe('text');
    expect(el.getAttribute('inputmode')).toBe('numeric');
    expect(el.getAttribute('placeholder')).toBe('dd/mm/yyyy');
    expect(el.id).toBe('bk-date');
    expect(el.name).toBe('date');
    expect(s.host().querySelector('input[type="date"], input[type="time"], input[type="datetime-local"]')).toBeNull();
  });

  it('UX-1 · the default state carries the root class, the calendar button’s ARIA and no aria-invalid', async () => {
    await mount({ describedBy: 'bk-date-hint' });

    expect(s.host().classList.contains('k-date-field')).toBe(true);
    expect(input().getAttribute('aria-invalid')).not.toBe('true');
    expect(input().getAttribute('aria-describedby')).toBe('bk-date-hint');
    const button = openButton();
    expect(button.type).toBe('button');
    expect(button.getAttribute('aria-label')).toBe('Choose date');
    expect(button.getAttribute('aria-haspopup')).toBe('dialog');
    expect(button.getAttribute('aria-expanded')).toBe('false');
    expect(calendar()).toBeNull();
  });

  it('UX-1 · a value set later by the screen shows as dd/mm/yyyy (13 January stays day first)', async () => {
    await mount({ value: null });
    expect(input().value).toBe('');

    fixture.componentRef.setInput('value', '2027-01-13');
    await s.settle();

    expect(input().value).toBe('13/01/2027');
  });

  it('UX-1 · the disabled state disables the input and the calendar button', async () => {
    await mount({ disabled: true });

    expect(input().disabled).toBe(true);
    expect(openButton().disabled).toBe(true);
  });

  it('UX-1 · invalid from outside (a 400 errors{} entry) sets aria-invalid and keeps the described-by ids', async () => {
    await mount({ invalid: true, describedBy: 'bk-date-hint bk-date-error' });

    expect(input().getAttribute('aria-invalid')).toBe('true');
    expect(input().getAttribute('aria-describedby')).toBe('bk-date-hint bk-date-error');
  });

  // --- typing (C14) ------------------------------------------------------------------------------------------------

  it('UX-1 · typing 13/01/2027 emits 2027-01-13: 13 January, not month 13', async () => {
    await mount({ value: null });

    await typeDate('13/01/2027');

    expect(values.at(-1)).toBe('2027-01-13');
    expect(errors.at(-1) ?? null).toBeNull();
    expect(input().getAttribute('aria-invalid')).not.toBe('true');
  });

  it('UX-1 · typing 24/11/2026 emits 2026-11-24', async () => {
    await mount({ value: null });

    await typeDate('24/11/2026');

    expect(values.at(-1)).toBe('2026-11-24');
    expect(errors.at(-1) ?? null).toBeNull();
  });

  it('UX-1 · typing the short year 24/11/26 is accepted as 24/11/2026', async () => {
    await mount({ value: null });

    await typeDate('24/11/26');

    expect(values.at(-1)).toBe('2026-11-24');
    expect(errors.at(-1) ?? null).toBeNull();
    expect(input().getAttribute('aria-invalid')).not.toBe('true');
  });

  it('UX-1 · typing 31/02/2027 is invalid with "Enter a date as dd/mm/yyyy" and emits null', async () => {
    await mount({ value: null });

    await typeDate('31/02/2027');

    expect(values.length, 'valueChange emitted').toBeGreaterThan(0);
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1)).toBe('Enter a date as dd/mm/yyyy');
    expect(input().getAttribute('aria-invalid')).toBe('true');
  });

  it('UX-1 · typing the US order 11/24/2026 is invalid with "Enter a date as dd/mm/yyyy"', async () => {
    await mount({ value: null });

    await typeDate('11/24/2026');

    expect(values.length, 'valueChange emitted').toBeGreaterThan(0);
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1)).toBe('Enter a date as dd/mm/yyyy');
    expect(input().getAttribute('aria-invalid')).toBe('true');
  });

  it('UX-1 · a valid day typed after an invalid one clears the field’s own error', async () => {
    await mount({ value: null });
    await typeDate('31/02/2027');

    await typeDate('13/01/2027');

    expect(values.at(-1)).toBe('2027-01-13');
    expect(errors.at(-1)).toBeNull();
    expect(input().getAttribute('aria-invalid')).not.toBe('true');
  });

  it('UX-1 · a past day typed (22/11/2026, the day before min) is refused: null, its own error, aria-invalid', async () => {
    await mount({ value: null });

    await typeDate('22/11/2026');

    expect(values.length, 'valueChange emitted').toBeGreaterThan(0);
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1), 'an out-of-range refusal').toEqual(expect.any(String));
    expect(errors.at(-1)).not.toBe('');
    expect(input().getAttribute('aria-invalid')).toBe('true');
  });

  it('UX-1 · min itself (23/11/2026) is accepted when typed', async () => {
    await mount({ value: null });

    await typeDate('23/11/2026');

    expect(values.at(-1)).toBe('2026-11-23');
    expect(errors.at(-1) ?? null).toBeNull();
  });

  it('UX-1 · a day beyond max typed (23/01/2027, the day after the horizon) is refused: null, its own error, aria-invalid', async () => {
    await mount({ value: null });

    await typeDate('23/01/2027');

    expect(values.length, 'valueChange emitted').toBeGreaterThan(0);
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1), 'an out-of-range refusal').toEqual(expect.any(String));
    expect(errors.at(-1)).not.toBe('');
    expect(input().getAttribute('aria-invalid')).toBe('true');
  });

  it('UX-1 · max itself (22/01/2027) is accepted when typed', async () => {
    await mount({ value: null });

    await typeDate('22/01/2027');

    expect(values.at(-1)).toBe('2027-01-22');
    expect(errors.at(-1) ?? null).toBeNull();
  });

  // --- the calendar (the open state) -------------------------------------------------------------------------------

  it('UX-1 · the calendar button opens a dialog with a month grid, its ARIA as the signed open state', async () => {
    await mount({ note: 'Book up to 60 days ahead. Days before today are closed.' });

    await open();

    const button = openButton();
    const cal = s.mustFind(calendar(), 'the calendar');
    expect(button.getAttribute('aria-expanded')).toBe('true');
    expect(button.getAttribute('aria-controls')).toBe(cal.id);
    expect(cal.id).not.toBe('');
    expect(cal.getAttribute('role')).toBe('dialog');
    expect(cal.getAttribute('aria-label')).toBe('Choose date');
    expect(month()).toBe('November 2026');
    const grid = s.mustFind(cal.querySelector<HTMLTableElement>('table.k-date-field__grid'), 'the grid');
    expect(grid.getAttribute('role')).toBe('grid');
    const monthId = s.mustFind(cal.querySelector('.k-date-field__month'), 'the month').id;
    expect(grid.getAttribute('aria-labelledby')).toBe(monthId);
    expect(words(cal.querySelector('.k-date-field__foot'))).toBe('Book up to 60 days ahead. Days before today are closed.');
  });

  it('UX-1 · the grid starts on Monday, and every day sits in its own weekday’s column with a dd/mm/yyyy label', async () => {
    await mount();
    await open();

    const heads = [...(calendar()?.querySelectorAll('.k-date-field__grid thead th') ?? [])].map((th) => words(th));
    expect(heads).toEqual(weekdays);
    const shown = days();
    expect(shown.map((d) => words(d))).toEqual(Array.from({ length: 30 }, (_, i) => String(i + 1)));
    for (const d of shown) {
      const n = Number(words(d));
      const weekday = weekdayOf(2026, 11, n);
      const label = labelOf(2026, 11, n);
      expect(d.getAttribute('aria-label')).toBe(label);
      expect((d.closest('td') as HTMLTableCellElement).cellIndex, label).toBe(weekday);
    }
    expect(day('Sun 01/11/2026').closest('tr')?.rowIndex, 'Sunday the 1st ends the first week').toBe(1);
  });

  it('UX-1 · past days are disabled in the grid; today is marked aria-current="date"; the value is selected', async () => {
    await mount();
    await open();

    for (let n = 1; n <= 22; n++) expect(day(labelOf(2026, 11, n)).disabled, labelOf(2026, 11, n)).toBe(true);
    for (let n = 23; n <= 30; n++) expect(day(labelOf(2026, 11, n)).disabled, labelOf(2026, 11, n)).toBe(false);
    expect(day('Mon 23/11/2026').getAttribute('aria-current')).toBe('date');
    expect(days().filter((d) => d.getAttribute('aria-current') === 'date')).toHaveLength(1);
    expect(day('Tue 24/11/2026').closest('td')?.getAttribute('aria-selected')).toBe('true');
    expect(calendar()?.querySelectorAll('[aria-selected="true"]')).toHaveLength(1);
    expect(step('Previous month').disabled, 'no month before min’s').toBe(true);
  });

  it('UX-1 · days beyond max are disabled in the grid, and there is no month after max’s', async () => {
    await mount();
    await open();

    step('Next month').click();
    await s.settle();
    expect(month()).toBe('December 2026');
    step('Next month').click();
    await s.settle();

    expect(month()).toBe('January 2027');
    expect(day('Fri 22/01/2027').disabled).toBe(false);
    for (let n = 23; n <= 31; n++) {
      const label = labelOf(2027, 1, n);
      expect(day(label).disabled, label).toBe(true);
    }
    expect((day('Fri 01/01/2027').closest('td') as HTMLTableCellElement).cellIndex, 'Friday the 1st').toBe(4);
    expect(step('Next month').disabled).toBe(true);
  });

  it('UX-1 · picking a day emits it as yyyy-mm-dd and closes the calendar', async () => {
    await mount();
    await open();

    day('Wed 25/11/2026').click();
    await s.settle();

    expect(values.at(-1)).toBe('2026-11-25');
    expect(errors.at(-1) ?? null).toBeNull();
    expect(openButton().getAttribute('aria-expanded')).toBe('false');
    expect(calendar()).toBeNull();
  });

  it('UX-1 · a disabled day picked emits nothing', async () => {
    await mount();
    await open();

    const past = day('Sun 22/11/2026');
    past.click();
    past.dispatchEvent(new MouseEvent('click', { bubbles: true }));
    await s.settle();

    expect(values).toEqual([]);
  });

  it('UX-1 · the grid is keyboard-operable: arrows, Page Up/Down move the focused day; the month follows', async () => {
    await mount();
    await open();
    expect(focused(), 'opening focuses the chosen day').toBe('Tue 24/11/2026');
    expect(day('Tue 24/11/2026').tabIndex).toBe(0);

    await press('ArrowRight');
    expect(focused()).toBe('Wed 25/11/2026');
    await press('ArrowDown');
    expect(focused()).toBe('Wed 02/12/2026');
    expect(month()).toBe('December 2026');
    await press('PageDown');
    expect(focused()).toBe('Sat 02/01/2027');
    expect(month()).toBe('January 2027');
    await press('PageUp');
    expect(focused()).toBe('Wed 02/12/2026');
    expect(month()).toBe('December 2026');
    await press('ArrowLeft');
    expect(focused()).toBe('Tue 01/12/2026');
    await press('ArrowUp');
    expect(focused()).toBe('Tue 24/11/2026');
    expect(month()).toBe('November 2026');
    expect(days().filter((d) => d.tabIndex === 0).map((d) => d.getAttribute('aria-label'))).toEqual(['Tue 24/11/2026']);
  });

  it('UX-1 · Escape closes the calendar, emits nothing and returns focus to the calendar button', async () => {
    await mount();
    await open();
    await press('ArrowRight');

    await press('Escape');

    expect(calendar()).toBeNull();
    expect(openButton().getAttribute('aria-expanded')).toBe('false');
    expect(document.activeElement).toBe(openButton());
    expect(values).toEqual([]);
  });
});
