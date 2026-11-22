import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { booking, bookings, ids, people } from '../../../../testing/f4-bookings';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import {
  ASK_FOR_A_CAR, ASK_FOR_A_ROOM, ASK_FOR_THAMES, ASK_TO_MOVE, CONVERSATIONS_PATH, DESIGN_NOW, SAMS_HAMPSTEAD, STATUS_ON, STATUS_PATH, changeTurn,
  confirmationPath, conversation, conversationIds, driversOnlyAtConfirmation, kewProposal, messagesPath, misunderstoodTurn, poolCarProposal, poolCarTurn, proposalTurn, thamesProposal,
  thamesTurn,
} from '../../../../testing/f7-assistant';
import { isGet, isPost } from '../../../../testing/requests';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { App } from '../../../app';
import { appConfig } from '../../../app.config';
import { SessionStore } from '../../../core/auth/session.store';

// bug3 items 2 and 3 (AGENT-4; web-architecture C8, assistant C5 and C7): the UI follows the agent.
//
// Item 2: each proposal card stays directly after the assistant reply whose turn returned it, also once later turns
// arrive (the card under the reply that made it, not a pile at the end of the log). The turns are the fixture's
// variant assistant-refused (Pool Car 2) and variant assistant-clash (Thames), each with one proposal, then variant
// misunderstood (no proposal).
//
// Item 3: the booking page open behind the panel follows a confirmed cancellation or change of that booking without a
// reload: it shows the new status or times, from the confirmation's `booking` or a fresh `GET /api/bookings/{id}`
// (either is the server's answer, UX-2; any such read is answered here with the booking as the confirmation left it).
// The booking is seed 819, Sam Okafor's Hampstead 1:1, Wed 25/11/2026 09:00–10:00 for 2. The cancel proposal is
// AssistantChangeAndCancelTests' shape (kind CancelBooking, the server's "Cancel …" summary, ProposalSummary.cs), and
// a passing change or cancel proposal's turn carries `openBooking` for the booking (assistant C7; AssistantToolbox).
// The confirmation's 200 is `{proposal, booking, uiActions: [openBooking]}` (assistant C5.4).
const created = { status: 201, statusText: 'Created' };

const hampsteadCancel = {
  id: '00000000-0000-4000-8000-800000000113',
  kind: 'CancelBooking',
  summary: 'Cancel Hampstead · 25/11/2026 09:00–10:00 · 2 people',
  resourceId: ids.hampstead,
  start: '2026-11-25T09:00:00Z',
  end: '2026-11-25T10:00:00Z',
  attendees: 2,
  bookingId: SAMS_HAMPSTEAD,
  status: 'Pending',
  expiresAt: '2026-11-23T10:10:00Z',
};
const ASK_TO_CANCEL = 'Cancel my Hampstead on Wednesday';
const cancelTurn = {
  conversationId: conversationIds.first,
  reply: "I'll cancel Hampstead, Wed 25/11/2026, 09:00–10:00, for 2. Confirm?",
  proposals: [hampsteadCancel],
  uiActions: [{ type: 'openBooking', bookingId: SAMS_HAMPSTEAD }],
  citations: [],
};

const hampstead = { id: ids.hampstead, name: 'Hampstead', type: 'Room', seats: 4, plate: null };
/** 819 as the cancellation's 200 returns it: cancelled by Sam Okafor at the design now. */
const oneToOneCancelled = booking({
  id: SAMS_HAMPSTEAD, resource: hampstead, start: '2026-11-25T09:00:00Z', end: '2026-11-25T10:00:00Z', attendees: 2, title: '1:1',
  bookedFor: people.sam, bookedBy: people.sam, createdAt: '2026-11-23T09:13:00Z',
  cancelled: { at: DESIGN_NOW, by: people.sam, reason: null },
});
/** 819 as the change's 200 returns it: moved to 14:00–15:00 the same day (variant assistant-change). */
const oneToOneMoved = booking({
  id: SAMS_HAMPSTEAD, resource: hampstead, start: '2026-11-25T14:00:00Z', end: '2026-11-25T15:00:00Z', attendees: 2, title: '1:1',
  bookedFor: people.sam, bookedBy: people.sam, createdAt: '2026-11-23T09:13:00Z',
});
/** The change turn as the API sends it for a change: openBooking only (AssistantToolbox), no navigate. */
const changeOnlyTurn = { ...changeTurn, uiActions: [{ type: 'openBooking', bookingId: SAMS_HAMPSTEAD }] };

