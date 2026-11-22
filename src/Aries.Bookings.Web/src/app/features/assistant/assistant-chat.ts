import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, map, of, switchMap, tap, throwError } from 'rxjs';
import { AssistantService, AssistantStatus, AssistantTurn, Confirmation, Proposal } from '../../core/api/assistant.service';
import { ResourcesService } from '../../core/api/resources.service';
import { UiFollowStore } from '../../core/follow/ui-follow.store';
import type { ApiProblem } from '../../core/problem/problem';
import { isBookingClash } from '../../core/problem/problem-issues';
import { WriteAction, writeAction } from '../../core/write/write-action';
import type { ProposalRefusal, ResourceSummary } from '../../kit';
import { CitationLink, citationLink } from './citation-link';
import { ProposalEntry, ProposalOutcomes } from './proposal-entry';
import { refusedWords } from './proposal-refusal';

// web-architecture C8, assistant C5–C9: the conversation the shell's panel shows. It lives for the signed-in user, not
// for the panel being open, so closing the panel loses nothing; sign-out forgets it. The panel only draws it.

/** One line of the chat log. A refusal and a clash come from a confirmation the server refused (AGENT-2). */
export type LogItem =
  | { kind: 'user'; text: string }
  | { kind: 'assistant'; text: string; proposals: readonly ProposalEntry[] }
  | { kind: 'refused'; text: string; ruleIds: readonly string[] }
  | { kind: 'clash'; problem: ApiProblem; proposal: Proposal };

const NOT_FOUND = 404;

@Injectable({ providedIn: 'root' })
export class AssistantChat implements ProposalOutcomes {
  private readonly api = inject(AssistantService);
  private readonly follow = inject(UiFollowStore);
  private readonly resources = inject(ResourcesService);

  /** `GET /api/assistant/status`, once after sign-in (AGENT-6); null until it answers. */
  readonly status = signal<AssistantStatus | null>(null);
  readonly statusProblem = signal<ApiProblem | null>(null);
  readonly log = signal<readonly LogItem[]>([]);
  /** The proposals the log already shows a card for: a proposal the server repeats gets none. */
  private readonly shownProposals = new Set<string>();
  readonly citations = signal<readonly CitationLink[]>([]);
  /** The last message the server refused. */
  readonly refusedMessage = signal<ApiProblem | null>(null);
  readonly resourcesProblem = signal<ApiProblem | null>(null);
  private readonly known = signal<ReadonlyMap<string, ResourceSummary>>(new Map());
  private readonly attempt = signal<WriteAction<AssistantTurn> | null>(null);

  /** True while a message is in flight (UX-2). */
  readonly sending = computed(() => this.attempt()?.busy() ?? false);

  private owner: string | null = null;
  private conversationId: string | null = null;
  private lastText = '';

  /** The shell calls this once the user is signed in: the status is asked once per user (AGENT-6). */
  begin(userId: string): void {
    if (this.owner === userId) return;
    this.forget();
    this.owner = userId;
    this.api.status().subscribe({
      next: (status) => this.status.set(status),
      error: (problem: ApiProblem) => this.statusProblem.set(problem),
    });
  }

  /** Sign-out: nothing of the conversation outlives the session. */
  forget(): void {
    this.owner = null;
    this.status.set(null);
    this.statusProblem.set(null);
    this.newConversation();
  }

  /** The panel's "New conversation": the next message starts one on the server. */
  newConversation(): void {
    this.conversationId = null;
    this.lastText = '';
    this.log.set([]);
    this.shownProposals.clear();
    this.citations.set([]);
    this.refusedMessage.set(null);
    this.attempt.set(null);
  }

  /** Sends `text` as the next message of the conversation, starting it first when there is none (AGENT-1). */
  send(text: string): void {
    if (this.sending()) return;
    this.append({ kind: 'user', text });
    this.lastText = text;
    this.deliver(text);
  }

  /** Sends the last message again, to the same conversation, after a refusal. */
  resend(): void {
    if (this.sending() || this.lastText === '') return;
    this.deliver(this.lastText);
  }

  resourceOf(proposal: Proposal): ResourceSummary | null {
    return proposal.resourceId === null ? null : (this.known().get(proposal.resourceId) ?? null);
  }

  confirmed(done: Confirmation): void {
    this.follow.bookingConfirmed(done.booking);
    this.follow.apply(done.uiActions);
  }

  refused(problem: ApiProblem, proposal: Proposal, refusal: ProposalRefusal): void {
    if (isBookingClash(problem)) this.append({ kind: 'clash', problem, proposal });
    else this.append({ kind: 'refused', text: refusedWords(problem), ruleIds: refusal.ruleIds });
  }

  private deliver(text: string): void {
    const attempt = writeAction(() => this.turnFor(text));
    this.attempt.set(attempt);
    this.refusedMessage.set(null);
    attempt.run().subscribe({
      next: (turn) => this.receive(turn),
      error: (problem: ApiProblem) => this.refusedMessage.set(problem),
    });
  }

  /** The message to the conversation; a conversation the server has forgotten (404) is replaced and the same text sent. */
  private turnFor(text: string): Observable<AssistantTurn> {
    return this.conversation().pipe(
      switchMap((id) => this.api.send(id, text)),
      catchError((problem: ApiProblem) => (problem.status === NOT_FOUND ? this.inNewConversation(text) : throwError(() => problem))),
    );
  }

  private inNewConversation(text: string): Observable<AssistantTurn> {
    this.conversationId = null;
    return this.conversation().pipe(switchMap((id) => this.api.send(id, text)));
  }

  private conversation(): Observable<string> {
    if (this.conversationId !== null) return of(this.conversationId);
    return this.api.startConversation().pipe(
      map((started) => started.id),
      tap((id) => (this.conversationId = id)),
    );
  }

  private receive(turn: AssistantTurn): void {
    this.append({ kind: 'assistant', text: turn.reply, proposals: this.addProposals(turn.proposals) });
    this.citations.set(turn.citations.map((citation) => citationLink(citation, turn.uiActions)));
    this.follow.apply(turn.uiActions);
  }

  /** The cards of the proposals this turn brought, which the log keeps under its reply (AGENT-4). */
  private addProposals(arrived: readonly Proposal[]): readonly ProposalEntry[] {
    const fresh = arrived.filter((proposal) => !this.shownProposals.has(proposal.id));
    if (fresh.length === 0) return [];
    const added = fresh.map((proposal) => new ProposalEntry(proposal, this.api, this));
    for (const proposal of fresh) this.shownProposals.add(proposal.id);
    this.readResources();
    return added;
  }

  /** The proposal's resource name and seats are reference data (UX-3): the session cache has them. */
  private readResources(): void {
    this.resourcesProblem.set(null);
    this.resources.list().subscribe({
      next: (page) => this.known.set(new Map(page.items.map((resource) => [resource.id, resource]))),
      error: (problem: ApiProblem) => this.resourcesProblem.set(problem),
    });
  }

  private append(item: LogItem): void {
    this.log.update((items) => [...items, item]);
  }
}
