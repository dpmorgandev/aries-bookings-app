import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { formatTime } from '../../core/time/london-time';
import type { Proposal, ProposalKind, ResourceSummary } from '../api-shapes';

/** Why the server refused a confirmation, as the screen words it from the problem (web-architecture C7): the reason
 * sentence and the rule IDs it names, each drawn as a `rule-chip` (AGENT-3, BOOK-1, a 422's violations). */
export interface ProposalRefusal {
  reason: string;
  ruleIds: readonly string[];
}

/** The card's signed states (docs/design/components.md: proposed, confirming, confirmed, declined, refused). */
type ProposalCardState = 'proposed' | 'confirming' | 'confirmed' | 'declined' | 'refused';

/** What each kind is called and what its Confirm says. CreateBooking and ChangeBooking are the signed assistant pages'
 * words (proposal, change); CancelBooking has no signed page, so its words follow the kit's verb-and-object rule. */
const WORDS: Record<ProposalKind, { kind: string; confirm: string; done: string }> = {
  CreateBooking: { kind: 'New booking', confirm: 'Confirm booking', done: 'Booked' },
  ChangeBooking: { kind: 'Move booking', confirm: 'Confirm change', done: 'Booked' },
  CancelBooking: { kind: 'Cancel booking', confirm: 'Confirm cancellation', done: 'Cancelled' },
};

let nextId = 0;

/** `ab-proposal-card` (design-system C7, C8, C15; assistant C5; AGENT-3, AGENT-7, UX-2): one assistant `Proposal`
 * with the server's summary as plain text, the fit figure, Confirm and Dismiss. The state is read from the inputs:
 * a refusal, or status Failed or Expired → refused; Confirmed → confirmed; Rejected → declined; Pending and busy →
 * confirming; Pending otherwise → proposed. Nothing changes until the server says so (no optimistic state). The host
 * is the article. The signed parts are docs/design/stylekit/components/proposal-card/*.html. */
@Component({
  // The kit's selector prefix is `ab` (design-system C3, C8); eslint.config.js allows only `app` so far.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'ab-proposal-card',
  templateUrl: './proposal-card.html',
  host: {
    class: 'k-proposal-card',
    role: 'article',
    '[attr.aria-labelledby]': 'summaryId',
    '[attr.data-comp]': 'dataComp()',
    '[class.k-proposal-card--confirmed]': "state() === 'confirmed'",
    '[class.k-proposal-card--declined]': "state() === 'declined'",
    '[class.k-proposal-card--refused]': "state() === 'refused'",
  },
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

  protected readonly summaryId = `pc-${++nextId}-sum`;

  protected readonly state = computed<ProposalCardState>(() => {
    const { status } = this.proposal();
    if (this.refusal() !== null || status === 'Failed' || status === 'Expired') return 'refused';
    if (status === 'Confirmed') return 'confirmed';
    if (status === 'Rejected') return 'declined';
    return this.busy() ? 'confirming' : 'proposed';
  });

  protected readonly dataComp = computed(() => `proposal-card · pattern · ${this.state()}`);
  protected readonly open = computed(() => this.state() === 'proposed' || this.state() === 'confirming');
  protected readonly words = computed(() => WORDS[this.proposal().kind]);

  /** The people asked for against the resource's seats, when both are known. */
  protected readonly fit = computed(() => {
    const people = this.proposal().attendees;
    const seats = this.resource()?.seats ?? null;
    return people === null || seats === null ? null : { people, seats };
  });

  /** `Open until 10:10`, the proposal's expiry in London time (UX-1). */
  protected readonly openUntil = computed(() => `Open until ${formatTime(this.proposal().expiresAt)}`);

  protected readonly linkText = computed(() => {
    const name = this.resource()?.name;
    return name ? `Open the ${name} booking` : 'Open the booking';
  });

  protected onConfirm(): void {
    if (this.busy() || this.disabled() || this.state() !== 'proposed') return;
    this.confirm.emit(this.proposal());
  }

  protected onDismiss(): void {
    if (this.busy() || this.disabled() || this.state() !== 'proposed') return;
    this.dismiss.emit(this.proposal());
  }

  /** A plain left click lets the screen navigate; a modified or middle click is the browser's (a new tab). */
  protected onOpen(event: MouseEvent): void {
    if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
    event.preventDefault();
    this.opened.emit();
  }
}
