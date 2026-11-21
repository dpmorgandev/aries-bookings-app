import { Signal, WritableSignal, signal } from '@angular/core';
import { AssistantService, Confirmation, Proposal } from '../../core/api/assistant.service';
import type { ApiProblem } from '../../core/problem/problem';
import { WriteAction, writeAction } from '../../core/write/write-action';
import type { ProposalRefusal } from '../../kit';
import { refusalOf } from './proposal-refusal';

/** What the chat does with the outcome of a proposal's write. */
export interface ProposalOutcomes {
  confirmed(done: Confirmation): void;
  /** A rule refused the confirmation (the same problem as `POST /api/bookings`). */
  refused(problem: ApiProblem, proposal: Proposal, refusal: ProposalRefusal): void;
}

/** One proposal in the panel (AGENT-3): its two writes, each its own `writeAction` (UX-2, API-5), and what the server
 * said. The card changes only from the server's answer. */
export class ProposalEntry {
  readonly proposal: WritableSignal<Proposal>;
  /** Set when a rule refused the confirmation: the card says Refused. */
  readonly refusal = signal<ProposalRefusal | null>(null);
  /** A failure that is no rule's (a 503, a 429): the card stays open, so Confirm can be pressed again. */
  readonly notice = signal<ApiProblem | null>(null);
  /** True while the confirmation is in flight. */
  readonly confirming: Signal<boolean>;
  /** True while the rejection is in flight: both buttons wait. */
  readonly dismissing: Signal<boolean>;

  private readonly confirmation: WriteAction<Confirmation>;
  private readonly rejection: WriteAction<{ proposal: Proposal }>;

  constructor(first: Proposal, api: AssistantService, private readonly outcomes: ProposalOutcomes) {
    this.proposal = signal(first);
    this.confirmation = writeAction((key) => api.confirm(first.id, key));
    this.rejection = writeAction(() => api.reject(first.id));
    this.confirming = this.confirmation.busy;
    this.dismissing = this.rejection.busy;
  }

  confirm(): void {
    if (this.confirming() || this.dismissing()) return;
    this.notice.set(null);
    this.confirmation.run().subscribe({
      next: (done) => {
        this.proposal.set(done.proposal);
        this.outcomes.confirmed(done);
      },
      error: (problem: ApiProblem) => this.failed(problem),
    });
  }

  dismiss(): void {
    if (this.confirming() || this.dismissing()) return;
    this.notice.set(null);
    this.rejection.run().subscribe({
      next: (done) => this.proposal.set(done.proposal),
      error: (problem: ApiProblem) => this.failed(problem),
    });
  }

  private failed(problem: ApiProblem): void {
    const refusal = refusalOf(problem);
    if (refusal === null) {
      this.notice.set(problem);
      return;
    }
    this.refusal.set(refusal);
    this.outcomes.refused(problem, this.proposal(), refusal);
  }
}
