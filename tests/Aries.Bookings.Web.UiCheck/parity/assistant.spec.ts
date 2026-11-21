import { Page, expect, test } from '@playwright/test';
import { RuledLine } from '../parity';
import { answer, api, signedInAs } from '../support/app';
import {
  ASK_FOR_A_CAR, ASK_FOR_A_ROOM, ASK_FOR_THAMES, ASK_HALF_EMPTY, ASK_THE_USUAL, ASK_TO_MOVE, ASK_WHAT_I_CANCELLED, NO_KEY_WORDS,
  OPENAI_DOWN_DETAIL, Script, answerTurn, ask, changeTurn, confirmButton, driversOnlyAtConfirmation, expectOnlySignedRegions,
  holdConfirmation, holdMessage, kewBooking, kewConfirmed, memberOwnTurn, misunderstoodTurn, openAiDown, openPanel, panelRegion,
  poolCarTurn, proposalTurn, scriptAssistant, thamesTakenAtConfirmation, thamesTurn,
} from '../support/assistant';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/assistant, F7 regions: panel-header, chat-log, proposal, citations, composer (AGENT-1, AGENT-2,
// AGENT-3, AGENT-4, AGENT-5, AGENT-6, AGENT-7, AUDIT-3, UX-2). The panel is the shell's drawer, opened with the header's
// Assistant button over the screen each signed state draws under it (its `data-under`), as the demo Member, Sam Okafor,
// or the demo Admin, Priya Shah, at the design now (Mon 23/11/2026 10:00 London; the server's Clock:FixedNow).
//
// The app under test has no OpenAI key, so the real API gives the no-key state only. Every other state is reached with
// the assistant's routes answered in the browser in the API's shapes, with the fixture variants' values
// (support/assistant.ts, e2e C2's scripted model); every other route is the real API's. States taken, all 13:
//   ready        Member on /find, the panel opened, nothing sent.
//   thinking     ready, then the variant proposal's message sent and held at this worker's sink.
//   answer       Admin on /admin/utilisation asks variant assistant-answer's question; the turn cites U1 (Board Room) and
//                navigates /utilisation for the period, so the utilisation page under it is the real API's.
//   proposal     Member on /find asks variant proposal's message; the turn's navigate /search opens Find with that search
//                (the real API's results) and its highlightSlot outlines Kew.
//   change       Member on /bookings asks variant assistant-change's message; its openBooking opens Sam's Hampstead 1:1
//                (seed 819), the real booking page.
//   misunderstood Member on /find; variant misunderstood's reply.
//   busy         proposal, then Confirm booking pressed with the confirmation held at the sink.
//   success      proposal, then Confirm booking answered 200 (variant assistant-confirmed); its openBooking opens the
//                booking page, whose read of that design-only booking is answered with it.
//   violation    Member on /find asks variant assistant-refused's message; Confirm booking answered with the C2.8 422
//                CON-6 row (Pool Car 2 for Jordan Lee).
//   clash        Member on /find asks variant assistant-clash's message; Confirm booking answered with the REST 409
//                BOOK-1 (Thames, seed 817) and its four alternatives.
//   error        Member on /find; the message answered 503 assistant-unavailable with C8.3's words.
//   no-key       Member on /find, nothing answered: the real API's status (enabled false, NoKey).
//   member-own   Member on /bookings asks variant assistant-member-own's question; the turn cites A1 (seed entry 933)
//                and navigates /activity with the filters it used.
// F6/10: in every state the regions screen.json does not sign for it (proposal, citations; chat-log in no-key) are
// checked absent (support/assistant.ts expectOnlySignedRegions), each reached with the state's own turn.
// Ruled line: the signed error state draws C8.3's detail with a typographic apostrophe; the API sends a straight one.
const SCREEN = 'assistant';

const ruledLines: RuledLine[] = [{
  state: 'error',
  signed: 'The assistant couldn’t reach OpenAI just now; the rest of the app works.',
  sent: OPENAI_DOWN_DETAIL,
  ruling: 'assistant C8.3 and AssistantApi.OpenAiUnreachableDetail',
}];

async function openOn(page: Page, role: 'Admin' | 'Member', path: string, script: Script | null) {
  if (script) await scriptAssistant(page, script);
  await signedInAs(page, role);
  await page.goto(path);
  await openPanel(page);
}

const chatLog = (page: Page) => panelRegion(page, 'chat-log');
const proposalRegion = (page: Page) => panelRegion(page, 'proposal');

/** Asks for a room on /find; the answer is the Kew proposal, then Find shows the search with Kew outlined. */
async function proposed(page: Page, script: Script = {}) {
  await openOn(page, 'Member', '/find', { turn: proposalTurn, ...script });
  await ask(page, ASK_FOR_A_ROOM);
  await expect(proposalRegion(page)).toContainText(proposalTurn.proposals[0].summary);
}

const reaches: Record<string, Reach> = {
  ready: async (page) => {
    await openOn(page, 'Member', '/find', {});
    await expect(chatLog(page)).toBeVisible();
  },

  thinking: async (page) => {
    await openOn(page, 'Member', '/find', { turn: proposalTurn });
    const held = await holdMessage(page);
    await ask(page, ASK_FOR_A_ROOM);
    await held.sent;
    await expect(chatLog(page)).toContainText('Thinking…');
  },

  answer: async (page) => {
    await openOn(page, 'Admin', '/admin/utilisation', { turn: answerTurn });
    await ask(page, ASK_HALF_EMPTY);
    await expect(panelRegion(page, 'citations')).toContainText('U1');
  },

  proposal: async (page) => {
    await proposed(page);
  },

  change: async (page) => {
    await openOn(page, 'Member', '/bookings', { turn: changeTurn });
    await ask(page, ASK_TO_MOVE);
    await expect(proposalRegion(page)).toContainText(changeTurn.proposals[0].summary);
  },

  misunderstood: async (page) => {
    await openOn(page, 'Member', '/find', { turn: misunderstoodTurn });
    await ask(page, ASK_THE_USUAL);
    await expect(chatLog(page)).toContainText(misunderstoodTurn.reply);
  },

  busy: async (page) => {
    await proposed(page);
    const held = await holdConfirmation(page);
    await confirmButton(page).click();
    await held.sent;
  },

  success: async (page) => {
    await answer(page, api('GET', `/api/bookings/${kewBooking.id}`), 200, kewBooking);
    await proposed(page, { confirmation: { status: 200, body: kewConfirmed } });
    await confirmButton(page).click();
    await expect(proposalRegion(page)).toContainText('Booked');
  },

  violation: async (page) => {
    await openOn(page, 'Member', '/find', { turn: poolCarTurn, confirmation: { status: 422, body: driversOnlyAtConfirmation } });
    await ask(page, ASK_FOR_A_CAR);
    await confirmButton(page).click();
    await expect(proposalRegion(page)).toContainText('Refused');
  },

  clash: async (page) => {
    await openOn(page, 'Member', '/find', { turn: thamesTurn, confirmation: { status: 409, body: thamesTakenAtConfirmation } });
    await ask(page, ASK_FOR_THAMES);
    await confirmButton(page).click();
    await expect(chatLog(page).locator('[data-comp^="clash-panel"]')).toBeVisible();
  },

  error: async (page) => {
    await openOn(page, 'Member', '/find', { turn: { status: 503, body: openAiDown(proposalTurn.conversationId) } });
    await ask(page, ASK_FOR_A_ROOM);
    await expect(panelRegion(page, 'composer')).toContainText(OPENAI_DOWN_DETAIL);
  },

  'no-key': async (page) => {
    await openOn(page, 'Member', '/find', null);
    await expect(panelRegion(page, 'composer')).toContainText(NO_KEY_WORDS);
  },

  'member-own': async (page) => {
    await openOn(page, 'Member', '/bookings', { turn: memberOwnTurn });
    await ask(page, ASK_WHAT_I_CANCELLED);
    await expect(panelRegion(page, 'citations')).toContainText('A1');
  },
};

/** Each state's reach, then F6/10's check that no region outside the state's signed set is drawn. */
const states: Record<string, Reach> = Object.fromEntries(Object.entries(reaches).map(([state, reach]) => [state, async (page: Page) => {
  await reach(page);
  await expectOnlySignedRegions(page, state);
}]));

parityTests(SCREEN, states, { ruledLines });

test('A11Y-1 · assistant · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});
