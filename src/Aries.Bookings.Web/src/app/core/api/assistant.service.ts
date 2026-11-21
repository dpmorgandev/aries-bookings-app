import { Injectable } from '@angular/core';
import { NEVER, Observable } from 'rxjs';
import type { Booking } from './bookings.service';

// assistant C6 (routes and payloads) and C7 (uiActions), web-architecture C8. F7 red: a shell that sends nothing.

/** `GET /api/assistant/status`: never the key (assistant C8.1). */
export interface AssistantStatus {
  enabled: boolean;
  model: string;
  reason: 'NoKey' | null;
}

/** `POST /api/assistant/conversations` → 201. */
export interface Conversation {
  id: string;
  expiresAt: string;
}

export type ProposalKind = 'CreateBooking' | 'ChangeBooking' | 'CancelBooking';
export type ProposalStatus = 'Pending' | 'Confirmed' | 'Rejected' | 'Failed' | 'Expired';

/** assistant C6 `Proposal` on the wire; `summary` is written by the server (C5.2). */
export interface Proposal {
  id: string;
  kind: ProposalKind;
  summary: string;
  resourceId: string | null;
  start: string | null;
  end: string | null;
  attendees: number | null;
  bookingId: string | null;
  status: ProposalStatus;
  expiresAt: string;
}

/** assistant C7: derived by the server from the tools that ran, never from the model's text. */
export interface NavigateAction {
  type: 'navigate';
  route: string;
  query: Record<string, string | number | boolean | readonly string[] | null>;
}

export interface HighlightSlotAction {
  type: 'highlightSlot';
  resourceId: string;
  start: string;
  end: string;
  proposalId: string;
}

export interface OpenBookingAction {
  type: 'openBooking';
  bookingId: string;
}

export type UiAction = NavigateAction | HighlightSlotAction | OpenBookingAction;

/** assistant C6 `Citation`: an activity entry's id is its number, a utilisation row's its resource id. */
export interface Citation {
  ref: string;
  kind: 'ActivityEntry' | 'UtilisationRow';
  id: string | number;
  label: string;
}

/** assistant C6 `AssistantTurn`. */
export interface AssistantTurn {
  conversationId: string;
  reply: string;
  proposals: Proposal[];
  uiActions: UiAction[];
  citations: Citation[];
}

/** `POST /api/assistant/proposals/{id}/confirmation` → 200. */
export interface Confirmation {
  proposal: Proposal;
  booking: Booking;
  uiActions: UiAction[];
}

/** `POST /api/assistant/proposals/{id}/rejection` → 200. */
export interface Rejection {
  proposal: Proposal;
}

/** The assistant's routes (assistant C6). Assistant calls are never cached (web-architecture C5a). */
@Injectable({ providedIn: 'root' })
export class AssistantService {
  /** `GET /api/assistant/status`. */
  readonly status: () => Observable<AssistantStatus> = () => NEVER;

  /** `POST /api/assistant/conversations`, no body. */
  readonly startConversation: () => Observable<Conversation> = () => NEVER;

  /** `POST /api/assistant/conversations/{id}/messages` `{text}`. */
  readonly send: (conversationId: string, text: string) => Observable<AssistantTurn> = () => NEVER;

  /** `POST /api/assistant/proposals/{id}/confirmation`, no body, with the action's `Idempotency-Key` (API-5). */
  readonly confirm: (proposalId: string, idempotencyKey: string) => Observable<Confirmation> = () => NEVER;

  /** `POST /api/assistant/proposals/{id}/rejection`, no body. */
  readonly reject: (proposalId: string) => Observable<Rejection> = () => NEVER;
}
