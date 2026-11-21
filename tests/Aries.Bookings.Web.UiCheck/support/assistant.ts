import { Locator, Page, Route, expect } from '@playwright/test';
import { hold } from './app';
import { apiBooking, resource, screenJson, user, variant } from './fixture';
import { driversOnly } from './pinned-problems';

// F7, the assistant panel (docs/design/screens/assistant; assistant C6–C9; web-architecture C8). The app under test has
// no OpenAI key (e2e C1), so a real call gives the no-key state (AGENT-6) and nothing else. Every other state is
// reached the way e2e C2 allows for a scripted model: the assistant's own routes are answered in the browser with the
// API's real response shapes (assistant C6, C9; the red API tests in tests/Aries.Bookings.Api.Tests/Assistant), filled
// with the design fixture's variants (docs/design/fixture/variants/{proposal,assistant-*,misunderstood}.json). Every
// other route reaches the real API and the seeded database. Where a variant's value is not the API's shape (a
// `navigate` query in instants where the tools send office dates; a confirmation's partial proposal; display fields
// on a problem), the API's shape is used and the variant's values kept.

export const STATUS = '/api/assistant/status';
export const CONVERSATIONS = '/api/assistant/conversations';
export const messagesPath = (conversationId: string) => `${CONVERSATIONS}/${conversationId}/messages`;
export const confirmationPath = (proposalId: string) => `/api/assistant/proposals/${proposalId}/confirmation`;
export const rejectionPath = (proposalId: string) => `/api/assistant/proposals/${proposalId}/rejection`;

/** assistant C8: the status with a key (the no-key one is the real API's). */
export const STATUS_ON = { enabled: true, model: 'gpt-6-luna', reason: null };

/** assistant C8.2 and the signed no-key line (variant no-key's `panelText`). */
export const NO_KEY_WORDS = variant<{ panelText: string }>('no-key').panelText;

/** assistant C8.3, as the API words it (AssistantApi.OpenAiUnreachableDetail): a straight apostrophe, where the signed
 * error state draws a typographic one. */
export const OPENAI_DOWN_DETAIL = "The assistant couldn't reach OpenAI just now; the rest of the app works.";

export const kew = resource('kew');
export const thames = resource('thames');
export const sam = user('sam-okafor');

// --- the variants, in the API's shapes ------------------------------------------------------------------------------

interface Turn { conversationId: string; reply: string; proposals: Proposal[]; uiActions: Record<string, unknown>[]; citations: unknown[] }
export interface Proposal { id: string; kind: string; summary: string; resourceId: string | null; start: string | null; end: string | null; attendees: number | null; bookingId: string | null; status: string; expiresAt: string }
interface Asked { message: string; turn: Turn }

const proposalVariant = variant<Asked>('proposal');
const changeVariant = variant<Asked>('assistant-change');
const refusedVariant = variant<Asked & { confirmation: { problem: Record<string, unknown> } }>('assistant-refused');
const clashVariant = variant<Asked & { confirmation: { problem: Record<string, unknown> & { conflict: Record<string, unknown>; alternatives: Record<string, unknown>[] } } }>('assistant-clash');
const answerVariant = variant<Asked>('assistant-answer');
const memberOwnVariant = variant<Asked>('assistant-member-own');
const misunderstoodVariant = variant<Asked>('misunderstood');
const confirmedVariant = variant<{ response: { booking: { id: string; title: string } } }>('assistant-confirmed');
const errorVariant = variant<{ problem: { title: string; instance: string; traceId: string } }>('assistant-error');

/** A conversation's 201 (assistant C6): 30 minutes from the design now (C9). */
export const conversationOf = (turn: Turn) => ({ id: turn.conversationId, expiresAt: '2026-11-23T10:30:00Z' });

/** variant proposal: Kew for 6, 14:00–15:00 tomorrow. A search then a proposal give `navigate /search` with the search
 * the tool ran, then `highlightSlot` (assistant C7; AssistantBookingScenarioTests). */
export const ASK_FOR_A_ROOM = proposalVariant.message;
export const kewProposal = proposalVariant.turn.proposals[0];
export const searchAction = {
  type: 'navigate', route: '/search',
  query: { type: 'Room', start: kewProposal.start, end: kewProposal.end, attendees: kewProposal.attendees, features: ['Screen'] },
};
export const proposalTurn: Turn = { ...proposalVariant.turn, uiActions: [searchAction, ...proposalVariant.turn.uiActions] };

