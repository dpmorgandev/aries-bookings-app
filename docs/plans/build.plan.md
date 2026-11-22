# Build plan

The state lives in `build.dag.yaml`. This file holds the reasoning only (planning C1, C13).

## Why this order

- **S**: the 16 specs, first. Agents build from their contracts, never from guesses.
- **F0**: the harness. The loop, agents, hooks and checks have to exist before any feature runs through them.
- **F1**: design (research, catalogues, directions, kit, screens). The screens are signed before the API is fixed,
  so the contract serves what the screens show.
- **F2** (alongside F1): the skeleton, deployed and working. Every seam and the live infrastructure are proven
  early, so the first deploy isn't a headache at the end.
- **AC**: the api-contract is confirmed against the signed screens. It is one diff David reads, and F3 waits for it.
- **F3**: users and resources. The first node built from the kit; it owns audit writes, busy writes, the session
  cache, idempotency and A11Y-1.
- **F4**: bookings, BOOK-1 in the database, alternatives, blocks and the date field.
- **F5**: constraints and the rules preview.
- **F6**: utilisation and activity history. Both read data that F3–F5 write.
- **F7**: the assistant. It calls the same services as the controllers, so it comes after them.
- **F8**: polish (check-in and the calendar invite, both cuttable).
- **F9**: handover (README, live link, video). Always last.

## Rule map notes

The placement notes are in planning C9:
- UX-2, UX-3, API-5 and A11Y-1 are on F3, the first node built from the kit;
- UX-1 is on F4, which has the first date entry;
- AUDIT-1 is on F3, and every later node touches it;
- BOOK-3 is on F5, with the constraints;
- HAND-5 is F9's only cuttable rule.

60 rule IDs, each placed once.

## Cut order and checkpoints

`HAND-5, BOOK-7, CON-9, BOOK-8, CON-11, BOOK-10, AGENT-7, AGENT-5`.

At each loop node's start, the main session compares the hours left (`deadline − now − 4 h reserve`) with the budgets
not yet done. If they don't fit, it proposes the next cut and David rules (planning C7, Q20).

## Risks

- **The deadline.** The critical path from F0 is 31 h of budget: 3 + 10 + 0.5 + 2.5 + 3 + 3 + 2 + 3 + 2 + 2.
  - F1 (10 h, realistically 12–18 h of wall time) is on it.
  - The first lever is the cut order. The second is drawing the admin screens straight from the kit in F3+ instead
    of as signed mockups.
- **Hosting.** Render free sleeps after 15 min (handled by keep-warm on `/health`). Neon free has 100 CU-hours a
  month, so `/health` never touches the database.
- **Render `checksPass` on `live`.** F2 proves it, and the fallback (CI also triggers on `live`) is ready.
- **The OpenAI SDK's experimental Responses client.** It is pinned, and confined to one adapter behind `IChatModel`.

## Rulings

- 2026-11-17, David: Q1–Q21 answered one at a time (requirements §7). "approve counts for all specs": approving
  this plan approves all 16 specs.
- 2026-11-19, David: "Yes approve" (B5 RULE CHANGE, finding F4/1). F4 seeds data-model C10's bookings with
  seed.json's ids (past, future, cancelled with reasons, the Kew block) and their audit entries, so F4's e2e reads
  them; DATA-2 moves into F4's touches. Catering lines and F6's utilisation shaping and acceptance stay in F6.
- 2026-11-19, David: "Proceed with recommendations" (B5 SPEC FIX and RULE CHANGE, finding F4/4; findings F4/5 and
  F4/6 option A). F4/4: api-contract C8.6's `status` takes a comma-separated list of C9 wire values, unknown → 400,
  and the retire preview asks for `Active,Pending` (criteria F4-4.1–F4-4.5). F4/5: the my-bookings `cancelled`
  parity state moves to F6 with its catering names; F4 keeps the BOOK-4 cancellation test. F4/6: a new node before
  F5 builds the app-shell (skip link, header, nav); F4 leaves the my-bookings `loading` focus line to that node.
  Correction, same day (orchestrator, told to David): F4/5's investigator found that no later node carries
  my-bookings' booking-list (F6 lists neither), so moving the cancelled state would need a DAG change and leave
  BOOK-4's history state unchecked. F4/5 instead follows its test-only fix (kind brief): the cancelled reach reads
  the real seeded API and fills only `items[].catering` from seed.json (F4-5.1–F4-5.3); the catering ruling stands,
  and the node that seeds catering removes the fill. David may still choose the deferral.
