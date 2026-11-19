# 46 · api-tester · F3 · red-api · round 1 · finding F3/13

Node: F3 · Users and resources
Worktree: .claude/worktrees/F3 (HEAD ca1a433)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-1 | MUST | Admins add users | Name, email (unique, case-insensitive, else **409**), role `Admin` or `Member`. |
| USER-3 | SHOULD | Deactivate, never delete | A deactivated user can't sign in (401) or make any change (403); their history stays. *Benefit:* utilisation history stays true. |
| RES-1 | MUST | Admins add resources | Name (unique per type), type (`Room`, `Car`, `Catering`, extensible), location, description, and type-specific attributes: rooms have seats and features (screen, VC, whiteboard); cars have seats and a plate. |
| RES-2 | MUST | Admins edit and retire resources | Retiring blocks new bookings; existing future bookings are listed for the admin to cancel or keep. History stays. |
| AUDIT-1 | MUST | Every change is recorded | One append-only entry per write: **who** (the signed-in user, and on whose behalf for BOOK-10), **when** (UTC instant from `TimeProvider`), **what** (action, entity, and the fields before → after), **why** (the reason given; required for admin cancellations, blocks and retirements, optional otherwise), and **how** (channel: UI, API, assistant, or system for seed data and BOOK-7's auto-release). Written by the Services layer **in the same transaction** as the change, so the history can't drift from the data. Never edited or deleted. *Benefit:* the company can answer "who cancelled the board-room booking and why" without asking around. |
| UX-2 | MUST | Writes are confirmed before they show | The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state. |
| UX-3 | SHOULD | Reference data is cached in the session | Signed-in user, resources, rules and catering items are held in memory and cleared on any write; availability, bookings and activity are always fetched fresh. No server-side cache. |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |

USER-2 and UX-1 are touched: add web specs where the F3 screens show them.

## Acceptance

- Every write in F3 records an AUDIT-1 entry in the same transaction.
- The one en-GB time helper shows dd/mm/yyyy and 24-hour time under an en-US browser locale.
- Every write control is disabled and busy while in flight; the list shows the new row only after the server
  confirms.
- The signed-in user and the resources list are cached in the session and cleared on any write.
- `POST /api/users` and `POST /api/resources`: the same `Idempotency-Key` and body returns the first response; a
  different body is 422 `idempotency-key-reused`.
- The UI check's axe pass (WCAG 2.2 AA) is clean on every F3 screen.


## Task

Red for finding F3/13 (`docs/trace/F3/findings/13.json`, code · api, `open`); read its root cause, `proposed_fix` and
acceptance, and api-contract C1.2 and C2.6 in `docs/contracts/api-contract.md`. A 400 shape error is keyed by JSON
path (`$.reason`), and a refused body reports only the formatter's `$.<field>` error; today the wire carries the C#
name (`Reason`) and a stray `request` key, and the tests pass because `Problem.NamesField` matches a case-insensitive
substring.

- In `tests/Aries.Bookings.Api.Tests/Support/Problem.cs`, make `NamesField` an exact, case-sensitive key match and add
  a helper that asserts the complete set of `errors{}` keys. Move every caller to the exact key: `$.<camelCase>` for
  body fields, the wire name for query and header errors (`pageSize`, `colour`, `Idempotency-Key`). That includes
  the F2 sessions and demo-sessions 400 tests the finding lists; never loosen an assertion.
- Write F3-13.1 to F3-13.8 as Api tests (real Postgres) with the exact key sets the criteria give. 13.1 to 13.7 fail
  on HEAD; 13.8 passes on HEAD as a guard (query keys are already wire names): name it.
- If any Postman request asserts an `errors` key, change it to the same exact key.

Trait `Rule` as each criterion's `rule_id` says. Change only tests and Postman; nothing staged or committed.
`dotnet build Aries.Bookings.sln -warnaserror` and `dotnet format Aries.Bookings.sln --verify-no-changes` exit 0.
Run `dotnet run --project tests/Aries.Bookings.Api.Tests` (Docker is running) and report every failing test on HEAD
with its reason; each must fail on an assertion about the keys, not on set-up.

## Lessons from earlier features

- F3/13 (this node): Build every 400 through the one Api/Errors/ValidationProblems.cs factory (errors{} keyed `$.<camelCase>` for body fields, wire names for query and header), and assert the exact errors{} key set, never a case-insensitive substring.
- F3/12 (this node): When a fix adds or removes a status on a route, brief the tester to update the C10.2 OpenAPI route-table test and the builder to update that action's [ProducesResponseType] list (C7) in the same round.
- F3/11 (this node): Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
- F3/10 (this node): Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.
- F3/9 (this node): Refuse an admin's write on their own account that removes their admin access (deactivation, Admin to Member) with 422 in Services by comparing the target id with actor.UserId, and pin the detail words in the contract.
- F3/8 (this node): Pin every write route's request body in api-contract C8, check web request bodies with exact equality, and give each edit form one UiCheck save against the real API.
- F3/7 (this node): Build each state's page header from that state's signed page, not from ready, and check that a refused state still has a link out.
- F3/6 (this node): In parity check 4, measure a component inside a sideways-scrolling frame (k-data-table) against that frame after scrolling it into view, and keep the page-level no-sideways-scroll check as the hard limit.
- F3/5 (this node): Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.
- F3/4 (this node): Pin any API detail that a signed screen shows word for word in api-contract, and mock the web's unit tests with the API's real problem body, not invented words.

## Reply: one JSON object as your agent file says
