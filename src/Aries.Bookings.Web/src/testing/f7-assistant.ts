// F7 web test data: the assistant's routes and payloads (assistant C6, C7, C8, C9) with the values of the design
// fixture's variants (docs/design/fixture/variants/{proposal,assistant-*,misunderstood,no-key}.json) and seed.json's
// rows, in the shapes the red API tests read (tests/Aries.Bookings.Api.Tests/Assistant/AssistantApi.cs). Test data
// only: no app code imports this.
//
// Problem words: api-contract C2.8 has no assistant row yet, so these bodies are not in pinned-problems.ts (which takes
// a row only after C2.8 has it). Their words are the contract's own: assistant C8.2 and C8.3 (503 AGENT-6), C9 (the
// daily caps), C5.4 (409 AGENT-3), as the red API tests pin them. A title or detail no contract pins is left out of
// the body rather than made up; the tests never read one. The two booking refusals at confirmation are C2.8 rows
// (PINNED_PROBLEMS), with the confirmation route as their instance (assistant C5.4: "the same problem details").

import { booking, ids, people, resources } from './f4-bookings';
import { PINNED_PROBLEMS } from './pinned-problems';

export const STATUS_PATH = '/api/assistant/status';
export const CONVERSATIONS_PATH = '/api/assistant/conversations';
export const messagesPath = (conversationId: string) => `${CONVERSATIONS_PATH}/${conversationId}/messages`;
export const confirmationPath = (proposalId: string) => `/api/assistant/proposals/${proposalId}/confirmation`;
export const rejectionPath = (proposalId: string) => `/api/assistant/proposals/${proposalId}/rejection`;

/** assistant C8: with a key, and without (variant no-key). */
export const STATUS_ON = { enabled: true, model: 'gpt-6-luna', reason: null };
export const STATUS_NO_KEY = { enabled: false, model: 'gpt-6-luna', reason: 'NoKey' };

/** assistant C8.2 and the signed no-key state's line, word for word. */
export const NO_KEY_WORDS = 'The assistant is off because no OpenAI key is set. Everything else works.';

/** The design now (Mon 23/11/2026 10:00 London): conversations live 30 minutes (C9), proposals 10 (C5.1). */
export const DESIGN_NOW = '2026-11-23T10:00:00Z';

export const conversationIds = {
  first: '00000000-0000-4000-8000-800000000101',
  second: '00000000-0000-4000-8000-800000000112',
} as const;

/** `POST /api/assistant/conversations` → 201. */
export const conversation = (id: string = conversationIds.first) => ({ id, expiresAt: '2026-11-23T10:30:00Z' });

// --- turns (assistant C6 `AssistantTurn`) ---------------------------------------------------------------------------

/** variant proposal: Sam's ask and the Kew proposal the search found (Thames is taken then, seed 817). */
export const ASK_FOR_A_ROOM = 'Book a room for 6 tomorrow 2–3pm with a screen';

export const kewProposal = {
  id: '00000000-0000-4000-8000-800000000102',
  kind: 'CreateBooking',
  summary: 'Kew · 24/11/2026 14:00–15:00 · 6 people',
  resourceId: ids.kew,
  start: '2026-11-24T14:00:00Z',
  end: '2026-11-24T15:00:00Z',
  attendees: 6,
  bookingId: null,
  status: 'Pending',
  expiresAt: '2026-11-23T10:10:00Z',
};

/** assistant C7: search_availability's navigate, then the passing proposal's highlightSlot, in the order the tools ran
 * (as AssistantBookingScenarioTests reads them). */