- 2026-11-19, David: "Proceed with recommendations" (B5 SPEC FIX and RULE CHANGE, findings F4/8 and F4/10). F4/8:
  `PUT /api/bookings/{id}` on a block is 409 RES-5 with the pinned words (api-contract C2.8, C4, C8.3); the
  booking page shows no change form for a block (F4-8.1–F4-8.5). F4/10, option A: `startsAfterNow=true` on the
  bookings list, the retire preview sends it with no `from`, and "future" means "starts after now" on both the
  preview and `affectedBookings` (F4-10.1–F4-10.4).

## F10: Skeleton live

> yes plan-feature

David's words, 2026-11-18, approving the main session's proposal, which read: "Skeleton live: CI green on main and
the skeleton released to Render + Neon, finishing F2's unmet acceptance lines (CI green on main; render.yaml on
branch live, released to live; demo-picker sign-in as Admin and as Member and the seeded resources on the live URL;
/health 200 without the database; deployment C20 proofs including #9). CI on main fails with a workflow file
issue: the e2e job's if uses hashFiles at job level."

Why a node and not a bug: `/plan-bug` refused (no rule ID covers CI; the requirement is §4 prose, "Deploy the
walking skeleton first", and F2's acceptance). F2 was signed off and merged with these acceptance lines unproven:
its QA ran against a local app, the push was blocked, and the main session did not flag the gap at sign-off.

Existing: requirements.md:191 ("Deploy the walking skeleton first"), F2 acceptance (DAG), deployment C20/C21.
Findings F2/2, F2/4, F2/6 touch CI or deploy and are fixed; none covers this.

Rules: none new. The work proves rules and contracts already decided (deployment C2-C21, HAND-2's live link).
Rejected alternative: tag the CI bug with HAND-2 and run /plan-bug. Rejected because HAND-2 is F9's rule and the
symptom does not break its wording; forcing it would make the trail lie about which rule failed.

## bug1

Opened by the orchestrator from CI on main (branching C5 step 5), 2026-11-19. Failing step: job `e2e`, step
`npm run e2e` in `tests/Aries.Bookings.Web.UiCheck`, run https://github.com/dpmorgandev/aries-bookings-app/actions/runs/44450638491
on d74780c (merge of F10), 10 of 99 failed:

> admin-users · ready, busy, success, violation, confirm, deactivated · 390: toHaveScreenshot failed, "Expected an
> image 390px by 866px, received 390px by 899px" (each 33 px taller than its baseline, 10-13% of pixels differ).
> admin-resource · busy, success, confirm · 390: "locator.click: Test timeout of 30000ms exceeded".
> A11Y-1 · admin-resource · axe (1440): "locator.click: Test timeout of 540000ms exceeded".
> The app log also shows one "fail: Microsoft.EntityFrameworkCore.Database.Transaction[20205] An error occurred
> using a transaction."

Rule: A11Y-1 (checked by the UI check), owned by F3. Introduced: the baselines were made in F3's QA (94e2c10) with
the app on the Windows host and the browser in the Playwright container; CI runs both in one Linux container. This is
the first e2e run in CI (before F10 the workflow was rejected). Local g4 runs `--ignore-snapshots`, so no gate compares
baselines. Related findings: F3/2 (e2e origin not a secure context), F3/3 (g4 UiCheck run undefined; baselines only at
QA). David, 2026-11-19: "yes go with that, start plan-bug".

## bug2

Reported 2026-11-19 on the live app after the F10 release. David: "I see Not found There is no page at /login."
(the orchestrator had given him `/login`; the sign-in page is `/sign-in`). The orchestrator's symptom for the node:

> On the live app, https://aries-bookings.onrender.com/ shows "Not found" instead of taking a signed-out visitor to
> /sign-in; /login also shows "Not found · There is no page at /login."

Rule: USER-2 ("so reviewers can try both roles in one click"), owned by F2. web-architecture C5: `/sign-in` is public
and every other route has `authGuard`, which sends a signed-out visitor to `/sign-in?returnUrl=…`. The route table has
no `''` route, so `/` falls to the unguarded `**` not-found route. Introduced in 9b68d42 (F3, `app.routes.ts`).
EXISTING: none. `/login` is not a route any contract names; only `/` is in scope.

## F11: App shell

> "Proceed with recommendations" (David, 2026-11-19, on finding F4/6: "a new node before F5 builds the app-shell
> (skip link, header, nav)"; see Rulings above).

Date: 2026-11-19.

- EXISTING: requirements.md §7 (2026-11-18, F3 ruling 6): "an app shell [is] not built in F3; [it becomes its] own
  node after F3". docs/trace/F4/findings/6.json: no node owns the shell (key app-shell-owned-by-no-node), with
  criteria F4-6.1 to F4-6.5. docs/trace/F3/findings/7.json and F3's reviewer noted the same gap. The shell's
  behaviour is already in the contracts (design-system C7 and landmarks, web-architecture C2, C5, C5a) and in every
  signed screen's preamble snippet, so this node adds no rule and no redraw.
- Rules: none new. The node delivers contract behaviour under A11Y-1 (skip link, one main landmark, focus) and
  USER-2 (nav by role, sign-out).
- Rejected alternative: build the shell inside F4 (F4/6 option A). Rejected by David's ruling: F4 shipped without it
  and the shell gets its own review, QA and trail.
- Spec: design-system C7 says the shell is "built in app/shell/" but no node is named and the one-main rule is
  implicit. Amendment below.

## Backlog

David, 2026-11-21: "add to backlog any bugs that can be added so we have a shorter completion time - and if we can bundle the bugs into a single node that we can run when the project is completed that would be ideal". All entries below are to be planned as one node (/plan-bug or /plan-feature, David approves) after the last feature node, before F9.

- 2026-11-21 · from F5 review (security S1-S3, reviewer R4) · David: "Backlog it (Recommended)" · Input upper bounds: constraint values (minutes, days, quota) and free text (CON-6 flag, catering notes, titles, reasons) have no upper limit, and a start or end at the DateTimeOffset limits throws in the CON-4 walk, so a huge admin value or a year-0001/9999 request answers a generic 500, not 400/422. Admin-only or harmless; nothing leaks. Return through /plan-bug or /plan-feature.
- 2026-11-21 · from F5 review round 3 (reviewer R1-R3, R5-R9) and QA · David: "Backlog all (Recommended)" · Find rules-failure alert has no retry step (design-system C9); the open-hours strip draws nothing for a 00:00 close; CON-10 words 102 min as "Max 1.7 h"; BookingService keeps an F4 constructor and NoConstraintsOrCatering for old tests; IUnitOfWork.RollbackAsync is a no-op default; the constraint preview queries inside a loop (N+1); no raw-empty or null body 400 test keyed $ on F5 routes (lesson F3/14); unchanged constraint rows get a new updated_at; no test pins CON-10 words for a non-driver or mixed-case flag. Also: AUDIT-2 (F6) must filter on resource_id to find a resource's constraint entries, since their entity_id is now the constraints row id.
- 2026-11-21 · from F6 green (builder notes, orchestrator) · David: "add to backlog any bugs that can be added" · Initial web bundle 754.88 kB against the 650 kB warning budget (671 kB before F6); kit components for the icon template (3 copies), pagination (2) and the filter bar (2), the designer's call; split BookingService (availability search into its own service); BookingsController from/to use the lenient framework DateOnly binding (05/11/2026 reads as 11 May; F6's QueryDates reads exact yyyy-MM-dd); the book nudge guesses type Room before the resource read answers and re-reads for a Car; admin-bookings approvals list only the pending rows of the page shown; admin-bookings and activity filters live in signals, not the URL, so a copied link loses them.
- 2026-11-21 · from F6 FAIL-1 (findings F6/1, F6/2; builder notes) · David: "add to backlog any bugs that can be added" · A block's reason ("Refit: new screen", signed admin-bookings pages) is not on the Booking wire shape, so the block row cannot show it; core/time has no weekday helper (admin-bookings splits formatWeekdayDate's output); SeedBookings parses three row shapes with the same column helpers (a small row reader); `dotnet test --project tests/Aries.Bookings.Api.Tests` can die before any test with "a new handshake ... doesn't match the previous handshake" (dotnet run of the same project works; the gates use dotnet run); my-bookings' Past pager keeps the signed name "Pages" beside "Upcoming pages" (F6/5), and "Past pages" would read better (a signed attribute: the designer's and David's call); the parity axe runs only WCAG-tagged rules, so landmark-* best-practice rules are checked only by the app-shell journey.
- 2026-11-21 · from F6 review round 1 (security S2-S4, reviewer R3-R10) · David: "add to backlog any bugs that can be added" · A huge `page` wraps the int OFFSET (Skip) and answers 500, not 400 (ActivityRepository and the older lists); GET /api/bookings `to=9999-12-31` throws on AddDays and answers 500; UtilisationService trusts the controller's Admin attribute and never checks the actor's role; activity "Clear filters" and the empty state's "Show all activity" keep the link's entityId; the Record chip can name a booking where a resource's history was asked for (entityId also matches resource_id); the utilisation range check is a BusinessRule remapped to 400 in the controller, not a shape check; an unknown utilisation resourceId answers an untested 404; stale "null until that node" comments on smallerAlternative (AvailableResource, AvailabilityResultResponse); peakHours dayOfWeek is an ISO int the contract does not type, untested on a weekend; "Waiting for approval · N" counts the shown page's pending rows, not all; gates.log roles checks exited 2 without a --since baseline; utilisation lists active resources only, so a resource retired inside the period drops out (ask David); lazy-load the admin screens for the bundle budget; the signed admin-resource pages write history links as `?resourceId=` and the booking pages as `?booking=`, where api-contract C8.8 and the app use `entityId` (F6/8; a signed-page correction, the designer's call); the signed find nudge screen draws Hampstead 2 / 4 with a nudge, which api-contract C8.4 (< 0.5, F6/7) no longer sends: redraw or drop that line when the find nudge state is built.
- 2026-11-21 · from F6 review round 2 (reviewer R1, P2) · David: "add to backlog any bugs that can be added" · formatIfInstant's NaN check lets an impossible day roll over (2026-02-30T10:00:00Z shows as 02/03/2026 10:00, not as sent); a title that is itself a valid instant shows in London time, not as typed (security note); docs/design/research/data-states.md:149 still marks the nudge edge NEEDS CLARIFICATION, now settled by C8.4 (< 0.5).
- 2026-11-21 · from F6 review round 3 (reviewer R1, R2, P2) · David: "add to backlog any bugs that can be added" · book.html:266 the nudgeProblem branch still draws the nudge region beside a 422, 409 or success when the availability read failed; book.ts:265 submit() clears problem() before the POST, so the nudge returns while a write is in flight and on a client-side shape error. Hide the nudge outside its signed state on both paths and add absence tests (busy, invalid, nudge-error then refusal).
- 2026-11-21 · from F7 green and refactor (builder and designer notes) · David: "add to backlog any bugs that can be added" · Kit components for the inline-alert (6 copies in the assistant panel, now one template) and the clash-panel (book and the panel), a twelfth component needs David's yes; the panel does not move focus into itself on open; a misunderstood reply has no wire flag, so the signed "Needs more detail" note is not drawn; a clash alternative in the panel opens /book with the slot instead of booking from the panel; the signed "Open these entries in Activity" and "Open this period in Utilisation" Sources links are not drawn (the turn's navigate opens them); a citation links to /activity?entryId=<id>, which the activity API does not filter on (the page shows the unfiltered list); the panel's data-comp stays "side (1440)" at 390; CancelBooking card words ("Cancel booking", "Confirm cancellation", confirmed "Cancelled") and a confirmed ChangeBooking's "Booked" are unsigned (a redraw); the stylekit snippet proposal-card/confirmed.html links "Open in my bookings" to /bookings where the signed page and the app use "Open the Kew booking" (a redraw); no fixture variant for a cancel proposal's success or refusal (F1/6); api-contract C2.8 has no assistant problem rows (cap, rate limit, turn limit, AGENT-3 no longer open, 503); the contract names IBookingsService, the code IBookingService; the initial web bundle is 802 kB against 650 kB (756 kB before F7's green); the OpenAI adapter is proved only against hand-written Responses JSON, so re-record it from a live call.
- 2026-11-21 · from F7 review round 1 (reviewer R3-R10, security S1-S5, P2) · David: "add to backlog any bugs that can be added" · The use-case USER-2 words ("Your role can't use this…") differ from the REST role check's ("…use this route…") and no test pins either (assistant C2.1); confirm and reject check Pending, then write, then set the status, so two simultaneous confirmations both run and the loser's BOOK-1 can overwrite Confirmed with Failed (claim the proposal first; reviewer R4, security S2); Conversation.Sent(count) drops the first N notes, not this turn's, under concurrent messages; the new FK fk_audit_entries_assistant_message has no backfill, so a database seeded before the seed's assistant-message row refuses the migration (check live before release); no test changes a booking that has catering through the assistant (the second preview that keeps the order is unproved); the web ProposalStatus and the kit's refused state handle 'Expired', which the server never sends; AssistantOptions is a positional record holding ApiKey, so its ToString would print the key if ever logged; MonotonicGuid exists only for a test helper's ordering; starting conversations has no per-user cap (in-memory, 2 h each); the daily caps count before the message is recorded, so in-flight messages can pass them; the confirmed summary omits the title, cancel reason and catering notes the model chose; a failed confirmation's rule detail goes back as a developer message, not tool data; StoredOutputEnabled keeps user text and admin reads at OpenAI (README residual risk, C10.5).
- 2026-11-21 · from F7 review round 2 (reviewer R1, P2) · David: "add to backlog any bugs that can be added" · ModelSqlLineEndingTests carry Rule AUDIT-4 though they test EF model and snapshot plumbing; keep only the Finding trait so they do not count toward AUDIT-4 in the ratchet.
- 2026-11-21 · from F7 QA (P2) · David: "add to backlog any bugs that can be added" · the assistant once proposed the Board Room with an id that does not exist (RES-1 back, qa Q11c; the same words a moment later proposed it, Q11e): give the booking tools short resource refs (R1…) or resolve by name, so the model never copies a 36-character id.
- 2026-11-21 · from F7 QA (P2) · list_resources returns no features, so "which rooms have a screen?" gets "I can't tell" (qa Q27); add features to its items.
- 2026-11-21 · from F7 QA (P2, test) · Postman "F7 assistant / AGENT-6 · the rest of the app answers, key or not: resources → 200" asserts an array; /api/resources answers a page {items, …}.
- 2026-11-21 · from F7 QA (P2) · instructions.md: the example "[U1]" was copied into a reply with no utilisation rows cited (qa Q17; the panel shows it as plain text, assistant C6.2); "last week" was read as the current week (qa Q18); a Member asking about others' activity is told "no recorded cancellations" rather than that he sees only his own (qa Q19b).
- 2026-11-21 · from the live walkthrough after F7 (P2) · the assistant panel: Enter adds a newline instead of sending, and at a short window height (about 540 px) the Send button sits below the fold.
- 2026-11-21 · from the live walkthrough after F7 (P2) · proposal cards collect at the end of the conversation log instead of under the reply that made them (the first booking's card moved below the second reply).
- 2026-11-21 · from the live walkthrough after F7 (P2) · after "Confirm cancellation" in the panel, the booking page already open behind it still shows Confirmed until reloaded.
- 2026-11-21 · from the live walkthrough after F7 (P2) · Activity opened by the assistant with a resource id as entityId labels the filter chip "Record: Board Room 23/11/2026 15:00–17:00" (one booking) though the filter is the whole room.
- 2026-11-22 · from F8 review round 1 (P2, reviewer R4) · the .ics fold tests use near-ASCII text, so a writer folding at 75 UTF-16 chars would also pass; add a case with a multi-octet character at octet 74–76 (api-contract C8.6.2.2).
- 2026-11-22 · from F8 review round 1 (P2, reviewer R5) · no test pins the release job's first run one interval after host start; the host-start test checks only ended bookings, which a run never releases anyway (C8.6.1.3).
- 2026-11-22 · from F8 review round 1 (P2, reviewer R6) · the invite's DTSTAMP is read from TimeProvider in BookingsController, not in the use case (architecture C6).
- 2026-11-22 · from F8 review round 1 (P2, reviewer R7) · RuleViolation gained a Title, so the domain holds C2.8 titles that belong to ProblemCatalog (architecture C3, C5.3).
- 2026-11-22 · from F8 review round 1 (P2, reviewer R8) · the release loop cancels catering with one query per due booking (no N+1).
- 2026-11-22 · from F8 review round 1 (P2, reviewer R9) · my-bookings decides the check-in window, ownership, type and status on the client; an API-computed "can check in" field would move BOOK-7 out of the component (web-architecture C4.3).
- 2026-11-22 · from F8 review round 1 (P2, reviewer R10) · the my-bookings check-in region lists every row with releasedAt, with no owner or age check, so an admin's list or old past pages fill it with Released lines.
- 2026-11-22 · from F8 review round 1 (P2, reviewer R11) · a 422 BOOK-7 on check-in shows as an inline alert, not ab-violation-list over violations[] (web-architecture C7).
- 2026-11-22 · from F8 review round 1 (P2, reviewer R12) · Content-Disposition writes the filename unquoted (plus filename*); C8.6.2.1 gives it quoted, and the test accepts both.
- 2026-11-22 · from F8 review round 1 (P2, reviewer R13) · the kit's Booking keeps checkedInAt and releasedAt optional with a stale comment now core/api carries both (designer's).
- 2026-11-22 · from F8 review round 1 (P2, security S1) · the .ics escaping covers backslash, ; , CR and LF only; other control characters (VT, FF, NEL, U+2028/9, NUL) in a title or location pass through.
- 2026-11-22 · from F8 review round 1 (P2, security S2) · ReleaseDueAsync never checks its actor is Actor.System; only the hosted service calls it today.
- 2026-11-22 · from F8 green web (P2) · the booking page keeps the previous booking's change, cancel and history regions on screen while the next id loads or fails.
- 2026-11-22 · from F8 green web (P2) · the check-in window is read only when the lists load; a window that opens while the page is open shows after the next read (a once-a-minute tick would fix it).
- 2026-11-22 · from F8 review round 2 (P2, security S2, repeat of round 1 S2) · ReleaseDueAsync still never checks actor.IsSystem.
- 2026-11-22 · from F8 review round 3 (P2, reviewer R1) · ReleaseRunFailureTests' test named '..._logs_one_Error_with_its_exception_and_no_secret_...' now asserts Exception is null: rename it to say the redacted text.

