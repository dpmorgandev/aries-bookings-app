import { Page, expect, test } from '@playwright/test';
import { signedInAsSeedUser } from '../support/accounts';
import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
import {
  BEN_SUPPLIER, BOARD_MEETING, alreadyCancelledVariant, apiBookingOf, bodyOf, clashVariant, requestsTo, seedBooking, setSlot, thames,
} from '../support/bookings';
import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';

// docs/design/screens/booking, F4 regions: booking-detail, change-form, cancel (BOOK-1, BOOK-4, BOOK-5, BOOK-6, BOOK-9,
// UX-1, UX-2). Two bookings, as the signed pages draw them:
// - Seed 820, Board Room, Thu 03/12/2026 10:00–12:00, for Jordan Lee, booked by Priya Shah, Sandwich platter for 10,
//   seen by its member ("Back to my bookings"): ready, loading, error, confirm, cancelled, already-cancelled. Jordan
//   Lee is not a demo account, so the demo member's page is given 820 as the API gives it to Jordan; forbidden is
//   the demo member opening 820 for real (the API's own 403).
// - Seed 828, Thames, Wed 25/11/2026 15:00–17:00, Ben Carter's Supplier meeting for 6, seen by the demo admin ("Back
//   to all bookings"): busy, clash, success. The change is to Tue 24/11/2026 14:00–15:00, the seed's taken slot
//   (variant clash-409), so clash is the real API's 409, which writes nothing. Busy holds the PUT at this worker's
//   sink (bug1); success answers it with the moved booking (13:00–14:00), so the shared database keeps 828 as seeded.
// The cancellation is always answered (cancelled, already-cancelled) or held, never sent, for the same reason.
// States left: violation (CON-1, CON-4, F5), pending (CON-9, F5).
// F8 regions: calendar-invite (BOOK-8; signed in ready only), reached by F4's ready (820, as above), unchanged. The
// released state (BOOK-7): Maya Chen (not a demo account; the seed's email sign-in) opens her own 770 (Thames, Fri
// 20/11/2026 10:15–12:15, released by the seed at 10:30) from the real API. Nothing is routed.
const SCREEN = 'booking';

/** Seed 770: Thames, Fri 20/11/2026 10:15–12:15, Maya Chen's Sprint planning, released by the seed at 10:30. */
const MAYAS_RELEASED = '00000000-0000-4000-8000-400000000770';
const invite = (page: Page) => page.locator('[data-region="calendar-invite"]');
const inviteLink = (page: Page) => invite(page).getByRole('link', { name: 'Download the calendar invite (.ics)', exact: true });

const board = seedBooking(BOARD_MEETING);
const ben = seedBooking(BEN_SUPPLIER);
const boardAsApi = apiBookingOf(board);
const boardCancelled = apiBookingOf(board, {
  status: 'Cancelled', cancelledAt: '2026-11-23T10:00:00Z', cancelledBy: boardAsApi.bookedFor,
  catering: { ...(boardAsApi.catering ?? {}), status: 'Cancelled' },
});
const benMoved = apiBookingOf(ben, { start: '2026-11-24T13:00:00Z', end: '2026-11-24T14:00:00Z' });

const detail = (page: Page) => page.locator('[data-region="booking-detail"]');
const changeForm = (page: Page) => page.locator('[data-region="change-form"]');
const cancel = (page: Page) => page.locator('[data-region="cancel"]');
const saveButton = (page: Page) => changeForm(page).getByRole('button', { name: /^(Save change|Saving…)$/ });
const confirmCancel = (page: Page) =>
  cancel(page).locator('[data-comp^="confirm-dialog"]').getByRole('button', { name: /^(Cancel booking|Cancelling…)$/ });
const readOf = (id: string) => api('GET', `/api/bookings/${id}`);
const cancellationOf = (id: string) => api('POST', `/api/bookings/${id}/cancellation`);

