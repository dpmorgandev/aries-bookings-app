import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import {
  ASK_FOR_A_CAR, ASK_FOR_A_ROOM, ASK_FOR_THAMES, ASK_HALF_EMPTY, ASK_TO_MOVE, ASK_WHAT_I_CANCELLED, CONVERSATIONS_PATH,
  DAILY_CAP_RETRY_AFTER, DESIGN_NOW, KEW_BOOKING_ID, NO_KEY_WORDS, RATE_LIMIT_RETRY_AFTER, STATUS_NO_KEY, STATUS_ON, STATUS_PATH,
  answerTurn, changeTurn, confirmationPath, confirmationUnavailable, conversation, conversationGone, conversationIds,
  dailyCapForEveryone, dailyCapForMe, driversOnlyAtConfirmation, kewConfirmed, kewProposal, kewRejected, markupTurn,
  memberOwnTurn, messagesPath, noLongerOpen, openAiDown, poolCarProposal, poolCarTurn, proposalTurn, rateLimited,
  rejectionPath, thamesProposal, thamesTakenAtConfirmation, thamesTurn, turnLimit,
} from '../../../../testing/f7-assistant';
import { isGet, isPost } from '../../../../testing/requests';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
import { App } from '../../../app';
import { appConfig } from '../../../app.config';
import { SessionStore } from '../../../core/auth/session.store';
import { UiFollowStore } from '../../../core/follow/ui-follow.store';

// The assistant panel (docs/design/screens/assistant; web-architecture C8; assistant C5–C9): AGENT-1, AGENT-2,
// AGENT-3, AGENT-4, AGENT-6, AGENT-7, AUDIT-3, with UX-2 and API-5 on its writes. The app is rendered whole, with its
// own providers and routes, because the panel lives in the shell: the header's Assistant button opens it over the
// screen, and the actions it applies move that screen. Requests are read with HttpTestingController and their
// method, path, body and headers compared exactly; every request matched is answered (F4/2). The payloads are the
// design fixture's variants in the API's shapes (testing/f7-assistant.ts). Sam Okafor (Member) or Priya Shah (Admin)
// is signed in at the design now, Mon 23/11/2026 10:00 London; the browser is en-US in New York (UX-1).
//
// Words are the signed assistant states' (docs/design/screens/assistant/*.html): "Assistant" opens the panel, the
// message box is labelled "Message", the button is "Send message" ("Sending…" while busy), a proposal card says "New
// booking" or "Move booking", "Waiting for you", "Open until 10:10", "Confirm booking" ("Confirming…") or "Confirm
// change", and "Dismiss"; after the server: "Booked", "Dismissed", "Refused". A problem's own words are the API's.
const UUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
const created = { status: 201, statusText: 'Created' };

