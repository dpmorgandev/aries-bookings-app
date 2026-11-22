import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, numberAttribute, signal, untracked, WritableSignal } from '@angular/core';
import { Params, Router, RouterLink } from '@angular/router';
import { Booking, BookingsService } from '../../../core/api/bookings.service';
import { Page } from '../../../core/api/page';
import { SessionStore } from '../../../core/auth/session.store';
import { ApiProblem } from '../../../core/problem/problem';
import { formatTime, formatWeekdayDate, shiftDay, toLondonParts } from '../../../core/time/london-time';
import { writeAction } from '../../../core/write/write-action';
import { BookingCard } from '../../../kit';

/** Bookings a page lists (api-contract C4, API-4). */
const PAGE_SIZE = 5;

/** One of the two lists: being read, read, or refused. */
interface Listing {
  phase: 'loading' | 'ready' | 'failed';
  page: Page<Booking> | null;
  problem: ApiProblem | null;
}

/** BOOK-7: check-in is open from this long before a booking's start to this long after it, both inclusive (api-contract C8.6.1.1). */
const CHECK_IN_WINDOW_MS = 15 * 60_000;

/** A booking the check-in region speaks of: one to check in to, one checked in, or one the job released. */
interface CheckInRow {
  booking: Booking;
  state: 'open' | 'checked-in' | 'released';
}

const loading: Listing = { phase: 'loading', page: null, problem: null };

/** Page numbers to link: the first, the last and the current one with its neighbours; `null` is a gap. */
function pageLinks(current: number, last: number): (number | null)[] {
  const shown = [...new Set([1, current - 1, current, current + 1, last])].filter((n) => n >= 1 && n <= last).sort((a, b) => a - b);
  return shown.flatMap((n, i) => (i > 0 && n - (shown[i - 1] ?? 0) > 1 ? [null, n] : [n]));
}

/** Whether the caller owns `booking`, as the one it is for or its booker (api-contract C8.6.1.1); an admin's list holds everyone's. */
function isOwn(booking: Booking, userId: string | undefined): boolean {
  return booking.bookedFor?.id === userId || booking.bookedBy?.id === userId;
}

/** Whether `booking` is a room booking the caller owns and that is Confirmed. */
function isOwnConfirmedRoom(booking: Booking, userId: string | undefined): boolean {
  return isOwn(booking, userId) && booking.kind === 'Booking' && booking.status === 'Active' && booking.resource.type === 'Room';
}

/** The check-in region's row for `booking` at `now`, or null when it has nothing to say about it. */
function checkInRowOf(booking: Booking, userId: string | undefined, now: number): CheckInRow | null {
  if (booking.releasedAt) return isOwn(booking, userId) ? { booking, state: 'released' } : null;
  if (!isOwnConfirmedRoom(booking, userId)) return null;
  const start = Date.parse(booking.start);
  if (booking.checkedInAt) return Date.parse(booking.end) > now ? { booking, state: 'checked-in' } : null;
  return Math.abs(now - start) <= CHECK_IN_WINDOW_MS ? { booking, state: 'open' } : null;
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
  private checkInTarget = '';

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

  /** BOOK-7: one check-in at a time (UX-2); `checkingIn` is the booking whose POST is in flight. */
  protected readonly checkIn = writeAction(() => this.bookings.checkIn(this.checkInTarget));
  protected readonly checkingIn = signal<string | null>(null);
  protected readonly checkInProblem = signal<ApiProblem | null>(null);

  protected readonly checkInRows = computed<CheckInRow[]>(() => {
    const userId = this.userName()?.id;
    const now = Date.now();
    const listed = [...(this.upcoming().page?.items ?? []), ...(this.past().page?.items ?? [])];
    return listed.flatMap((booking) => checkInRowOf(booking, userId, now) ?? []);
  });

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

  protected whenOf(booking: Booking): string {
    return `${formatWeekdayDate(booking.start)} · ${formatTime(booking.start)}–${formatTime(booking.end)}`;
  }

  protected timeOf(instant: string | null): string {
    return instant ? formatTime(instant) : '';
  }

  /** BOOK-7: checks in to `booking`; the list changes only from the fresh read after the API's 200 (UX-2). */
  protected checkInTo(booking: Booking): void {
    if (this.checkIn.busy()) return;
    this.checkInTarget = booking.id;
    this.checkingIn.set(booking.id);
    this.checkInProblem.set(null);
    this.checkIn.run().subscribe({
      next: () => {
        this.checkingIn.set(null);
        this.refresh();
      },
      error: (problem: ApiProblem) => {
        this.checkingIn.set(null);
        this.checkInProblem.set(problem);
        if (problem.status === 409) this.refresh();
      },
    });
  }

  protected pagesOf(listing: Listing): { current: number; last: number; links: (number | null)[]; from: number; to: number } | null {
    const page = listing.page;
    if (!page || page.totalCount <= page.pageSize) return null;
    const last = Math.ceil(page.totalCount / page.pageSize);
    const from = (page.page - 1) * page.pageSize + 1;
    return { current: page.page, last, links: pageLinks(page.page, last), from, to: Math.min(page.page * page.pageSize, page.totalCount) };
  }

  /** Reads both lists again without blanking them, so the check-in region keeps its rows and its problem (F3/11). */
  private refresh(): void {
    this.readUpcoming(this.upcomingPage());
    this.readPast(this.pastPage());
  }

  private loadUpcoming(page: number): void {
    this.upcoming.set(loading);
    this.readUpcoming(page);
  }

  private loadPast(page: number): void {
    this.past.set(loading);
    this.readPast(page);
  }

  private readUpcoming(page: number): void {
    const from = toLondonParts(new Date()).date;
    this.read(this.upcoming, { from, sort: 'start', page, pageSize: PAGE_SIZE });
  }

  private readPast(page: number): void {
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
