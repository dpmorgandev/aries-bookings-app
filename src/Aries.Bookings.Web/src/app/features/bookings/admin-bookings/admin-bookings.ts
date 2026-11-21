import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, Injector, afterNextRender, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Booking, BookingQuery, BookingsService } from '../../../core/api/bookings.service';
import { Page } from '../../../core/api/page';
import { Resource, ResourcesService } from '../../../core/api/resources.service';
import { UsersService } from '../../../core/api/users.service';
import { User } from '../../../core/auth/session.store';
import { Pager, pagerOf } from '../../../core/format/pagination';
import { ApiProblem } from '../../../core/problem/problem';
import { LondonTimePipe } from '../../../core/time/london-time.pipe';
import { formatDate, formatTime, formatWeekdayDate, toLondonParts } from '../../../core/time/london-time';
import { writeAction } from '../../../core/write/write-action';
import { DateField } from '../../../kit';

/** The words of the Status filter and the wire status each asks for (api-contract C8.6: stored Confirmed is `Active`). */
const STATUS_CHOICES = [
  { label: 'Confirmed', wire: 'Active' },
  { label: 'Pending', wire: 'Pending' },
  { label: 'Cancelled', wire: 'Cancelled' },
] as const;
type StatusLabel = (typeof STATUS_CHOICES)[number]['label'];

type TypeChoice = '' | 'Room' | 'Car';
const DEFAULT_PAGE_SIZE = 25;
const LARGEST_PAGE_SIZE = 100;

interface Filters {
  resourceId: string;
  userId: string;
  type: TypeChoice;
  status: '' | StatusLabel;
  from: string | null;
  to: string | null;
}

const NO_FILTERS: Filters = { resourceId: '', userId: '', type: '', status: '', from: null, to: null };

/** A page size from the URL: a whole number from 1 to the API's largest page, else the default (API-4). */
function pageSizeOf(text: string | null): number {
  const size = Number(text);
  return Number.isInteger(size) && size >= 1 && size <= LARGEST_PAGE_SIZE ? size : DEFAULT_PAGE_SIZE;
}

/** `Mon` for an instant: the short weekday `formatWeekdayDate` leads with. */
const weekdayOf = (instant: string): string => formatWeekdayDate(instant).split(' ')[0] ?? '';

/** The admin bookings screen (docs/design/screens/admin-bookings): every booking filtered and paged (UTIL-2, API-4),
 * an admin's cancellation with a reason (BOOK-4) and the pending bookings waiting for an approval (CON-9). Rules are the
 * API's; the screen sends what was typed and shows what comes back (web-architecture C4.3). */
