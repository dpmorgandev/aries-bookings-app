# 09 · web-tester · F11 · red · round 3 (finding F11/3)

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 0747107)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The node's acceptance is unchanged (`01-web-tester.md`). This round answers finding F11/3
(`docs/trace/F11/findings/3.json`, kind `test`), criteria all `tightens`:

- F11-3.1 (A11Y-1): with Sam already holding a booking beyond the seed's, `app-shell.spec.ts:98` at 390 passes its
  reach without counting cards (both GET /api/bookings reads answered 200; first upcoming card links to
  /bookings/00000000-0000-4000-8000-400000000838; first past card links to /bookings/00000000-0000-4000-8000-400000000774),
  and the skip link, Enter, then Tab to the booking list's first control (the 838 card's link), not a Primary nav link.
- F11-3.2 (USER-2): with Sam's upcoming list at 6 (seed 4, a Thames booking, a cancelled Focus Pod 2),
  `app-shell.spec.ts:133` passes its reach on the same anchors, and every sign-out check stays as it is.
- F11-3.3 (A11Y-1): in the full run (workers 2, either file order) none of the four app-shell journeys (:66, :80,
  :98, :133) has an exact card total in its reach, and all four pass; 195 passed, 0 failed.

## Task

Two phases. **Stop after phase 1 and reply**; the orchestrator commits red and then messages you for phase 2.

**Phase 1 (red):** make the order dependence deterministic so the current reach fails every run. In
`journeys/app-shell.spec.ts` only, before the app-shell tests read /bookings, write one booking for Sam through the
API (POST /api/bookings with a demo session for Sam) in a slot no other journey or parity test uses (read
`journeys/*.spec.ts` and `parity/*` to pick it; not Thames 24/11 13:00-14:00 and not Focus Pod 2 24/11 15:00-16:00),
on or after 24/11/2026 so the seed anchors 838 and 774 stay first. Find the write by its id, as playwright.config.ts
:54-57 asks. Keep the exact count of 9 for now. Run the four app-shell journeys and show they fail on the count
(expected 9, received 10), and that `clash-alternative` and `member-books` still pass in a full journeys run.

**Phase 2 (after the orchestrator's message):** replace the exact counts in `samOnMyBookings` and the sign-out
test's reach with the finding's anchors (both reads 200 within READ_LIMIT with named errors; 838 first upcoming; 774
first past). Keep every later assertion; correct the header comment at :7-11. Prove with the full
`npm run e2e -- --ignore-snapshots` (workers 2).

Only `tests/Aries.Bookings.Web.UiCheck/journeys/app-shell.spec.ts` changes. Nothing staged or committed.

## Lessons from earlier features

- F11/3: Never wait on an exact total of cards in a list that other journeys on the shared seeded database also write to; wait for the reads to answer and for seed anchors no journey can move, and prove it with a run where another write lands first, since --workers=1 runs files alphabetically.
- F11/2: When an e2e sign-in stall comes back after a host-filter scanning exception, look in the filter's own log for loopback requests on a 10 s grid before you suspect app code, because a scanning exception does not take loopback out of the filter's path.
- bug2/4: Give every e2e wait on a real API call its own limit and a named error, and log each request and the database in the run folder, so a stall names its layer instead of reading as a 30 s test timeout.
- F3/5: Reset focus to the top of the document before an accessibility Tab check, so it measures the page and not where the last click left focus.

## Reply: one JSON object as your agent file says