- 2026-11-22 · from bug3 review round 1 (P2, reviewer R3) · A new, unsigned inline alert in the filters region says 'The resource’s name didn’t load.'. No spec covers it, and it also shows when entityId is a booking, where no resource was asked for.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R5) · Backfilled messages hold '(this message was not recorded)', and Activity shows that as Asked: “(this message was not recorded)”. The words are unsigned, and the migration test never reads them.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R6) · The panel height assumes a one-row bar of 3rem + 1px, but the bar can wrap (flex-wrap, :181). If it wraps (narrow desktop, Admin nav, zoom), Send drops below the window. Untested.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R7) · The panel's height is driven by a scroll-linked CSS animation. C6 doesn't list this use of animation, and reduced motion (tokens.css) doesn't reach it. No visible motion results.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R8) · The narrowing note says 'a Member can read only your own activity' while it talks about 'the person'. The wording mixes 'you' and 'the person' so that it contains the test's substring.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R9) · The CON-3 cap says 'at most 3652058 days ahead, as far as the calendar goes', but only about 2.9M days remain from today, and the number has no separator.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R10) · The resources-problem alert moved out of the proposal region into a bare section with no data-region, so it now sits outside every signed region of the panel.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R11) · A NUL in a booking title still gets a 500 (Postgres 22021) on create. Brief 05 says it 'goes to the Backlog', but no Backlog line at HEAD records it.
- 2026-11-22 · from bug3 review round 1 (P2, reviewer R12) · IsSystem uses record value equality, so any Actor with the same values as System (empty user id, Member, System channel, no message) counts. The doc says 'System itself'.
- 2026-11-22 · from bug3 review round 1 (P2, security S3) · AlternativesAsync does day.AddDays(1) on the asked start's date. A start on 31/12/9999 with a clash or only CON-4..7 refusals throws a 500. BookingAlternatives was fixed; this was not.
- 2026-11-22 · from bug3 review round 1 (P2, security S4) · End.AddMinutes(buffer) in Opened (and line 570 in Rescheduled) overflows for an end at the calendar's last quarter hour with a buffer of 15+ minutes: an unhandled exception, so a 500.
- 2026-11-22 · from bug3 review round 1 (P2, security S5) · Escape's line-break set omits U+001C to U+001E, which some readers (for example Python's splitlines) treat as line boundaries. Other control characters also pass through raw.
- 2026-11-22 · from bug3 green api (out of scope as briefed) · a NUL in free text (a booking title) answers 500 (Postgres 22021) instead of a 400.