/** The demo member on 820, given as the API gives it to Jordan Lee. */
async function openBoardMeeting(page: Page) {
  await answer(page, readOf(board.id), 200, boardAsApi);
  await signedInAs(page, 'Member');
  await page.goto(`/bookings/${board.id}`);
  await expect(detail(page).locator('[data-comp^="booking-card"]')).toContainText('10:00–12:00');
}

async function askToCancel(page: Page) {
  await openBoardMeeting(page);
  await cancel(page).getByRole('button', { name: /^Cancel booking$/ }).click();
  await expect(confirmCancel(page)).toBeVisible();
}

/** The demo admin on 828, for real. */
async function openBenSupplier(page: Page) {
  await signedInAs(page, 'Admin');
  await page.goto(`/bookings/${ben.id}`);
  await expect(changeForm(page).getByLabel('Date', { exact: true })).toHaveValue('25/11/2026');
}

/** … moved to Tue 24/11/2026 `start`–`end` (Save change not yet pressed). */
async function moveBen(page: Page, start: string, end: string) {
  await openBenSupplier(page);
  await setSlot(changeForm(page), { date: '24/11/2026', start, end });
}

const states: Record<string, Reach> = {
  ready: openBoardMeeting,

  loading: async (page) => {
    const read = await hold(page, readOf(board.id));
    await signedInAs(page, 'Member');
    await page.goto(`/bookings/${board.id}`);
    await read.sent;
  },

  error: async (page) => {
    await answer(page, readOf(board.id), 500, problem(500, 'Something went wrong'));
    await signedInAs(page, 'Member');
    await page.goto(`/bookings/${board.id}`);
    await expect(detail(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  busy: async (page) => {
    await moveBen(page, '14:00', '15:00');
    const put = await hold(page, api('PUT', `/api/bookings/${ben.id}`));
    await saveButton(page).click();
    await put.sent;
  },

  confirm: askToCancel,

  clash: async (page) => {
    await moveBen(page, '14:00', '15:00');
    await saveButton(page).click();
    await expect(changeForm(page).locator('[data-comp^="clash-panel"]')).toBeVisible();
  },

  success: async (page) => {
    await moveBen(page, '13:00', '14:00');
    await answer(page, api('PUT', `/api/bookings/${ben.id}`), 200, benMoved);
    await answer(page, readOf(ben.id), 200, benMoved);
    await saveButton(page).click();
    await expect(detail(page).locator('.k-inline-alert__title')).toHaveText('Booking changed');
  },

  cancelled: async (page) => {
    await askToCancel(page);
    await answer(page, cancellationOf(board.id), 200, boardCancelled);
    await answer(page, readOf(board.id), 200, boardCancelled);
    await confirmCancel(page).click();
    await expect(detail(page).locator('.k-inline-alert__title')).toHaveText('Booking cancelled');
  },

  forbidden: async (page) => {
    await signedInAs(page, 'Member');
    await page.goto(`/bookings/${board.id}`);
    await expect(detail(page).locator('[data-comp^="inline-alert"]')).toBeVisible();
  },

  'already-cancelled': async (page) => {
    await askToCancel(page);
    await answer(page, cancellationOf(board.id), 409, alreadyCancelledVariant.problem);
    await answer(page, readOf(board.id), 200, boardCancelled);
    await confirmCancel(page).click();
    await expect(detail(page).locator('.k-inline-alert__title')).toHaveText('Booking already cancelled');
  },

  released: async (page) => {
    await signedInAsSeedUser(page, 'maya-chen');
    await page.goto(`/bookings/${MAYAS_RELEASED}`);
    await expect(detail(page).locator('[data-comp^="booking-card"]')).toContainText('Released');
  },
};

parityTests(SCREEN, states);

test('A11Y-1 · booking · axe', async ({ context }) => {
  expect(await accessibilityOfEveryState(context, SCREEN, states)).toEqual([]);
});

// BOOK-4 against the real API: the demo member opening a booking that isn't his is refused by the API (403), and the
// screen shows its own signed line, never the API's detail.
test('BOOK-4 · booking · the demo member opening Jordan Lee’s 820 gets the API’s 403 and the signed This booking isn’t yours.', async ({ page }) => {
  await preparePage(page);
  const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === `/api/bookings/${board.id}`);
  await states.forbidden(page);
  const response = await read;

  expect(response.status(), `GET /api/bookings/${board.id}`).toBe(403);
  const alert = detail(page).locator('[data-comp^="inline-alert"]');
  await expect(alert.locator('.k-inline-alert__title')).toHaveText('This booking isn’t yours.');
  await expect(alert.locator('.k-inline-alert__text')).toHaveText('Members can open only their own bookings. Go back to my bookings to see yours.');
  const body = (await response.json()) as { detail?: string };
  if (body.detail) await expect(page.locator('main')).not.toContainText(body.detail);
});

// BOOK-1 and BOOK-9 against the real API: moving 828 onto Thames' taken 14:00–15:00 is refused with 409, the clash
// names it, and the alternatives are offered as Move to buttons; nothing on 828 changes.
test('BOOK-1 · booking · moving 828 to 24/11/2026 14:00–15:00 is refused with 409; the clash names 14:00–15:00 and 828 keeps 25/11/2026 15:00–17:00', async ({ page }) => {
  await preparePage(page);
  const refused = page.waitForResponse((r) => r.request().method() === 'PUT' && new URL(r.url()).pathname === `/api/bookings/${ben.id}`);
  await states.clash(page);
  const response = await refused;

  expect(response.status(), `PUT /api/bookings/${ben.id} answered ${await response.text()}`).toBe(409);
  const panel = changeForm(page).locator('[data-comp^="clash-panel"]');
  await expect(panel).toContainText('BOOK-1');
  await expect(panel).toContainText(clashVariant.problem.detail);
  await expect(panel.getByRole('button', { name: `Move to ${thames.name} 13:00–14:00` })).toHaveCount(1);
  await expect(detail(page).locator('[data-comp^="booking-card"]')).toContainText('25/11/2026');
  await expect(detail(page).locator('[data-comp^="booking-card"]')).toContainText('15:00–17:00');
});

// UX-2 and BOOK-5: a double click on Save change sends one PUT, held at the sink, whose body is exactly
// {start, end, attendees, title} (api-contract C8.6, F3/8), with Cancel booking disabled while it is in flight.
test('UX-2 · booking · a double click on Save change sends one PUT with exactly {start, end, attendees, title}; the button is busy and Cancel booking waits', async ({ page }) => {
  const puts = requestsTo(page, 'PUT', `/api/bookings/${ben.id}`);
  await preparePage(page);
  await moveBen(page, '14:00', '15:00');
  const put = await hold(page, api('PUT', `/api/bookings/${ben.id}`));
  await saveButton(page).dblclick();
  await put.sent;

  await expect(saveButton(page)).toBeDisabled();
  await expect(saveButton(page)).toHaveAttribute('aria-busy', 'true');
  await expect(cancel(page).getByRole('button', { name: /^Cancel booking$/ })).toBeDisabled();
  expect(puts.length, `PUT /api/bookings/${ben.id} requests`).toBe(1);
  expect(bodyOf(puts[0])).toStrictEqual({
    start: '2026-11-24T14:00:00.000Z', end: '2026-11-24T15:00:00.000Z', attendees: ben.attendees, title: ben.title,
  });
});

// UX-2 and BOOK-4: a double click on the confirm sends one cancellation, held at the sink, with no Idempotency-Key.
test('UX-2 · booking · a double click on the cancel confirm sends one POST …/cancellation, with no Idempotency-Key, and the confirm is busy', async ({ page }) => {
  const posts = requestsTo(page, 'POST', `/api/bookings/${board.id}/cancellation`);
  await preparePage(page);
  await askToCancel(page);
  const post = await hold(page, cancellationOf(board.id));
  await confirmCancel(page).dblclick();
  await post.sent;

  await expect(confirmCancel(page)).toBeDisabled();
  await expect(confirmCancel(page)).toHaveAttribute('aria-busy', 'true');
  expect(posts.length, 'cancellation POSTs').toBe(1);
  expect(posts[0].headers()['idempotency-key']).toBeUndefined();
});

// BOOK-8: the ready state's invite link is api-contract C8.6.2's route for 820, as the signed link reads it, with
// `download`. (The signed page's own href, /api/bookings/<id>/invite.ics, predates C8.6.2; the contract's route wins.)
test('BOOK-8 · booking · 820’s link Download the calendar invite (.ics) goes to /api/bookings/820/calendar-invite and has download', async ({ page }) => {
  await preparePage(page);
  await states.ready(page);

  await expect(invite(page)).toHaveAttribute('data-req', 'BOOK-8');
  await expect(inviteLink(page)).toHaveAttribute('href', `/api/bookings/${board.id}/calendar-invite`);
  await expect(inviteLink(page)).toHaveAttribute('download');
});

// David's ruling, 2026-11-22, "Data decides": the invite link shows on every loaded Booking page and never for a
// cancelled or released one, nor while loading, after a failed read or when forbidden. Each state this spec already
// reaches is reached again on a page of its own (pending and violation are not reached here; the Vitest covers them).
const INVITE_SHOWN: Record<string, string> = { busy: ben.id, confirm: board.id, clash: ben.id, success: ben.id };
const INVITE_HIDDEN = ['loading', 'error', 'forbidden', 'cancelled', 'already-cancelled', 'released'] as const;

test('BOOK-8 · booking · data decides: the invite link shows in busy, confirm, clash and success, and not in loading, error, forbidden, cancelled, already-cancelled or released', async ({ context }) => {
  test.setTimeout((Object.keys(INVITE_SHOWN).length + INVITE_HIDDEN.length) * 30_000);
  for (const [state, id] of Object.entries(INVITE_SHOWN)) {
    const page = await context.newPage();
    try {
      await preparePage(page);
      await states[state](page);
      await expect(inviteLink(page), `the invite link in ${state}`).toHaveAttribute('href', `/api/bookings/${id}/calendar-invite`);
      await expect(inviteLink(page), `the invite link in ${state}`).toHaveAttribute('download');
    } finally {
      await page.close();
    }
  }
  for (const state of INVITE_HIDDEN) {
    const page = await context.newPage();
    try {
      await preparePage(page);
      await states[state](page);
      await expect(invite(page), `the calendar-invite region in ${state}`).toHaveCount(0);
    } finally {
      await page.close();
    }
  }
});

// BOOK-7 auto-release against the real API: 770 reads as api-contract C8.6.1.4 puts it (Cancelled, releasedAt the seed's
// release instant, no cancellation fields), the card says so in the signed words, and the released page draws only
// page-header, booking-detail and history-link (screen.json): nothing to change, cancel or download.
test('BOOK-7 · booking · Maya’s 770 reads Released 10:30: not checked in. from releasedAt, with no change form, cancel or invite link', async ({ page }) => {
  await preparePage(page);
  const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === `/api/bookings/${MAYAS_RELEASED}`);
  await states.released(page);
  const response = await read;

  expect(response.status(), `GET /api/bookings/${MAYAS_RELEASED}`).toBe(200);
  const body = (await response.json()) as Record<string, unknown>;
  expect(body['status']).toBe('Cancelled');
  expect(body['releasedAt']).toBe('2026-11-20T10:30:00Z');
  expect(body['cancelledAt']).toBeNull();
  const card = detail(page).locator('[data-comp^="booking-card"]');
  await expect(card).toHaveAttribute('data-comp', 'booking-card · pattern · released');
  await expect(card).toContainText('Released 10:30: not checked in.');
  await expect(card.locator('.k-status-tag')).toHaveText('Released');
  await expect(changeForm(page)).toHaveCount(0);
  await expect(cancel(page)).toHaveCount(0);
  await expect(invite(page)).toHaveCount(0);
  await expect(page.locator('[data-region="history-link"]')).toHaveCount(1);
});
