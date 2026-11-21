import { Page, Request, Route, expect, test } from '@playwright/test';
import { preparePage, signedInAs } from '../support/app';
import {
  ASK_FOR_A_ROOM, NO_KEY_WORDS, ask, confirmButton, confirmationPath, dismissButton, kew, kewProposal, messageBox, openPanel,
  panelRegion, proposalTurn, scriptAssistant,
} from '../support/assistant';
import { bodyOf, bookButton, bookingForm, openBookFromResults, openFind, requestsTo, results } from '../support/bookings';
import { resource } from '../support/fixture';
import { apiCall } from '../support/utilisation';

// e2e C2 assistant.spec.ts (AGENT-1, AGENT-3, AGENT-4), and AGENT-6's fallback, on the app under test: the real API and
// the seeded database, with no OpenAI key.
//
// The scripted model: the API's model is not reachable here, so the assistant's own routes are answered in the browser
// in the API's shapes (support/assistant.ts). Sam Okafor asks "Book a room for 6 tomorrow 2–3pm with a screen"; the
// turn is variant proposal's Kew, 24/11/2026 14:00–15:00 for 6, with the search's navigate /search and the proposal's
// highlightSlot. Confirm is what makes the booking real: the confirmation the app sends is passed on, with the app's
// own headers (its token, X-Client, its Idempotency-Key), to the real `POST /api/bookings` with the proposal's command,
// and answered as the confirmation route answers (assistant C5.4: the same use case, 200 {proposal, booking,
// uiActions: [openBooking]}). So "nothing booked before Confirm" and "booked after" are read from the real API.
//
// The journeys project runs after every parity test (playwright config), so these writes can't change a parity state.
// F4/7: Kew 24/11/2026 14:00–15:00 is free in the seed (Kew's 824 is 11:00–12:30) and no other journey books it;
// the AGENT-6 booking is Focus Pod 2, Fri 27/11/2026 10:00–11:00 for 2, free in the seed and booked by no other
// journey. Each is found by the id its 201 returned, and carries a title of its own.
const ASSISTANT_TITLE = 'Booked by the assistant';
const NO_KEY_TITLE = 'Planning without the assistant';
const focusPod2 = resource('focus-pod-2');

/** Kew free for 6 with a screen at 14:00–15:00 tomorrow, as the real API's availability search says. */
const AVAILABILITY = `/api/availability?type=Room&start=${encodeURIComponent(kewProposal.start ?? '')}&end=${encodeURIComponent(kewProposal.end ?? '')}&attendees=6&features=Screen`;
const offered = async (page: Page) =>
  ((await apiCall<{ resource: { id: string } }[]>(page, 'GET', AVAILABILITY)).body ?? []).map((r) => r.resource.id);

/** The confirmation passed on to the real `POST /api/bookings` with the proposal's command; returns what it made. */
async function confirmThroughTheRealApi(page: Page): Promise<{ made: Promise<{ status: number; id: string }> }> {
  let resolve: (value: { status: number; id: string }) => void = () => undefined;
  const made = new Promise<{ status: number; id: string }>((r) => (resolve = r));
  await page.route((url) => url.pathname === confirmationPath(kewProposal.id), async (route: Route) => {
    const request: Request = route.request();
    if (request.method() !== 'POST') return route.fallback();
    const created = await route.fetch({
      url: new URL('/api/bookings', request.url()).href,
      method: 'POST',
      headers: { ...request.headers(), 'content-type': 'application/json' },
      postData: JSON.stringify({ resourceId: kew.id, start: kewProposal.start, end: kewProposal.end, attendees: kewProposal.attendees, title: ASSISTANT_TITLE }),
    });
    const booking = (await created.json()) as { id: string };
    resolve({ status: created.status(), id: booking.id });
    if (created.status() !== 201) return route.fulfill({ response: created });
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      headers: { 'Cache-Control': 'no-store' },
      body: JSON.stringify({
        proposal: { ...kewProposal, status: 'Confirmed', bookingId: booking.id },
        booking,
        uiActions: [{ type: 'openBooking', bookingId: booking.id }],
      }),
    });
  });
  return { made };
}

/** Sam on /find opens the panel and asks for a room; the scripted turn proposes Kew. */
async function askForARoom(page: Page) {
  await preparePage(page);
  await scriptAssistant(page, { turn: proposalTurn });
  await signedInAs(page, 'Member');
  await page.goto('/find');
  await openPanel(page);
  await ask(page, ASK_FOR_A_ROOM);
  await expect(panelRegion(page, 'proposal')).toContainText(kewProposal.summary);
}

