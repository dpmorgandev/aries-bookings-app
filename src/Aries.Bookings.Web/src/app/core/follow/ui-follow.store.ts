import { Injectable, Signal, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import type { UiAction } from '../api/assistant.service';
import type { Booking } from '../api/bookings.service';

// web-architecture C8 (AGENT-4): the one place assistant output touches the rest of the UI. Screens read its signals;
// they don't know the assistant exists.

/** The slot a passing proposal names (assistant C7 `highlightSlot`): the search and resource screens outline it. */
export interface SlotHighlight {
  resourceId: string;
  start: string;
  end: string;
  proposalId: string;
}

@Injectable({ providedIn: 'root' })
export class UiFollowStore {
  private readonly router = inject(Router);
  private readonly slot = signal<SlotHighlight | null>(null);
  private readonly open = signal(false);
  private readonly question = signal<string | null>(null);
  private readonly confirmed = signal<Booking | null>(null);

  /** The slot to outline, or null. */
  readonly highlight: Signal<SlotHighlight | null> = this.slot.asReadonly();

  /** Whether the shell's assistant panel is open. */
  readonly panelOpen: Signal<boolean> = this.open.asReadonly();

  /** A question a screen puts in the panel's message box (AGENT-5's ask-assistant), not yet sent. */
  readonly draft: Signal<string | null> = this.question.asReadonly();

  /** The booking the assistant's last confirmation left, as the server returned it: the booking page open for it shows it
   * without a reload (AGENT-4). */
  readonly confirmedBooking: Signal<Booking | null> = this.confirmed.asReadonly();

  /** Records the booking a confirmed proposal changed or cancelled. */
  bookingConfirmed(booking: Booking): void {
    this.confirmed.set(booking);
  }

  /** Applies each action in order: navigate, highlightSlot, openBooking; an unknown type is ignored and logged. */
  apply(actions: readonly UiAction[]): void {
    for (const action of actions) this.applyOne(action);
  }

  /** Opens the panel, with `draft` in its message box when given. */
  openPanel(draft?: string): void {
    this.question.set(draft ?? null);
    this.open.set(true);
  }

  /** Closes the panel. */
  closePanel(): void {
    this.open.set(false);
  }

  /** Forgets everything the assistant left on the screens (sign-out). */
  reset(): void {
    this.open.set(false);
    this.question.set(null);
    this.slot.set(null);
    this.confirmed.set(null);
  }

  private applyOne(action: UiAction): void {
    switch (action.type) {
      case 'navigate':
        void this.router.navigate([action.route], { queryParams: action.query });
        return;
      case 'highlightSlot':
        this.slot.set({ resourceId: action.resourceId, start: action.start, end: action.end, proposalId: action.proposalId });
        return;
      case 'openBooking':
        void this.router.navigate(['/bookings', action.bookingId]);
        return;
      default:
        console.warn('Ignored an assistant action of an unknown type:', (action as { type: unknown }).type);
    }
  }
}
