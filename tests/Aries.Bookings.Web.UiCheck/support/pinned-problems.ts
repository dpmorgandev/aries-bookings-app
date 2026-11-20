// api-contract C2.8 "Signed words" (F3/10; David, 2026-11-18): the problem bodies a UI check answers a route with
// are these rows, word for word, as the API sends them. A new row is added here only after api-contract C2.8 has it.

/** 403 USER-2, wrong role (C3.4): the API's one sentence for every route (a screen's forbidden state shows its own
 * signed line instead, web-architecture C7). */
export const roleRefused = (instance: string) => ({
  type: '/problems/user-2', title: 'Not allowed', status: 403,
  detail: "Your role can't use this route. Sign in as an Admin to continue.",
  instance, ruleId: 'USER-2', traceId: '00-design-fixture',
});

/** The detail of the role refusal, which a forbidden state must not show (web-architecture C7). */
export const ROLE_REFUSED_DETAIL = roleRefused('/api').detail;

// --- F5 (api-contract C2.8, commit c4004e0; the red API pins them in SignedWords.cs, commit 936cd2e) ----------------

/** 422 CON-6 alone (book · violation, fixture car-422): Pool Car 2 for Jordan Lee, who is not a driver. One violation,
 * so the top-level detail is its own message (C2.4; the fixture's "1 rule failed." is the known difference C2.8 names).
 * Every violation is CON-6, so `alternatives` is present (C2.5); no car is allowed for a non-driver, so it is empty. */
export const driversOnly = {
  type: '/problems/con-6', title: 'Drivers only', status: 422,
  detail: 'Pool Car 2 can be booked by drivers only, and Jordan Lee is not marked as a driver. Ask an admin to mark you as a driver, or book a room.',
  instance: '/api/bookings', ruleId: 'CON-6', traceId: '00-design-fixture',
  violations: [
    { ruleId: 'CON-6', detail: 'Pool Car 2 can be booked by drivers only, and Jordan Lee is not marked as a driver. Ask an admin to mark you as a driver, or book a room.' },
  ],
  alternatives: [],
};

/** 422 CON-1, CON-2 (catering), CON-4 and CON-5 at once (book · overflow, fixture overflow): Kew, Mon 23/11/2026
 * 18:00–01:00 for 9 with Sandwich platter for 9, at the design now (Mon 23/11/2026 10:00, 8 h before). C2.8 words:
 * CON-4 "ends outside it" (the fixture's "runs outside it" is a known difference) and the fixture's BOOK-2 "ends on
 * another day" is dropped (it has no rule). CON-1 is not in C2.5's list, so no `alternatives`. */
export const kewOverflow = {
  type: '/problems/con-1', title: 'Booking too long', status: 422, detail: '4 rules failed.',
  instance: '/api/bookings', ruleId: 'CON-1', traceId: '00-design-fixture',
  violations: [
    { ruleId: 'CON-1', detail: '7 h asked; Kew allows at most 4 h. Shorten the booking or pick another room.' },
    { ruleId: 'CON-2', detail: 'Catering needs 24 h notice; this meeting starts in 8 h. Remove the catering or move the meeting.' },
    { ruleId: 'CON-4', detail: 'Kew can be booked Mon–Fri 08:00–19:00; 18:00–01:00 ends outside it. Move it inside those hours.' },
    { ruleId: 'CON-5', detail: '9 people asked; Kew seats 6. Pick a larger room or invite fewer people.' },
  ],
};

/** C2.8's CON-1 detail of a CON-11 preview row ("the same rows' details, with the proposed values"): the booking's own
 * hours, its resource and the proposed most. C2.8 pins no form for a half hour; 3.5 h is written "3.5". */
export const tooLongInPreview = (asked: string, resource: string, most: number) =>
  `${asked} h asked; ${resource} allows at most ${most} h. Shorten the booking or pick another room.`;
