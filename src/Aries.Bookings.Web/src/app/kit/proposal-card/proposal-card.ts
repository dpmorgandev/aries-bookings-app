import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import type { Proposal, ResourceSummary } from '../api-shapes';

/** Why the server refused a confirmation, as the screen words it from the problem (web-architecture C7): the reason
 * sentence and the rule IDs it names, each drawn as a `rule-chip` (AGENT-3, BOOK-1, a 422's violations). */
export interface ProposalRefusal {
  reason: string;
  ruleIds: readonly string[];
}

const RED = 'proposal-card is a red shell; F7 kit builds it';

/** `ab-proposal-card` (design-system C7, C8, C15; assistant C5; AGENT-3, UX-2): one assistant `Proposal` with the
 * server's summary, Confirm and Dismiss. F7 red shell: the inputs and outputs only; the signed parts are
 * docs/design/stylekit/components/proposal-card/*.html. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-proposal-card',
  templateUrl: './proposal-card.html',
  host: { class: 'k-proposal-card' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProposalCard {
  /** The proposal, as a turn's `proposals[]` or a confirmation's `proposal` gives it (assistant C6). */
  readonly proposal = input.required<Proposal>();
  /** The proposal's resource (from the session cache): its name for the booked link, its `seats` for the fit figure. */
  readonly resource = input<ResourceSummary | null>(null);
  /** True while its confirmation is in flight (C15): Confirm busy, Dismiss disabled. */
  readonly busy = input(false);
  /** True while another write for this proposal is in flight (its rejection): both buttons disabled, not busy. */
  readonly disabled = input(false);
  /** The server's refusal of the confirmation, if any: the refused state. */
  readonly refusal = input<ProposalRefusal | null>(null);
  /** The new booking's page, on the booked state's link. */
  readonly href = input<string | null>(null);

  /** The proposal, on a click of Confirm when not busy or disabled. */
  readonly confirm = output<Proposal>();
  /** The proposal, on a click of Dismiss when not busy or disabled. */
  readonly dismiss = output<Proposal>();
  /** A plain click of the booked state's link, so the screen navigates. */
  readonly opened = output<void>();

  protected onConfirm(): void {
    throw new Error(RED);
  }

  protected onDismiss(): void {
    throw new Error(RED);
  }

  protected onOpen(event: MouseEvent): void {
    void event;
    throw new Error(RED);
  }
}