@Component({
  selector: 'app-admin-bookings',
  imports: [NgTemplateOutlet, RouterLink, DateField, LondonTimePipe],
  templateUrl: './admin-bookings.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminBookings {
  private readonly bookings = inject(BookingsService);
  private readonly resources = inject(ResourcesService);
  private readonly users = inject(UsersService);
  private readonly injector = inject(Injector);
  private readonly urlQuery = inject(ActivatedRoute).snapshot.queryParamMap;
  private loadNumber = 0;
  private actingOn = '';

  protected readonly weekdayDate = formatWeekdayDate;
  protected readonly statusChoices = STATUS_CHOICES;
  protected readonly skeletonRows = [1, 2, 3, 4, 5];

  // The list: `result` is null until the first read answers; a refresh keeps the old page on screen under aria-busy.
  protected readonly result = signal<Page<Booking> | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly loadProblem = signal<ApiProblem | null>(null);
  protected readonly pager = computed<Pager | null>(() => {
    const page = this.result();
    return page ? pagerOf(page, 'bookings') : null;
  });
  protected readonly pending = computed(() =>
    (this.result()?.items ?? []).filter((booking) => booking.kind === 'Booking' && booking.status === 'Pending'));

  // The filters: what the fields hold, and what the list was last asked for.
  protected readonly fields = signal<Filters>(NO_FILTERS);
  protected readonly applied = signal<Filters>(NO_FILTERS);
  protected readonly fromError = signal<string | null>(null);
  protected readonly toError = signal<string | null>(null);
  protected readonly pageNumber = signal(1);
  private readonly pageSize = pageSizeOf(this.urlQuery.get('pageSize'));
  protected readonly isFiltered = computed(() => JSON.stringify(this.applied()) !== JSON.stringify(NO_FILTERS));
  protected readonly resourceOptions = signal<Resource[]>([]);
  protected readonly userOptions = signal<User[]>([]);
  protected readonly optionsProblem = signal<ApiProblem | null>(null);

  // Writes: one at a time on the screen (UX-2, F4/9).
  protected readonly cancel = writeAction(() => this.bookings.cancel(this.actingOn, this.cancelReason().trim()));
  protected readonly approve = writeAction(() => this.bookings.approve(this.actingOn));
  protected readonly reject = writeAction(() => this.bookings.reject(this.actingOn, this.rejectReason().trim()));
  protected readonly isWriting = computed(() => this.cancel.busy() || this.approve.busy() || this.reject.busy());
  protected readonly cancelling = signal<Booking | null>(null);
  protected readonly cancelReason = signal('');
  protected readonly cancelProblem = signal<ApiProblem | null>(null);
  protected readonly cancelled = signal<Booking | null>(null);
  protected readonly rejecting = signal<Booking | null>(null);
  protected readonly rejectReason = signal('');
  protected readonly approvalProblem = signal<ApiProblem | null>(null);
  protected readonly approvingId = signal<string | null>(null);

  constructor() {
    const asked = Number(this.urlQuery.get('page'));
    if (Number.isInteger(asked) && asked > 1) this.pageNumber.set(asked);
    this.load();
    this.loadOptions();
  }

  // --- the list ---------------------------------------------------------------------------------------------------

  protected load(): void {
    const thisLoad = ++this.loadNumber;
    this.isLoading.set(true);
    this.loadProblem.set(null);
    this.bookings.list(this.query()).subscribe({
      next: (page) => {
        if (thisLoad !== this.loadNumber) return;
        this.result.set(page);
        this.isLoading.set(false);
        this.openCancelFromLink();
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.loadProblem.set(problem);
        this.isLoading.set(false);
      },
    });
  }

  private query(): BookingQuery {
    const { resourceId, userId, type, status, from, to } = this.applied();
    const wire = STATUS_CHOICES.find((choice) => choice.label === status)?.wire;
    return {
      ...(resourceId ? { resourceId } : {}),
      ...(userId ? { userId } : {}),
      ...(type ? { type } : {}),
      ...(wire ? { status: wire } : {}),
      ...(from ? { from } : {}),
      ...(to ? { to } : {}),
      sort: 'start',
      page: this.pageNumber(),
      pageSize: this.pageSize,
    };
  }

  private loadOptions(): void {
    this.resources.list().subscribe({
      next: (page) => this.resourceOptions.set(page.items),
      error: (problem: ApiProblem) => this.optionsProblem.set(problem),
    });
    this.users.list().subscribe({
      next: (page) => this.userOptions.set(page.items),
      error: (problem: ApiProblem) => this.optionsProblem.set(problem),
    });
  }

  // --- the filters ------------------------------------------------------------------------------------------------

  protected choose(field: 'resourceId' | 'userId' | 'type' | 'status', event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.fields.update((fields) => ({ ...fields, [field]: value }));
  }

  protected setDay(field: 'from' | 'to', day: string | null): void {
    this.fields.update((fields) => ({ ...fields, [field]: day }));
  }

  /** A date field left empty is no filter; one holding text that is not a date has already said so (`DateField`). */
  protected filter(event: Event): void {
    event.preventDefault();
    if (this.fromError() !== null || this.toError() !== null) return;
    this.applied.set(this.fields());
    this.pageNumber.set(1);
    this.load();
  }

  protected clearFilters(): void {
    this.fields.set(NO_FILTERS);
    this.applied.set(NO_FILTERS);
    this.fromError.set(null);
    this.toError.set(null);
    this.pageNumber.set(1);
    this.load();
  }

  protected showPage(event: Event, page: number): void {
    event.preventDefault();
    this.pageNumber.set(page);
    this.load();
  }

  protected filterWords(): { key: string; value: string }[] {
    const { resourceId, userId, type, status, from, to } = this.applied();
    const chips = [
      { key: 'Resource', value: this.resourceOptions().find((resource) => resource.id === resourceId)?.name ?? '' },
      { key: 'User', value: this.userOptions().find((user) => user.id === userId)?.name ?? '' },
      { key: 'Type', value: type },
      { key: 'Status', value: status },
      { key: 'From', value: from ? formatDate(from) : '' },
      { key: 'To', value: to ? formatDate(to) : '' },
    ];
    return chips.filter((chip) => chip.value !== '');
  }

  // --- naming a booking -------------------------------------------------------------------------------------------

  protected whoFor(booking: Booking): string {
    if (booking.kind === 'Block') return '—';
    return (booking.bookedFor ?? booking.bookedBy)?.name ?? '—';
  }

  protected seatsOf(booking: Booking): string {
    if (booking.kind === 'Block') return '—';
    return `${booking.attendees ?? '—'} / ${booking.resource.seats ?? '—'}`;
  }

  private spansDays(booking: Booking): boolean {
    return toLondonParts(booking.start).date !== toLondonParts(booking.end).date;
  }

  /** `Mon 30/11/2026`, or both ends in full when the booking ends on another London day. */
  protected dateWords(booking: Booking): string {
    const start = formatWeekdayDate(booking.start);
    return this.spansDays(booking) ? `${start}–${formatWeekdayDate(booking.end)}` : start;
  }

  /** `08:00–19:00`, or `08:00 Mon–19:00 Wed` when the booking ends on another London day. */
  protected timeWords(booking: Booking): string {
    if (!this.spansDays(booking)) return `${formatTime(booking.start)}–${formatTime(booking.end)}`;
    return `${formatTime(booking.start)} ${weekdayOf(booking.start)}–${formatTime(booking.end)} ${weekdayOf(booking.end)}`;
  }

  protected isCancellable(booking: Booking): boolean {
    return booking.kind === 'Booking' && booking.status !== 'Cancelled';
  }

  protected statusWords(booking: Booking): string {
    return booking.status === 'Active' ? 'Confirmed' : booking.status;
  }

  // --- cancel any (BOOK-4) ----------------------------------------------------------------------------------------

  protected askToCancel(booking: Booking): void {
    if (this.isWriting()) return;
    this.rejecting.set(null);
    this.cancelled.set(null);
    this.cancelProblem.set(null);
    this.cancelReason.set('');
    this.cancelling.set(booking);
    this.focusReason('ab-dlg-reason');
  }

  /** The row's own link, `?cancel=<id>`, opens the same question once the list has it. */
  private openCancelFromLink(): void {
    const id = this.urlQuery.get('cancel');
    if (!id || this.cancelling() !== null) return;
    const booking = this.result()?.items.find((item) => item.id === id);
    if (booking && this.isCancellable(booking)) this.askToCancel(booking);
  }

  protected typeCancelReason(event: Event): void {
    this.cancelReason.set((event.target as HTMLTextAreaElement).value);
  }

  protected keepBooking(): void {
    if (this.isWriting()) return;
    this.cancelling.set(null);
    this.cancelProblem.set(null);
  }

  /** The reason goes as typed (trimmed); whether it is required, and for whose booking, is the API's rule (BOOK-4). */
  protected confirmCancel(): void {
    const booking = this.cancelling();
    if (!booking || this.isWriting()) return;
    this.actingOn = booking.id;
    this.cancelProblem.set(null);
    this.cancel.run().subscribe({
      next: (done) => {
        this.cancelling.set(null);
        this.cancelled.set(done);
        this.load();
      },
      error: (problem: ApiProblem) => this.cancelProblem.set(problem),
    });
  }

  // --- approvals (CON-9) ------------------------------------------------------------------------------------------

  protected approveBooking(booking: Booking): void {
    if (this.isWriting()) return;
    this.actingOn = booking.id;
    this.approvingId.set(booking.id);
    this.approvalProblem.set(null);
    this.approve.run().subscribe({
      next: () => this.load(),
      error: (problem: ApiProblem) => this.approvalProblem.set(problem),
    });
  }

  protected askToReject(booking: Booking): void {
    if (this.isWriting()) return;
    this.cancelling.set(null);
    this.approvalProblem.set(null);
    this.rejectReason.set('');
    this.rejecting.set(booking);
    this.focusReason('ab-rej-reason');
  }

  protected typeRejectReason(event: Event): void {
    this.rejectReason.set((event.target as HTMLTextAreaElement).value);
  }

  protected keepPending(): void {
    if (this.isWriting()) return;
    this.rejecting.set(null);
    this.approvalProblem.set(null);
  }

  protected confirmReject(): void {
    const booking = this.rejecting();
    if (!booking || this.isWriting()) return;
    this.actingOn = booking.id;
    this.approvalProblem.set(null);
    this.reject.run().subscribe({
      next: () => {
        this.rejecting.set(null);
        this.load();
      },
      error: (problem: ApiProblem) => this.approvalProblem.set(problem),
    });
  }

  private focusReason(id: string): void {
    afterNextRender(() => document.getElementById(id)?.focus(), { injector: this.injector });
  }
}
