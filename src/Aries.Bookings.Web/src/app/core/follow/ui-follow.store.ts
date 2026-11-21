import { Injectable, Signal, signal } from '@angular/core';
import type { UiAction } from '../api/assistant.service';

// web-architecture C8 (AGENT-4): the one place assistant output touches the rest of the UI. Screens read its signals;
// they don't know the assistant exists. F7 red: a shell with no behaviour.

/** The slot a passing proposal names (assistant C7 `highlightSlot`): the search and resource screens outline it. */
export interface SlotHighlight {
  resourceId: string;
  start: string;
  end: string;
  proposalId: string;
}

@Injectable({ providedIn: 'root' })
export class UiFollowStore {
  /** The slot to outline, or null. */
  readonly highlight: Signal<SlotHighlight | null> = signal<SlotHighlight | null>(null).asReadonly();

  /** Whether the shell's assistant panel is open. */
  readonly panelOpen: Signal<boolean> = signal(false).asReadonly();

  /** A question a screen puts in the panel's message box (AGENT-5's ask-assistant), not yet sent. */
  readonly draft: Signal<string | null> = signal<string | null>(null).asReadonly();

  /** Applies each action in order: navigate, highlightSlot, openBooking; an unknown type is ignored and logged. */
  readonly apply: (actions: readonly UiAction[]) => void = () => undefined;

  /** Opens the panel, with `draft` in its message box when given. */
  readonly openPanel: (draft?: string) => void = () => undefined;

  /** Closes the panel. */
  readonly closePanel: () => void = () => undefined;
}
