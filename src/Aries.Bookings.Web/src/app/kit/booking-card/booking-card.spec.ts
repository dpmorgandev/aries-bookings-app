import { ComponentFixture, TestBed } from '@angular/core/testing';
import { booking, bookings, ids, people } from '../../../testing/f4-bookings';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../testing/screen-harness';
import type { Booking } from '../api-shapes';
import { BookingCard } from './booking-card';

// design-system C8 (BOOK-6, BOOK-4, RES-5, UX-1): one Booking as the signed article, its state read from the booking
// (kind Block → block, status Cancelled → cancelled, Pending → pending) and `past`; times in London whatever the
// browser's locale. The signed parts are docs/design/stylekit/components/booking-card/*.html. Rows are seed.json's.

const asBooking = (b: unknown) => b as Booking;

/** Seed 821: Board Room, Thu 26/11/2026 14:00–16:00, Aisha Rahman's Design review for 9, pending (CON-9). */
const aisha = { id: '00000000-0000-4000-8000-100000000006', name: 'Aisha Rahman' };
const designReview = asBooking({
  ...booking({
    id: '00000000-0000-4000-8000-400000000821',
    resource: { id: ids.boardRoom, name: 'Board Room', type: 'Room', seats: 12, plate: null },
    start: '2026-11-26T14:00:00Z', end: '2026-11-26T16:00:00Z', attendees: 9, title: 'Design review',
    bookedFor: aisha, bookedBy: aisha, createdAt: '2026-11-22T16:00:00Z',
  }),
  status: 'Pending',
});

/** Seed 818: Kew blocked Mon 30/11/2026 08:00 to Wed 02/12/2026 19:00 by Priya Shah. */
const kewBlock = asBooking({
  id: '00000000-0000-4000-8000-400000000818', kind: 'Block', status: 'Active',
  resource: { id: ids.kew, name: 'Kew', type: 'Room', seats: 6, plate: null },
  start: '2026-11-30T08:00:00Z', end: '2026-12-02T19:00:00Z', attendees: null, title: null, catering: null,
  bookedFor: null, bookedBy: people.priya, cancelledAt: null, cancelledBy: null, cancelReason: null,
  createdAt: '2026-11-16T09:00:00Z',
});

const variants = ['k-booking-card--past', 'k-booking-card--cancelled', 'k-booking-card--block', 'k-booking-card--released'];

