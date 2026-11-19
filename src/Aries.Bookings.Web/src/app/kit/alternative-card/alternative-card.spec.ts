import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PINNED_PROBLEMS as PINNED } from '../../../testing/pinned-problems';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../testing/screen-harness';
import type { Alternative } from '../api-shapes';
import { AlternativeCard, type AlternativeState } from './alternative-card';

// design-system C8, C15 (BOOK-9, UX-2): one alternative as a row of the clash panel's table; its button books it in
// one click, and while busy it is disabled with aria-busy="true", the spinner and "Booking…", and emits nothing. The
// alternatives are fixture clash-409's (api-contract C2.8): Thames 13:00–14:00 (8 seats) and Kew 14:00–15:00 (6 seats)
// for 6 people. The signed parts are docs/design/stylekit/components/alternative-card/*.html.

const [thames1300, , , kew1400] = PINNED.bookingClash.alternatives as unknown as Alternative[];
const bookedHref = '/bookings/00000000-0000-4000-8000-4000000f4001';

@Component({
  selector: 'app-alternative-card-host',
  imports: [AlternativeCard],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <table class="k-clash-panel__table">
      <tbody>
        <tr ab-alternative-card [alternative]="alternative()" [attendees]="attendees()" [busy]="busy()" [state]="state()"
            [href]="href()" (book)="booked.push($event)" (opened)="opens.push(true)"></tr>
      </tbody>
    </table>`,
})
class AlternativeCardHost {
  readonly alternative = signal<Alternative>(thames1300);
  readonly attendees = signal(6);
  readonly busy = signal(false);
  readonly state = signal<AlternativeState>('default');
  readonly href = signal<string | null>(null);
  readonly booked: Alternative[] = [];
  readonly opens: true[] = [];
}

describe('tr[ab-alternative-card]', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<AlternativeCardHost>;
  let s: ReturnType<typeof screenOf<AlternativeCardHost>>;
  let host: AlternativeCardHost;

  async function mount(set: Partial<{ alternative: Alternative; busy: boolean; state: AlternativeState; href: string | null }> = {}) {
    fixture = TestBed.createComponent(AlternativeCardHost);
    host = fixture.componentInstance;
    if (set.alternative) host.alternative.set(set.alternative);
    if (set.busy !== undefined) host.busy.set(set.busy);
    if (set.state) host.state.set(set.state);
    if (set.href !== undefined) host.href.set(set.href);
    s = screenOf(fixture);
    await s.settle();
  }

  const row = () => s.mustFind(s.host().querySelector<HTMLTableRowElement>('tbody > tr'), 'the row');
  const part = (name: string) => row().querySelector<HTMLElement>(`.k-alternative-card__${name}`);
  const text = (name: string) => words(part(name));
  const bookButton = () => row().querySelector<HTMLButtonElement>('button.k-alternative-card__book');
  const mustBook = () => s.mustFind(bookButton(), 'the book button');
  const variants = ['k-alternative-card--booked', 'k-alternative-card--gone'];
  const otherVariants = (keep: string | null) => variants.filter((v) => v !== keep && row().classList.contains(v));

  /** The row is the host `<tr>`, its first cell the row header naming the resource. */
  function expectRow(name: string, time: string) {
    expect(row().classList.contains('k-alternative-card')).toBe(true);
    expect(row().cells.length, 'name, time, fit, status, action').toBe(5);
    const header = s.mustFind(part('name'), 'the row header');
    expect(header.tagName).toBe('TH');
    expect(header.getAttribute('scope')).toBe('row');
    expect(row().cells[0]).toBe(header);
    expect(words(header)).toBe(name);
    expect(text('time')).toBe(time);
  }

  function expectFit(people: number, seats: number) {
    expect(text('people')).toBe(String(people));
    expect(text('of')).toBe(`/ ${seats}`);
    const boxes = s.mustFind(part('boxes'), 'the seat boxes');
    expect(boxes.getAttribute('aria-hidden')).toBe('true');
    expect(boxes.querySelectorAll('.k-alternative-card__person')).toHaveLength(people);
    expect(boxes.querySelectorAll('.k-alternative-card__seat')).toHaveLength(seats - people);
  }

  /** Status is a word and a glyph as well as a colour (A11Y-1). */
  function expectStatus(word: string) {
    expect(text('status')).toBe(word);
    expect(part('status')?.querySelector('.k-icon[aria-hidden="true"]')).not.toBeNull();
  }

  // --- default -----------------------------------------------------------------------------------------------------

  it('BOOK-9 · default: Thames 13:00–14:00 in London time, 6 / 8, Free, and "Book Thames 13:00–14:00"', async () => {
    await mount();

    expectRow('Thames', '13:00–14:00');
    expect(row().getAttribute('data-comp')).toBe('alternative-card · pattern · default');
    expect(otherVariants(null)).toEqual([]);
    expectFit(6, 8);
    expectStatus('Free');
    const button = mustBook();
    expect(button.type).toBe('button');
    expect(button.classList.contains('k-button')).toBe(true);
    expect(words(button)).toBe('Book Thames 13:00–14:00');
    expect(button.disabled).toBe(false);
    expect(button.getAttribute('aria-busy')).not.toBe('true');
    expect(button.querySelector('.k-spinner')).toBeNull();
  });

  it('BOOK-9 · default for another resource: Kew 14:00–15:00, 6 / 6 with no free seat boxes, "Book Kew 14:00–15:00"', async () => {
    await mount({ alternative: kew1400 });

    expectRow('Kew', '14:00–15:00');
    expectFit(6, 6);
    expectStatus('Free');
    expect(words(mustBook())).toBe('Book Kew 14:00–15:00');
  });

  it('BOOK-9 · one click on the book button emits the alternative, once', async () => {
    await mount();

    mustBook().click();
    await s.settle();

    expect(host.booked).toEqual([thames1300]);
  });

  // --- busy (UX-2, C15) --------------------------------------------------------------------------------------------

  it('UX-2 · busy: the button is disabled with aria-busy="true", the spinner and "Booking…"', async () => {
    await mount({ busy: true });

    expectRow('Thames', '13:00–14:00');
    expect(row().getAttribute('data-comp')).toBe('alternative-card · pattern · busy');
    expectStatus('Free');
    const button = mustBook();
    expect(button.disabled).toBe(true);
    expect(button.getAttribute('aria-busy')).toBe('true');
    expect(button.querySelector('.k-spinner .k-icon[aria-hidden="true"]')).not.toBeNull();
    expect(words(button)).toBe('Booking…');
  });

  it('UX-2 · a second click while busy emits nothing: one book for two clicks', async () => {
    await mount();
    mustBook().click();
    await s.settle();
    host.busy.set(true);
    await s.settle();

    const button = mustBook();
    button.click();
    button.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 }));
    await s.settle();

    expect(host.booked).toEqual([thames1300]);
    expect(button.disabled).toBe(true);
  });

  it('UX-2 · once the write settles (busy false again) the button is enabled and labelled as before', async () => {
    await mount({ busy: true });
    expect(mustBook().disabled, 'busy first').toBe(true);

    host.busy.set(false);
    await s.settle();

    expect(mustBook().disabled).toBe(false);
    expect(mustBook().getAttribute('aria-busy')).not.toBe('true');
    expect(words(mustBook())).toBe('Book Thames 13:00–14:00');
  });

  // --- booked and gone (only after the server says so) -------------------------------------------------------------

  it('BOOK-9 · booked: the --booked variant, "Booked for you", an "Open booking" link to its page, and no book button', async () => {
    await mount({ alternative: kew1400, state: 'booked', href: bookedHref });

    expectRow('Kew', '14:00–15:00');
    expect(row().getAttribute('data-comp')).toBe('alternative-card · pattern · booked');
    expect(row().classList.contains('k-alternative-card--booked')).toBe(true);
    expect(otherVariants('k-alternative-card--booked')).toEqual([]);
    expectFit(6, 6);
    expectStatus('Booked for you');
    expect(bookButton()).toBeNull();
    const link = s.mustFind(part('action')?.querySelector<HTMLAnchorElement>('a.k-link'), 'the Open booking link');
    expect(words(link)).toBe('Open booking');
    expect(link.getAttribute('href')).toBe(bookedHref);
  });

  it('BOOK-9 · booked: a plain click on "Open booking" emits opened once and leaves navigation to the screen', async () => {
    await mount({ alternative: kew1400, state: 'booked', href: bookedHref });
    const link = s.mustFind(part('action')?.querySelector<HTMLAnchorElement>('a.k-link'), 'the Open booking link');

    let prevented = false;
    const seen = (e: Event) => {
      prevented = e.defaultPrevented;
      e.preventDefault();
    };
    document.addEventListener('click', seen);
    link.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 }));
    document.removeEventListener('click', seen);
    await s.settle();

    expect(host.opens).toHaveLength(1);
    expect(prevented, 'the screen navigates, not the browser').toBe(true);
    expect(host.booked).toEqual([]);
  });

  it('BOOK-9 · gone: the --gone variant, "No longer free", "Pick another slot", and no book button', async () => {
    await mount({ alternative: kew1400, state: 'gone' });

    expectRow('Kew', '14:00–15:00');
    expect(row().getAttribute('data-comp')).toBe('alternative-card · pattern · gone');
    expect(row().classList.contains('k-alternative-card--gone')).toBe(true);
    expect(otherVariants('k-alternative-card--gone')).toEqual([]);
    expectStatus('No longer free');
    expect(text('note')).toBe('Pick another slot');
    expect(bookButton()).toBeNull();
    expect(row().querySelector('a')).toBeNull();
  });
});
