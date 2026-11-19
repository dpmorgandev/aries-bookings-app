import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, numberAttribute, signal, untracked, WritableSignal } from '@angular/core';
import { Params, Router, RouterLink } from '@angular/router';
import { Booking, BookingsService } from '../../../core/api/bookings.service';
import { Page } from '../../../core/api/page';
import { SessionStore } from '../../../core/auth/session.store';
import { ApiProblem } from '../../../core/problem/problem';
import { shiftDay, toLondonParts } from '../../../core/time/london-time';
import { BookingCard } from '../../../kit';

/** Bookings a page lists (api-contract C4, API-4). */
const PAGE_SIZE = 5;

/** One of the two lists: being read, read, or refused. */
interface Listing {
  phase: 'loading' | 'ready' | 'failed';
  page: Page<Booking> | null;
  problem: ApiProblem | null;
}

const loading: Listing = { phase: 'loading', page: null, problem: null };

/** Page numbers to link: the first, the last and the current one with its neighbours; `null` is a gap. */
function pageLinks(current: number, last: number): (number | null)[] {
  const shown = [...new Set([1, current - 1, current, current + 1, last])].filter((n) => n >= 1 && n <= last).sort((a, b) => a - b);
  return shown.flatMap((n, i) => (i > 0 && n - (shown[i - 1] ?? 0) > 1 ? [null, n] : [n]));
}

/** The my-bookings screen (docs/design/screens/my-bookings): the signed-in user's upcoming and past bookings,
 * cancelled ones included (BOOK-6, BOOK-4), read fresh from the API with the London office dates of api-contract C1.4. */
@Component({
  selector: 'app-my-bookings',
  imports: [BookingCard, NgTemplateOutlet, RouterLink],
  templateUrl: './my-bookings.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MyBookings {
  private readonly bookings = inject(BookingsService);
  private readonly router = inject(Router);

  /** Query parameter `upcomingPage` (withComponentInputBinding). */
  readonly upcomingPage = input(1, { transform: (value: unknown) => numberAttribute(value, 1) });
  /** Query parameter `pastPage`. */
  readonly pastPage = input(1, { transform: (value: unknown) => numberAttribute(value, 1) });

  protected readonly userName = inject(SessionStore).user;
  protected readonly upcoming = signal<Listing>(loading);
  protected readonly past = signal<Listing>(loading);

  protected readonly isLoading = computed(() => this.upcoming().phase === 'loading' || this.past().phase === 'loading');
  protected readonly failed = computed(() => this.upcoming().problem ?? this.past().problem);
  protected readonly isEmpty = computed(() =>
    this.upcoming().page?.totalCount === 0 && this.past().page?.totalCount === 0);

  constructor() {
    effect(() => {
      const page = this.upcomingPage();
      untracked(() => this.loadUpcoming(page));
    });
    effect(() => {
      const page = this.pastPage();
      untracked(() => this.loadPast(page));
    });
  }

  protected reload(): void {
    this.loadUpcoming(this.upcomingPage());
    this.loadPast(this.pastPage());
  }

  /** The query parameter that shows page `page` of the list `key` names. */
  protected query(key: string, page: number): Params {
    return { [key]: page };
  }

  protected open(id: string): void {
    void this.router.navigate(['/bookings', id]);
  }

  protected pagesOf(listing: Listing): { current: number; last: number; links: (number | null)[]; from: number; to: number } | null {
    const page = listing.page;
    if (!page || page.totalCount <= page.pageSize) return null;
    const last = Math.ceil(page.totalCount / page.pageSize);
    const from = (page.page - 1) * page.pageSize + 1;
    return { current: page.page, last, links: pageLinks(page.page, last), from, to: Math.min(page.page * page.pageSize, page.totalCount) };
  }

  private loadUpcoming(page: number): void {
    this.upcoming.set(loading);
    const from = toLondonParts(new Date()).date;
    this.read(this.upcoming, { from, sort: 'start', page, pageSize: PAGE_SIZE });
  }

  private loadPast(page: number): void {
    this.past.set(loading);
    const to = shiftDay(toLondonParts(new Date()).date, -1);
    this.read(this.past, { to, sort: '-start', page, pageSize: PAGE_SIZE });
  }

  private read(into: WritableSignal<Listing>, query: Parameters<BookingsService['list']>[0]): void {
    this.bookings.list(query).subscribe({
      next: (page) => into.set({ phase: 'ready', page, problem: null }),
      error: (problem: ApiProblem) => into.set({ phase: 'failed', page: null, problem }),
    });
  }
}