- 2026-11-22 · from bug3 review round 2 (P2, reviewer R1) · RollbackAfterFailureAsync catches Exception and drops it with no log and no rethrow, so a failed rollback leaves no trace at all.
- 2026-11-22 · from bug3 review round 2 (P2, reviewer R2) · The claim release uses a bare catch { ReleaseClaim(); throw; }. UnderUserLockAsync (BookingService.cs:255) uses the same catch-all-and-rethrow shape.
- 2026-11-22 · from bug3 review round 2 (P2, reviewer R3) · The summary says the rethrown exception is 'the one architecture C10 answers 500 for'. C10 is configuration and secrets. The 500 path is architecture C5 item 5.
- 2026-11-22 · from bug3 review round 2 (P2, security S1) · ReplaceAsync takes over an abandoned key row with no check that it is still the abandoned one, so two simultaneous retries can both get Reserved and both write.

## bug3

2026-11-22. The Backlog bundle. David, 2026-11-21: "if we can bundle the bugs into a single node that we can run when
the project is completed that would be ideal"; scope ruled 2026-11-22: "User-facing + safety (Recommended)". The
symptoms, as recorded in the Backlog above (each line there is the verbatim source):

> 1. Assistant panel: Enter adds a newline instead of sending; at about 540 px high the Send button sits below the fold.
> 2. Proposal cards collect at the end of the conversation log instead of under the reply that made them.
> 3. After "Confirm cancellation" in the panel, the booking page already open behind it still shows Confirmed.
> 4. Activity opened with a resource id as entityId labels the chip "Record: Board Room 23/11/2026 15:00–17:00".
> 5. A huge `page` wraps the OFFSET and answers 500; GET /api/bookings `to=9999-12-31` answers 500; a start or end at the
>    DateTimeOffset limits throws in the CON-4 walk (500); constraint values and free text have no upper bound.
> 6. Two simultaneous confirmations of one proposal both run; the loser's BOOK-1 can overwrite Confirmed with Failed.
> 7. fk_audit_entries_assistant_message has no backfill, so a database seeded before the seed's assistant-message row
>    refuses the migration (check live before release).
> 8. The assistant copies 36-character resource ids (RES-1 once); list_resources has no features ("I can't tell");
>    "last week" read as this week; a Member asking about others' activity is told "no recorded cancellations".
> 9. BookingsController from/to use the lenient DateOnly binding: 05/11/2026 reads as 11 May.
> 10. book: the nudge region draws beside a 422, 409 or success, and returns while a write is in flight.
> 11. my-bookings' check-in region lists every row with releasedAt, no owner or age check; the booking page keeps the
>     previous booking's change, cancel and history regions while the next id loads or fails.
> 12. The .ics escaping lets VT, FF, NEL, U+2028/9 and NUL through in a title or location.
> 13. ReleaseDueAsync never checks its actor is Actor.System.
> 14. AssistantOptions is a positional record holding ApiKey, so its ToString would print the key if logged.
> 15. Postman "F7 assistant / AGENT-6 … resources → 200" asserts an array; /api/resources answers a page.

Rules and owners (the node that wrote the code is the one each Backlog line names): 1–3 AGENT-1, AGENT-3, AGENT-4,
A11Y-1 (F7) · 4 AUDIT-2 (F6) · 5 API-3 (F2), API-4 (F6) · 6 AGENT-3 (F7) · 7 AUDIT-4 (F7) · 8 AGENT-1, AGENT-5 (F7) · 9
UX-1 (F4) · 10 UTIL-4 (F6) · 11 BOOK-7, BOOK-6 (F8, F4) · 12 BOOK-8 (F8) · 13 BOOK-7 (F8) · 14 AGENT-6 (F7) · 15 AGENT-6
(F7). Introducing commits are not blamed line by line for a bundle of fifteen; the red step's reproductions pin each.
EXISTING: bug1 fixed A11Y-1 (CI baselines), not this cause, so 1 is not a regression of bug1; related fixed findings
F5/2 and F6/6 (date limits), F6/7 and F6/10 (the nudge). Everything else in the Backlog stays out and is listed in
the README as known limits.