describe('AssistantPanel · the UI follows the agent (bug3)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<App>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<App>>;

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(DESIGN_NOW));
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(App);
    s = screenOf(fixture);
    await s.settle();
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  async function answerStatus() {
    for (const r of backend.match(isGet(STATUS_PATH))) r.flush(STATUS_ON);
    await s.settle();
  }

  const bar = () => [...s.host().querySelectorAll('header')].find((h) => h.closest('main') === null) ?? null;
  const panel = () => s.host().querySelector<HTMLElement>('aside');
  const region = (id: string) => panel()?.querySelector<HTMLElement>(`[data-region="${id}"]`) ?? null;
  const messageBox = () => s.control(region('composer'), 'Message') as unknown as HTMLTextAreaElement;
  const sendButton = () => s.button(region('composer'), /^(Send message|Sending…)$/);

  /** Sam Okafor at `url`, then the panel opened with the header's Assistant button, a key set. */
  async function openAt(url: string) {
    TestBed.inject(SessionStore).set(sessionOf(users.sam));
    await TestBed.inject(Router).navigateByUrl(url);
    await s.settle();
    await answerStatus();
    s.button(bar(), /^Assistant$/).click();
    await s.settle();
    await answerStatus();
  }

  function one(requests: TestRequest[], what: string): TestRequest {
    expect(requests.length, what).toBe(1);
    return requests[0];
  }

  const messages = () => backend.match(isPost(messagesPath(conversationIds.first)));

  /** Types `text`, presses Send message and answers the message with `turn`; the first one also starts the conversation. */
  async function say(text: string, turn: object) {
    s.type(messageBox(), text);
    await s.settle();
    sendButton().click();
    await s.settle();
    for (const start of backend.match(isPost(CONVERSATIONS_PATH))) start.flush(conversation(), created);
    await s.settle();
    one(messages(), `the message "${text}"`).flush(turn);
    await s.settle();
  }

  // --- item 2: each card under the reply that made it --------------------------------------------------------------

  const messagesOf = (who: 'user' | 'assistant') =>
    [...(panel()?.querySelectorAll<HTMLElement>(`[data-comp="chat-message · pattern · ${who}"]`) ?? [])];
  const messageSaying = (who: 'user' | 'assistant', text: string) =>
    s.mustFind(messagesOf(who).find((m) => words(m).includes(text)), `the ${who} message "${text}"`);
  const cardOf = (summary: string) => s.mustFind(
    [...(panel()?.querySelectorAll<HTMLElement>('[data-comp^="proposal-card"]') ?? [])]
      .find((card) => words(card.querySelector('.k-proposal-card__summary')) === summary),
    `the proposal card "${summary}"`);

  /** Each element follows the one before it in the document, named for the failure. */
  function expectInOrder(named: readonly [string, HTMLElement][]) {
    for (let i = 1; i < named.length; i++) {
      const [beforeName, before] = named[i - 1];
      const [afterName, after] = named[i];
      const follows = (before.compareDocumentPosition(after) & Node.DOCUMENT_POSITION_FOLLOWING) !== 0;
      expect(follows, `${afterName} comes after ${beforeName}`).toBe(true);
    }
  }

  it('AGENT-4 · two turns with a proposal each: each card sits directly after the reply that made it, before the next message', async () => {
    await openAt('/find');
    await say(ASK_FOR_A_CAR, poolCarTurn);
    await say(ASK_FOR_THAMES, thamesTurn);

    expectInOrder([
      ['the first message', messageSaying('user', ASK_FOR_A_CAR)],
      ['the first reply', messageSaying('assistant', poolCarTurn.reply)],
      ['the Pool Car 2 card', cardOf(poolCarProposal.summary)],
      ['the second message', messageSaying('user', ASK_FOR_THAMES)],
      ['the second reply', messageSaying('assistant', thamesTurn.reply)],
      ['the Thames card', cardOf(thamesProposal.summary)],
    ]);
  });

  it('AGENT-4 · a later turn with no proposal leaves both cards under their own replies; the new message and reply follow the second card', async () => {
    await openAt('/find');
    await say(ASK_FOR_A_CAR, poolCarTurn);
    await say(ASK_FOR_THAMES, thamesTurn);
    await say('And the usual for Friday?', misunderstoodTurn);

    expectInOrder([
      ['the first reply', messageSaying('assistant', poolCarTurn.reply)],
      ['the Pool Car 2 card', cardOf(poolCarProposal.summary)],
      ['the second message', messageSaying('user', ASK_FOR_THAMES)],
      ['the second reply', messageSaying('assistant', thamesTurn.reply)],
      ['the Thames card', cardOf(thamesProposal.summary)],
      ['the third message', messageSaying('user', 'And the usual for Friday?')],
      ['the third reply', messageSaying('assistant', misunderstoodTurn.reply)],
    ]);
  });

  it('AGENT-4 · each card under its own reply still confirms its own proposal: Confirm on the first card posts Pool Car 2’s confirmation', async () => {
    await openAt('/find');
    await say(ASK_FOR_A_CAR, poolCarTurn);
    await say(ASK_FOR_THAMES, thamesTurn);

    const first = cardOf(poolCarProposal.summary);
    expect((messageSaying('assistant', poolCarTurn.reply).compareDocumentPosition(first) & Node.DOCUMENT_POSITION_FOLLOWING) !== 0,
      'the Pool Car 2 card after the first reply').toBe(true);
    expect((first.compareDocumentPosition(messageSaying('user', ASK_FOR_THAMES)) & Node.DOCUMENT_POSITION_FOLLOWING) !== 0,
      'the Pool Car 2 card before the second message').toBe(true);
    s.button(first, /^Confirm/).click();
    await s.settle();

    expect(backend.match(isPost(confirmationPath(thamesProposal.id))).length, 'Thames confirmations').toBe(0);
    one(backend.match(isPost(confirmationPath(poolCarProposal.id))), 'the Pool Car 2 confirmation')
      .flush(driversOnlyAtConfirmation, { status: 422, statusText: 'Unprocessable Entity' });
  });

  // David's ruling, 2026-11-22: "Cards under replies; signed states unchanged (Recommended)". Each card sits directly
  // after the reply that made it, inside the chat log, and keeps its `data-region="proposal"` wrapper; every signed
  // state has one proposal and keeps its parity. Here the signed proposal state's data: Sam on /find asks variant
  // proposal's message and the turn proposes Kew.
  it('AGENT-4 · in the signed proposal state’s data, exactly one [data-region="proposal"] exists, inside the chat log, directly after its reply', async () => {
    await openAt('/find');
    await say(ASK_FOR_A_ROOM, proposalTurn);

    const wrappers = [...(panel()?.querySelectorAll<HTMLElement>('[data-region="proposal"]') ?? [])];
    expect(wrappers.length, '[data-region="proposal"] elements in the panel').toBe(1);
    const wrapper = wrappers[0];
    const log = s.mustFind(region('chat-log'), 'the chat-log region');
    expect(log.contains(wrapper), 'the proposal region is inside the chat-log region').toBe(true);
    expect(words(wrapper.querySelector('.k-proposal-card__summary')), 'the card in the proposal region').toBe(kewProposal.summary);
    const reply = messageSaying('assistant', proposalTurn.reply);
    expect((reply.compareDocumentPosition(wrapper) & Node.DOCUMENT_POSITION_FOLLOWING) !== 0, 'the proposal region after its reply').toBe(true);
    const between = [...log.querySelectorAll<HTMLElement>('[data-comp^="chat-message"]')]
      .filter((m) => (reply.compareDocumentPosition(m) & Node.DOCUMENT_POSITION_FOLLOWING) !== 0
        && (m.compareDocumentPosition(wrapper) & Node.DOCUMENT_POSITION_FOLLOWING) !== 0);
    expect(between.map((m) => words(m)), 'chat messages between the reply and its proposal').toStrictEqual([]);
  });

  // --- item 3: the booking page behind the panel ------------------------------------------------------------------

  const page = () => s.host().querySelector<HTMLElement>('main app-booking');
  const pageCard = () => s.mustFind(page()?.querySelector<HTMLElement>('[data-region="booking-detail"] [data-comp^="booking-card"]'), 'the booking card on the page');
  const bookingReads = () => backend.match(isGet(`/api/bookings/${SAMS_HAMPSTEAD}`));

  /** Sam's 819 open on its page (the read answered), with the panel open over it. */
  async function onHisBookingPage() {
    await openAt(`/bookings/${SAMS_HAMPSTEAD}`);
    for (const read of bookingReads()) read.flush(bookings.oneToOne);
    await s.settle();
    expect(words(pageCard().querySelector('.k-status-tag')), 'the page before the confirmation').toBe('Confirmed');
  }

  /** Answers the confirmation with `done`, then any read of 819 the page sends with `after`. */
  async function confirmWith(proposalId: string, done: object, after: object) {
    s.button(panel(), /^Confirm/).click();
    await s.settle();
    one(backend.match(isPost(confirmationPath(proposalId))), 'the confirmation').flush(done);
    await s.settle();
    for (let round = 0; round < 3; round++) {
      const reads = bookingReads();
      for (const read of reads) read.flush(after);
      await s.settle();
      if (reads.length === 0) break;
    }
  }

  it('AGENT-4 · Confirm cancellation in the panel: the booking page open behind it shows Cancelled, with no reload', async () => {
    await onHisBookingPage();
    await say(ASK_TO_CANCEL, cancelTurn);

    await confirmWith(hampsteadCancel.id, {
      proposal: { ...hampsteadCancel, status: 'Confirmed' },
      booking: oneToOneCancelled,
      uiActions: [{ type: 'openBooking', bookingId: SAMS_HAMPSTEAD }],
    }, oneToOneCancelled);

    expect(TestBed.inject(Router).url, 'still the booking’s page').toBe(`/bookings/${SAMS_HAMPSTEAD}`);
    expect(words(pageCard().querySelector('.k-status-tag')), 'the status on the page after the cancellation').toBe('Cancelled');
    expect(pageCard().getAttribute('data-comp')).toBe('booking-card · pattern · cancelled');
    expect(words(page()?.querySelector('[data-region="cancel"]')), 'the page’s cancel region').toContain('Nothing left to cancel.');
  });

  it('AGENT-4 · Confirm change in the panel: the booking page open behind it shows the new time, 14:00–15:00, with no reload', async () => {
    await onHisBookingPage();
    await say(ASK_TO_MOVE, changeOnlyTurn);

    const change = changeTurn.proposals[0];
    await confirmWith(change.id, {
      proposal: { ...change, status: 'Confirmed' },
      booking: oneToOneMoved,
      uiActions: [{ type: 'openBooking', bookingId: SAMS_HAMPSTEAD }],
    }, oneToOneMoved);

    expect(TestBed.inject(Router).url, 'still the booking’s page').toBe(`/bookings/${SAMS_HAMPSTEAD}`);
    expect(words(pageCard().querySelector('.k-booking-card__time')), 'the time on the page after the change').toBe('14:00–15:00');
    expect(words(pageCard().querySelector('.k-booking-card__date'))).toBe('Wed 25/11/2026');
    expect(words(pageCard().querySelector('.k-status-tag'))).toBe('Confirmed');
  });
});