const kewCard = (page: Page) => results(page).locator('[data-comp^="resource-card"]').filter({ has: page.locator('.k-resource-card__name', { hasText: /^Kew$/ }) });

test.describe.serial('the assistant books a room for 6 tomorrow 2–3pm with a screen, on Confirm only', () => {
  test('AGENT-1 · asked for a room for 6 tomorrow 2–3pm with a screen, the panel shows the server’s Kew proposal with Confirm booking and Dismiss', async ({ page }) => {
    await askForARoom(page);

    const card = panelRegion(page, 'proposal');
    await expect(card.locator('.k-proposal-card__summary')).toHaveText(kewProposal.summary);
    await expect(card).toContainText('Open until 10:10');
    await expect(confirmButton(page)).toHaveText('Confirm booking');
    await expect(dismissButton(page)).toBeEnabled();
    await expect(panelRegion(page, 'chat-log')).toContainText(proposalTurn.reply);
  });

  test('AGENT-4 · the turn’s navigate opens Find on that search, and its highlightSlot outlines Kew’s card, Proposed by the assistant: 14:00–15:00', async ({ page }) => {
    await askForARoom(page);

    await expect(page.locator('[data-region="search-form"]').getByLabel('Date', { exact: true })).toHaveValue('24/11/2026');
    await expect(kewCard(page)).toHaveCount(1);
    await expect(kewCard(page)).toHaveAttribute('data-comp', 'resource-card · pattern · highlighted');
    await expect(kewCard(page)).toContainText('Proposed by the assistant: 14:00–15:00');
  });

  test('AGENT-3 · nothing is booked before Confirm (the API still offers Kew); Confirm books it once, with an Idempotency-Key, and the booking card opens', async ({ page }) => {
    const confirmations = requestsTo(page, 'POST', confirmationPath(kewProposal.id));
    const creates = requestsTo(page, 'POST', '/api/bookings');
    await askForARoom(page);
    const { made } = await confirmThroughTheRealApi(page);

    expect(await offered(page), 'Kew offered by the API before Confirm').toContain(kew.id);
    expect(confirmations.length, 'confirmations before Confirm').toBe(0);
    expect(creates.length, 'bookings created by the page before Confirm').toBe(0);

    await confirmButton(page).click();
    const booking = await made;

    expect(booking.status, 'POST /api/bookings behind the confirmation').toBe(201);
    expect(confirmations.length, 'confirmations for one click').toBe(1);
    expect(confirmations[0].headers()['idempotency-key'], 'the Idempotency-Key header (API-5)').toBeTruthy();
    expect(bodyOf(confirmations[0]), 'the confirmation’s body').toStrictEqual({});
    await expect(page).toHaveURL(new RegExp(`/bookings/${booking.id}$`));
    const card = page.locator('[data-region="booking-detail"] [data-comp^="booking-card"]');
    await expect(card).toContainText(kew.name);
    await expect(card).toContainText('24/11/2026');
    await expect(card).toContainText('14:00–15:00');
    await expect(panelRegion(page, 'proposal')).toContainText('Booked');
    const held = await apiCall<{ status: string; title: string }>(page, 'GET', `/api/bookings/${booking.id}`);
    expect(held.status).toBe(200);
    expect(held.body.status).toBe('Active');
    expect(held.body.title).toBe(ASSISTANT_TITLE);
    expect(await offered(page), 'Kew offered by the API after Confirm').not.toContain(kew.id);
  });
});

test('AGENT-6 · with no key the panel says so and has no message box; Find and booking still work: Focus Pod 2, 27/11/2026 10:00–11:00 for 2', async ({ page }) => {
  const creates = requestsTo(page, 'POST', '/api/bookings');
  await preparePage(page);
  await signedInAs(page, 'Member');
  await page.goto('/find');
  await openPanel(page);

  await expect(panelRegion(page, 'composer')).toContainText(NO_KEY_WORDS);
  await expect(messageBox(page)).toHaveCount(0);

  await openFind(page, { date: '27/11/2026', start: '10:00', end: '11:00', people: 2 });
  await openBookFromResults(page, focusPod2.name);
  await bookingForm(page).getByLabel('Title', { exact: true }).fill(NO_KEY_TITLE);
  const made = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === '/api/bookings');
  await bookButton(page, focusPod2.name).click();
  const response = await made;

  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
  expect(creates.length, 'POST /api/bookings requests').toBe(1);
  const id = String(((await response.json()) as { id: string }).id);
  const held = await apiCall<{ status: string; title: string }>(page, 'GET', `/api/bookings/${id}`);
  expect(held.body.status).toBe('Active');
  expect(held.body.title).toBe(NO_KEY_TITLE);
});
