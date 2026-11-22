import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Proposal } from '../../../core/api/assistant.service';
import { UiFollowStore } from '../../../core/follow/ui-follow.store';
import type { Alternative } from '../../../core/problem/problem';
import { formatTime, formatWeekdayDate } from '../../../core/time/london-time';
import { AlternativeCard, ProposalCard } from '../../../kit';
import { AssistantChat, LogItem } from '../assistant-chat';
import { noticeOf } from '../message-notice';

/** assistant C6: a message is 1 to 1,000 characters. */
const MAX_MESSAGE = 1000;
const MESSAGE_SHAPE = 'Enter a message of 1 to 1,000 characters';
const NO_ANSWER_WORDS = 'The server didn’t answer. Try again; if it fails again, quote the trace ID.';
const NO_KEY_WORDS = 'The assistant is off because no OpenAI key is set. Everything else works.';

const IME_KEY_CODE = 229;

type ClashItem = Extract<LogItem, { kind: 'clash' }>;

/** The row a clash names as asked for: the resource, the taken slot and the people against its seats. */
interface AskedFor {
  name: string;
  day: string;
  time: string;
  people: number;
  seats: number | null;
}

/** The assistant panel (docs/design/screens/assistant; web-architecture C8; AGENT-1, 3, 4, 6, AUDIT-3), the shell's
 * right-side drawer. It draws the conversation `AssistantChat` keeps and sends what is typed; every rule, summary and
 * refusal in it is the server's (AGENT-2). The reply is plain text, never markup (AGENT-1). */
@Component({
  // The panel is the shell's `aside` and a direct child of it, which the kit's layout (`.k-app-shell > .k-assistant-panel`)
  // needs; eslint.config.js allows only `app` elements for components.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'aside[app-assistant-panel]',
  imports: [AlternativeCard, NgTemplateOutlet, ProposalCard, ReactiveFormsModule, RouterLink],
  templateUrl: './assistant-panel.html',
  host: {
    class: 'k-assistant-panel',
    '[attr.aria-labelledby]': 'titleId()',
    '[attr.data-comp]': 'dataComp()',
  },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AssistantPanel {
  private readonly follow = inject(UiFollowStore);
  private readonly router = inject(Router);
  protected readonly chat = inject(AssistantChat);

  protected readonly noKeyWords = NO_KEY_WORDS;
  protected readonly noAnswerWords = NO_ANSWER_WORDS;
  protected readonly message = new FormControl('', { nonNullable: true });
  protected readonly messageError = signal<string | null>(null);

  protected readonly isOff = computed(() => this.chat.status()?.enabled === false);
  protected readonly titleId = computed(() => (this.isOff() ? 'ap-off-title' : 'ap-side-title'));
  protected readonly dataComp = computed(() => (this.isOff() ? 'assistant-panel · layout · off' : 'assistant-panel · layout · side (1440)'));
  protected readonly notice = computed(() => {
    const refused = this.chat.refusedMessage();
    return refused ? noticeOf(refused) : null;
  });

  constructor() {
    effect(() => {
      const draft = this.follow.draft();
      if (draft !== null) untracked(() => this.message.setValue(draft));
    });
  }

  protected close(): void {
    this.follow.closePanel();
  }

  protected submit(event: Event): void {
    event.preventDefault();
    const text = this.message.value.trim();
    const fits = text !== '' && text.length <= MAX_MESSAGE;
    this.messageError.set(fits ? null : MESSAGE_SHAPE);
    if (!fits || this.chat.sending()) return;
    this.message.reset('');
    this.chat.send(text);
  }

  /** AGENT-1: Enter sends, Shift+Enter adds a line. A key that belongs to an input method's composition is left alone;
   * Safari reports the Enter that ends one as keyCode 229. */
  protected typeKey(event: KeyboardEvent): void {
    if (event.key !== 'Enter' || event.shiftKey || event.isComposing || event.keyCode === IME_KEY_CODE) return;
    this.submit(event);
  }

  protected tryAgain(): void {
    this.chat.resend();
  }

  protected startNew(): void {
    this.chat.newConversation();
  }

  protected hrefOf(proposal: Proposal): string | null {
    return proposal.bookingId === null ? null : `/bookings/${proposal.bookingId}`;
  }

  protected open(proposal: Proposal): void {
    if (proposal.bookingId !== null) this.follow.apply([{ type: 'openBooking', bookingId: proposal.bookingId }]);
  }

  /** BOOK-9 beside the clash: the alternative opens the booking form with its slot and the people asked for, to be
   * confirmed there; the panel itself writes nothing (AGENT-3). */
  protected chooseAlternative(alternative: Alternative, attendees: number): void {
    const { resourceId, start, end } = alternative;
    void this.router.navigate(['/book'], { queryParams: { resourceId, start, end, attendees } });
  }

  protected askedFor(item: ClashItem): AskedFor {
    const { problem, proposal } = item;
    const resource = this.chat.resourceOf(proposal);
    const slot = problem.conflict ?? { start: proposal.start ?? '', end: proposal.end ?? '' };
    return {
      name: resource?.name ?? '',
      day: formatWeekdayDate(slot.start),
      time: `${formatTime(slot.start)}–${formatTime(slot.end)}`,
      people: proposal.attendees ?? 0,
      seats: resource?.seats ?? null,
    };
  }

  /** One box per person, then one per seat left over (drawn only; the figures say it). */
  protected boxes(count: number): number[] {
    return Array.from({ length: Math.max(0, count) }, (_, n) => n);
  }

  protected alternativeKey(alternative: Alternative): string {
    return `${alternative.resourceId}|${alternative.start}|${alternative.end}`;
  }
}