describe('ab-booking-card', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<BookingCard>;
  let s: ReturnType<typeof screenOf<BookingCard>>;
  let opened: string[];

  async function mount(b: Booking, past = false) {
    fixture = TestBed.createComponent(BookingCard);
    fixture.componentRef.setInput('booking', b);
    fixture.componentRef.setInput('href', `/bookings/${b.id}`);
    fixture.componentRef.setInput('past', past);
    s = screenOf(fixture);
    opened = [];
    fixture.componentInstance.opened.subscribe((id) => opened.push(id));
    await s.settle();
  }

  const part = (name: string) => s.host().querySelector<HTMLElement>(`.k-booking-card__${name}`);
  const text = (name: string) => words(part(name));
  const link = () => s.mustFind(s.host().querySelector<HTMLAnchorElement>('a.k-booking-card__link'), 'the resource link');
  const tag = () => s.mustFind(s.host().querySelector<HTMLElement>('.k-booking-card__status .k-status-tag'), 'the status tag');
  const otherVariants = (keep: string | null) => variants.filter((v) => v !== keep && s.host().classList.contains(v));

  /** The root carries `k-booking-card`; the article is the host (role) or the element the host renders. */
  function expectArticle(name: string) {
    expect(s.host().classList.contains('k-booking-card')).toBe(true);
    const article = s.mustFind(s.host().matches('article, [role="article"]') ? s.host() : s.host().querySelector('article'), 'the article');
    const heading = s.mustFind(s.host().querySelector<HTMLElement>('h3.k-booking-card__name'), 'the name heading');
    expect(heading.id).not.toBe('');
    expect(article.getAttribute('aria-labelledby')).toBe(heading.id);
    expect(words(heading)).toBe(name);
  }

  /** Status is a word and a glyph as well as a colour (A11Y-1). */
  function expectStatus(modifier: string, word: string) {
    expect(tag().classList.contains(`k-status-tag--${modifier}`)).toBe(true);
    expect(words(tag())).toBe(word);
    expect(tag().querySelector('.k-icon[aria-hidden="true"]')).not.toBeNull();
  }

  // --- states ------------------------------------------------------------------------------------------------------

  it('BOOK-6 · upcoming: the article, the London day and times, the fit, and Confirmed (Hampstead 25/11/2026 09:00–10:00)', async () => {
    await mount(asBooking(bookings.oneToOne));

    expectArticle('Hampstead');
    expect(s.host().getAttribute('data-comp')).toBe('booking-card · pattern · upcoming');
    expect(otherVariants(null)).toEqual([]);
    expect(text('date')).toBe('Wed 25/11/2026');
    expect(text('time')).toBe('09:00–10:00');
    expect(text('people')).toBe('2');
    expect(text('of')).toBe('/ 4');
    expect(text('unit')).toBe('people / seats');
    expect(text('title')).toBe('1:1');
    expect(words(s.host().querySelector('.k-booking-card__meta'))).toContain('For Sam Okafor');
    expectStatus('confirmed', 'Confirmed');
  });

  it('BOOK-6 · past: the k-booking-card--past variant, still Confirmed (Kew 20/11/2026 17:30–18:30)', async () => {
    await mount(asBooking(bookings.kewInterview), true);

    expectArticle('Kew');
    expect(s.host().getAttribute('data-comp')).toBe('booking-card · pattern · past');
    expect(s.host().classList.contains('k-booking-card--past')).toBe(true);
    expect(otherVariants('k-booking-card--past')).toEqual([]);
    expect(text('date')).toBe('Fri 20/11/2026');
    expect(text('time')).toBe('17:30–18:30');
    expect(text('people')).toBe('5');
    expect(text('of')).toBe('/ 6');
    expect(text('title')).toBe('Interview');
    expectStatus('confirmed', 'Confirmed');
  });

  it('BOOK-4 · cancelled: the k-booking-card--cancelled variant, Cancelled, and who cancelled when and why in London time', async () => {
    await mount(asBooking(bookings.cancelledRetro));

    expectArticle('Focus Pod 1');
    expect(s.host().getAttribute('data-comp')).toBe('booking-card · pattern · cancelled');
    expect(s.host().classList.contains('k-booking-card--cancelled')).toBe(true);
    expect(otherVariants('k-booking-card--cancelled')).toEqual([]);
    expect(text('date')).toBe('Wed 18/11/2026');
    expect(text('time')).toBe('09:15–11:15');
    expect(text('title')).toBe('Retrospective');
    expect(text('note')).toBe('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
    expectStatus('cancelled', 'Cancelled');
  });

  it('BOOK-6 · pending: no variant class, Pending, and the CON-9 approval note with its rule chip', async () => {
    await mount(designReview);

    expectArticle('Board Room');
    expect(s.host().getAttribute('data-comp')).toBe('booking-card · pattern · pending');
    expect(otherVariants(null)).toEqual([]);
    expect(text('date')).toBe('Thu 26/11/2026');
    expect(text('time')).toBe('14:00–16:00');
    expect(text('people')).toBe('9');
    expect(text('of')).toBe('/ 12');
    expect(text('title')).toBe('Design review');
    expect(words(s.host().querySelector('.k-booking-card__meta'))).toContain('For Aisha Rahman');
    expect(text('note')).toBe('Needs an admin’s approval CON-9');
    expect(words(part('note')?.querySelector('.k-rule-chip'))).toBe('CON-9');
    expectStatus('pending', 'Pending');
  });

  it('RES-5 · block: the k-booking-card--block variant, both ends in full, no people, and Block', async () => {
    await mount(kewBlock);

    expectArticle('Kew');
    expect(s.host().getAttribute('data-comp')).toBe('booking-card · pattern · block');
    expect(s.host().classList.contains('k-booking-card--block')).toBe(true);
    expect(otherVariants('k-booking-card--block')).toEqual([]);
    expect(text('date')).toBe('Mon 30/11/2026 08:00');
    expect(text('time')).toBe('to Wed 02/12/2026 19:00');
    expect(text('people')).toBe('–');
    expect(text('of')).toBe('/ 6');
    expect(text('unit')).toBe('blocked, no people');
    expect(part('title')).toBeNull();
    expect(words(s.host().querySelector('.k-booking-card__meta'))).toContain('by Priya Shah');
    expectStatus('block', 'Block');
  });

  it('BOOK-6 · a booking with catering names the item and its headcount (Board meeting, Sandwich platter for 10)', async () => {
    await mount(asBooking(bookings.boardMeeting));

    expectArticle('Board Room');
    expect(text('date')).toBe('Thu 03/12/2026');
    expect(text('time')).toBe('10:00–12:00');
    expect(text('meta')).toContain('For Jordan Lee');
    const metas = [...s.host().querySelectorAll('.k-booking-card__meta')].map((m) => words(m));
    expect(metas.some((m) => m.includes('Sandwich platter') && m.includes('10')), metas.join(' | ')).toBe(true);
  });

  // --- the link and its output -------------------------------------------------------------------------------------

  /** Clicks the link as `init` says; whether the kit prevented the browser's own navigation (read after the kit's
   * listeners, then prevented so jsdom does not try to navigate). */
  async function clickLink(init: MouseEventInit): Promise<boolean> {
    let prevented = false;
    const seen = (e: Event) => {
      prevented = e.defaultPrevented;
      e.preventDefault();
    };
    document.addEventListener('click', seen);
    link().dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0, ...init }));
    document.removeEventListener('click', seen);
    await s.settle();
    return prevented;
  }

  it('BOOK-6 · the resource name links to the booking’s page; a plain click emits opened with its id, once', async () => {
    await mount(asBooking(bookings.oneToOne));

    expect(link().getAttribute('href')).toBe(`/bookings/${bookings.oneToOne.id}`);
    expect(words(link())).toBe('Hampstead');
    const prevented = await clickLink({});

    expect(opened).toEqual([bookings.oneToOne.id]);
    expect(prevented, 'the screen navigates, not the browser').toBe(true);
  });

  it('BOOK-6 · a Ctrl or middle click is left to the browser: opened is not emitted', async () => {
    await mount(asBooking(bookings.oneToOne));
    expect(link().getAttribute('href')).toBe(`/bookings/${bookings.oneToOne.id}`);

    const ctrlPrevented = await clickLink({ ctrlKey: true });
    const middlePrevented = await clickLink({ button: 1 });

    expect(opened).toEqual([]);
    expect(ctrlPrevented).toBe(false);
    expect(middlePrevented).toBe(false);
  });
});