export const searchAction = {
  type: 'navigate', route: '/search',
  query: { type: 'Room', start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', attendees: 6, features: ['Screen'] },
};
export const kewHighlight = {
  type: 'highlightSlot', resourceId: ids.kew, start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', proposalId: kewProposal.id,
};

export const proposalTurn = {
  conversationId: conversationIds.first,
  reply: 'Thames is taken then. Kew is free 14:00–15:00 tomorrow and has a screen. Shall I book it?',
  proposals: [kewProposal],
  uiActions: [searchAction, kewHighlight],
  citations: [],
};

/** A reply that holds markup: it must show as the text it is (C10.4, never innerHTML). */
export const markupTurn = {
  conversationId: conversationIds.first,
  reply: 'Kew is <b>free</b> <img src="x" alt="x"> at 14:00.',
  proposals: [], uiActions: [], citations: [],
};

/** variant misunderstood. */
export const misunderstoodTurn = {
  conversationId: conversationIds.first,
  reply: 'I’m not sure what “the usual” means. Which room or car, which day, and what time?',
  proposals: [], uiActions: [], citations: [],
};

/** variant assistant-change (AGENT-7): Sam's Hampstead 1:1 (seed 819) moved to 14:00–15:00. A passing change
 * proposal's actions are its highlightSlot and openBooking (assistant C7; AssistantUiActionsTests). */
export const ASK_TO_MOVE = 'Move my Hampstead on Wednesday to 2pm';
export const SAMS_HAMPSTEAD = '00000000-0000-4000-8000-400000000819';
export const hampsteadChange = {
  id: '00000000-0000-4000-8000-800000000111',
  kind: 'ChangeBooking',
  summary: 'Hampstead · 25/11/2026 09:00–10:00 → 14:00–15:00 · 2 people',
  resourceId: ids.hampstead,
  start: '2026-11-25T14:00:00Z',
  end: '2026-11-25T15:00:00Z',
  attendees: 2,
  bookingId: SAMS_HAMPSTEAD,
  status: 'Pending',
  expiresAt: '2026-11-23T10:10:00Z',
};
export const changeTurn = {
  conversationId: conversationIds.first,
  reply: "I'll move Hampstead, Wed 25/11/2026, from 09:00–10:00 to 14:00–15:00, for 2. Confirm?",
  proposals: [hampsteadChange],
  uiActions: [
    { type: 'highlightSlot', resourceId: ids.hampstead, start: '2026-11-25T14:00:00Z', end: '2026-11-25T15:00:00Z', proposalId: hampsteadChange.id },
    { type: 'openBooking', bookingId: SAMS_HAMPSTEAD },
  ],
  citations: [],
};

/** variant assistant-refused: Pool Car 2 for 2, 09:00–13:00 tomorrow. */
export const ASK_FOR_A_CAR = 'Book Pool Car 2 tomorrow 9 to 1 for me and one other';
export const poolCarProposal = {
  id: '00000000-0000-4000-8000-800000000106',
  kind: 'CreateBooking',
  summary: 'Pool Car 2 · 24/11/2026 09:00–13:00 · 2 people',
  resourceId: '00000000-0000-4000-8000-200000000008',
  start: '2026-11-24T09:00:00Z',
  end: '2026-11-24T13:00:00Z',
  attendees: 2,
  bookingId: null,
  status: 'Pending',
  expiresAt: '2026-11-23T10:10:00Z',
};
export const poolCarTurn = {
  conversationId: conversationIds.first,
  reply: "I'll book Pool Car 2, 24/11/2026, 09:00–13:00, for 2. Confirm?",
  proposals: [poolCarProposal],
  uiActions: [],
  citations: [],
};

/** variant assistant-clash: Thames by name, taken (seed 817) between the proposal and Confirm. */
export const ASK_FOR_THAMES = 'Book Thames tomorrow 2–3pm for 6 with a screen';
export const thamesProposal = {
  id: '00000000-0000-4000-8000-800000000109',
  kind: 'CreateBooking',
  summary: 'Thames · 24/11/2026 14:00–15:00 · 6 people',
  resourceId: ids.thames,
  start: '2026-11-24T14:00:00Z',
  end: '2026-11-24T15:00:00Z',
  attendees: 6,
  bookingId: null,
  status: 'Pending',
  expiresAt: '2026-11-23T10:10:00Z',
};
export const thamesTurn = {
  conversationId: conversationIds.first,
  reply: "I'll book Thames, 24/11/2026, 14:00–15:00, for 6. Confirm?",
  proposals: [thamesProposal],
  uiActions: [{ type: 'highlightSlot', resourceId: ids.thames, start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', proposalId: thamesProposal.id }],
  citations: [],
};

/** variant assistant-member-own (AUDIT-3): Sam's own cancellation, seed activity entry 933, and search_activity's
 * navigate with the filters it used (dates as the tool's `fromDate`/`toDate`, AssistantUiActionsTests). */
export const ASK_WHAT_I_CANCELLED = 'What did I cancel last week?';
export const memberOwnTurn = {
  conversationId: conversationIds.first,
  reply: "You cancelled 1 booking last week: Focus Pod 1, 18/11/2026 09:15–11:15 — 'Meeting moved online' [A1].",
  proposals: [],
  uiActions: [{
    type: 'navigate', route: '/activity',
    query: { userId: null, entityType: null, entityId: null, action: 'booking.cancelled', channel: null, from: '2026-11-16', to: '2026-11-22' },
  }],
  citations: [{ ref: 'A1', kind: 'ActivityEntry', id: 933, label: "Sam Okafor cancelled Focus Pod 1, 18/11/2026 09:15–11:15 — 'Meeting moved online'" }],
};

/** variant assistant-answer (AGENT-5): Priya's question on the utilisation figures, cited as U1 (Board Room), and the
 * utilisation tools' navigate for the period (office dates, AssistantUiActionsTests). */
export const ASK_HALF_EMPTY = 'Which rooms sit half empty?';
export const answerTurn = {
  conversationId: conversationIds.first,
  reply: 'Board Room [U1] was booked 56% of its open hours but used 27% of its seats, 26/10/2026–22/11/2026.',
  proposals: [],
  uiActions: [{ type: 'navigate', route: '/utilisation', query: { from: '2026-10-26', to: '2026-11-22', type: 'Room' } }],
  citations: [{ ref: 'U1', kind: 'UtilisationRow', id: ids.boardRoom, label: 'Board Room: 122.5 of 220 h booked, 27% of seats used' }],
};

// --- confirmation and rejection (assistant C5.4, C5.5) --------------------------------------------------------------

/** variant assistant-confirmed: the booking the Kew proposal makes (a design id outside the seed range). */
export const KEW_BOOKING_ID = '00000000-0000-4000-8000-400000000901';
export const kewBooking = booking({
  id: KEW_BOOKING_ID, resource: resources.kew, start: '2026-11-24T14:00:00Z', end: '2026-11-24T15:00:00Z', attendees: 6,
  title: 'Booked by the assistant', bookedFor: people.sam, bookedBy: people.sam, createdAt: DESIGN_NOW,
});
export const kewConfirmed = {
  proposal: { ...kewProposal, status: 'Confirmed', bookingId: KEW_BOOKING_ID },
  booking: kewBooking,
  uiActions: [{ type: 'openBooking', bookingId: KEW_BOOKING_ID }],
};
export const kewRejected = { proposal: { ...kewProposal, status: 'Rejected' } };

// --- problems -------------------------------------------------------------------------------------------------------

const TRACE = '00-design-fixture';

/** assistant C8.3: OpenAI failed (timeout, 401, 429, 5xx); the API's words (AssistantApi.OpenAiUnreachableDetail). The
 * title is variant assistant-error's. */
export const openAiDown = (conversationId: string = conversationIds.first) => ({
  type: '/problems/assistant-unavailable', title: 'Assistant unavailable', status: 503,
  detail: "The assistant couldn't reach OpenAI just now; the rest of the app works.",
  instance: messagesPath(conversationId), ruleId: 'AGENT-6', traceId: TRACE,
});

/** assistant C9: the per-user daily cap at its default of 50, and the cap for everyone. No ruleId (spend
 * protection). `Retry-After` is the seconds to London midnight: 14 h from the design now. */
export const DAILY_CAP_RETRY_AFTER = '50400';
export const dailyCapForMe = (conversationId: string = conversationIds.first) => ({
  type: '/problems/assistant-daily-cap', status: 429,
  detail: "You've used today's 50 assistant messages. It resets at midnight; the rest of the app works.",
  instance: messagesPath(conversationId), traceId: TRACE,
});
export const dailyCapForEveryone = (conversationId: string = conversationIds.first) => ({
  type: '/problems/assistant-daily-cap', status: 429,
  detail: "The assistant has reached today's limit for everyone. It resets at midnight; the rest of the app works.",
  instance: messagesPath(conversationId), traceId: TRACE,
});

/** assistant C9: 20 messages per user in 10 minutes, then the built-in limiter's 429 with `Retry-After`. */
export const RATE_LIMIT_RETRY_AFTER = '30';
export const rateLimited = (conversationId: string = conversationIds.first) => ({
  type: '/problems/rate-limited', title: 'Too many requests', status: 429, instance: messagesPath(conversationId), traceId: TRACE,
});

/** assistant C9: the 21st user turn in one conversation. */
export const turnLimit = (conversationId: string = conversationIds.first) => ({
  type: '/problems/assistant-turn-limit', status: 409, instance: messagesPath(conversationId), traceId: TRACE,
});

/** assistant C9: a conversation idle for 30 minutes is gone (404; the red API tests read the status only). */
export const conversationGone = (conversationId: string = conversationIds.first) => ({
  title: 'Not found', status: 404, instance: messagesPath(conversationId), traceId: TRACE,
});

/** assistant C5.4: confirmed, rejected, failed or expired already. */
export const noLongerOpen = (proposalId: string) => ({
  type: '/problems/agent-3', status: 409, detail: 'This proposal is no longer open', instance: confirmationPath(proposalId),
  ruleId: 'AGENT-3', traceId: TRACE,
});

/** assistant C5.4: the confirmation's rule failure is `POST /api/bookings`'s own problem (C2.8 rows). */
export const driversOnlyAtConfirmation = { ...PINNED_PROBLEMS.driversOnly, instance: confirmationPath(poolCarProposal.id) };
export const thamesTakenAtConfirmation = { ...PINNED_PROBLEMS.bookingClash, instance: confirmationPath(thamesProposal.id) };

/** A 503 at confirmation: the write may have happened, so a retry is the same action (web-architecture C5a). */
export const confirmationUnavailable = (proposalId: string) => ({
  type: '/problems/server-error', title: 'Service unavailable', status: 503, instance: confirmationPath(proposalId), traceId: TRACE,
});