/** variant assistant-change (AGENT-7): a passing change proposal also opens the booking (assistant C7). */
export const ASK_TO_MOVE = changeVariant.message;
export const changeTurn: Turn = {
  ...changeVariant.turn,
  uiActions: [...changeVariant.turn.uiActions, { type: 'openBooking', bookingId: changeVariant.turn.proposals[0].bookingId }],
};

/** variant assistant-refused and the C2.8 CON-6 row it shows at confirmation (assistant C5.4: the same problem as POST
 * /api/bookings). */
export const ASK_FOR_A_CAR = refusedVariant.message;
export const poolCarTurn = refusedVariant.turn;
export const driversOnlyAtConfirmation = { ...driversOnly, instance: confirmationPath(poolCarTurn.proposals[0].id) };

/** variant assistant-clash: Thames taken (seed 817) between the proposal and Confirm, so the confirmation is the REST
 * 409 BOOK-1 (api-contract C2 shape: `conflict {start, end}`, `alternatives[]` items without display fields). */
export const ASK_FOR_THAMES = clashVariant.message;
export const thamesTurn = clashVariant.turn;
const clashProblem = clashVariant.confirmation.problem;
export const thamesTakenAtConfirmation = {
  type: clashProblem['type'], title: clashProblem['title'], status: 409, detail: clashProblem['detail'],
  instance: confirmationPath(thamesTurn.proposals[0].id), ruleId: 'BOOK-1', traceId: clashProblem['traceId'],
  conflict: { start: clashProblem.conflict['start'], end: clashProblem.conflict['end'] },
  alternatives: clashProblem.alternatives.map(({ kind, resourceId, resourceName, start, end, seats }) => ({ kind, resourceId, resourceName, start, end, seats })),
};

/** variant assistant-answer (AGENT-5): the utilisation tools navigate with office dates (AssistantUiActionsTests). */
export const ASK_HALF_EMPTY = answerVariant.message;
export const answerTurn: Turn = {
  ...answerVariant.turn,
  uiActions: [{ type: 'navigate', route: '/utilisation', query: { from: '2026-10-26', to: '2026-11-22', type: 'Room' } }],
};

/** variant assistant-member-own (AUDIT-3): search_activity navigates with every filter it used, office dates. */
export const ASK_WHAT_I_CANCELLED = memberOwnVariant.message;
export const memberOwnTurn: Turn = {
  ...memberOwnVariant.turn,
  uiActions: [{
    type: 'navigate', route: '/activity',
    query: { userId: null, entityType: null, entityId: null, action: 'booking.cancelled', channel: null, from: '2026-11-16', to: '2026-11-22' },
  }],
};

export const ASK_THE_USUAL = misunderstoodVariant.message;
export const misunderstoodTurn = misunderstoodVariant.turn;

/** variant assistant-confirmed: the booking the Kew proposal makes (a design id outside the seed range), as api-contract
 * C9's `Booking`, and the confirmation's 200 (assistant C5.4). */
export const kewBooking = {
  ...apiBooking({
    id: confirmedVariant.response.booking.id, kind: 'Booking', resourceId: kew.id, start: kewProposal.start ?? '', end: kewProposal.end ?? '',
    status: 'Confirmed', forUserId: sam.id, madeByUserId: sam.id, attendees: 6, title: confirmedVariant.response.booking.title, reason: null,
    createdAt: '2026-11-23T10:00:00Z', cancelledAt: null, cancelledByUserId: null, cancellationReason: null, catering: null,
  }),
};
export const kewConfirmed = {
  proposal: { ...kewProposal, status: 'Confirmed', bookingId: kewBooking.id },
  booking: kewBooking,
  uiActions: [{ type: 'openBooking', bookingId: kewBooking.id }],
};

/** variant assistant-error, with the API's words (C8.3). */
export const openAiDown = (conversationId: string) => ({
  type: '/problems/assistant-unavailable', title: errorVariant.problem.title, status: 503, detail: OPENAI_DOWN_DETAIL,
  instance: messagesPath(conversationId), ruleId: 'AGENT-6', traceId: errorVariant.problem.traceId,
});

