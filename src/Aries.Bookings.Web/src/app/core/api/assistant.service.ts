import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { IDEMPOTENCY_KEY } from '../write/idempotency.interceptor';
import type { Booking } from './bookings.service';

// assistant C6 (routes and payloads) and C7 (uiActions), web-architecture C8.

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
  private readonly http = inject(HttpClient);

  /** `GET /api/assistant/status`. */
  status(): Observable<AssistantStatus> {
    return this.http.get<AssistantStatus>('/api/assistant/status');
  }

  /** `POST /api/assistant/conversations`, no body. */
  startConversation(): Observable<Conversation> {
    return this.http.post<Conversation>('/api/assistant/conversations', null);
  }

  /** `POST /api/assistant/conversations/{id}/messages` `{text}`. */
  send(conversationId: string, text: string): Observable<AssistantTurn> {
    return this.http.post<AssistantTurn>(`/api/assistant/conversations/${conversationId}/messages`, { text });
  }

  /** `POST /api/assistant/proposals/{id}/confirmation`, no body, with the action's `Idempotency-Key` (API-5). */
  confirm(proposalId: string, idempotencyKey: string): Observable<Confirmation> {
    return this.http.post<Confirmation>(`/api/assistant/proposals/${proposalId}/confirmation`, null, {
      context: new HttpContext().set(IDEMPOTENCY_KEY, idempotencyKey),
    });
  }

  /** `POST /api/assistant/proposals/{id}/rejection`, no body. */
  reject(proposalId: string): Observable<Rejection> {
    return this.http.post<Rejection>(`/api/assistant/proposals/${proposalId}/rejection`, null);
  }
}
