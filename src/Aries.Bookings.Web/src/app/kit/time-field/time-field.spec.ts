import { ComponentFixture, TestBed } from '@angular/core/testing';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../testing/screen-harness';
import { TimeField } from './time-field';

// design-system C8, C14 (UX-1, BOOK-2): 24-hour HH:mm only, offered on the 15-minute grid as a listbox between `min`
// and `max` (the CON-4 window the screen gives); `1400` and `14:00` are accepted; off-grid is invalid with
// "Times are on the quarter hour, e.g. 14:15". The signed parts are docs/design/stylekit/components/time-field/*.html.

const offGrid = 'Times are on the quarter hour, e.g. 14:15';
const quarterHours = (from: number, to: number) => Array.from({ length: (to - from) / 15 + 1 }, (_, i) => {
  const m = from + i * 15;
  return `${String(Math.floor(m / 60)).padStart(2, '0')}:${String(m % 60).padStart(2, '0')}`;
});

describe('ab-time-field', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<TimeField>;
  let s: ReturnType<typeof screenOf<TimeField>>;
  let values: (string | null)[];
  let errors: (string | null)[];

  async function mount(inputs: Record<string, unknown> = {}) {
    fixture = TestBed.createComponent(TimeField);
    const all: Record<string, unknown> = { inputId: 'bk-start', value: '14:00', min: '08:00', max: '19:00', ...inputs };
    for (const [name, value] of Object.entries(all)) fixture.componentRef.setInput(name, value);
    s = screenOf(fixture);
    values = [];
    errors = [];
    fixture.componentInstance.valueChange.subscribe((v) => values.push(v));
    fixture.componentInstance.errorChange.subscribe((e) => errors.push(e));
    await s.settle();
  }

  const input = () => s.mustFind(s.host().querySelector<HTMLInputElement>('input.k-time-field__input'), 'the text input');
  const listbox = () => s.host().querySelector<HTMLElement>('[role="listbox"]');
  const options = () => [...(listbox()?.querySelectorAll<HTMLElement>('[role="option"]') ?? [])];
  const offered = () => options().map((o) => words(o));

  async function typeTime(text: string) {
    s.type(input(), text);
    await s.settle();
  }

  /** The combobox pattern: Down Arrow on the focused input opens the listbox. */
  async function openList() {
    const el = input();
    el.focus();
    el.dispatchEvent(new FocusEvent('focus'));
    el.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowDown', bubbles: true, cancelable: true }));
    await s.settle();
  }

  /** A person's click on an option: press, release, click (on its button if it has one). */
  async function pick(option: HTMLElement) {
    const target = option.querySelector<HTMLElement>('button') ?? option;
    for (const type of ['mousedown', 'mouseup', 'click']) target.dispatchEvent(new MouseEvent(type, { bubbles: true, cancelable: true, button: 0 }));
    await s.settle();
  }

  // --- the default, disabled and invalid states ----------------------------------------------------------------------

  it('UX-1 · shows 14:00 as 24-hour text in a combobox input, never a native time input', async () => {
    await mount();

    const el = input();
    expect(s.host().classList.contains('k-time-field')).toBe(true);
    expect(el.value).toBe('14:00');
    expect(el.type).toBe('text');
    expect(el.getAttribute('inputmode')).toBe('numeric');
    expect(el.getAttribute('placeholder')).toBe('HH:mm');
    expect(el.getAttribute('role')).toBe('combobox');
    expect(el.getAttribute('aria-autocomplete')).toBe('list');
    expect(el.getAttribute('aria-expanded')).toBe('false');
    expect(el.getAttribute('aria-invalid')).not.toBe('true');
    expect(el.id).toBe('bk-start');
    expect(el.name).toBe('start');
    expect(s.host().querySelector('input[type="date"], input[type="time"], input[type="datetime-local"]')).toBeNull();
  });

  it('UX-1 · a value set later by the screen shows as HH:mm', async () => {
    await mount({ value: null });
    expect(input().value).toBe('');

    fixture.componentRef.setInput('value', '08:45');
    await s.settle();

    expect(input().value).toBe('08:45');
  });

  it('UX-1 · the disabled state disables the input', async () => {
    await mount({ disabled: true });

    expect(input().disabled).toBe(true);
  });

  it('UX-1 · invalid from outside (a 400 errors{} entry) sets aria-invalid and keeps the described-by ids', async () => {
    await mount({ invalid: true, describedBy: 'bk-start-hint bk-start-error' });

    expect(input().getAttribute('aria-invalid')).toBe('true');
    expect(input().getAttribute('aria-describedby')).toBe('bk-start-hint bk-start-error');
  });

  // --- the listbox (BOOK-2's 15-minute grid) -----------------------------------------------------------------------

  it('BOOK-2 · the listbox offers 02:30 and not 02:20: every quarter hour of a 00:00–23:45 window, and nothing else', async () => {
    await mount({ value: null, min: '00:00', max: '23:45' });

    await openList();

    expect(offered()).toContain('02:30');
    expect(offered()).not.toContain('02:20');
    expect(offered()).toEqual(quarterHours(0, 23 * 60 + 45));
  });

  it('BOOK-2 · the listbox offers only the quarter hours inside min and max (08:00 to 19:00, both included)', async () => {
    await mount();

    await openList();

    expect(offered()).toEqual(quarterHours(8 * 60, 19 * 60));
  });

  it('UX-1 · the open listbox is linked to the combobox and marks the value as selected', async () => {
    await mount();

    await openList();

    const el = input();
    const list = s.mustFind(listbox(), 'the listbox');
    expect(el.getAttribute('aria-expanded')).toBe('true');
    expect(list.id).not.toBe('');
    expect(el.getAttribute('aria-controls')).toBe(list.id);
    const selected = options().filter((o) => o.getAttribute('aria-selected') === 'true').map((o) => words(o));
    expect(selected).toEqual(['14:00']);
  });

  it('UX-1 · picking an option emits it as HH:mm and closes the listbox', async () => {
    await mount();
    await openList();

    await pick(s.mustFind(options().find((o) => words(o) === '14:15'), 'the option 14:15'));

    expect(values.at(-1)).toBe('14:15');
    expect(errors.at(-1) ?? null).toBeNull();
    expect(input().getAttribute('aria-expanded')).toBe('false');
    expect(listbox()).toBeNull();
  });

  it('UX-1 · Escape closes the listbox and emits nothing', async () => {
    await mount();
    await openList();
    expect(input().getAttribute('aria-expanded'), 'opened first').toBe('true');

    input().dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape', bubbles: true, cancelable: true }));
    await s.settle();

    expect(input().getAttribute('aria-expanded')).toBe('false');
    expect(listbox()).toBeNull();
    expect(values).toEqual([]);
  });

  // --- typing (C14) ------------------------------------------------------------------------------------------------

  it('UX-1 · typing 1400 is accepted as 14:00', async () => {
    await mount({ value: null });

    await typeTime('1400');

    expect(values.at(-1)).toBe('14:00');
    expect(errors.at(-1) ?? null).toBeNull();
    expect(input().getAttribute('aria-invalid')).not.toBe('true');
  });

  it('UX-1 · typing 14:00 is accepted as 14:00', async () => {
    await mount({ value: null });

    await typeTime('14:00');

    expect(values.at(-1)).toBe('14:00');
    expect(errors.at(-1) ?? null).toBeNull();
    expect(input().getAttribute('aria-invalid')).not.toBe('true');
  });

  it('BOOK-2 · typing 14:20 is invalid with "Times are on the quarter hour, e.g. 14:15" and emits null', async () => {
    await mount({ value: null });

    await typeTime('14:20');

    expect(values.length, 'valueChange emitted').toBeGreaterThan(0);
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1)).toBe(offGrid);
    expect(input().getAttribute('aria-invalid')).toBe('true');
  });

  it('BOOK-2 · typing 02:20 in a 00:00–23:45 window is invalid with the quarter-hour words; 02:30 is accepted', async () => {
    await mount({ value: null, min: '00:00', max: '23:45' });

    await typeTime('02:20');
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1)).toBe(offGrid);
    expect(input().getAttribute('aria-invalid')).toBe('true');

    await typeTime('02:30');
    expect(values.at(-1)).toBe('02:30');
    expect(errors.at(-1)).toBeNull();
    expect(input().getAttribute('aria-invalid')).not.toBe('true');
  });

  it('UX-1 · a 12-hour time (2pm) is refused: null, its own error, aria-invalid', async () => {
    await mount({ value: null });

    await typeTime('2pm');

    expect(values.length, 'valueChange emitted').toBeGreaterThan(0);
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1)).toEqual(expect.any(String));
    expect(errors.at(-1)).not.toBe('');
    expect(input().getAttribute('aria-invalid')).toBe('true');
  });

  it('BOOK-2 · a quarter hour outside the window (07:45 before min 08:00) is refused when typed', async () => {
    await mount({ value: null });

    await typeTime('07:45');

    expect(values.length, 'valueChange emitted').toBeGreaterThan(0);
    expect(values.at(-1)).toBeNull();
    expect(errors.at(-1)).toEqual(expect.any(String));
    expect(errors.at(-1)).not.toBe('');
    expect(input().getAttribute('aria-invalid')).toBe('true');
  });

  it('BOOK-2 · min and max themselves (08:00, 19:00) are accepted when typed', async () => {
    await mount({ value: null });

    await typeTime('08:00');
    expect(values.at(-1)).toBe('08:00');
    await typeTime('1900');
    expect(values.at(-1)).toBe('19:00');
    expect(errors.at(-1) ?? null).toBeNull();
  });
});