describe('AssistantPanel', () => {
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

  // --- reaching the panel ------------------------------------------------------------------------------------------

  /** Answers every pending `GET /api/assistant/status` (the shell asks on sign-in; web-architecture C8). */
  async function answerStatus(status: object) {
    for (const r of backend.match(isGet(STATUS_PATH))) r.flush(status);
    await s.settle();
  }

  async function signInAt(url: string, who: (typeof users)[keyof typeof users] = users.sam, status: object = STATUS_ON) {
    TestBed.inject(SessionStore).set(sessionOf(who));
    await TestBed.inject(Router).navigateByUrl(url);
    await s.settle();
    await answerStatus(status);
  }

  /** The page's own header: the `header` outside the main. */
  const bar = () => [...s.host().querySelectorAll('header')].find((h) => h.closest('main') === null) ?? null;
  const opener = () => [...(bar()?.querySelectorAll('button') ?? [])].find((b) => words(b) === 'Assistant') ?? null;
  const panel = () => s.host().querySelector<HTMLElement>('aside');
  const region = (id: string) => panel()?.querySelector<HTMLElement>(`[data-region="${id}"]`) ?? null;

  async function openPanel(status: object = STATUS_ON) {
    s.mustFind(opener(), 'the Assistant button in the header').click();
    await s.settle();
    await answerStatus(status);
  }

  async function openAt(url: string, who: (typeof users)[keyof typeof users] = users.sam) {
    await signInAt(url, who);
    await openPanel();
  }

  const messageBox = () => s.control(region('composer'), 'Message') as unknown as HTMLTextAreaElement;
  const sendButton = () => s.button(region('composer'), /^(Send message|Sending…)$/);

  async function typeAndSend(text: string) {
    s.type(messageBox(), text);
    await s.settle();
    sendButton().click();
    await s.settle();
  }

  /** The one request of a kind, which must be there. */
  function one(requests: TestRequest[], what: string): TestRequest {
    expect(requests.length, what).toBe(1);
    return requests[0];
  }

  const conversationStarts = () => backend.match(isPost(CONVERSATIONS_PATH));
  const messages = (conversationId: string = conversationIds.first) => backend.match(isPost(messagesPath(conversationId)));

  /** Types and sends `text` as the first message: answers the conversation's 201 and returns the message, pending. */
  async function sendFirst(text: string, conversationId: string = conversationIds.first): Promise<TestRequest> {
    await typeAndSend(text);
    one(conversationStarts(), 'POST /api/assistant/conversations').flush(conversation(conversationId), created);
    await s.settle();
    return one(messages(conversationId), `POST ${messagesPath(conversationId)}`);
  }

  /** Sends `text` as the first message and answers it with `turn`. */
  async function ask(text: string, turn: object) {
    (await sendFirst(text)).flush(turn);
    await s.settle();
  }

  const proposalRegion = () => region('proposal');
  const confirmButton = () => s.button(proposalRegion(), /^Confirm/);
  const dismissButton = () => s.button(proposalRegion(), /^Dismiss$/);
  const confirmations = (proposalId: string = kewProposal.id) => backend.match(isPost(confirmationPath(proposalId)));
  const rejections = (proposalId: string = kewProposal.id) => backend.match(isPost(rejectionPath(proposalId)));

  /** Opens the panel on /find, asks for a room, answers with Kew's proposal and presses Confirm booking: the
   * confirmation, pending. */
  async function confirmKew(): Promise<TestRequest> {
    await openAt('/find');
    await ask(ASK_FOR_A_ROOM, proposalTurn);
    confirmButton().click();
    await s.settle();
    return one(confirmations(), 'POST …/confirmation');
  }

  async function fail(request: TestRequest, body: object, status: number, headers: Record<string, string> = {}) {
    request.flush(body, { status, statusText: 'Refused', headers });
    await s.settle();
  }

  /** AGENT-6 and the DAG acceptance: a refused assistant call leaves the rest of the app as it was. */
  async function expectTheRestOfTheAppStillWorks(at: string) {
    const router = TestBed.inject(Router);
    expect(router.url, 'the screen under the panel').toBe(at);
    expect(TestBed.inject(SessionStore).user()?.id, 'still signed in').toBe(users.sam.id);
    await router.navigateByUrl('/bookings');
    await s.settle();
    expect(s.host().querySelector('app-my-bookings'), 'My bookings still opens').not.toBeNull();
  }

  // --- status and the no-key fallback (AGENT-6) ----------------------------------------------------------------------

  it('AGENT-6 · with no key the panel says "The assistant is off because no OpenAI key is set. Everything else works." and offers no message box or Send', async () => {
    await signInAt('/find', users.sam, STATUS_NO_KEY);
    await openPanel(STATUS_NO_KEY);

    expect(words(region('composer')), 'the composer region').toContain(NO_KEY_WORDS);
    expect(region('composer')?.querySelector('textarea') ?? null, 'a message box').toBeNull();
    expect(s.buttons(panel(), /^Send message$/), 'a Send message button').toEqual([]);
    expect(region('chat-log'), 'the chat log, with no key').toBeNull();
  });

  it('AGENT-6 · with no key the panel header says Off; the screen under it and the nav are unchanged', async () => {
    await signInAt('/find', users.sam, STATUS_NO_KEY);
    await openPanel(STATUS_NO_KEY);

    expect(words(region('panel-header'))).toContain('Off');
    expect(words(region('panel-header'))).not.toContain('gpt-6-luna');
    await expectTheRestOfTheAppStillWorks('/find');
  });

  it('AGENT-6 · with a key the panel header names the model, gpt-6-luna, and the message box and Send message are there', async () => {
    await openAt('/find');

    expect(words(region('panel-header'))).toContain('gpt-6-luna');
    expect(messageBox().tagName).toBe('TEXTAREA');
    expect(sendButton().disabled, 'Send message disabled before anything is sent').toBe(false);
  });

  // --- sending (AGENT-1, UX-2) ---------------------------------------------------------------------------------------

  it('AGENT-1 · the first Send starts a conversation (POST /api/assistant/conversations, no body), then posts exactly {text} to its messages route', async () => {
    await openAt('/find');
    await typeAndSend(ASK_FOR_A_ROOM);

    const start = one(conversationStarts(), 'POST /api/assistant/conversations');
    expect(start.request.body, 'the conversation’s body').toBeNull();
    expect(messages().length, 'no message before the conversation exists').toBe(0);
    start.flush(conversation(), created);
    await s.settle();

    const message = one(messages(), `POST ${messagesPath(conversationIds.first)}`);
    expect(message.request.body).toStrictEqual({ text: ASK_FOR_A_ROOM });
    message.flush(proposalTurn);
  });

  it('AGENT-1 · a second message goes to the same conversation; no second conversation is started', async () => {
    await openAt('/find');
    await ask(ASK_FOR_A_ROOM, proposalTurn);

    await typeAndSend('Make it 3pm instead');

    expect(conversationStarts().length, 'conversations started for the second message').toBe(0);
    const second = one(messages(), 'the second message');
    expect(second.request.body).toStrictEqual({ text: 'Make it 3pm instead' });
    second.flush({ ...proposalTurn, proposals: [], uiActions: [], reply: 'Kew is free 15:00–16:00 too.' });
  });

  it('AGENT-1 · the chat log shows the person’s message under You, then the reply under Assistant, in a role="log"', async () => {
    await openAt('/find');
    await ask(ASK_FOR_A_ROOM, proposalTurn);

    const log = s.mustFind(region('chat-log'), 'the chat-log region');
    expect(log.querySelector('[role="log"]'), 'the role="log" list').not.toBeNull();
    const text = words(log);
    expect(text).toContain(`You ${ASK_FOR_A_ROOM}`);
    expect(text).toContain(`Assistant ${proposalTurn.reply}`);
    expect(text.indexOf(ASK_FOR_A_ROOM), 'the message before the reply').toBeLessThan(text.indexOf(proposalTurn.reply));
  });

  it('AGENT-1 · the reply is plain text: markup in it shows as the characters sent and makes no element', async () => {
    await openAt('/find');
    await ask('Is Kew free?', markupTurn);

    const log = s.mustFind(region('chat-log'), 'the chat-log region');
    expect(words(log)).toContain(markupTurn.reply);
    expect(log.querySelector('b'), 'a <b> made from the reply').toBeNull();
    expect(log.querySelector('img'), 'an <img> made from the reply').toBeNull();
  });

  it('UX-2 · while the message is in flight Send is disabled with aria-busy="true", the log says Thinking…, and a second click sends nothing', async () => {
    await openAt('/find');
    const pending = await sendFirst(ASK_FOR_A_ROOM);

    expect(sendButton().disabled, 'Send disabled in flight').toBe(true);
    expect(sendButton().getAttribute('aria-busy')).toBe('true');
    expect(words(sendButton())).toBe('Sending…');
    expect(words(region('chat-log'))).toContain('Thinking…');
    expect(region('chat-log')?.querySelector('[aria-busy="true"]') ?? null, 'the thinking message is aria-busy').not.toBeNull();

    sendButton().click();
    await s.settle();
    expect(conversationStarts().length, 'conversations started by the second click').toBe(0);
    expect(messages().length, 'messages sent by the second click').toBe(0);
    pending.flush(proposalTurn);
    await s.settle();
    expect(sendButton().disabled, 'Send after the answer').toBe(false);
  });

  it('AGENT-1 · a message to a conversation that has expired (404) starts a new conversation and sends the same text to it', async () => {
    await openAt('/find');
    await ask(ASK_FOR_A_ROOM, proposalTurn);
    await typeAndSend('Make it 3pm instead');
    await fail(one(messages(), 'the message to the old conversation'), conversationGone(), 404);

    one(conversationStarts(), 'a new conversation after the 404').flush(conversation(conversationIds.second), created);
    await s.settle();

    const again = one(messages(conversationIds.second), 'the message to the new conversation');
    expect(again.request.body).toStrictEqual({ text: 'Make it 3pm instead' });
    again.flush({ ...markupTurn, conversationId: conversationIds.second, reply: 'Kew is free 15:00–16:00 too.' });
  });

  it('AGENT-1 · the 409 assistant-turn-limit offers New conversation; pressed, the next message starts one', async () => {
    await openAt('/find');
    await ask(ASK_FOR_A_ROOM, proposalTurn);
    await typeAndSend('One more question');
    await fail(one(messages(), 'the 21st turn'), turnLimit(), 409);

    s.button(panel(), /^New conversation$/).click();
    await s.settle();
    await typeAndSend('Start again: a room for 4');

    one(conversationStarts(), 'the new conversation').flush(conversation(conversationIds.second), created);
    await s.settle();
    const first = one(messages(conversationIds.second), 'the first message of the new conversation');
    expect(first.request.body).toStrictEqual({ text: 'Start again: a room for 4' });
    first.flush({ ...markupTurn, conversationId: conversationIds.second, reply: 'For when?' });
  });

  // --- proposals (AGENT-3, UX-2, API-5) ------------------------------------------------------------------------------

  it('AGENT-3 · a proposal shows the server’s summary as written, New booking, Waiting for you, Open until 10:10, Confirm booking and Dismiss; nothing is sent until one is pressed', async () => {
    await openAt('/find');
    await ask(ASK_FOR_A_ROOM, proposalTurn);

    const card = s.mustFind(proposalRegion(), 'the proposal region');
    expect(words(card.querySelector('.k-proposal-card__summary')), 'the summary').toBe(kewProposal.summary);
    expect(words(card)).toContain('New booking');
    expect(words(card)).toContain('Waiting for you');
    expect(words(card), 'the expiry in London time (UX-1)').toContain('Open until 10:10');
    expect(words(confirmButton())).toBe('Confirm booking');
    expect(words(dismissButton())).toBe('Dismiss');
    expect(confirmations().length, 'confirmations before a press').toBe(0);
    expect(rejections().length, 'rejections before a press').toBe(0);
    expect(region('citations'), 'the citations region of a turn with none').toBeNull();
  });

  it('AGENT-3 · Confirm booking posts the proposal’s confirmation, no body, with a UUID Idempotency-Key (API-5)', async () => {
    const confirmation = await confirmKew();

    expect(confirmation.request.body).toBeNull();
    expect(confirmation.request.headers.get('Idempotency-Key')).toMatch(UUID);
    confirmation.flush(kewConfirmed);
  });

  it('UX-2 · while Confirm is in flight it is disabled with aria-busy="true" and Dismiss is disabled; a second Confirm and a click on Dismiss send nothing', async () => {
    const confirmation = await confirmKew();

    expect(confirmButton().disabled, 'Confirm in flight').toBe(true);
    expect(confirmButton().getAttribute('aria-busy')).toBe('true');
    expect(words(confirmButton())).toBe('Confirming…');
    expect(dismissButton().disabled, 'Dismiss while Confirm is in flight').toBe(true);

    confirmButton().click();
    dismissButton().click();
    await s.settle();
    expect(confirmations().length, 'confirmations sent by the second click').toBe(0);
    expect(rejections().length, 'rejections sent while Confirm is in flight').toBe(0);
    confirmation.flush(kewConfirmed);
  });

  it('UX-2 · the card says Booked only after the server’s 200, and then links to the booking', async () => {
    const confirmation = await confirmKew();
    expect(words(proposalRegion()), 'the card before the answer').not.toContain('Booked');

    confirmation.flush(kewConfirmed);
    await s.settle();

    expect(words(proposalRegion())).toContain('Booked');
    const links = [...(proposalRegion()?.querySelectorAll('a') ?? [])].map((a) => a.getAttribute('href'));
    expect(links).toContain(`/bookings/${KEW_BOOKING_ID}`);
    expect(s.buttons(proposalRegion(), /^Confirm/), 'Confirm after Booked').toEqual([]);
  });

  it('AGENT-4 · the confirmation’s openBooking opens the booking’s page under the panel, and the panel stays open', async () => {
    const confirmation = await confirmKew();
    confirmation.flush(kewConfirmed);
    await s.settle();

    expect(TestBed.inject(Router).url).toBe(`/bookings/${KEW_BOOKING_ID}`);
    expect(panel(), 'the panel after the page changed').not.toBeNull();
    expect(words(proposalRegion())).toContain('Booked');
  });

  it('API-5 · a Confirm retried after a 503 sends the same Idempotency-Key', async () => {
    const first = await confirmKew();
    const key = first.request.headers.get('Idempotency-Key');
    await fail(first, confirmationUnavailable(kewProposal.id), 503);

    confirmButton().click();
    await s.settle();

    const retry = one(confirmations(), 'the retried confirmation');
    expect(key).toMatch(UUID);
    expect(retry.request.headers.get('Idempotency-Key')).toBe(key);
    retry.flush(kewConfirmed);
  });

  it('AGENT-3 · Dismiss posts the proposal’s rejection, no body and no Idempotency-Key; the card then says Dismissed and offers no button', async () => {
    await openAt('/find');
    await ask(ASK_FOR_A_ROOM, proposalTurn);

    dismissButton().click();
    await s.settle();
    const rejection = one(rejections(), 'POST …/rejection');
    expect(rejection.request.body).toBeNull();
    expect(rejection.request.headers.has('Idempotency-Key')).toBe(false);
    expect(confirmations().length, 'confirmations').toBe(0);
    rejection.flush(kewRejected);
    await s.settle();

    expect(words(proposalRegion())).toContain('Dismissed');
    expect(proposalRegion()?.querySelectorAll('button').length, 'buttons on a dismissed card').toBe(0);
  });

  it('AGENT-3 · a Confirm refused with 409 AGENT-3 shows "This proposal is no longer open" and opens no booking', async () => {
    const confirmation = await confirmKew();
    await fail(confirmation, noLongerOpen(kewProposal.id), 409);

    expect(words(panel())).toContain('This proposal is no longer open');
    expect(words(proposalRegion())).not.toContain('Booked');
    expect(TestBed.inject(Router).url, 'no booking page opened').not.toMatch(/^\/bookings\//);
  });

  it('AGENT-2 · a Confirm refused with 422 CON-6 shows CON-6 and the API’s words in the panel, and the card says Refused', async () => {
    await openAt('/find');
    await ask(ASK_FOR_A_CAR, poolCarTurn);
    confirmButton().click();
    await s.settle();
    await fail(one(confirmations(poolCarProposal.id), 'POST …/confirmation'), driversOnlyAtConfirmation, 422);

    const detail = driversOnlyAtConfirmation.violations[0].detail;
    expect(words(panel())).toContain(detail);
    expect(words(panel())).toContain('CON-6');
    expect(words(proposalRegion())).toContain('Refused');
    expect(words(proposalRegion())).toContain('CON-6');
    expect(s.buttons(proposalRegion(), /^Confirm/), 'Confirm on a refused card').toEqual([]);
    expect(TestBed.inject(Router).url).toBe('/find');
  });

  it('AGENT-2 · a Confirm refused with 409 BOOK-1 shows the clash panel with the API’s words, BOOK-1 and its four alternatives, and the card says Refused', async () => {
    await openAt('/find');
    await ask(ASK_FOR_THAMES, thamesTurn);
    confirmButton().click();
    await s.settle();
    await fail(one(confirmations(thamesProposal.id), 'POST …/confirmation'), thamesTakenAtConfirmation, 409);

    const clash = s.mustFind(panel()?.querySelector('[data-comp^="clash-panel"]'), 'the clash panel');
    expect(words(clash)).toContain(thamesTakenAtConfirmation.detail);
    expect(words(clash)).toContain('BOOK-1');
    expect(clash.querySelectorAll('[data-comp^="alternative-card"]').length, 'alternatives offered').toBe(4);
    expect(words(proposalRegion())).toContain('Refused');
    expect(words(proposalRegion())).toContain('BOOK-1');
  });

  it('AGENT-7 · a change proposal shows Move booking, the server’s summary and Confirm change; Confirm change posts its confirmation', async () => {
    await openAt('/bookings');
    await ask(ASK_TO_MOVE, changeTurn);

    expect(words(proposalRegion())).toContain('Move booking');
    expect(words(proposalRegion()?.querySelector('.k-proposal-card__summary'))).toBe(changeTurn.proposals[0].summary);
    expect(words(confirmButton())).toBe('Confirm change');
    confirmButton().click();
    await s.settle();
    const confirmation = one(confirmations(changeTurn.proposals[0].id), 'POST …/confirmation of the change');
    expect(confirmation.request.headers.get('Idempotency-Key')).toMatch(UUID);
    confirmation.flush({ ...kewConfirmed, proposal: { ...changeTurn.proposals[0], status: 'Confirmed' }, uiActions: [] });
  });

  // --- the UI follows the agent (AGENT-4) ------------------------------------------------------------------------------

  it('AGENT-4 · a turn’s uiActions are applied in order: navigate /search opens Find with that search, highlightSlot sets the highlight', async () => {
    await openAt('/bookings');
    await ask(ASK_FOR_A_ROOM, proposalTurn);

    expect(s.host().querySelector('app-find'), `the find screen (at ${TestBed.inject(Router).url})`).not.toBeNull();
    expect(TestBed.inject(UiFollowStore).highlight()?.proposalId).toBe(kewProposal.id);
    expect(panel(), 'the panel after the page changed').not.toBeNull();
  });

  // --- citations (AUDIT-3, AGENT-5) ----------------------------------------------------------------------------------

  it('AUDIT-3 · a cited activity entry shows its ref and the server’s label and links to /activity?entryId=933; no proposal region', async () => {
    await openAt('/bookings');
    await ask(ASK_WHAT_I_CANCELLED, memberOwnTurn);

    const citations = s.mustFind(region('citations'), 'the citations region');
    const cited = memberOwnTurn.citations[0];
    expect(words(citations)).toContain('[A1]');
    const link = s.mustFind([...citations.querySelectorAll('a')].find((a) => words(a) === cited.label), `a link reading "${cited.label}"`);
    expect(link.getAttribute('href')).toBe('/activity?entryId=933');
    expect(proposalRegion(), 'the proposal region of a turn with none').toBeNull();
  });

  it('AGENT-5 · an admin’s utilisation answer cites its row by ref and label, and opens the utilisation page for the period', async () => {
    await openAt('/admin/utilisation', users.priya);
    await ask(ASK_HALF_EMPTY, answerTurn);

    expect(words(region('citations'))).toContain(`[U1]`);
    expect(words(region('citations'))).toContain(answerTurn.citations[0].label);
    expect(TestBed.inject(Router).parseUrl(TestBed.inject(Router).url).queryParams).toStrictEqual({ from: '2026-10-26', to: '2026-11-22', type: 'Room' });
    expect(s.host().querySelector('app-admin-utilisation'), 'the utilisation page').not.toBeNull();
  });

  it('AGENT-5 · a question a screen hands the panel opens it with the question in the message box, not yet sent', async () => {
    await signInAt('/admin/utilisation', users.priya);
    const question = 'Which rooms sat half empty from 26/10/2026 to 22/11/2026?';

    TestBed.inject(UiFollowStore).openPanel(question);
    await s.settle();
    await answerStatus(STATUS_ON);

    expect(panel(), 'the panel').not.toBeNull();
    expect(messageBox().value).toBe(question);
    expect(conversationStarts().length, 'conversations started').toBe(0);
  });

  // --- refusals of a message (AGENT-6 and the DAG's acceptance) ------------------------------------------------------

  it('AGENT-6 · a 503 from OpenAI shows the API’s words in the composer and offers Send message again; the rest of the app still works', async () => {
    await openAt('/find');
    await fail(await sendFirst(ASK_FOR_A_ROOM), openAiDown(), 503);

    expect(words(region('composer'))).toContain("The assistant couldn't reach OpenAI just now; the rest of the app works.");
    expect(s.buttons(region('composer'), /^Send message again$/).length, 'Send message again').toBe(1);
    await expectTheRestOfTheAppStillWorks('/find');
  });

  it('AGENT-6 · Send message again resends the same text to the same conversation', async () => {
    await openAt('/find');
    await fail(await sendFirst(ASK_FOR_A_ROOM), openAiDown(), 503);

    s.button(region('composer'), /^Send message again$/).click();
    await s.settle();

    expect(conversationStarts().length, 'conversations started by the retry').toBe(0);
    const retry = one(messages(), 'the resent message');
    expect(retry.request.body).toStrictEqual({ text: ASK_FOR_A_ROOM });
    retry.flush(proposalTurn);
  });

  it('AGENT-6 · the daily cap’s 429 shows "You’ve used today’s 50 assistant messages…" as the API words it; the rest of the app still works', async () => {
    await openAt('/find');
    await fail(await sendFirst(ASK_FOR_A_ROOM), dailyCapForMe(), 429, { 'Retry-After': DAILY_CAP_RETRY_AFTER });

    expect(words(panel())).toContain(dailyCapForMe().detail);
    await expectTheRestOfTheAppStillWorks('/find');
  });

  it('AGENT-6 · the cap for everyone’s 429 shows its own words; the rest of the app still works', async () => {
    await openAt('/find');
    await fail(await sendFirst(ASK_FOR_A_ROOM), dailyCapForEveryone(), 429, { 'Retry-After': DAILY_CAP_RETRY_AFTER });

    expect(words(panel())).toContain(dailyCapForEveryone().detail);
    await expectTheRestOfTheAppStillWorks('/find');
  });

  it('AGENT-6 · the per-user rate limit’s 429 shows "Too many tries, wait 30 s" from Retry-After; the rest of the app still works', async () => {
    await openAt('/find');
    await fail(await sendFirst(ASK_FOR_A_ROOM), rateLimited(), 429, { 'Retry-After': RATE_LIMIT_RETRY_AFTER });

    expect(words(panel())).toContain('Too many tries, wait 30 s');
    await expectTheRestOfTheAppStillWorks('/find');
  });
});