// --- answering the assistant's routes -------------------------------------------------------------------------------

export interface Reply { status: number; body: unknown; headers?: Record<string, string> }

/** What the scripted assistant answers: the turn to the one message, and the confirmation; `null` leaves a route to
 * the real API (which, with no key, refuses). */
export interface Script {
  turn?: Turn | Reply;
  confirmation?: Reply;
  rejection?: Reply;
}

const json = (route: Route, reply: Reply) => route.fulfill({
  status: reply.status,
  contentType: reply.status >= 400 ? 'application/problem+json' : 'application/json',
  headers: { 'Cache-Control': 'no-store', ...(reply.headers ?? {}) },
  body: JSON.stringify(reply.body),
});

const isReply = (value: Turn | Reply): value is Reply => 'status' in value && 'body' in value;

/** Answers the assistant's routes as `script` says, with a key (STATUS_ON) and one conversation, the turn's own id. */
export async function scriptAssistant(page: Page, script: Script) {
  const turn = script.turn && !isReply(script.turn) ? script.turn : proposalTurn;
  await page.route((url) => url.pathname.startsWith('/api/assistant/'), async (route) => {
    const request = route.request();
    const path = new URL(request.url()).pathname;
    if (request.method() === 'GET' && path === STATUS) return json(route, { status: 200, body: STATUS_ON });
    if (request.method() !== 'POST') return route.fallback();
    if (path === CONVERSATIONS) return json(route, { status: 201, body: conversationOf(turn) });
    if (path === messagesPath(turn.conversationId) && script.turn) {
      return json(route, isReply(script.turn) ? script.turn : { status: 200, body: script.turn });
    }
    if (path.endsWith('/confirmation') && script.confirmation) return json(route, script.confirmation);
    if (path.endsWith('/rejection') && script.rejection) return json(route, script.rejection);
    return route.fallback();
  });
}

/** Holds the one message (the thinking state): it never reaches the API. */
export const holdMessage = (page: Page) =>
  hold(page, (url, request) => request.method() === 'POST' && /^\/api\/assistant\/conversations\/[^/]+\/messages$/.test(url.pathname));

/** Holds the confirmation (the busy state): it never reaches the API. */
export const holdConfirmation = (page: Page) =>
  hold(page, (url, request) => request.method() === 'POST' && /^\/api\/assistant\/proposals\/[^/]+\/confirmation$/.test(url.pathname));

// --- the panel, as a person finds it --------------------------------------------------------------------------------

/** The header's Assistant button (the signed states' `k-app-shell__assistant`). */
export const opener = (page: Page) => page.getByRole('button', { name: 'Assistant', exact: true });
export const panel = (page: Page) => page.locator('aside');
export const panelRegion = (page: Page, id: string): Locator => page.locator(`aside [data-region="${id}"]`);
export const messageBox = (page: Page) => panelRegion(page, 'composer').getByLabel('Message', { exact: true });
export const sendButton = (page: Page) => panelRegion(page, 'composer').getByRole('button', { name: /^(Send message|Sending…)$/ });
export const confirmButton = (page: Page) => panelRegion(page, 'proposal').getByRole('button', { name: /^Confirm/ });
export const dismissButton = (page: Page) => panelRegion(page, 'proposal').getByRole('button', { name: 'Dismiss', exact: true });

/** Opens the panel with the header's Assistant button. */
export async function openPanel(page: Page) {
  await opener(page).click();
  await expect(panel(page), 'the assistant panel').toBeVisible();
}

/** Types `text` into the message box and presses Send message. */
export async function ask(page: Page, text: string) {
  await messageBox(page).fill(text);
  await sendButton(page).click();
}

/**
 * F6/10: a region screen.json signs only for some states (proposal, citations; chat-log is not in no-key) is drawn in
 * those and in no other. `expectParity` checks the state's own regions; this checks the rest are absent.
 */
export async function expectOnlySignedRegions(page: Page, state: string) {
  for (const r of screenJson('assistant').regions) {
    if (r.states.includes(state)) continue;
    await expect(page.locator(`[data-region="${r.id}"]`), `${r.id} is not drawn in ${state}`).toHaveCount(0);
  }
}
