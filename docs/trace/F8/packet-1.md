# Review packet 1 · F8 · Polish, check-in, calendar invite

HEAD b9385ec56c119ebe58feb4bc4d868b8f1b97e86d · main ed353a5 · merge-base ed353a5

## Rule rows


| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |

## Acceptance (the node's, from the DAG)

```yaml
- id: F8
  title: 'Polish, check-in, calendar invite'
  kind: feature
  owner: loop
  depends_on: [F7]
  rules: []
  cuttable: [BOOK-8, BOOK-7]
  touches: []
  fixes: []
  design: false
  screens: [my-bookings, booking]
  regions_in_scope: [check-in, calendar-invite]
  gates: []
  release: false
  parallel_safe: false
  migrations: true
  budget: 2h
  status: in_progress
  attempts: 1
  signed_off: null
  cut: []
  acceptance: ['every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state']
```

## Rulings in this node (David)

371:- 2026-11-21 · F8 · David: "Yes, as proposed (Recommended)" · SPEC FIX: api-contract C8.6 decides BOOK-7 and BOOK-8. Check-in (owner, room, Confirmed) is open from 15 min before to 15 min after start, 409 BOOK-7 twice, 422 BOOK-7 outside the window, a car or not Confirmed; a once-a-minute hosted job releases unchecked Confirmed room bookings 15 min after start (status Released, slot freed, catering cancelled, one booking.released entry, channel System; cars never); Booking gains releasedAt beside checkedInAt (the signed "Released 10:30" line; added by Claude to serve the signed screens, named to David). The .ics invite: one VEVENT per C8.6.2, Block 404, another member's 403 BOOK-4.
372:- 2026-11-21 · F8 · David: "Only bookings still running (Recommended)" · SPEC FIX: api-contract C8.6.1.3 releases only a Confirmed unchecked room booking that is still running (start + 15 min < now < end, strict), so an ended booking is never released (seed and live history keep their rows) and a check-in at exactly start + 15 min wins; the job never runs at host start-up. Raised by the F8 api-tester (711 seeded past bookings would have been released).
373:- 2026-11-22 · F8 · David: "Yes, as proposed (Recommended)" · SPEC FIX: api-contract C2.8 gains the check-in rows (409 BOOK-7 twice, 422 BOOK-7 too early, too late, a car, not Confirmed; 403 BOOK-4 another user's check-in), and the 403 BOOK-4 {verb} list adds "download the invite for". Claude added one detail beyond the preview: a Block on check-in uses the not-Confirmed row with "a block" as {status}. Raised by the F8 web-tester.
374:- 2026-11-22 · F8 · David: "Data decides (Recommended)" · SCREEN RULING: my-bookings check-in shows on every row that qualifies (owner, Confirmed room booking, inside the window) in every state, the signed cancelled state included; booking calendar-invite shows on every loaded Booking page except a Block, cancelled, released, loading, error and forbidden. The baselines this changes need a baseline: ruling at QA.

## Findings in this node

- docs/trace/F8/findings/1.json · test · api-test-counts-shared-class-db-list-against-own-insert-total · fixed
- Orchestrator rulings (gates.log): two USER-2-only 401 tests pass in red (the fallback auth policy), named in the red api commit; one F6/10 absence guard passes in red web by design; the api-tester's roles baseline file was missing, so scope was checked over the whole tree (all orchestrator work committed first); the release instant is kept in cancelled_at for Released rows (no migration; the wire shows releasedAt, cancelledAt null); the designer built the kit's released card (web-builder cannot write the kit), kit fields stay optional until core/api had them; audit-kit 11/11 with no CSS change, its rewrites equal HEAD ignoring line endings and were restored, so gD was not due; a B1 test defect (setInput with the same id) went back to the web-tester; finding F8/1 (kind test, F5's F5_2_5 counted a shared class database) fixed by the api-tester; the refactor ran after a first gates pass and all gates re-ran on it.
- David's screen ruling "Data decides" widens where check-in and the invite link show, so more baselines change at QA (baseline: rulings).
- P2 findings from this review go to docs/plans/build.plan.md, Backlog (none recorded yet for F8).

## Lessons from earlier features


- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.

## Commits

```text
b9385ec trace(F8): gates g1-g6 pass after refactor
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

15574dc refactor(F8): BookingAttendance out of BookingService; Booking.With for copies
Node: F8
Step: refactor
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

c4f672c plan(F8): api-builder refactor prompt
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

910f29d trace(F8): gates g1-g6 pass, finding 1 fixed
Node: F8
Step: work
Finding: F8/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

245f0b5 test(F8): F5_2_5 finds its own rooms by id, not by a total count
Node: F8
Step: red
Rule: RES-3
Rule: CON-4
Finding: F8/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

a63a8e8 trace(F8): finding 1 (test: F5_2_5 counts the shared class database) and api-tester prompt
Node: F8
Step: work
Finding: F8/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

43e0cb1 plan(F8): investigator prompt for finding 1
Node: F8
Step: work
Finding: F8/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

5e5b7df docs(context): f8-finding-1
Node: F8
Step: work

a498066 trace(F8): finding 1 evidence (g3, F5_2_5 room count)
Node: F8
Step: work
Finding: F8/1
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

8a626b2 test(F8): reach the cancelled 820 through the cancel flow
B1: setInput with the same id fired no re-read, so no build could pass it. Assertions unchanged. Vitest 616/616 on 33c38dc plus this.
Node: F8
Step: red
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

0b85f6d plan(F8): web-tester prompt for the same-id test defect
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

33c38dc feat(F8): green web
Node: F8
Step: green
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

771cfc2 plan(F8): web-builder prompt
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

ae92205 feat(F8): kit released booking card
Node: F8
Step: green
Rule: BOOK-7
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

6f2f3b9 plan(F8): designer prompt (kit released card)
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

db0531e feat(F8): green api
Node: F8
Step: green
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

5c6f34c plan(F8): api-builder prompt
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

ffd6371 test(F8): red web after C2.8 words and the data-decides ruling
Node: F8
Step: red
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

5d347b9 plan(F8): screen ruling and web-tester prompt after it
David: "Data decides (Recommended)" for where check-in and the invite link show.
Node: F8
Step: work
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

3b9f505 spec(F8): C2.8 check-in problem words
Node: F8
Step: work
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

ecacaa0 test(F8): red web
Node: F8
Step: red
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

052223c plan(F8): web-tester prompt
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

f1e5972 test(F8): red api
Node: F8
Step: red
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

d936dce plan(F8): api-tester prompt after SPEC FIX 2
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

20efea3 spec(F8): auto-release touches only bookings still running
Node: F8
Step: work
Rule: BOOK-7
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

48af997 plan(F8): api-tester prompt
Node: F8
Step: work
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

35b2b5d spec(F8): api-contract C8.6 decides check-in, auto-release and the calendar invite
Node: F8
Step: work
Rule: BOOK-7
Rule: BOOK-8
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

610b16e plan(F8): start
Lessons: F6/4, F6/10, F4/8, F4/9, F4/5, F4/7, F4/2, F3/11, F11/1, F1/5. Migration owner: F8 (only node in progress).
Node: F8
Step: start
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01VoLTmojqSGUwWoUpupbR2H

```

## gates.log

```text
2026-11-21T23:56:55Z · red-api · roles check api-tester (whole tree; no baseline file for the agent id) · exit 0 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --filter-class Aries.Bookings.Domain.Tests.Bookings.BookingCheckInTests ( total 15, fail 15 ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --filter-class Aries.Bookings.Domain.Tests.Bookings.BookingReleaseTests ( total 14, fail 14 ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Services.Tests -- --filter-class Aries.Bookings.Services.Tests.Bookings.BookingServiceCheckInTests ( total 11, fail 11 ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Services.Tests -- --filter-class Aries.Bookings.Services.Tests.Bookings.BookingServiceReleaseTests ( total 8, fail 8 ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.CheckInEndpointTests ( total 16, fail 15, pass 1: Checking_in_without_a_token_is_401_USER_2, USER-2 only, built fallback policy ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.CalendarInviteEndpointTests ( total 24, fail 23, pass 1: An_invite_without_a_token_is_401_USER_2, USER-2 only, built fallback policy ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.AutoReleaseEndpointTests ( total 11, fail 11 ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.SeededCheckInAndReleaseTests ( total 5, fail 5 ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Platform.OpenApiCheckInAndInviteTests ( total 5, fail 5 ) · exit 2 · HEAD d936dce
2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Architecture.Tests ( total 43, succeeded 43, guards ) · exit 0 · HEAD d936dce
2026-11-22T00:19:21Z · red-web · roles check web-tester (whole tree) · exit 0 · HEAD 052223c
2026-11-22T00:19:21Z · red-web · npm run build (src/Aries.Bookings.Web) · exit 0 · HEAD 052223c
2026-11-22T00:19:21Z · red-web · npm run lint · exit 0 · HEAD 052223c
2026-11-22T00:19:21Z · red-web · npm test ( 606 tests, 24 failed: the new my-bookings.check-in and booking.invite specs; 1 new absence guard passes ) · exit 1 · HEAD 052223c
2026-11-22T00:19:21Z · red-web · UiCheck not run (web guard); playwright --list loads 367 tests · n/a · HEAD 052223c
2026-11-22T00:38:28Z · red-web r2 · roles check web-tester (whole tree) · exit 0 · HEAD 5d347b9
2026-11-22T00:38:28Z · red-web r2 · npm run build · exit 0 · HEAD 5d347b9
2026-11-22T00:38:28Z · red-web r2 · npm run lint · exit 0 · HEAD 5d347b9
2026-11-22T00:38:28Z · red-web r2 · npm test ( 616 tests, 34 failed: the two F8 specs; 1 F6/10 guard passes ) · exit 1 · HEAD 5d347b9
2026-11-22T00:50:36Z · green-api · roles check api-builder (whole tree) · exit 0 · HEAD 5c6f34c
2026-11-22T00:50:36Z · green-api · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 5c6f34c
2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --filter-trait Rule=BOOK-7 ( 29/29 ) · exit 0 · HEAD 5c6f34c
2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Services.Tests -- --filter-trait Rule=BOOK-7 ( 19/19 ) · exit 0 · HEAD 5c6f34c
2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-trait Rule=BOOK-7 ( 34/34 ) · exit 0 · HEAD 5c6f34c
2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-trait Rule=BOOK-8 ( 25/25 ) · exit 0 · HEAD 5c6f34c
2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests ( 2, failed 1: F5_2_5 counts 7 rooms after F5_2_4 inserted Test Aspen 70; out of F8 scope, to g3 ) · exit 2 · HEAD 5c6f34c
2026-11-22T00:58:22Z · green-web (kit) · roles check designer (whole tree) · exit 0 · HEAD 6f2f3b9
2026-11-22T00:58:22Z · green-web (kit) · npm ci (.claude/scripts/design, its lockfile) · exit 0 · HEAD 6f2f3b9
2026-11-22T00:58:22Z · green-web (kit) · node .claude/scripts/design/audit-kit.mjs ( 11/11 pass; its rewrites equal HEAD ignoring line endings, restored ) · exit 0 · HEAD 6f2f3b9
2026-11-22T01:04:00Z · green-web · roles check web-builder (whole tree) · exit 0 · HEAD 771cfc2
2026-11-22T01:04:00Z · green-web · npm run build · exit 0 · HEAD 771cfc2
2026-11-22T01:04:00Z · green-web · npm run lint · exit 0 · HEAD 771cfc2
2026-11-22T01:04:00Z · green-web · npm test ( 615/616; 1 fail: booking.invite 'moving from 820 to its cancelled read', a test defect: setInput with the same id fires no re-read; to the web-tester, B1 ) · exit 1 · HEAD 771cfc2
2026-11-22T01:06:49Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 8a626b2
2026-11-22T01:07:07Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 8a626b2
2026-11-22T01:07:13Z · g1 · npm run lint (node@24) · exit 0 · HEAD 8a626b2
2026-11-22T01:07:21Z · g1 · npm run build (node@24) · exit 0 · HEAD 8a626b2
2026-11-22T01:07:24Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 302 ) · exit 0 · HEAD 8a626b2
2026-11-22T01:07:28Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 274 ) · exit 0 · HEAD 8a626b2
2026-11-22T01:07:33Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 43 ) · exit 0 · HEAD 8a626b2
2026-11-22T01:07:47Z · g2 · npm test -- --reporters=json (node@24) ( Tests  616 passed (616) ) · exit 0 · HEAD 8a626b2
2026-11-22T01:07:47Z · g2 · numFailedTests in artifacts/test-results/web.json ( 0 ) · exit 0 · HEAD 8a626b2
2026-11-22T01:08:13Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 722 ) · exit 2 · HEAD 8a626b2
2026-11-22T01:18:24Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 245f0b5
2026-11-22T01:18:40Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 245f0b5
2026-11-22T01:18:47Z · g1 · npm run lint (node@24) · exit 0 · HEAD 245f0b5
2026-11-22T01:18:56Z · g1 · npm run build (node@24) · exit 0 · HEAD 245f0b5
2026-11-22T01:19:00Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 302 ) · exit 0 · HEAD 245f0b5
2026-11-22T01:19:04Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 274 ) · exit 0 · HEAD 245f0b5
2026-11-22T01:19:09Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 43 ) · exit 0 · HEAD 245f0b5
2026-11-22T01:19:24Z · g2 · npm test -- --reporters=json (node@24) ( Tests  616 passed (616) ) · exit 0 · HEAD 245f0b5
2026-11-22T01:19:25Z · g2 · numFailedTests in artifacts/test-results/web.json ( 0 ) · exit 0 · HEAD 245f0b5
2026-11-22T01:19:51Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 723 ) · exit 0 · HEAD 245f0b5
2026-11-22T01:30:39Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 369 passed (4.8m) ) · exit 0 · HEAD 245f0b5
2026-11-22T01:30:40Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 245f0b5
2026-11-22T01:30:40Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 245f0b5
2026-11-22T01:32:28Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 245f0b5
2026-11-22T01:39:46Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 15574dc
2026-11-22T01:40:03Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 15574dc
2026-11-22T01:40:16Z · g1 · npm run lint (node@24) · exit 0 · HEAD 15574dc
2026-11-22T01:40:25Z · g1 · npm run build (node@24) · exit 0 · HEAD 15574dc
2026-11-22T01:40:28Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 302 ) · exit 0 · HEAD 15574dc
2026-11-22T01:40:32Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 274 ) · exit 0 · HEAD 15574dc
2026-11-22T01:40:37Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 43 ) · exit 0 · HEAD 15574dc
2026-11-22T01:40:54Z · g2 · npm test -- --reporters=json (node@24) ( Tests  616 passed (616) ) · exit 0 · HEAD 15574dc
2026-11-22T01:40:54Z · g2 · numFailedTests in artifacts/test-results/web.json ( 0 ) · exit 0 · HEAD 15574dc
2026-11-22T01:41:20Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 723 ) · exit 0 · HEAD 15574dc
2026-11-22T01:45:52Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 369 passed (3.9m) ) · exit 0 · HEAD 15574dc
2026-11-22T01:45:52Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 15574dc
2026-11-22T01:45:52Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 15574dc
2026-11-22T01:47:38Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 15574dc
```

## Diff stat

```text
 docs/context/20261122-010931-f8-finding-1.md                                              |  53 ++++++++
 docs/contracts/api-contract.md                                                            |  45 +++++-
 docs/plans/build.dag.yaml                                                                 |   4 +-
 docs/trace/F8/findings/1-evidence.md                                                      |  21 +++
 docs/trace/F8/findings/1.json                                                             |  63 +++++++++
 docs/trace/F8/gates.log                                                                   |  73 ++++++++++
 docs/trace/F8/prompts/01-api-tester.md                                                    |  75 ++++++++++
 docs/trace/F8/prompts/02-api-tester.md                                                    |  40 ++++++
 docs/trace/F8/prompts/03-web-tester.md                                                    |  72 ++++++++++
 docs/trace/F8/prompts/04-web-tester.md                                                    |  40 ++++++
 docs/trace/F8/prompts/05-api-builder.md                                                   |  67 +++++++++
 docs/trace/F8/prompts/06-designer.md                                                      |  47 +++++++
 docs/trace/F8/prompts/07-web-builder.md                                                   |  64 +++++++++
 docs/trace/F8/prompts/08-web-tester.md                                                    |  37 +++++
 docs/trace/F8/prompts/09-investigator.md                                                  |  39 ++++++
 docs/trace/F8/prompts/10-api-tester.md                                                    |  40 ++++++
 docs/trace/F8/prompts/11-api-builder.md                                                   |  35 +++++
 src/Aries.Bookings.Api/Background/BookingReleaseService.cs                                |  37 +++++
 src/Aries.Bookings.Api/Calendar/CalendarInvite.cs                                         |  83 ++++++++++++
 src/Aries.Bookings.Api/Contracts/BookingResponse.cs                                       |   7 +-
 src/Aries.Bookings.Api/Controllers/BookingsController.cs                                  |  33 ++++-
 src/Aries.Bookings.Api/Errors/ProblemCatalog.cs                                           |   5 +
 src/Aries.Bookings.Api/Mappers/BookingContractMapper.cs                                   |   6 +-
 src/Aries.Bookings.Api/Program.cs                                                         |   2 +
 src/Aries.Bookings.Domain/Bookings/Booking.cs                                             | 230 +++++++++++++++++++++----------
 src/Aries.Bookings.Domain/Common/OfficeTime.cs                                            |   3 +
 src/Aries.Bookings.Domain/Common/RuleViolation.cs                                         |   3 +-
 src/Aries.Bookings.Persistence/Mappers/BookingMapper.cs                                   |   2 +
 src/Aries.Bookings.Persistence/Repositories/BookingRepository.cs                          |  17 +++
 src/Aries.Bookings.Services/Actor.cs                                                      |   9 +-
 src/Aries.Bookings.Services/AuditEntries.cs                                               |   2 +-
 src/Aries.Bookings.Services/BookingAttendance.cs                                          | 110 +++++++++++++++
 src/Aries.Bookings.Services/BookingAudit.cs                                               |   3 +-
 src/Aries.Bookings.Services/BookingService.cs                                             |  30 ++--
 src/Aries.Bookings.Services/BookingWrites.cs                                              |  19 +++
 src/Aries.Bookings.Services/IBookingService.cs                                            |  20 +++
 src/Aries.Bookings.Services/Ports/IBookingRepository.cs                                   |   8 ++
 src/Aries.Bookings.Web/src/app/core/api/bookings.service.ts                               |  21 ++-
 src/Aries.Bookings.Web/src/app/core/download/save-text-file.ts                            |   9 ++
 src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html                     |  29 +++-
 src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.invite.spec.ts           | 288 +++++++++++++++++++++++++++++++++++++++
 src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.ts                       |  33 ++++-
 src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.check-in.spec.ts | 340 ++++++++++++++++++++++++++++++++++++++++++++++
 src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html             |  45 ++++++
 src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts               |  85 +++++++++++-
 src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.data.ts                |  58 +++++++-
 src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.html                   |   1 +
 src/Aries.Bookings.Web/src/app/kit/api-shapes.ts                                          |   8 +-
 src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.html                         |   6 +
 src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.ts                           |  19 ++-
 src/Aries.Bookings.Web/src/testing/f8-check-in.ts                                         |  91 +++++++++++++
 src/Aries.Bookings.Web/src/testing/pinned-problems.ts                                     |  45 ++++++
 tests/Aries.Bookings.Api.Tests/Bookings/AutoReleaseEndpointTests.cs                       | 292 +++++++++++++++++++++++++++++++++++++++
 tests/Aries.Bookings.Api.Tests/Bookings/CalendarInviteEndpointTests.cs                    | 459 ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
 tests/Aries.Bookings.Api.Tests/Bookings/CheckInEndpointTests.cs                           | 303 +++++++++++++++++++++++++++++++++++++++++
 tests/Aries.Bookings.Api.Tests/Bookings/SeededCheckInAndReleaseTests.cs                   | 157 +++++++++++++++++++++
 tests/Aries.Bookings.Api.Tests/Builders/TestBookingBuilder.cs                             |  14 ++
 tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs                   |  12 +-
 tests/Aries.Bookings.Api.Tests/Platform/OpenApiCheckInAndInviteTests.cs                   | 109 +++++++++++++++
 tests/Aries.Bookings.Api.Tests/Support/BookingReadBack.cs                                 |  13 +-
 tests/Aries.Bookings.Api.Tests/Support/BookingRows.cs                                     |  33 +++++
 tests/Aries.Bookings.Api.Tests/Support/CateringRows.cs                                    |  20 +++
 tests/Aries.Bookings.Domain.Tests/Bookings/BookingCheckInTests.cs                         | 207 ++++++++++++++++++++++++++++
 tests/Aries.Bookings.Domain.Tests/Bookings/BookingReleaseTests.cs                         | 185 +++++++++++++++++++++++++
 tests/Aries.Bookings.Domain.Tests/Builders/BookingBuilder.cs                              |  10 +-
 tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceCheckInTests.cs                | 213 +++++++++++++++++++++++++++++
 tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceReleaseTests.cs                | 238 ++++++++++++++++++++++++++++++++
 tests/Aries.Bookings.Services.Tests/Builders/BookingBuilder.cs                            |  17 ++-
 tests/Aries.Bookings.Services.Tests/Fakes/FakeBookingRepository.cs                        |  15 ++
 tests/Aries.Bookings.Web.UiCheck/journeys/check-in.spec.ts                                | 108 +++++++++++++++
 tests/Aries.Bookings.Web.UiCheck/parity/booking.spec.ts                                   |  83 +++++++++++-
 tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts                               | 123 ++++++++++++++++-
 tests/Aries.Bookings.Web.UiCheck/support/accounts.ts                                      |  55 ++++++++
 tests/Aries.Bookings.Web.UiCheck/support/app.ts                                           |   3 +-
 tests/postman/README.md                                                                   |  11 +-
 tests/postman/aries-bookings.postman_collection.json                                      | 348 +++++++++++++++++++++++++++++++++++++++++++++++
 tests/rule-counts.json                                                                    |  34 ++---
 77 files changed, 5433 insertions(+), 151 deletions(-)
```

## Diff (git diff main...HEAD, excluding docs/specs, requirements.md, review packets and the findings/<k>-evidence/ folders (copied run logs; read them in place))

```diff
diff --git a/docs/context/20261122-010931-f8-finding-1.md b/docs/context/20261122-010931-f8-finding-1.md
new file mode 100644
index 0000000..5006c48
--- /dev/null
+++ b/docs/context/20261122-010931-f8-finding-1.md
@@ -0,0 +1,53 @@
+---
+timestamp: 2026-11-22T01:09:31Z
+previous-context: 20261121-212657-f7-merged.md
+checkpoint: false
+node: F8
+step: fail-1
+branch: feature/F8
+head: a498066
+tests: not-run
+next-action: Dispatch the investigator on F8 finding 1 (g3: FarFutureEndEndpointTests F5_2_5 counts 7 rooms, expects 6)
+---
+## Summary
+F8 (check-in, auto-release, calendar invite) is green on both sides. Three SPEC FIXes and one screen ruling by David.
+g1 and g2 pass at 8a626b2; g3 fails on one F5 test: F5_2_5 counts the room F5_2_4 inserts in the same class database.
+F8's diff touches no room or search code. FAIL-1 started: evidence in findings/1-evidence, attempts 1.
+g4 (UiCheck) needs David's web guard off: ask before it.
+## Done since last
+a498066 trace(F8): finding 1 evidence (g3, F5_2_5 room count)
+8a626b2 test(F8): reach the cancelled 820 through the cancel flow
+0b85f6d plan(F8): web-tester prompt for the same-id test defect
+33c38dc feat(F8): green web
+771cfc2 plan(F8): web-builder prompt
+ae92205 feat(F8): kit released booking card
+6f2f3b9 plan(F8): designer prompt (kit released card)
+db0531e feat(F8): green api
+5c6f34c plan(F8): api-builder prompt
+ffd6371 test(F8): red web after C2.8 words and the data-decides ruling
+5d347b9 plan(F8): screen ruling and web-tester prompt after it
+3b9f505 spec(F8): C2.8 check-in problem words
+ecacaa0 test(F8): red web
+052223c plan(F8): web-tester prompt
+f1e5972 test(F8): red api
+d936dce plan(F8): api-tester prompt after SPEC FIX 2
+20efea3 spec(F8): auto-release touches only bookings still running
+48af997 plan(F8): api-tester prompt
+35b2b5d spec(F8): api-contract C8.6 decides check-in, auto-release and the calendar invite
+610b16e plan(F8): start
+ed353a5 plan(F7): live walkthrough P2s to the Backlog
+## State
+branch feature/F8 · head a498066 · tests not-run · uncommitted 0 · blockers g3 finding 1 · 132 min on F8
+## Next action
+Dispatch the investigator on F8 finding 1 (g3: FarFutureEndEndpointTests F5_2_5 counts 7 rooms, expects 6)
+## Open decisions
+- Baseline rulings at QA: my-bookings ready and cancelled, booking ready, busy, confirm, clash, success (new regions).
+- Plan the bundled Backlog node before F9 (David's earlier wish; not yet planned).
+- Release F8 to live (F8 has release false).
+- Backlog: booking page keeps the previous booking's regions while the next id loads (web-builder note).
+- Utilisation for resources retired in a period; the data-model spec heading that names another project; the unsigned CancelBooking words.
+## Pointers
+docs/plans/build.dag.yaml
+docs/trace/F8/gates.log
+docs/trace/F8/findings/1-evidence.md
+docs/contracts/api-contract.md
diff --git a/docs/contracts/api-contract.md b/docs/contracts/api-contract.md
index 9a1cade..b1d8fe2 100644
--- a/docs/contracts/api-contract.md
+++ b/docs/contracts/api-contract.md
@@ -63,7 +63,7 @@
    | 409 BOOK-4, `POST /api/bookings/{id}/cancellation` twice | `Booking already cancelled` | `This booking was already cancelled, so nothing changed.` (fixture `already-cancelled-409`) |
    | 409 RES-5, `PUT /api/bookings/{id}` on a block | `Conflict` | `This is a block on {resource}, so it can't be changed. Cancel the block to lift it, then add a new block for the new period.` (F4/8) |
    | 422 BOOK-4, an admin cancels another's booking without a reason | `Rule not met` | `A reason is needed to cancel someone else's booking. Add the reason and try again.` |
-   | 403 BOOK-4, another user's booking (get, change, cancel) | `Not allowed` | `This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.` ({verb} = `view`, `change` or `cancel`) |
+   | 403 BOOK-4, another user's booking (get, change, cancel) | `Not allowed` | `This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.` ({verb} = `view`, `change`, `cancel` or `download the invite for`) |
    | 422 BOOK-2, one violation each | `Rule not met` | `The start {at} has already passed. Choose a start from now on.` · `The booking ends at {end}, which is not after its start at {start}. Choose an end after the start.` (a block: `The block ends at …`) · `The start {at} is not on the 15-minute grid. Choose a start at :00, :15, :30 or :45.` · the same for `The end {at}` ({at} = London `24/11/2026 14:10`) |
    | 422 RES-2, a booking or block on a retired resource | `Rule not met` | `{name} is retired, so it can't be booked. Pick a resource that is still active.` |
    | 422 RES-1 attributes, one violation each | `Rule not met` | `A {type} needs at least 1 seat; none was given.` or `…; {seats} was given.`, then ` Give its seats as a whole number of 1 or more.` · `A {type} has no seats, but {seats} was given. Remove the seats.` · `A {type} has no features, but {features} was given. Remove the features.` · `A {type} needs a plate. Give its number plate.` · `A {type} has no plate, but "{plate}" was given. Remove the plate.` |
@@ -80,6 +80,12 @@
    | 409 CON-9, approval or rejection of a booking that is not pending | `Conflict` | `This booking is {status}, so it can't be approved or rejected. Only a pending booking can.` |
    | 409 RES-4, `POST /api/catering-items/{id}/retirement` twice | `Conflict` | `{item} is already retired, so nothing changed.` |
    | CON-11 preview violations | — | the same rows' details, with the proposed values. A single violation's top-level `detail` is its own message (C2.4); fixture `car-422`'s "1 rule failed." is a known difference. Fixture `overflow`'s BOOK-2 "ends on another day" has no rule behind it and is dropped from that state |
+   | 409 BOOK-7, `POST /api/bookings/{id}/check-in` twice (F8, David 2026-11-22) | `Already checked in` | `You checked in to {resource} at {at}, so nothing changed.` ({at} = `checkedInAt` in London time, HH:mm) |
+   | 422 BOOK-7, check-in too early | `Check-in not open yet` | `Check-in for {resource} opens at {opens}, 15 min before the start. Check in from then.` ({opens} = start − 15 min, London HH:mm) |
+   | 422 BOOK-7, check-in too late | `Check-in closed` | `Check-in for {resource} closed at {closes}, 15 min after the start. Book it again if you still need it.` ({closes} = start + 15 min, London HH:mm) |
+   | 422 BOOK-7, check-in on a car | `Rule not met` | `{resource} is a car, and only room bookings are checked in. Nothing to do.` |
+   | 422 BOOK-7, check-in on a booking that is not Confirmed | `Rule not met` | `This booking is {status}, so it can't be checked in. Only a confirmed booking can.` ({status} = `pending`, `cancelled`, `rejected` or `released`; a Block is the same row with `a block` for `{status}`) |
+   | 403 BOOK-4, check-in on another user's booking | `Not allowed` | `This booking belongs to someone else, so only its booker can check in to it.` |
 
 **409 example** (BOOK-1):
 ```json
@@ -236,12 +242,43 @@ resource fits (UTIL-4). At exactly half (2 of 4, 3 of 6, 4 of 8, 6 of 12) it is
 | `POST /api/bookings` `{resourceId, start, end, attendees, title, catering?, forUserId?}` (`Idempotency-Key`, C11) | Any (`forUserId` Admin only, BOOK-10) | 201 `Booking`, `Location`; 409 BOOK-1 + alternatives; 422 + violations (+ alternatives per C2.5) |
 | `PUT /api/bookings/{id}` same body minus `resourceId`, `forUserId` | Owner/Admin | 200; same errors, the booking itself ignored in the overlap (BOOK-5) |
 | `POST /api/bookings/{id}/cancellation` `{reason?}` | Owner/Admin (reason required when an admin cancels another's) | 200 `Booking`; 409 BOOK-4 already cancelled; 422 BOOK-4 no reason |
-| `POST /api/bookings/{id}/check-in` | Owner | 200 (BOOK-7, COULD) |
+| `POST /api/bookings/{id}/check-in` | Owner | 200 `Booking` with `checkedInAt` set; 403 BOOK-4 another user's booking; 404; 409 BOOK-7 already checked in (C5.2); 422 BOOK-7 outside the window, not a room, or not Confirmed (BOOK-7, COULD; C8.6.1) |
 | `POST /api/bookings/{id}/approval`, `/rejection` `{reason}` | Admin | 200 (CON-9, COULD) |
-| `GET /api/bookings/{id}/calendar-invite` | Owner/Admin | 200 `text/calendar` (BOOK-8, COULD) |
+| `GET /api/bookings/{id}/calendar-invite` | Owner/Admin | 200 `text/calendar`; 403 BOOK-4 another user's booking; 404, a Block included (BOOK-8, COULD; C8.6.2) |
 
 `catering` = `{itemId, headcount, notes}` (RES-4). COULD routes are built only if their node survives the cut order.
 
+**C8.6.1 Check-in and auto-release (BOOK-7, COULD)** (amended 2026-11-21, F8, David: "Yes, as proposed")
+1. **Window.** Check-in is open from 15 minutes before a booking's start to 15 minutes after it, both inclusive,
+   on the API's clock (`TimeProvider`). Only a `Booking` (not a `Block`) on a **room**, with stored status
+   `Confirmed`, can be checked in. "Owner" here is the booking's `forUser` or its booker.
+2. **Check-in.** Sets `checked_in_at` to now and writes one `booking.checked_in` activity entry (AUDIT-1, the
+   request's channel), in the same transaction. A second check-in is 409 BOOK-7 (C5.2). Too early, too late, a car,
+   or a booking that is not `Confirmed` is 422 BOOK-7, its `detail` saying which in plain words.
+3. **Auto-release.** A hosted background service runs once a minute on `TimeProvider`, starting one interval after
+   the host starts (never at start-up). Each run, every `Confirmed` room `Booking` with `checked_in_at` null that is
+   **still running** — start + 15 minutes < now < end, strictly on both sides, so a check-in at exactly start + 15
+   minutes still wins and a booking that has ended is history and is never touched (amended 2026-11-21, F8, David:
+   "Only bookings still running (Recommended)") — is set to `Released`: its slot is
+   free (it no longer holds the slot, data-model C2), its open catering orders are cancelled with it, and one
+   `booking.released` entry is written per booking, channel `System`, no actor, in the same transaction. Car bookings
+   are never released. A run that finds nothing writes nothing; a booking released once is never released again.
+4. **Wire.** `Booking.status` for a released row stays `Cancelled` (C9's mapping of stored `Released`, so the
+   C8.6 `status` filter is unchanged); C9 adds `Booking.releasedAt`, the release instant or null, beside
+   `Booking.checkedInAt`. A released booking's `cancelledAt`, `cancelledBy` and `cancelReason` stay null, so the
+   screens tell "Released 10:30: not checked in" from a cancellation by `releasedAt` alone.
+
+**C8.6.2 Calendar invite (BOOK-8, COULD)** (amended 2026-11-21, F8, David: "Yes, as proposed")
+1. `GET /api/bookings/{id}/calendar-invite` answers `text/calendar; charset=utf-8` with
+   `Content-Disposition: attachment; filename="aries-booking-<id>.ics"`. It is mocked: nothing is sent anywhere.
+2. The body is one `VCALENDAR` (`VERSION:2.0`, `PRODID:-//Aries bookings//EN`, `METHOD:PUBLISH`, CRLF line
+   endings, lines folded at 75 octets) holding one `VEVENT`: `UID:<id>@aries-bookings`, `DTSTAMP` now,
+   `DTSTART` and `DTEND` the booking's start and end in UTC (`yyyyMMddTHHmmssZ`), `SUMMARY:<title> · <resource
+   name>` (just the resource name when there is no title), `LOCATION:<resource name>, <resource location>`, and
+   `STATUS:CONFIRMED` for Confirmed, `TENTATIVE` for Pending, `CANCELLED` for Cancelled, Rejected or Released.
+   Text values are escaped per RFC 5545 (`\\`, `\;`, `\,`, `\n`).
+3. A `Block` is 404 (it has no invitee); another member's booking is 403 BOOK-4; an admin may download any booking's.
+
 **C8.7 Utilisation (UTIL-1, UTIL-3, UTIL-4)** — Admin
 - `GET /api/utilisation?from=&to=&type=&resourceId=` → 200 `[{resourceId, resourceName, type, availableHours,
   bookedHours, utilisation, seatUtilisation, bookingCount}]`. `utilisation` = booked ÷ available inside CON-4's
@@ -282,6 +319,8 @@ data and stand as written. C9 adds and sharpens these shapes, each named by the
   name the item ("Sandwich platter for 10"); `status` is the order's own (data-model `CateringOrder`).
 - `Booking.cancelledBy` = `{id, name}` or null: admin-bookings "Cancelled by". `Booking.checkedInAt` (BOOK-7,
   COULD) is set by `POST /api/bookings/{id}/check-in` and null otherwise: my-bookings.check-in.
+  `Booking.releasedAt` (BOOK-7, COULD) is the instant the C8.6.1 job released it, null otherwise: the released
+  states of my-bookings and booking.
 - `CateringItem` = `{id, name, description, retired}`: admin-resources.catering-items ("Status", "Retire").
 - `AvailabilityResult` and `RuleText` are as C8.4 and C8.5 give them; `ConstraintSet` stays data-model's.
 
diff --git a/docs/plans/build.dag.yaml b/docs/plans/build.dag.yaml
index 189243e..7c509ca 100644
--- a/docs/plans/build.dag.yaml
+++ b/docs/plans/build.dag.yaml
@@ -266,8 +266,8 @@ nodes:
   parallel_safe: false
   migrations: true
   budget: 2h
-  status: pending
-  attempts: 0
+  status: in_progress
+  attempts: 1
   signed_off: null
   cut: []
   acceptance: ['every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state']
diff --git a/docs/trace/F8/findings/1-evidence.md b/docs/trace/F8/findings/1-evidence.md
new file mode 100644
index 0000000..167c339
--- /dev/null
+++ b/docs/trace/F8/findings/1-evidence.md
@@ -0,0 +1,21 @@
+# F8 · finding 1 · evidence
+
+Source: gate g3, HEAD 8a626b2, 2026-11-22T01:08:13Z.
+
+```text
+dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml --report-xunit-xml-filename Aries.Bookings.Api.Tests.xml --results-directory artifacts/test-results
+total: 724 · failed: 1 · skipped: 1 · succeeded: 722 · exit 2
+
+failed Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests.F5_2_5_A_Room_search_ending_in_year_9999_is_200_with_an_empty_array_in_under_2_s (403ms)
+  Assert.Equal() Failure: Values differ
+  Expected: 6
+  Actual:   7
+```
+
+Also seen at green api (db0531e): the class run alone fails the same way twice
+(`--filter-class Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests`, 2 tests, 1 failed); the method
+run alone passes (api-builder's note). F5_2_4 in the same class inserts `Test Aspen 70` into the class fixture's
+database (`IClassFixture<ApiFactory>`); F5_2_5's warm-up counts `Rooms.Length` rooms (line 86). F8's diff touches
+no room, search or availability code (`git diff main...HEAD --stat`). The class passed in F7's g3 (662 succeeded).
+
+Files: `1-evidence/Api.log`, `1-evidence/Aries.Bookings.Api.Tests.xml` (paths as `<repo>`, `<home>`).
diff --git a/docs/trace/F8/findings/1.json b/docs/trace/F8/findings/1.json
new file mode 100644
index 0000000..3c630a1
--- /dev/null
+++ b/docs/trace/F8/findings/1.json
@@ -0,0 +1,63 @@
+{
+  "schema_version": 1,
+  "id": "F8/1",
+  "node": "F8",
+  "k": 1,
+  "rules": [
+    "RES-3",
+    "CON-4"
+  ],
+  "status": "fixed",
+  "source": "gate",
+  "source_ref": "g3",
+  "what_failed": "At g3 (HEAD 8a626b2), FarFutureEndEndpointTests.F5_2_5_A_Room_search_ending_in_year_9999_is_200_with_an_empty_array_in_under_2_s expected its warm-up Room search (Wed 25/11/2026 10:00-11:00 UTC) to return 6 rooms. It returned 7 (Assert.Equal at FarFutureEndEndpointTests.cs:86). The class also fails 2 tests, 1 failed, when run alone with --filter-class. The method passes when run alone. 722 of 724 succeeded.",
+  "root_cause": "This is a test defect from F5. F8 only exposed it. Both tests in the class share one database, because the fixture is per class (tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs:16 IClassFixture<ApiFactory>, and tests/Aries.Bookings.Api.Tests/Support/ApiFactory.cs:20 'one database per test class'). F5_2_4 inserts a free 6-seat room, 'Test Aspen 70', into that database (FarFutureEndEndpointTests.cs:51). Its warm-up POST is a 422, so the room keeps no booking (lines 52-54). F5_2_5 then inserts its own six rooms (lines 79-82) and asserts the warm-up search returns exactly Rooms.Length = 6 rooms (line 86). That count is only right if F5_2_5 runs before F5_2_4. Nothing else in the database can change the count: the seed is off (ApiFactory.cs:65 Seed:Enabled false), the clock is fixed (ApiFactory.cs:30 FakeTimeProvider at TestClock.Now), and no hosted service or F8 code adds a Room to this class's database. The run's XML confirms the order: F5_2_4 started at 01:07:54.81, and F5_2_5 started at 01:07:58.67, after it had finished, and counted 7. The project sets no test orderer: there is no xunit.runner.json, and no TestCaseOrderer attribute appears under tests/Aries.Bookings.Api.Tests. So xunit v3's default orderer sets the order within the class. That orderer does not follow source order. The defect predates F8: the class at HEAD matches the lines F5 added (docs/trace/F5/packet-2.md:14443-14523), and the xunit.v3 version is 4.0.3 both in F7 (docs/trace/F7/packet-2.md:720) and at HEAD (Directory.Packages.props:18). The repository does not show what flipped the order between F7's g3 and F8's. The likeliest input is that each node builds and runs in its own worktree. I have not verified this. No F8 room, search or availability change is involved.",
+  "root_cause_kind": "test",
+  "root_cause_key": "api-test-counts-shared-class-db-list-against-own-insert-total",
+  "layer": "tests",
+  "files": [
+    "tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs:16",
+    "tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs:51",
+    "tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs:86",
+    "tests/Aries.Bookings.Api.Tests/Support/ApiFactory.cs:20",
+    "tests/Aries.Bookings.Api.Tests/Support/ApiFactory.cs:65"
+  ],
+  "proposed_fix": "In FarFutureEndEndpointTests.F5_2_5, stop asserting that the warm-up search over the shared class database returns exactly Rooms.Length rooms. Instead, assert that the 200 response contains each of the six rooms this test inserted, found by the ids it used (Id(10) to Id(15)). Ignore rows another test in the class may have written, such as F5_2_4's Test Aspen 70. Keep the timed year-9999 search assertion as it is: 200 with an empty array in under 2 s. It is already independent of order, because every Room in the class takes the same type defaults and fails CON-4. Do not touch F5_2_4, ApiFactory or production code. Prove the fix with the class run (--filter-class Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests), where F5_2_4 currently runs first, and with the method run alone. Both must pass.",
+  "different_approach": null,
+  "acceptance": [
+    {
+      "id": "F8-1.1",
+      "rule_id": "RES-3",
+      "effect": "tightens",
+      "given": "The FarFutureEndEndpointTests class database, where F5_2_4 has already inserted the free 6-seat room 'Test Aspen 70' (Id(1)) and the Room type defaults (4 h, 60 days, Mon-Fri 08:00-19:00)",
+      "when": "F5_2_5 inserts its six rooms (Id(10) to Id(15)) and a Member searches GET /api/availability?type=Room for Wed 25/11/2026 10:00-11:00 UTC, which is 10:00-11:00 London time (GMT)",
+      "then": "F5_2_5 passes: the warm-up is 200 and contains all six of its own room ids, wherever Test Aspen 70 appears in the response. The search from 25/11/2026 09:00Z to 30/12/9999 00:00Z is 200 with an empty array in under 2 s. Running the whole class with --filter-class reports 2 passed, 0 failed.",
+      "testable": true,
+      "untestable_reason": null
+    },
+    {
+      "id": "F8-1.2",
+      "rule_id": "CON-4",
+      "effect": "tightens",
+      "given": "A fresh FarFutureEndEndpointTests class database where F5_2_4 has not run",
+      "when": "F5_2_5 is run alone with --filter-method",
+      "then": "It still passes: the warm-up is 200 and contains its six room ids, and the year-9999 search is 200 with an empty array in under 2 s. The test passes in either order.",
+      "testable": true,
+      "untestable_reason": null
+    }
+  ],
+  "brief_fix": null,
+  "spec_fix": null,
+  "tags": [
+    "tests",
+    "api-tests",
+    "shared-db",
+    "class-fixture",
+    "test-order",
+    "xunit-v3",
+    "availability",
+    "con-4",
+    "res-3"
+  ],
+  "lesson": "In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database."
+}
diff --git a/docs/trace/F8/gates.log b/docs/trace/F8/gates.log
new file mode 100644
index 0000000..8030c83
--- /dev/null
+++ b/docs/trace/F8/gates.log
@@ -0,0 +1,73 @@
+2026-11-21T23:56:55Z · red-api · roles check api-tester (whole tree; no baseline file for the agent id) · exit 0 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --filter-class Aries.Bookings.Domain.Tests.Bookings.BookingCheckInTests ( total 15, fail 15 ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --filter-class Aries.Bookings.Domain.Tests.Bookings.BookingReleaseTests ( total 14, fail 14 ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Services.Tests -- --filter-class Aries.Bookings.Services.Tests.Bookings.BookingServiceCheckInTests ( total 11, fail 11 ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Services.Tests -- --filter-class Aries.Bookings.Services.Tests.Bookings.BookingServiceReleaseTests ( total 8, fail 8 ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.CheckInEndpointTests ( total 16, fail 15, pass 1: Checking_in_without_a_token_is_401_USER_2, USER-2 only, built fallback policy ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.CalendarInviteEndpointTests ( total 24, fail 23, pass 1: An_invite_without_a_token_is_401_USER_2, USER-2 only, built fallback policy ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.AutoReleaseEndpointTests ( total 11, fail 11 ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Bookings.SeededCheckInAndReleaseTests ( total 5, fail 5 ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Platform.OpenApiCheckInAndInviteTests ( total 5, fail 5 ) · exit 2 · HEAD d936dce
+2026-11-21T23:56:55Z · red-api · dotnet run --project tests/Aries.Bookings.Architecture.Tests ( total 43, succeeded 43, guards ) · exit 0 · HEAD d936dce
+2026-11-22T00:19:21Z · red-web · roles check web-tester (whole tree) · exit 0 · HEAD 052223c
+2026-11-22T00:19:21Z · red-web · npm run build (src/Aries.Bookings.Web) · exit 0 · HEAD 052223c
+2026-11-22T00:19:21Z · red-web · npm run lint · exit 0 · HEAD 052223c
+2026-11-22T00:19:21Z · red-web · npm test ( 606 tests, 24 failed: the new my-bookings.check-in and booking.invite specs; 1 new absence guard passes ) · exit 1 · HEAD 052223c
+2026-11-22T00:19:21Z · red-web · UiCheck not run (web guard); playwright --list loads 367 tests · n/a · HEAD 052223c
+2026-11-22T00:38:28Z · red-web r2 · roles check web-tester (whole tree) · exit 0 · HEAD 5d347b9
+2026-11-22T00:38:28Z · red-web r2 · npm run build · exit 0 · HEAD 5d347b9
+2026-11-22T00:38:28Z · red-web r2 · npm run lint · exit 0 · HEAD 5d347b9
+2026-11-22T00:38:28Z · red-web r2 · npm test ( 616 tests, 34 failed: the two F8 specs; 1 F6/10 guard passes ) · exit 1 · HEAD 5d347b9
+2026-11-22T00:50:36Z · green-api · roles check api-builder (whole tree) · exit 0 · HEAD 5c6f34c
+2026-11-22T00:50:36Z · green-api · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 5c6f34c
+2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --filter-trait Rule=BOOK-7 ( 29/29 ) · exit 0 · HEAD 5c6f34c
+2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Services.Tests -- --filter-trait Rule=BOOK-7 ( 19/19 ) · exit 0 · HEAD 5c6f34c
+2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-trait Rule=BOOK-7 ( 34/34 ) · exit 0 · HEAD 5c6f34c
+2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-trait Rule=BOOK-8 ( 25/25 ) · exit 0 · HEAD 5c6f34c
+2026-11-22T00:50:36Z · green-api · dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests ( 2, failed 1: F5_2_5 counts 7 rooms after F5_2_4 inserted Test Aspen 70; out of F8 scope, to g3 ) · exit 2 · HEAD 5c6f34c
+2026-11-22T00:58:22Z · green-web (kit) · roles check designer (whole tree) · exit 0 · HEAD 6f2f3b9
+2026-11-22T00:58:22Z · green-web (kit) · npm ci (.claude/scripts/design, its lockfile) · exit 0 · HEAD 6f2f3b9
+2026-11-22T00:58:22Z · green-web (kit) · node .claude/scripts/design/audit-kit.mjs ( 11/11 pass; its rewrites equal HEAD ignoring line endings, restored ) · exit 0 · HEAD 6f2f3b9
+2026-11-22T01:04:00Z · green-web · roles check web-builder (whole tree) · exit 0 · HEAD 771cfc2
+2026-11-22T01:04:00Z · green-web · npm run build · exit 0 · HEAD 771cfc2
+2026-11-22T01:04:00Z · green-web · npm run lint · exit 0 · HEAD 771cfc2
+2026-11-22T01:04:00Z · green-web · npm test ( 615/616; 1 fail: booking.invite 'moving from 820 to its cancelled read', a test defect: setInput with the same id fires no re-read; to the web-tester, B1 ) · exit 1 · HEAD 771cfc2
+2026-11-22T01:06:49Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:07Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:13Z · g1 · npm run lint (node@24) · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:21Z · g1 · npm run build (node@24) · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:24Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 302 ) · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:28Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 274 ) · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:33Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 43 ) · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:47Z · g2 · npm test -- --reporters=json (node@24) ( Tests  616 passed (616) ) · exit 0 · HEAD 8a626b2
+2026-11-22T01:07:47Z · g2 · numFailedTests in artifacts/test-results/web.json ( 0 ) · exit 0 · HEAD 8a626b2
+2026-11-22T01:08:13Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 722 ) · exit 2 · HEAD 8a626b2
+2026-11-22T01:18:24Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 245f0b5
+2026-11-22T01:18:40Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 245f0b5
+2026-11-22T01:18:47Z · g1 · npm run lint (node@24) · exit 0 · HEAD 245f0b5
+2026-11-22T01:18:56Z · g1 · npm run build (node@24) · exit 0 · HEAD 245f0b5
+2026-11-22T01:19:00Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 302 ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:19:04Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 274 ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:19:09Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 43 ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:19:24Z · g2 · npm test -- --reporters=json (node@24) ( Tests  616 passed (616) ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:19:25Z · g2 · numFailedTests in artifacts/test-results/web.json ( 0 ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:19:51Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 723 ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:30:39Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 369 passed (4.8m) ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:30:40Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:30:40Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 245f0b5
+2026-11-22T01:32:28Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 245f0b5
+2026-11-22T01:39:46Z · g1 · dotnet build Aries.Bookings.sln -warnaserror · exit 0 · HEAD 15574dc
+2026-11-22T01:40:03Z · g1 · dotnet format --verify-no-changes · exit 0 · HEAD 15574dc
+2026-11-22T01:40:16Z · g1 · npm run lint (node@24) · exit 0 · HEAD 15574dc
+2026-11-22T01:40:25Z · g1 · npm run build (node@24) · exit 0 · HEAD 15574dc
+2026-11-22T01:40:28Z · g2 · dotnet run --project tests/Aries.Bookings.Domain.Tests -- --report-xunit-xml ( succeeded: 302 ) · exit 0 · HEAD 15574dc
+2026-11-22T01:40:32Z · g2 · dotnet run --project tests/Aries.Bookings.Services.Tests -- --report-xunit-xml ( succeeded: 274 ) · exit 0 · HEAD 15574dc
+2026-11-22T01:40:37Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 43 ) · exit 0 · HEAD 15574dc
+2026-11-22T01:40:54Z · g2 · npm test -- --reporters=json (node@24) ( Tests  616 passed (616) ) · exit 0 · HEAD 15574dc
+2026-11-22T01:40:54Z · g2 · numFailedTests in artifacts/test-results/web.json ( 0 ) · exit 0 · HEAD 15574dc
+2026-11-22T01:41:20Z · g3 · dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml ( succeeded: 723 ) · exit 0 · HEAD 15574dc
+2026-11-22T01:45:52Z · g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 369 passed (3.9m) ) · exit 0 · HEAD 15574dc
+2026-11-22T01:45:52Z · g4 · rule traits and titles in artifacts/test-results, none Fail ( missing: none · Fail results 0 ) · exit 0 · HEAD 15574dc
+2026-11-22T01:45:52Z · g5 · node scripts/test-ratchet.mjs artifacts/test-results · exit 0 · HEAD 15574dc
+2026-11-22T01:47:38Z · g6 · node --test --test-concurrency=1 scripts/*.test.mjs in tests/Aries.Bookings.Web.UiCheck (orchestrator extra; no /feature gate runs these) ( ℹ fail 0 ) · exit 0 · HEAD 15574dc
diff --git a/docs/trace/F8/prompts/01-api-tester.md b/docs/trace/F8/prompts/01-api-tester.md
new file mode 100644
index 0000000..fcf12b1
--- /dev/null
+++ b/docs/trace/F8/prompts/01-api-tester.md
@@ -0,0 +1,75 @@
+# 01 · api-tester · F8 · red-api · round 1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD 35b2b5d)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+Touched: AUDIT-1 (the `booking.checked_in` and `booking.released` entries), BOOK-6 (the list shows released rows).
+
+## Acceptance
+
+- `docs/contracts/api-contract.md` C8.6's check-in and calendar-invite rows, **C8.6.1** (window, check-in, the
+  auto-release job, the wire) and **C8.6.2** (the `.ics` body), and C9's `Booking.checkedInAt` and
+  `Booking.releasedAt`: each success and each listed failure is its own test.
+- Every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state (DAG; the
+  web side's, after you).
+
+## Task
+
+Red on the API side for F8, following `docs/contracts/api-contract.md` (C1–C5 errors and the status table, C5.2
+one-time actions, C8.6 with C8.6.1 and C8.6.2 — decided today, read them in full — and C9 shapes),
+`docs/contracts/data-model.md` (C2 Active and the slot, the `bookings` table, C8 audit entries and actions incl.
+`booking.checked_in` and `booking.released`, channel `System`), `docs/contracts/architecture.md` (layers,
+`TimeProvider`, hosted services if it names them) and `docs/contracts/testing.md` (C1–C8, C10).
+
+In scope:
+
+- **Domain.Tests:** check-in on `Booking` — inside the window at both edges (start − 15 min and start + 15 min,
+  inclusive) succeeds; one minute outside either edge, a car, a Block, a Pending/Cancelled/Released booking, and a
+  second check-in each refuse with BOOK-7 (the second as the conflict kind, the rest as business-rule). Release on
+  `Booking` — a Confirmed unchecked room booking at start + 15 min is releasable and becomes `Released`; checked in,
+  a car, a Block or not Confirmed is not. Use the domain's own clock argument, as the existing tests do.
+- **Services.Tests:** the check-in use case (owner = `forUser` or booker; another member → BOOK-4 forbidden; admin
+  who is neither → BOOK-4 forbidden, the row says Owner) writes one `booking.checked_in` entry in the same unit of
+  work; the release use case run at a given instant releases exactly the due bookings, cancels their open catering,
+  writes one `booking.released` entry each with channel `System` and no actor, and a second run releases nothing.
+- **Api.Tests** (real Postgres, `FakeTimeProvider`): `POST /api/bookings/{id}/check-in` 200 with `checkedInAt`,
+  403, 404, 409 BOOK-7, each 422 BOOK-7 case, all `application/problem+json` with `ruleId`; the background job
+  advanced with the fake clock (or its run method invoked once, whichever architecture allows) releases a due
+  booking, the slot is bookable again (`POST /api/bookings` for the same slot → 201), `GET /api/bookings/{id}`
+  shows `status: Cancelled`, `releasedAt` set, `cancelledAt`/`cancelledBy`/`cancelReason` null, and the activity
+  route shows the `booking.released` entry; `GET /api/bookings/{id}/calendar-invite` 200 `text/calendar` with the
+  `Content-Disposition` filename and a body matching C8.6.2 field by field (UID, DTSTART/DTEND in UTC, SUMMARY with
+  and without a title, LOCATION, STATUS for Confirmed, Pending and a cancelled one, RFC 5545 escaping, CRLF), 403 for
+  another member, 200 for an admin, 404 for a Block and for an unknown id. Seeded Released bookings answer
+  `releasedAt` (the seed's release instant) on `GET /api/bookings/{id}`.
+- **OpenAPI route table (api-contract C7, C10.2):** add or extend the route-table test so both routes are listed
+  with exactly their C8.6 statuses, problems as `application/problem+json`, and the invite's 200 as `text/calendar`.
+- **Postman:** a folder `F8 check-in and invite`, request names starting with the rule ID (`BOOK-8 · `), using the
+  collection's sign-in path; seeded data only (check-in's 422 "too early" on a future seeded booking is enough there).
+- **Storage:** data-model's `bookings` table has `checked_in_at` and no release column. Whether the release instant
+  is a new column or comes from an existing one is the builder's choice; test only the wire. Any package or
+  project reference you need goes in `requests[]` (the orchestrator owns csproj and props).
+- Leave `tests/rule-coverage.pending.txt` alone.
+- Throwing stubs only where a test needs a type to compile. Every rule test carries `[Trait("Rule", "<ID>")]`.
+- `dotnet build Aries.Bookings.sln -warnaserror` must exit 0; every Rule-traited test must fail on the stubs. Guards
+  may pass; list them in your notes, and name any rule test on already-built behaviour that passes at HEAD.
+- Secrets in tests are generated at run time, never literals.
+- Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
+- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.
+- F4/5: Before you brief or rule on a node's seed scope, list every in-scope state's screen.json fixture sources and match each one to what the node's seed and API serve. Fill a later node's field (catering) from seed.json on the real read rather than dropping the state.
+- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
+- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
+- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/02-api-tester.md b/docs/trace/F8/prompts/02-api-tester.md
new file mode 100644
index 0000000..81de949
--- /dev/null
+++ b/docs/trace/F8/prompts/02-api-tester.md
@@ -0,0 +1,40 @@
+# 02 · api-tester · F8 · red-api · round 1 · after SPEC FIX 2 (C8.6.1.3)
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD 20efea3)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+`docs/contracts/api-contract.md` C8.6.1.3 as amended at 20efea3 (re-read it): a booking is due for release only
+while it is **still running**, start + 15 min < now < end, strictly on both sides; a booking that has ended is never
+released; a check-in at exactly start + 15 min wins; the job never runs at host start-up, its first run is one
+interval after start.
+
+## Task
+
+David ruled on the gap you raised ("Only bookings still running (Recommended)"). Bring your uncommitted red work in
+line with the amended C8.6.1.3, nothing else:
+
+- Domain: `A_booking_already_over_and_never_checked_in_is_released` becomes its opposite (an ended booking is not
+  released); a booking at exactly start + 15 min is not yet due (one minute later it is); add the end edge (at its
+  end instant, not due).
+- Services: the release run's due set follows the same rule, with an ended unchecked room booking among the rows
+  left as they are.
+- Api: auto-release tests advance the clock to a point inside a still-running booking (past start + 15 min, before
+  its end); add one test that a seeded factory's host start releases nothing (a seeded past Confirmed room booking
+  with no check-in still reads `Confirmed` after start-up and after one run).
+- Keep every other test as it is. `dotnet build Aries.Bookings.sln -warnaserror` exits 0, every Rule-traited test
+  still fails on the stubs, guards as before. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/03-web-tester.md b/docs/trace/F8/prompts/03-web-tester.md
new file mode 100644
index 0000000..21fc216
--- /dev/null
+++ b/docs/trace/F8/prompts/03-web-tester.md
@@ -0,0 +1,72 @@
+# 03 · web-tester · F8 · red-web · round 1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD f1e5972)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+- Every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state (DAG).
+- The check-in and invite calls follow `docs/contracts/api-contract.md` C8.6, C8.6.1, C8.6.2 and C9
+  (`Booking.checkedInAt`, `Booking.releasedAt`) exactly as the red api tests at f1e5972 pin them.
+
+## Task
+
+Red on the Angular side for F8, following `docs/contracts/testing.md` (C9, C10), `docs/contracts/e2e.md` (C1
+parity, pixel baselines, axe; C2 naming), `docs/contracts/web-architecture.md` (C2–C7, C11), `docs/contracts/
+api-contract.md` (C8.6 with C8.6.1 and C8.6.2, C9), `docs/contracts/screens.md` and the signed screens.
+
+- **Screens and regions in scope** (DAG): my-bookings region `check-in` (button, status-tag; states ready, busy,
+  released) and booking region `calendar-invite` (a link; state ready). Extend the existing parity specs
+  `parity/my-bookings.spec.ts` and `parity/booking.spec.ts`; never change earlier tests or baselines. Take the
+  states those specs left to this node: my-bookings busy and released, booking released, plus the region's
+  presence in my-bookings ready and booking ready. Each signed `docs/design/screens/<id>/screen.json` lists the
+  states, regions, words and fixture fields; match its words exactly (the check-in line, "Released 10:30: not
+  checked in within 15 min of the start.", "Download the calendar invite (.ics)", the booking released line).
+  Lesson F6/10: a conditional region (the check-in button, the released line) shows only in the states its
+  screen.json lists; test its absence in the other signed states reached with data that would trigger it (a car
+  booking, a booking outside the window, a checked-in booking). Name in your notes which states you took and how
+  each is reached.
+- **Reaching states:** prefer the real seeded API (lesson F4/5: match each state's screen.json fixture to seed.json
+  and the red api tests; seeded 838 is Sam's Focus Pod 1 at 10:15, seeded 770 and 771 are Released). Use `hold()`
+  for busy. Route a call only where the seed cannot give the state, with the API's real response shapes, and say
+  which in your notes.
+- **Parity:** one test per state × width titled `<screen> · <state> · <width>`, calling `expectParity` and ending
+  with the `toHaveScreenshot` call e2e C1 names.
+- **e2e journeys** (new `journeys/check-in.spec.ts`): BOOK-7, the owner checks in from My bookings and the row shows
+  checked in, read back with `request` from the API; BOOK-8, the booking page's invite link downloads
+  `aries-booking-<id>.ics` whose body holds `UID:<id>@aries-bookings`. Lesson F4/7: each journey makes its own
+  booking through the API and finds it by the id the API returned; never check in, release or change a seeded row
+  that a parity spec shoots.
+- **Vitest specs** beside the code: the check-in button shows only for an owner's Confirmed room booking inside the
+  window (15 min before to 15 min after start, on the app's clock), posts once to `POST /api/bookings/{id}/check-in`
+  and is `disabled` with `aria-busy="true"` in flight (UX-2; lesson F4/9: with several rows, a click on a second row's button while one is in flight), then shows the
+  checked-in status; 409 and 422 BOOK-7 show their rule ID and the problem's words (lesson F3/11: show the error,
+  keep the list); a booking with `releasedAt` shows the released line with the time in UX-1 form; the invite link's
+  `href` is the C8.6.2 route for that id with a `download` attribute, and is absent for a Block. Mocks use the API's
+  real problem bodies; URLs and bodies checked with exact equality.
+- Every test title for a rule starts `<ID> · `. Throwing shells only: components, services and routes a spec needs
+  to compile, with no behaviour.
+- `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` must exit 0; `npm test` must show each new rule spec
+  failing. Run web commands as `npx -y -p node@24 npm …`. **Do not run the UiCheck e2e**: the orchestrator runs it at
+  g4 with David's web guard off. Make the new UiCheck specs type-check and say they were not run. Never write a
+  baseline.
+- The orchestrator owns `package.json`, lockfiles, `angular.json` and tsconfig files: a change is a `requests[]` item.
+- No secrets, keys or passwords as literals. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
+- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
+- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.
+- F4/5: Before you brief or rule on a node's seed scope, list every in-scope state's screen.json fixture sources and match each one to what the node's seed and API serve. Fill a later node's field (catering) from seed.json on the real read rather than dropping the state.
+- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
+- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/04-web-tester.md b/docs/trace/F8/prompts/04-web-tester.md
new file mode 100644
index 0000000..07eb358
--- /dev/null
+++ b/docs/trace/F8/prompts/04-web-tester.md
@@ -0,0 +1,40 @@
+# 04 · web-tester · F8 · red-web · round 1 · after David's rulings on your two requests
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD 3b9f505, plus the uncommitted ruling line in requirements.md)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+- `docs/contracts/api-contract.md` C2.8 now has the check-in rows (409 BOOK-7 twice, 422 BOOK-7 too early, too
+  late, a car, not Confirmed, 403 BOOK-4 another user's check-in) and the 403 BOOK-4 `{verb}` `download the invite
+  for` (3b9f505). Web tests mock only these words.
+- David ruled "Data decides": the my-bookings check-in region shows on every row that qualifies (owner, Confirmed
+  room booking, inside the window) in every state, the signed cancelled state included; booking calendar-invite
+  shows on every loaded Booking page (ready, busy, confirm, clash, success, pending, violation) and never for a
+  Block, cancelled, released, loading, error or forbidden.
+
+## Task
+
+Bring your committed red work (052223c) in line with both, nothing else:
+
+- Move the check-in problem bodies in `src/testing/f8-check-in.ts` to the C2.8 words, into
+  `pinned-problems.ts` beside the other pinned rows, and assert the screen shows those words exactly with BOOK-7.
+- Add presence tests per the ruling: on my-bookings cancelled, 838's check-in shows; on booking, the invite link
+  shows in busy, confirm, clash, success, pending and violation (one Vitest each, or a table test), and stays absent
+  for Block, cancelled, released, loading, error and forbidden. Parity specs: assert the region in the states their
+  parity tests already reach; add no new parity state and write no baseline.
+- Keep every other test as it is. `npm run build` and `npm run lint` exit 0; each new rule spec fails on HEAD.
+  Do not run the UiCheck e2e. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/05-api-builder.md b/docs/trace/F8/prompts/05-api-builder.md
new file mode 100644
index 0000000..4b05729
--- /dev/null
+++ b/docs/trace/F8/prompts/05-api-builder.md
@@ -0,0 +1,67 @@
+# 05 · api-builder · F8 · green-api · round 1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD ffd6371)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+- Every test in the red api commit `f1e5972` (`git show f1e5972 --stat` lists the files) passes, and every
+  existing test stays green.
+- `docs/contracts/api-contract.md` C8.6 rows, C8.6.1 (check-in window, check-in, auto-release **only while still
+  running**: start + 15 min < now < end, strict; first run one interval after host start, never at start-up), C8.6.2
+  (the `.ics` body), C9 (`Booking.checkedInAt`, `Booking.releasedAt`) and the C2.8 rows for check-in (409 BOOK-7,
+  each 422 BOOK-7 kind, 403 BOOK-4 check-in, and `{verb}` `download the invite for` on the invite's 403), word for
+  word.
+
+## Task
+
+Green on the API side for F8, outside-in in one dispatch: domain → services → persistence → api, per
+`docs/contracts/api-contract.md` (C2 errors and C2.8 words, C4 status table, C5.2, C8.6, C8.6.1, C8.6.2, C9,
+C10.2), `docs/contracts/data-model.md` (C2 slot, the `bookings` table, C8 audit entries `booking.checked_in`,
+`booking.released`, channel `System`), `docs/contracts/architecture.md` (layers, `TimeProvider`, unit of work) and
+`docs/contracts/testing.md` C5–C7.
+
+- Replace every throwing stub the tester added: `Booking.CheckIn` and `Booking.Release`,
+  `IBookingService.CheckInAsync` and `ReleaseDueAsync`, `Actor.System`, `IBookingRepository.ListDueForReleaseAsync`
+  (the query selects kind Booking, room resources, `Confirmed`, `checked_in_at` null, start + 15 min < now < end).
+- Api: the two controller actions with exact `[ProducesResponseType]` lists (C10.2; the invite's 200 is
+  `text/calendar` only), the `.ics` writer (CRLF, 75-octet folding, RFC 5545 escaping, UTC), and a hosted service
+  on `TimeProvider` that runs every minute, first one interval after start, resolving `IBookingService` from a new
+  scope each run and calling `ReleaseDueAsync(Actor.System)`. The seeded test factories must never release anything
+  (`Host_start_and_one_run_release_no_seeded_booking_that_has_ended`).
+- Wire: `releasedAt` and `checkedInAt` on `BookingResponse`. A released row's `cancelledAt`, `cancelledBy` and
+  `cancelReason` stay null on the wire; seeded 770 and 771 read `releasedAt` = the seed's release instant (today
+  stored in `cancelled_at` for Released rows; the storage is your choice, test only the wire).
+- F8 is the migration owner (`migrations: true`). If you add a column, one migration with `dotnet ef migrations add
+  <Name> --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api`, and lesson F7/1 holds.
+- Postman folder `F8 check-in and invite` must pass against the built API in your notes' judgement; the orchestrator
+  runs it at QA.
+- Run tests with `dotnet run --project tests/<project> -- --filter-class <Class>` (or `--filter-trait "Rule=<ID>"`);
+  plain `dotnet test` with a directory is a usage error on this SDK. Api.Tests need Docker (it is up).
+
+The tester's notes, to check against the tests, not to take on trust:
+- At exactly start + 15 min check-in is allowed and the booking is not yet due; release is due from start + 16 in
+  the tests (strictly after + 15).
+- A Block on check-in is 422 BOOK-7 (C2.8's not-Confirmed row with `a block` as `{status}`); the invite on a Block is
+  404.
+- Two USER-2-only tests (`…without_a_token_is_401_USER_2`) already pass; keep them passing.
+- 24 existing read-back tests are red only on the two new C9 fields.
+
+Out of scope: the Angular app and the kit (F8's web step). Nothing staged or committed. Any package or project
+reference goes in `requests[]`.
+
+## Lessons from earlier features
+
+- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
+- F7/2: In every red brief for the API side that adds a route or changes a route's statuses, name api-contract C10.2 and the OpenApi route-table test file for the tester, not only the [ProducesResponseType] list for the builder.
+- F7/1: Never put multi-line SQL in the EF model as a raw string: normalise it to LF and test that no model or snapshot SQL contains a carriage return, so the snapshot matches on every checkout.
+- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/06-designer.md b/docs/trace/F8/prompts/06-designer.md
new file mode 100644
index 0000000..0f6b029
--- /dev/null
+++ b/docs/trace/F8/prompts/06-designer.md
@@ -0,0 +1,47 @@
+# 06 · designer · F8 · green-web (kit) · round 1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD db0531e)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+The kit's `ab-booking-card` draws the signed `released` variant from a booking with `releasedAt` set, and the kit's
+`api-shapes.ts` `Booking` carries C9's `checkedInAt` and `releasedAt`.
+
+## Task
+
+Kit slice for F8, before the web builder (design-system C8 "How each is built"). Read `docs/contracts/
+design-system.md` C3, C7, C8, `docs/contracts/api-contract.md` C9 (`Booking.checkedInAt`, `Booking.releasedAt`,
+and that a released row's wire `status` is `Cancelled`), the sink's released part in `docs/design/stylekit/
+components/booking-card/` and `.k-booking-card--released` in `kit/css/booking.css`, and the signed released pages
+`docs/design/screens/my-bookings/released.html` and `docs/design/screens/booking/released.html`.
+
+- `src/Aries.Bookings.Web/src/app/kit/api-shapes.ts`: add `checkedInAt: string | null` and `releasedAt: string |
+  null` to `Booking` (UTC instants, as the other instants).
+- `src/Aries.Bookings.Web/src/app/kit/booking-card/`: add the `released` state, read from `releasedAt` set (it wins
+  over `cancelled`, since a released row's wire status is `Cancelled`), with the host class `k-booking-card--released`,
+  the sink's parts, its words ("Released HH:mm: not checked in." with the time in London through
+  `src/app/core/time/london-time.ts`, and the Released status tag), as the signed pages draw it. Update the class's
+  doc line that says released waits for the API. The existing kit spec (`booking-card.spec.ts`) and the two F8 specs
+  `features/bookings/my-bookings/my-bookings.check-in.spec.ts` and `features/bookings/booking/booking.invite.spec.ts`
+  show what they expect of the card; do not change any spec.
+- Add the released state to `/kit` if the sink page does not show it yet.
+
+`npx -y -p node@24 npm test -- --include src/app/kit/booking-card/booking-card.spec.ts` passes, and `npm run build`,
+`npm run lint` (in `src/Aries.Bookings.Web`) and `node .claude/scripts/design/audit-kit.mjs` (from the repo root)
+exit 0. No spec, screen, `core/` or CSS change unless the sink needs a part it lacks (then say so: a CSS change runs
+gD). Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
+- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/07-web-builder.md b/docs/trace/F8/prompts/07-web-builder.md
new file mode 100644
index 0000000..85ba092
--- /dev/null
+++ b/docs/trace/F8/prompts/07-web-builder.md
@@ -0,0 +1,64 @@
+# 07 · web-builder · F8 · green-web · round 1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD after "feat(F8): kit released booking card")
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+- Every test in the red web commits passes: `052223c` and `ffd6371` (`git show <sha> --stat` lists the files: the
+  Vitest specs `features/bookings/my-bookings/my-bookings.check-in.spec.ts` and
+  `features/bookings/booking/booking.invite.spec.ts`, and the UiCheck specs). The 582 Vitest tests passing now
+  stay green.
+- Every built screen passes its parity spec and matches its signed screen at 1440 and 390, every state (DAG).
+- David's ruling "Data decides": the my-bookings check-in region shows on every row that qualifies (owner,
+  Confirmed room booking, inside the window) in every state; booking calendar-invite shows on every loaded Booking
+  page (ready, busy, confirm, clash, success, pending, violation) and never for a Block, cancelled, released,
+  loading, error or forbidden.
+
+## Task
+
+Green on the Angular side for F8: my-bookings region `check-in` and booking region `calendar-invite`, plus the
+released states of both screens, from the kit and the signed `docs/design/screens/my-bookings/screen.json` and
+`docs/design/screens/booking/screen.json`, wired to the API, per `docs/contracts/web-architecture.md` (C2–C8,
+C11), `docs/contracts/screens.md`, `docs/contracts/design-system.md` (C8, the busy-state rule) and
+`docs/contracts/api-contract.md` (C2.8 check-in rows, C8.6, C8.6.1, C8.6.2, C9). The API is green at db0531e.
+
+- `core/api` `Booking` gains `checkedInAt` and `releasedAt` (C9); the booking service gains the check-in POST (no
+  body, no Idempotency-Key) and the invite download. The kit's `ab-booking-card` already draws `released` from
+  `releasedAt` (the designer's commit); its two kit fields are optional only because `core/api` lacked them, so
+  say in your notes once they are set, and do not edit the kit (it is the designer's).
+- The invite link: the route is Owner/Admin and the token rides only on HttpClient (web-architecture C6), so a click
+  fetches the `.ics` through the app's client and saves it as `aries-booking-<id>.ics`; the `href` stays the C8.6.2
+  route with `download`, as the specs pin.
+- Check-in: the window on the app's clock, every check-in button disabled with `aria-busy` while any one is in
+  flight (lesson F4/9), the 409 and 422 BOOK-7 words from the API's problem shown in the region with the rule ID,
+  the list kept (lesson F3/11).
+- Build so the UiCheck specs can pass, but **do not run UiCheck**: the orchestrator runs it at g4 with David's web
+  guard off. Never write a baseline.
+- `npx -y -p node@24 npm test`, `npm run build` and `npm run lint` in `src/Aries.Bookings.Web` exit 0.
+
+The web-tester's notes, for you to check against the tests, not to take on trust:
+- No signed words exist for a checked-in booking; the tests require the text "Checked in" and no button.
+- The signed booking page's invite href `/api/bookings/<id>/invite.ics` predates C8.6.2; follow the contract.
+- The BOOK-7 journey books as Priya (admin) for herself and expects her My bookings to list her booking; it checks
+  Sam's 838 is not offered to her.
+- The signed my-bookings pages leave out the "For <name>" meta line; the kit card always shows it (the designer's
+  note). Follow the signed screens where the tests pin it, and name what you did.
+
+Out of scope: the API, the kit, specs. Nothing staged or committed. Package changes go in `requests[]`.
+
+## Lessons from earlier features
+
+- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
+- F4/9: When one screen offers several write controls for the same request (the main submit and each BOOK-9 alternative), disable all of them while any one is in flight, and test a click on a second control, not only a double click on the first.
+- F3/11: Never tell a builder to turn a failed read (a 404 from a route a later node builds included) into an empty result; show the error, take counts from the API, and keep the write reachable.
+- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/08-web-tester.md b/docs/trace/F8/prompts/08-web-tester.md
new file mode 100644
index 0000000..c55f6b3
--- /dev/null
+++ b/docs/trace/F8/prompts/08-web-tester.md
@@ -0,0 +1,37 @@
+# 08 · web-tester · F8 · red-web · round 1 · B1 after green web
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD 33c38dc)
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+`booking.invite.spec.ts` can pass on a correct build: a test reaches each state through inputs the component
+actually reacts to.
+
+## Task
+
+Green web is at 33c38dc; `npm test` is 615/616. The one failure, raw:
+
+```text
+× BOOK-8 · moving from 820 to its cancelled read takes the invite link away (signed cancelled state: no calendar-invite)
+```
+
+Its `show(f8.boardMeetingCancelled)` calls `setInput('id', <820's id>)` on a component already showing 820. An
+unchanged input fires nothing, so there is no second read and no cancelled state to render; no build can pass it.
+Fix only this test in `src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.invite.spec.ts`: reach the
+cancelled 820 from a fresh component (`openAs` on the cancelled read), or move through another id first, keeping
+its assertions (`Cancelled` shown, no invite link, no calendar-invite region). Do not weaken any assertion or touch
+another test. `npx -y -p node@24 npm test` in `src/Aries.Bookings.Web` should then pass in full on 33c38dc; say so.
+Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F6/10: Show a conditional region (nudge, banner, hint) only in the states its signed screen.json lists, and test its absence in every other signed state reached with data that would trigger it.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/09-investigator.md b/docs/trace/F8/prompts/09-investigator.md
new file mode 100644
index 0000000..807b16e
--- /dev/null
+++ b/docs/trace/F8/prompts/09-investigator.md
@@ -0,0 +1,39 @@
+# 09 · investigator · F8 · fail-1 · round 1 · finding 1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD after "docs(context): f8-finding-1")
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+The failing test belongs to an earlier node's rule (F5's CON-1/CON-4 far-future-end tests, api-contract F5_2_5).
+
+## Acceptance
+
+One finding JSON for finding 1 (`docs/trace/F8/findings/1.json`), with the root cause from the evidence, its kind,
+its key, the fix in words and Given/When/Then criteria.
+
+## Task
+
+Gate g3 failed at HEAD 8a626b2. Evidence: `docs/trace/F8/findings/1-evidence.md` and
+`docs/trace/F8/findings/1-evidence/` (the xunit XML and the run log). Prompts so far: `docs/trace/F8/prompts/`.
+
+`Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests.F5_2_5_A_Room_search_ending_in_year_9999_is_200_with_an_empty_array_in_under_2_s`
+expects 6 rooms in its warm-up search and gets 7. Find why it fails now, when the same class passed in F7's g3:
+read the test class, its fixture (`IClassFixture<ApiFactory>`), how xunit v3 orders tests within a class here, and
+whether anything in F8's diff (`git diff main...HEAD -- src tests`) changes the room count, the order, or the
+fixture (for example a hosted service, the API's clock, the seeded rooms, or the test assembly's tests). Say
+whether the defect predates F8 and only surfaced now, and what made it surface.
+
+Earlier findings with related keys, to compare: F11/3 `journey-reach-counts-shared-list-against-seed-total-on-shared-db`,
+F4/7 `journeys-identify-own-write-by-shared-title-on-shared-db`.
+
+## Lessons from earlier features
+
+- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/10-api-tester.md b/docs/trace/F8/prompts/10-api-tester.md
new file mode 100644
index 0000000..f57126b
--- /dev/null
+++ b/docs/trace/F8/prompts/10-api-tester.md
@@ -0,0 +1,40 @@
+# 10 · api-tester · F8 · red-api · round 2 · after F8/1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD after "plan(F8): investigator prompt for finding 1")
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+The test under fix guards RES-3 and CON-4 (F5).
+
+## Acceptance
+
+`docs/trace/F8/findings/1.json` criteria F8-1.1 and F8-1.2: with F5_2_4's `Test Aspen 70` already in the class
+database, `FarFutureEndEndpointTests.F5_2_5` passes (the warm-up 200 contains each of its own six room ids, wherever
+other rows appear; the year-9999 search is 200 with an empty array in under 2 s); the class run reports 2 passed,
+0 failed; the method run alone still passes.
+
+## Task
+
+Finding F8/1 (root cause kind `test`, read `docs/trace/F8/findings/1.json`): F5_2_5 asserts the warm-up search over
+the shared class database returns exactly `Rooms.Length` rooms, which only holds when it runs before F5_2_4.
+
+In `tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs`, change only F5_2_5's warm-up assertion
+to "contains each of the six room ids this test inserted" (found by id, `Id(10)` to `Id(15)`). Keep the timed
+year-9999 assertion, its Rule traits and its name. Do not touch F5_2_4, `ApiFactory` or production code.
+
+Prove it: `dotnet run --project tests/Aries.Bookings.Api.Tests -- --filter-class
+Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests` → 2 passed, and the method alone
+(`--filter-method` with its full name) → passed. Report both counts. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F8/1: In an IClassFixture<ApiFactory> class, assert a list response contains the ids this test inserted, never a total row count, because another test in the class may run first and write to the same database.
+- F4/7: Have every e2e journey find its own write by the id the API returned, never by a title, name or slot that another journey on the one shared seeded database may also write, and prove it with a --workers=1 journeys-only run.
+
+## Reply: one JSON object as your agent file says
diff --git a/docs/trace/F8/prompts/11-api-builder.md b/docs/trace/F8/prompts/11-api-builder.md
new file mode 100644
index 0000000..40c20a2
--- /dev/null
+++ b/docs/trace/F8/prompts/11-api-builder.md
@@ -0,0 +1,35 @@
+# 11 · api-builder · F8 · refactor · round 1
+
+Node: F8 · Polish, check-in, calendar invite
+Worktree: .claude/worktrees/F8 (HEAD after "trace(F8): gates g1-g6 pass, finding 1 fixed")
+
+## Rules
+
+| ID | Pri | Requirement | Interpretation |
+|---|---|---|---|
+| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
+| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
+
+## Acceptance
+
+Behaviour unchanged: every test that passes now still passes; `dotnet build Aries.Bookings.sln -warnaserror` and
+`dotnet format --verify-no-changes` exit 0.
+
+## Task
+
+Refactor only the two candidates you listed at green (db0531e):
+
+1. `src/Aries.Bookings.Services/BookingService.cs` is about 540 lines: move check-in, release and the invite read
+   into an internal class beside `BookingWrites` (your name: `BookingAttendance`), keeping `IBookingService`'s
+   signatures and every Architecture guard green.
+2. `src/Aries.Bookings.Domain/Bookings/Booking.cs` repeats the 21-argument constructor call: let `Rescheduled`,
+   `Decided`, `Cancel`, `CheckIn`, `Release` share one `With` copy method.
+
+No new behaviour, no test edits. Run Domain, Services, Architecture and Api tests with `dotnet run --project
+tests/<project>` and report the counts. Nothing staged or committed.
+
+## Lessons from earlier features
+
+- F4/8: When one table holds several kinds (Booking and Block), pin in api-contract what every write route answers for each kind, and test each write route with each kind before green.
+
+## Reply: one JSON object as your agent file says
diff --git a/src/Aries.Bookings.Api/Background/BookingReleaseService.cs b/src/Aries.Bookings.Api/Background/BookingReleaseService.cs
new file mode 100644
index 0000000..0fc4bd0
--- /dev/null
+++ b/src/Aries.Bookings.Api/Background/BookingReleaseService.cs
@@ -0,0 +1,37 @@
+using Aries.Bookings.Services;
+
+namespace Aries.Bookings.Api.Background;
+
+/// <summary>
+/// BOOK-7's auto-release (api-contract C8.6.1.3): once a minute on the app's <see cref="TimeProvider"/>, the first run one
+/// interval after the host starts and never at start-up, each run in a scope of its own releasing what is due as the
+/// <see cref="Actor.System"/>.
+/// </summary>
+internal sealed class BookingReleaseService(IServiceScopeFactory scopes, TimeProvider clock, ILogger<BookingReleaseService> logger)
+    : BackgroundService
+{
+    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);
+
+    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
+    {
+        using var timer = new PeriodicTimer(Interval, clock);
+        while (await timer.WaitForNextTickAsync(stoppingToken))
+        {
+            await ReleaseDueAsync(stoppingToken);
+        }
+    }
+
+    private async Task ReleaseDueAsync(CancellationToken ct)
+    {
+        using var scope = scopes.CreateScope();
+        var result = await scope.ServiceProvider.GetRequiredService<IBookingService>().ReleaseDueAsync(Actor.System, ct);
+        if (!result.IsSuccess)
+        {
+            logger.LogWarning("Release run refused by {RuleId}: nothing was released, the next run tries again", result.Violations[0].RuleId);
+        }
+        else if (result.Value.Count > 0)
+        {
+            logger.LogInformation("Release run released {Count} booking(s) that were not checked in", result.Value.Count);
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Api/Calendar/CalendarInvite.cs b/src/Aries.Bookings.Api/Calendar/CalendarInvite.cs
new file mode 100644
index 0000000..51e0e98
--- /dev/null
+++ b/src/Aries.Bookings.Api/Calendar/CalendarInvite.cs
@@ -0,0 +1,83 @@
+using System.Globalization;
+using System.Text;
+using Aries.Bookings.Domain.Bookings;
+using Aries.Bookings.Services;
+
+namespace Aries.Bookings.Api.Calendar;
+
+/// <summary>
+/// BOOK-8's mocked calendar invite (api-contract C8.6.2): one <c>VCALENDAR</c> holding one <c>VEVENT</c>, CRLF line
+/// endings, every line folded at 75 octets, instants in UTC and text escaped per RFC 5545. Nothing is sent anywhere.
+/// </summary>
+internal static class CalendarInvite
+{
+    public const string MediaType = "text/calendar";
+
+    private const int MaxLineOctets = 75;
+    private const string LineEnd = "\r\n";
+    private const string InstantFormat = "yyyyMMdd'T'HHmmss'Z'";
+
+    public static string FileName(Guid bookingId) => $"aries-booking-{bookingId}.ics";
+
+    public static string Write(BookingView view, DateTimeOffset now)
+    {
+        var booking = view.Booking;
+        var name = view.Resource.Name;
+        string[] lines =
+        [
+            "BEGIN:VCALENDAR",
+            "VERSION:2.0",
+            "PRODID:-//Aries bookings//EN",
+            "METHOD:PUBLISH",
+            "BEGIN:VEVENT",
+            $"UID:{booking.Id}@aries-bookings",
+            $"DTSTAMP:{Instant(now)}",
+            $"DTSTART:{Instant(booking.Start)}",
+            $"DTEND:{Instant(booking.End)}",
+            $"SUMMARY:{Escape(string.IsNullOrEmpty(booking.Title) ? name : $"{booking.Title} · {name}")}",
+            $"LOCATION:{Escape($"{name}, {view.Resource.Location}")}",
+            $"STATUS:{StatusOf(booking.Status)}",
+            "END:VEVENT",
+            "END:VCALENDAR",
+        ];
+        return string.Concat(lines.Select(line => Fold(line) + LineEnd));
+    }
+
+    private static string Instant(DateTimeOffset instant) => instant.ToUniversalTime().ToString(InstantFormat, CultureInfo.InvariantCulture);
+
+    private static string StatusOf(BookingStatus status) => status switch
+    {
+        BookingStatus.Confirmed => "CONFIRMED",
+        BookingStatus.Pending => "TENTATIVE",
+        _ => "CANCELLED",
+    };
+
+    /// <summary>RFC 5545 3.3.11: backslash, semicolon and comma are escaped, a line break becomes <c>\n</c>.</summary>
+    private static string Escape(string text) => text
+        .Replace("\\", "\\\\", StringComparison.Ordinal)
+        .Replace(";", "\\;", StringComparison.Ordinal)
+        .Replace(",", "\\,", StringComparison.Ordinal)
+        .Replace("\r\n", "\\n", StringComparison.Ordinal)
+        .Replace("\n", "\\n", StringComparison.Ordinal)
+        .Replace("\r", "\\n", StringComparison.Ordinal);
+
+    /// <summary>RFC 5545 3.1: a line over 75 octets continues on the next line after a space, never inside a UTF-8 character.</summary>
+    private static string Fold(string line)
+    {
+        var folded = new StringBuilder();
+        var octetsOnLine = 0;
+        foreach (var rune in line.EnumerateRunes())
+        {
+            if (octetsOnLine + rune.Utf8SequenceLength > MaxLineOctets)
+            {
+                folded.Append(LineEnd).Append(' ');
+                octetsOnLine = 1;
+            }
+
+            folded.Append(rune.ToString());
+            octetsOnLine += rune.Utf8SequenceLength;
+        }
+
+        return folded.ToString();
+    }
+}
diff --git a/src/Aries.Bookings.Api/Contracts/BookingResponse.cs b/src/Aries.Bookings.Api/Contracts/BookingResponse.cs
index 3c74dce..76e596f 100644
--- a/src/Aries.Bookings.Api/Contracts/BookingResponse.cs
+++ b/src/Aries.Bookings.Api/Contracts/BookingResponse.cs
@@ -2,7 +2,8 @@ namespace Aries.Bookings.Api.Contracts;
 
 /// <summary>
 /// A booking or a block (api-contract C9, amendment AC). <c>Status</c> is <c>Active</c>, <c>Pending</c> or
-/// <c>Cancelled</c>; a block has no <c>BookedFor</c>, attendees or title. <c>Catering</c> is RES-4's order, null when the booking has none.
+/// <c>Cancelled</c>; a block has no <c>BookedFor</c>, attendees or title. <c>Catering</c> is RES-4's order, null when the booking has none. <c>ReleasedAt</c> is BOOK-7's
+/// release instant: a released row reads <c>Cancelled</c> with no <c>CancelledAt</c>, <c>CancelledBy</c> or <c>CancelReason</c>.
 /// </summary>
 public sealed record BookingResponse(
     Guid Id,
@@ -19,4 +20,6 @@ public sealed record BookingResponse(
     DateTimeOffset? CancelledAt,
     PersonResponse? CancelledBy,
     string? CancelReason,
-    DateTimeOffset CreatedAt);
+    DateTimeOffset CreatedAt,
+    DateTimeOffset? CheckedInAt,
+    DateTimeOffset? ReleasedAt);
diff --git a/src/Aries.Bookings.Api/Controllers/BookingsController.cs b/src/Aries.Bookings.Api/Controllers/BookingsController.cs
index c7afc93..72933e8 100644
--- a/src/Aries.Bookings.Api/Controllers/BookingsController.cs
+++ b/src/Aries.Bookings.Api/Controllers/BookingsController.cs
@@ -1,5 +1,7 @@
 using System.ComponentModel.DataAnnotations;
+using System.Text;
 using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Calendar;
 using Aries.Bookings.Api.Contracts;
 using Aries.Bookings.Api.Errors;
 using Aries.Bookings.Api.Filters;
@@ -14,7 +16,7 @@ namespace Aries.Bookings.Api.Controllers;
 
 [ApiController]
 [Route("api/bookings")]
-public sealed class BookingsController(IBookingService bookings, HttpActorAccessor actors) : ControllerBase
+public sealed class BookingsController(IBookingService bookings, HttpActorAccessor actors, TimeProvider clock) : ControllerBase
 {
     private const int DefaultPageSize = 25;
     private const int MaxPageSize = 100;
@@ -110,6 +112,35 @@ public sealed class BookingsController(IBookingService bookings, HttpActorAccess
         return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
     }
 
+    /// <summary>BOOK-7: the booking's owner checks in from 15 minutes before its start to 15 minutes after it.</summary>
+    [HttpPost("{id:guid}/check-in")]
+    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemCatalog.MediaType)]
+    public async Task<IActionResult> CheckIn(Guid id, CancellationToken ct)
+    {
+        var result = await bookings.CheckInAsync(actors.Current, id, ct);
+        return result.IsSuccess ? Ok(BookingContractMapper.ToResponse(result.Value)) : this.ToProblem(result.Violations);
+    }
+
+    /// <summary>BOOK-8: the mocked calendar invite, an <c>.ics</c> download of the booking.</summary>
+    [HttpGet("{id:guid}/calendar-invite")]
+    [ProducesResponseType<string>(StatusCodes.Status200OK, CalendarInvite.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemCatalog.MediaType)]
+    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemCatalog.MediaType)]
+    public async Task<IActionResult> CalendarInviteFor(Guid id, CancellationToken ct)
+    {
+        var now = clock.GetUtcNow();
+        var result = await bookings.GetForInviteAsync(actors.Current, id, ct);
+        return result.IsSuccess
+            ? File(Encoding.UTF8.GetBytes(CalendarInvite.Write(result.Value, now)), $"{CalendarInvite.MediaType}; charset=utf-8", CalendarInvite.FileName(id))
+            : this.ToProblem(result.Violations);
+    }
+
     /// <summary>CON-9: an admin approves a pending booking, which becomes Active.</summary>
     [HttpPost("{id:guid}/approval")]
     [Authorize(Roles = "Admin")]
diff --git a/src/Aries.Bookings.Api/Errors/ProblemCatalog.cs b/src/Aries.Bookings.Api/Errors/ProblemCatalog.cs
index f1675d6..aa5101e 100644
--- a/src/Aries.Bookings.Api/Errors/ProblemCatalog.cs
+++ b/src/Aries.Bookings.Api/Errors/ProblemCatalog.cs
@@ -60,6 +60,11 @@ internal static class ProblemCatalog
             return "Bookings clash with the block";
         }
 
+        if (violation.Title is { } own)
+        {
+            return own;
+        }
+
         if (RuleTitles.TryGetValue(violation.RuleId, out var title))
         {
             return title;
diff --git a/src/Aries.Bookings.Api/Mappers/BookingContractMapper.cs b/src/Aries.Bookings.Api/Mappers/BookingContractMapper.cs
index bb24a03..3cf0d79 100644
--- a/src/Aries.Bookings.Api/Mappers/BookingContractMapper.cs
+++ b/src/Aries.Bookings.Api/Mappers/BookingContractMapper.cs
@@ -30,10 +30,12 @@ internal static class BookingContractMapper
             ToCatering(view.Catering),
             ToPerson(view.BookedFor),
             ToPerson(view.BookedBy)!,
-            booking.CancelledAt,
+            booking.Status == BookingStatus.Released ? null : booking.CancelledAt,
             ToPerson(view.CancelledBy),
             booking.CancellationReason,
-            booking.CreatedAt);
+            booking.CreatedAt,
+            booking.CheckedInAt,
+            booking.ReleasedAt);
     }
 
     public static PageResponse<BookingResponse> ToResponse(Page<BookingView> page) =>
diff --git a/src/Aries.Bookings.Api/Program.cs b/src/Aries.Bookings.Api/Program.cs
index d8d003a..5fee321 100644
--- a/src/Aries.Bookings.Api/Program.cs
+++ b/src/Aries.Bookings.Api/Program.cs
@@ -1,5 +1,6 @@
 using Aries.Bookings.Api.Assistant;
 using Aries.Bookings.Api.Auth;
+using Aries.Bookings.Api.Background;
 using Aries.Bookings.Api.Configuration;
 using Aries.Bookings.Api.Errors;
 using Aries.Bookings.Persistence;
@@ -31,6 +32,7 @@ services.AddScoped<IUtilisationService, UtilisationService>();
 services.AddScoped<IActivityService, ActivityService>();
 services.AddScoped<IAssistantMessagesService, AssistantMessagesService>();
 services.AddAssistant();
+services.AddHostedService<BookingReleaseService>();
 
 services.AddDemoAndSeedOptions();
 services.AddAuth();
diff --git a/src/Aries.Bookings.Domain/Bookings/Booking.cs b/src/Aries.Bookings.Domain/Bookings/Booking.cs
index 6ac1ddd..33cbc81 100644
--- a/src/Aries.Bookings.Domain/Bookings/Booking.cs
+++ b/src/Aries.Bookings.Domain/Bookings/Booking.cs
@@ -103,6 +103,9 @@ public sealed class Booking
 
     public DateTimeOffset? CheckedInAt { get; }
 
+    /// <summary>BOOK-7: the instant the auto-release freed the slot, kept in the cancellation instant; null unless <c>Released</c>.</summary>
+    public DateTimeOffset? ReleasedAt => Status == BookingStatus.Released ? CancelledAt : null;
+
     /// <summary><see cref="BookingStatus.Pending"/> or <see cref="BookingStatus.Confirmed"/>: the row holds its slot.</summary>
     public bool IsActive => Status is BookingStatus.Pending or BookingStatus.Confirmed;
 
@@ -289,30 +292,77 @@ public sealed class Booking
             return Refused(ViolationKind.BusinessRule, "A reason is needed to cancel someone else's booking. Add the reason and try again.");
         }
 
-        return Result<Booking>.Success(new Booking(
-            Id,
-            Kind,
-            ResourceId,
-            Start,
-            End,
-            BufferMinutes,
-            OccupiedUntil,
-            BookingStatus.Cancelled,
-            ForUserId,
-            MadeByUserId,
-            Attendees,
-            SeatsAtBooking,
-            Title,
-            Reason,
-            CreatedAt,
-            now,
-            byUserId,
-            string.IsNullOrWhiteSpace(reason) ? null : reason,
-            DecidedAt,
-            DecidedByUserId,
-            CheckedInAt));
+        return Result<Booking>.Success(With(draft =>
+        {
+            draft.Status = BookingStatus.Cancelled;
+            draft.CancelledAt = now;
+            draft.CancelledByUserId = byUserId;
+            draft.CancellationReason = string.IsNullOrWhiteSpace(reason) ? null : reason;
+        }));
+    }
+
+    /// <summary>
+    /// BOOK-7 (api-contract C8.6.1): checked in at <paramref name="now"/>, open from 15 minutes before the start to 15
+    /// minutes after it, both inclusive. A second check-in is a <c>Conflict</c>; too early, too late, a block, a booking
+    /// on a resource that is not a room, or one that is not <c>Confirmed</c> is a business-rule violation.
+    /// </summary>
+    public Result<Booking> CheckIn(Resource resource, DateTimeOffset now)
+    {
+        if (CheckedInAt is { } first)
+        {
+            return CheckInRefused(
+                ViolationKind.Conflict,
+                $"You checked in to {resource.Name} at {OfficeTime.DescribeTime(first)}, so nothing changed.",
+                "Already checked in");
+        }
+
+        if (Kind == BookingKind.Block || Status != BookingStatus.Confirmed)
+        {
+            var status = Kind == BookingKind.Block ? "a block" : Status.ToString().ToLowerInvariant();
+            return CheckInRefused(ViolationKind.BusinessRule, $"This booking is {status}, so it can't be checked in. Only a confirmed booking can.");
+        }
+
+        if (resource.TypeCode != ResourceTypeCodes.Room)
+        {
+            return CheckInRefused(ViolationKind.BusinessRule, $"{resource.Name} is a car, and only room bookings are checked in. Nothing to do.");
+        }
+
+        if (now < Start - CheckInWindow)
+        {
+            return CheckInRefused(
+                ViolationKind.BusinessRule,
+                $"Check-in for {resource.Name} opens at {OfficeTime.DescribeTime(Start - CheckInWindow)}, 15 min before the start. Check in from then.",
+                "Check-in not open yet");
+        }
+
+        if (now > Start + CheckInWindow)
+        {
+            return CheckInRefused(
+                ViolationKind.BusinessRule,
+                $"Check-in for {resource.Name} closed at {OfficeTime.DescribeTime(Start + CheckInWindow)}, 15 min after the start. Book it again if you still need it.",
+                "Check-in closed");
+        }
+
+        return Result<Booking>.Success(With(draft => draft.CheckedInAt = now));
     }
 
+    /// <summary>
+    /// BOOK-7's auto-release (api-contract C8.6.1.3): a <c>Confirmed</c> room booking not checked in that is still running,
+    /// start + 15 minutes &lt; <paramref name="now"/> &lt; end (strict on both sides), becomes <c>Released</c> and frees its
+    /// slot. Anything else is refused: at exactly start + 15 minutes it is not yet due, and an ended booking is history.
+    /// </summary>
+    public Result<Booking> Release(Resource resource, DateTimeOffset now) =>
+        IsDueForRelease(resource, now)
+            ? Result<Booking>.Success(With(draft =>
+            {
+                draft.Status = BookingStatus.Released;
+                draft.CancelledAt = now;
+            }))
+            : Result<Booking>.Failure(new RuleViolation(
+                RuleIds.Book7,
+                ViolationKind.BusinessRule,
+                $"This booking on {resource.Name} is not due for release: only a confirmed room booking not checked in that is still running more than 15 minutes after its start is."));
+
     /// <summary>
     /// BOOK-1 (domain half): the first active row on the same resource, other than this booking itself (BOOK-5), whose
     /// <c>[Start, OccupiedUntil)</c> overlaps this one's; null when the slot is free. Touching intervals don't clash.
@@ -368,6 +418,78 @@ public sealed class Booking
             decidedByUserId,
             checkedInAt);
 
+    private static readonly TimeSpan CheckInWindow = TimeSpan.FromMinutes(15);
+
+    private bool IsDueForRelease(Resource resource, DateTimeOffset now) =>
+        Kind == BookingKind.Booking
+        && Status == BookingStatus.Confirmed
+        && resource.TypeCode == ResourceTypeCodes.Room
+        && CheckedInAt is null
+        && Start + CheckInWindow < now
+        && now < End;
+
+    private static Result<Booking> CheckInRefused(ViolationKind kind, string message, string? title = null) =>
+        Result<Booking>.Failure(new RuleViolation(RuleIds.Book7, kind, message, Title: title));
+
+    /// <summary>A copy of this booking with <paramref name="change"/> applied; the one place a changed booking is built.</summary>
+    private Booking With(Action<Draft> change)
+    {
+        var draft = new Draft(this);
+        change(draft);
+        return new Booking(
+            Id,
+            Kind,
+            ResourceId,
+            draft.Start,
+            draft.End,
+            draft.BufferMinutes,
+            draft.OccupiedUntil,
+            draft.Status,
+            ForUserId,
+            MadeByUserId,
+            draft.Attendees,
+            SeatsAtBooking,
+            draft.Title,
+            Reason,
+            CreatedAt,
+            draft.CancelledAt,
+            draft.CancelledByUserId,
+            draft.CancellationReason,
+            draft.DecidedAt,
+            draft.DecidedByUserId,
+            draft.CheckedInAt);
+    }
+
+    /// <summary>The fields a change may alter, starting as this booking's own.</summary>
+    private sealed class Draft(Booking from)
+    {
+        public DateTimeOffset Start { get; set; } = from.Start;
+
+        public DateTimeOffset End { get; set; } = from.End;
+
+        public int BufferMinutes { get; set; } = from.BufferMinutes;
+
+        public DateTimeOffset OccupiedUntil { get; set; } = from.OccupiedUntil;
+
+        public BookingStatus Status { get; set; } = from.Status;
+
+        public int? Attendees { get; set; } = from.Attendees;
+
+        public string? Title { get; set; } = from.Title;
+
+        public DateTimeOffset? CancelledAt { get; set; } = from.CancelledAt;
+
+        public Guid? CancelledByUserId { get; set; } = from.CancelledByUserId;
+
+        public string? CancellationReason { get; set; } = from.CancellationReason;
+
+        public DateTimeOffset? DecidedAt { get; set; } = from.DecidedAt;
+
+        public Guid? DecidedByUserId { get; set; } = from.DecidedByUserId;
+
+        public DateTimeOffset? CheckedInAt { get; set; } = from.CheckedInAt;
+    }
+
     private static Booking Opened(
         Guid id,
         Resource resource,
@@ -439,32 +561,16 @@ public sealed class Booking
                 $"This booking is {Status.ToString().ToLowerInvariant()}, so it can't be changed. Make a new booking instead.");
     }
 
-    private Booking Rescheduled(DateTimeOffset start, DateTimeOffset end, int? attendees, string? title, int bufferMinutes)
-    {
-        var utcEnd = end.ToUniversalTime();
-        return new Booking(
-            Id,
-            Kind,
-            ResourceId,
-            start.ToUniversalTime(),
-            utcEnd,
-            bufferMinutes,
-            utcEnd.AddMinutes(bufferMinutes),
-            Status,
-            ForUserId,
-            MadeByUserId,
-            attendees,
-            SeatsAtBooking,
-            title,
-            Reason,
-            CreatedAt,
-            CancelledAt,
-            CancelledByUserId,
-            CancellationReason,
-            DecidedAt,
-            DecidedByUserId,
-            CheckedInAt);
-    }
+    private Booking Rescheduled(DateTimeOffset start, DateTimeOffset end, int? attendees, string? title, int bufferMinutes) =>
+        With(draft =>
+        {
+            draft.Start = start.ToUniversalTime();
+            draft.End = end.ToUniversalTime();
+            draft.BufferMinutes = bufferMinutes;
+            draft.OccupiedUntil = draft.End.AddMinutes(bufferMinutes);
+            draft.Attendees = attendees;
+            draft.Title = title;
+        });
 
     /// <summary>CON-9: only a pending booking is decided; anything else is a conflict naming its status as the wire shows it (api-contract C2.8).</summary>
     private Result<Booking> Decided(BookingStatus decision, Guid adminId, DateTimeOffset now)
@@ -477,28 +583,12 @@ public sealed class Booking
                 $"This booking is {WireStatus(Status)}, so it can't be approved or rejected. Only a pending booking can."));
         }
 
-        return Result<Booking>.Success(new Booking(
-            Id,
-            Kind,
-            ResourceId,
-            Start,
-            End,
-            BufferMinutes,
-            OccupiedUntil,
-            decision,
-            ForUserId,
-            MadeByUserId,
-            Attendees,
-            SeatsAtBooking,
-            Title,
-            Reason,
-            CreatedAt,
-            CancelledAt,
-            CancelledByUserId,
-            CancellationReason,
-            now,
-            adminId,
-            CheckedInAt));
+        return Result<Booking>.Success(With(draft =>
+        {
+            draft.Status = decision;
+            draft.DecidedAt = now;
+            draft.DecidedByUserId = adminId;
+        }));
     }
 
     /// <summary>The status as api-contract C9 writes it in lower case: <c>pending</c>, <c>active</c>, or <c>cancelled</c> for every row that gave up its slot.</summary>
diff --git a/src/Aries.Bookings.Domain/Common/OfficeTime.cs b/src/Aries.Bookings.Domain/Common/OfficeTime.cs
index 4de44cf..3f712b2 100644
--- a/src/Aries.Bookings.Domain/Common/OfficeTime.cs
+++ b/src/Aries.Bookings.Domain/Common/OfficeTime.cs
@@ -40,6 +40,9 @@ public static class OfficeTime
     public static bool IsOnGrid(DateTimeOffset instant) => ToLocal(instant).TimeOfDay.Ticks % Grid.Ticks == 0;
 
     /// <summary>An instant as a message shows it (UX-1): London time, for example <c>25/11/2026 10:00</c>.</summary>
+    /// <summary>The clock time in Europe/London as <c>HH:mm</c> (api-contract C2.8's <c>{at}</c>, <c>{opens}</c>, <c>{closes}</c>).</summary>
+    public static string DescribeTime(DateTimeOffset instant) => ToLocal(instant).ToString("HH:mm", CultureInfo.InvariantCulture);
+
     public static string Describe(DateTimeOffset instant) => ToLocal(instant).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
 
     /// <summary>A slot as a message shows it (UX-1): <c>14:00–15:00 on 24/11/2026</c>, or both ends in full when it spans days.</summary>
diff --git a/src/Aries.Bookings.Domain/Common/RuleViolation.cs b/src/Aries.Bookings.Domain/Common/RuleViolation.cs
index deba71d..1f19053 100644
--- a/src/Aries.Bookings.Domain/Common/RuleViolation.cs
+++ b/src/Aries.Bookings.Domain/Common/RuleViolation.cs
@@ -4,4 +4,5 @@ public sealed record RuleViolation(
     string RuleId,
     ViolationKind Kind,
     string Message,
-    IReadOnlyDictionary<string, object?>? Extensions = null);
+    IReadOnlyDictionary<string, object?>? Extensions = null,
+    string? Title = null);
diff --git a/src/Aries.Bookings.Persistence/Mappers/BookingMapper.cs b/src/Aries.Bookings.Persistence/Mappers/BookingMapper.cs
index d522ac6..acea1d9 100644
--- a/src/Aries.Bookings.Persistence/Mappers/BookingMapper.cs
+++ b/src/Aries.Bookings.Persistence/Mappers/BookingMapper.cs
@@ -11,12 +11,14 @@ internal static partial class BookingMapper
     [MapProperty(nameof(Booking.Start), nameof(BookingRecord.StartsAt))]
     [MapProperty(nameof(Booking.End), nameof(BookingRecord.EndsAt))]
     [MapperIgnoreSource(nameof(Booking.IsActive))]
+    [MapperIgnoreSource(nameof(Booking.ReleasedAt))]
     [MapperIgnoreTarget(nameof(BookingRecord.Version))]
     public static partial BookingRecord ToRecord(Booking booking);
 
     [MapProperty(nameof(Booking.Start), nameof(BookingRecord.StartsAt))]
     [MapProperty(nameof(Booking.End), nameof(BookingRecord.EndsAt))]
     [MapperIgnoreSource(nameof(Booking.IsActive))]
+    [MapperIgnoreSource(nameof(Booking.ReleasedAt))]
     [MapperIgnoreTarget(nameof(BookingRecord.Version))]
     public static partial void Apply(Booking booking, BookingRecord record);
 
diff --git a/src/Aries.Bookings.Persistence/Repositories/BookingRepository.cs b/src/Aries.Bookings.Persistence/Repositories/BookingRepository.cs
index 229b1e3..a613b41 100644
--- a/src/Aries.Bookings.Persistence/Repositories/BookingRepository.cs
+++ b/src/Aries.Bookings.Persistence/Repositories/BookingRepository.cs
@@ -1,5 +1,6 @@
 using Aries.Bookings.Domain.Bookings;
 using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Resources;
 using Aries.Bookings.Persistence.Mappers;
 using Aries.Bookings.Persistence.Records;
 using Aries.Bookings.Services;
@@ -17,6 +18,8 @@ internal sealed class BookingRepository(BookingsDbContext db) : IBookingReposito
 {
     private static readonly string[] ActiveStatuses = [nameof(BookingStatus.Pending), nameof(BookingStatus.Confirmed)];
 
+    private static readonly TimeSpan ReleaseGrace = TimeSpan.FromMinutes(15);
+
     private static readonly string Active = nameof(CateringOrderStatus.Active);
 
     private sealed class BookingRow
@@ -131,6 +134,20 @@ internal sealed class BookingRepository(BookingsDbContext db) : IBookingReposito
         return [.. records.Select(BookingMapper.ToDomain)];
     }
 
+    /// <summary>BOOK-7 (api-contract C8.6.1.3): tracked, so the release changes these very records; rooms only, start + 15 min &lt; now &lt; end.</summary>
+    public async Task<IReadOnlyList<BookingView>> ListDueForReleaseAsync(DateTimeOffset now, CancellationToken ct)
+    {
+        var confirmed = nameof(BookingStatus.Confirmed);
+        var kind = nameof(BookingKind.Booking);
+        var graceEnded = now - ReleaseGrace;
+        var rows = await Rows()
+            .Where(row => row.Booking.Kind == kind && row.Booking.Status == confirmed && row.Resource.TypeCode == ResourceTypeCodes.Room)
+            .Where(row => row.Booking.CheckedInAt == null && row.Booking.StartsAt < graceEnded && row.Booking.EndsAt > now)
+            .OrderBy(row => row.Booking.StartsAt)
+            .ToListAsync(ct);
+        return await ToViewsAsync(rows, ct);
+    }
+
     public void Add(Booking booking) => db.Set<BookingRecord>().Add(BookingMapper.ToRecord(booking));
 
     public void Update(Booking booking) =>
diff --git a/src/Aries.Bookings.Services/Actor.cs b/src/Aries.Bookings.Services/Actor.cs
index b64fae7..46540d7 100644
--- a/src/Aries.Bookings.Services/Actor.cs
+++ b/src/Aries.Bookings.Services/Actor.cs
@@ -3,4 +3,11 @@ using Aries.Bookings.Domain.Users;
 
 namespace Aries.Bookings.Services;
 
-public sealed record Actor(Guid UserId, Role Role, Channel Channel, Guid? AssistantMessageId);
+public sealed record Actor(Guid UserId, Role Role, Channel Channel, Guid? AssistantMessageId)
+{
+    /// <summary>BOOK-7's release job (api-contract C8.6.1): channel <c>System</c>, and no user behind its audit entries.</summary>
+    public static Actor System { get; } = new(Guid.Empty, Role.Member, Channel.System, null);
+
+    /// <summary>True for <see cref="System"/>: its audit entries name no user.</summary>
+    public bool IsSystem => Channel == Channel.System;
+}
diff --git a/src/Aries.Bookings.Services/AuditEntries.cs b/src/Aries.Bookings.Services/AuditEntries.cs
index 6c06076..6d99191 100644
--- a/src/Aries.Bookings.Services/AuditEntries.cs
+++ b/src/Aries.Bookings.Services/AuditEntries.cs
@@ -15,7 +15,7 @@ internal static class AuditEntries
         Guid? onBehalfOfUserId = null) =>
         new(
             now,
-            actor.UserId,
+            actor.IsSystem ? null : actor.UserId,
             onBehalfOfUserId,
             actor.Channel,
             target.Action,
diff --git a/src/Aries.Bookings.Services/BookingAttendance.cs b/src/Aries.Bookings.Services/BookingAttendance.cs
new file mode 100644
index 0000000..b6bf891
--- /dev/null
+++ b/src/Aries.Bookings.Services/BookingAttendance.cs
@@ -0,0 +1,110 @@
+using Aries.Bookings.Domain.Bookings;
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Services.Ports;
+
+namespace Aries.Bookings.Services;
+
+/// <summary>
+/// BOOK-7's check-in and auto-release and BOOK-8's invite read: the use cases about whether a booking is turned up
+/// to, each following architecture C7 (load, one reading of the clock, the domain call, the change and its audit
+/// entry staged, the one save).
+/// </summary>
+internal sealed class BookingAttendance(
+    IBookingRepository bookings,
+    IUserRepository users,
+    IAuditLog auditLog,
+    IUnitOfWork unitOfWork,
+    TimeProvider clock,
+    BookingWrites writes)
+{
+    private const string NotCheckedInReason = "Not checked in within 15 min";
+
+    public async Task<Result<BookingView>> CheckInAsync(Actor actor, Guid id, CancellationToken ct)
+    {
+        var now = clock.GetUtcNow();
+        if (await users.ForbiddenWriteAsync(actor, ct) is { } forbidden)
+        {
+            return Result<BookingView>.Failure(forbidden);
+        }
+
+        var current = await bookings.GetByIdAsync(id, ct);
+        if (current is null)
+        {
+            return BookingWrites.UnknownBooking<BookingView>(id);
+        }
+
+        if (!IsOwner(actor, current.Booking))
+        {
+            return Result<BookingView>.Failure(new RuleViolation(
+                RuleIds.Book4,
+                ViolationKind.Forbidden,
+                "This booking belongs to someone else, so only its booker can check in to it."));
+        }
+
+        var checkedIn = current.Booking.CheckIn(current.Resource, now);
+        if (!checkedIn.IsSuccess)
+        {
+            return Result<BookingView>.Failure([.. checkedIn.Violations]);
+        }
+
+        bookings.Update(checkedIn.Value);
+        auditLog.Add(AuditEntries.For(actor, now, BookingAudit.Target("checked_in", checkedIn.Value), BookingAudit.Changed(current.Booking, checkedIn.Value)));
+        await unitOfWork.SaveChangesAsync(ct);
+        return Result<BookingView>.Success(current with { Booking = checkedIn.Value });
+    }
+
+    public async Task<Result<IReadOnlyList<Guid>>> ReleaseDueAsync(Actor actor, CancellationToken ct)
+    {
+        var now = clock.GetUtcNow();
+        var released = new List<Guid>();
+        foreach (var due in await bookings.ListDueForReleaseAsync(now, ct))
+        {
+            var freed = due.Booking.Release(due.Resource, now);
+            if (!freed.IsSuccess)
+            {
+                return Result<IReadOnlyList<Guid>>.Failure([.. freed.Violations]);
+            }
+
+            bookings.Update(freed.Value);
+            auditLog.Add(AuditEntries.For(
+                actor, now, BookingAudit.Target("released", freed.Value), BookingAudit.Changed(due.Booking, freed.Value), NotCheckedInReason));
+            await writes.Catering.CancelWithBookingAsync(actor, due.Booking.Id, due.Booking.ResourceId, NotCheckedInReason, now, ct);
+            released.Add(due.Booking.Id);
+        }
+
+        return released.Count == 0 || await TrySaveReleasesAsync(ct)
+            ? Result<IReadOnlyList<Guid>>.Success(released)
+            : Result<IReadOnlyList<Guid>>.Failure(new RuleViolation(
+                RuleIds.Book7,
+                ViolationKind.Conflict,
+                "A booking changed while the release ran, so nothing was released. The next run tries again."));
+    }
+
+    public async Task<Result<BookingView>> GetForInviteAsync(Actor actor, Guid id, CancellationToken ct)
+    {
+        var read = await writes.ReadAsync(actor, id, "download the invite for", ct);
+        return read.IsSuccess && read.Value.Booking.Kind == BookingKind.Block
+            ? Result<BookingView>.Failure(new RuleViolation(
+                RuleIds.Book8,
+                ViolationKind.NotFound,
+                $"Booking {id} is a block, and a block has no invite. Download the invite for a booking instead."))
+            : read;
+    }
+
+    /// <summary>BOOK-7: only the booking's for user or its booker checks in; an admin who is neither is not the owner.</summary>
+    private static bool IsOwner(Actor actor, Booking booking) => booking.ForUserId == actor.UserId || booking.MadeByUserId == actor.UserId;
+
+    /// <summary>The release run's one save; false when a booking changed under it (a stale xmin), so the next run decides again.</summary>
+    private async Task<bool> TrySaveReleasesAsync(CancellationToken ct)
+    {
+        try
+        {
+            await unitOfWork.SaveChangesAsync(ct);
+            return true;
+        }
+        catch (PersistenceConflictException conflict) when (conflict.Reason == ConflictReason.Concurrency)
+        {
+            return false;
+        }
+    }
+}
diff --git a/src/Aries.Bookings.Services/BookingAudit.cs b/src/Aries.Bookings.Services/BookingAudit.cs
index 7202ca6..2742629 100644
--- a/src/Aries.Bookings.Services/BookingAudit.cs
+++ b/src/Aries.Bookings.Services/BookingAudit.cs
@@ -35,11 +35,12 @@ internal static class BookingAudit
         ["attendees"] = booking.Attendees?.ToString(CultureInfo.InvariantCulture),
         ["title"] = booking.Title,
         ["reason"] = booking.Reason,
-        ["cancelledAt"] = booking.CancelledAt is { } at ? AuditEntries.Text(at) : null,
+        ["cancelledAt"] = booking.Status != BookingStatus.Released && booking.CancelledAt is { } at ? AuditEntries.Text(at) : null,
         ["cancelledBy"] = booking.CancelledByUserId?.ToString(),
         ["cancellationReason"] = booking.CancellationReason,
         ["decidedAt"] = booking.DecidedAt is { } decided ? AuditEntries.Text(decided) : null,
         ["decidedBy"] = booking.DecidedByUserId?.ToString(),
+        ["checkedInAt"] = booking.CheckedInAt is { } checkedIn ? AuditEntries.Text(checkedIn) : null,
     };
 
     private static Dictionary<string, string?> Fields(CateringOrder order) => new()
diff --git a/src/Aries.Bookings.Services/BookingService.cs b/src/Aries.Bookings.Services/BookingService.cs
index 0618215..4edc54f 100644
--- a/src/Aries.Bookings.Services/BookingService.cs
+++ b/src/Aries.Bookings.Services/BookingService.cs
@@ -32,6 +32,8 @@ public sealed class BookingService(
         new BookingCatering(cateringItems, cateringOrders, constraints, auditLog),
         new BookingConflicts(bookings, resources, constraints));
 
+    private BookingAttendance attendance => new(bookings, users, auditLog, unitOfWork, clock, writes);
+
     private BookingCatering catering => writes.Catering;
 
     private BookingConflicts conflicts => writes.Conflicts;
@@ -56,7 +58,7 @@ public sealed class BookingService(
     {
         if (actor.Role != Role.Admin && query.UserId is { } userId && userId != actor.UserId)
         {
-            return Result<Page<BookingView>>.Failure(NotYours("Only an admin can list another user's bookings. Remove userId, or sign in as an Admin."));
+            return Result<Page<BookingView>>.Failure(BookingWrites.NotYours("Only an admin can list another user's bookings. Remove userId, or sign in as an Admin."));
         }
 
         var now = clock.GetUtcNow();
@@ -64,16 +66,9 @@ public sealed class BookingService(
         return Result<Page<BookingView>>.Success(await bookings.ListAsync(allowed, ct));
     }
 
-    public async Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct)
-    {
-        var view = await bookings.GetByIdAsync(id, ct);
-        if (view is null)
-        {
-            return BookingWrites.UnknownBooking<BookingView>(id);
-        }
+    public Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct) => writes.ReadAsync(actor, id, "view", ct);
 
-        return MayAct(actor, view.Booking) ? Result<BookingView>.Success(view) : Result<BookingView>.Failure(NotYoursToAct("view"));
-    }
+    public Task<Result<BookingView>> GetForInviteAsync(Actor actor, Guid id, CancellationToken ct) => attendance.GetForInviteAsync(actor, id, ct);
 
     public async Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct)
     {
@@ -113,6 +108,10 @@ public sealed class BookingService(
     public Task<Result<BookingView>> RejectAsync(Actor actor, Guid id, string reason, CancellationToken ct) =>
         writes.DecideAsync(actor, id, "rejected", (booking, now) => booking.Reject(actor.UserId, now), reason, ct);
 
+    public Task<Result<BookingView>> CheckInAsync(Actor actor, Guid id, CancellationToken ct) => attendance.CheckInAsync(actor, id, ct);
+
+    public Task<Result<IReadOnlyList<Guid>>> ReleaseDueAsync(Actor actor, CancellationToken ct) => attendance.ReleaseDueAsync(actor, ct);
+
     public async Task<Result<BookingView>> PreviewCreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct)
     {
         var writing = await BeginCreateAsync(actor, resourceId, details, ct);
@@ -219,13 +218,6 @@ public sealed class BookingService(
     private static DateTimeOffset EndPlusBuffer(DateTimeOffset end, int bufferMinutes) =>
         end > DateTimeOffset.MaxValue.AddMinutes(-bufferMinutes) ? DateTimeOffset.MaxValue : end.AddMinutes(bufferMinutes);
 
-    private static bool MayAct(Actor actor, Booking booking) => actor.Role == Role.Admin || booking.ForUserId == actor.UserId;
-
-    private static RuleViolation NotYours(string message) => new(RuleIds.Book4, ViolationKind.Forbidden, message);
-
-    private static RuleViolation NotYoursToAct(string verb) => NotYours(
-        $"This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.");
-
     private static Result<T> UnknownResource<T>(Guid id) => Result<T>.Failure(new RuleViolation(
         RuleIds.Res1,
         ViolationKind.NotFound,
@@ -310,9 +302,9 @@ public sealed class BookingService(
             return BookingWrites.UnknownBooking<Writing>(id);
         }
 
-        if (!MayAct(actor, current.Booking))
+        if (!BookingWrites.MayAct(actor, current.Booking))
         {
-            return Result<Writing>.Failure(NotYoursToAct("change"));
+            return Result<Writing>.Failure(BookingWrites.NotYoursToAct("change"));
         }
 
         var item = await catering.FindItemAsync(details.Catering, ct);
diff --git a/src/Aries.Bookings.Services/BookingWrites.cs b/src/Aries.Bookings.Services/BookingWrites.cs
index 0b2b69c..1b8075d 100644
--- a/src/Aries.Bookings.Services/BookingWrites.cs
+++ b/src/Aries.Bookings.Services/BookingWrites.cs
@@ -41,6 +41,25 @@ internal sealed class BookingWrites(
         ViolationKind.NotFound,
         $"No booking {id} exists. Check the id, or pick the booking from your bookings list."));
 
+    public static bool MayAct(Actor actor, Booking booking) => actor.Role == Role.Admin || booking.ForUserId == actor.UserId;
+
+    public static RuleViolation NotYours(string message) => new(RuleIds.Book4, ViolationKind.Forbidden, message);
+
+    public static RuleViolation NotYoursToAct(string verb) => NotYours(
+        $"This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.");
+
+    /// <summary>A booking for its owner or an admin; <paramref name="verb"/> completes BOOK-4's refusal (api-contract C2.8's <c>{verb}</c>).</summary>
+    public async Task<Result<BookingView>> ReadAsync(Actor actor, Guid id, string verb, CancellationToken ct)
+    {
+        var view = await bookings.GetByIdAsync(id, ct);
+        if (view is null)
+        {
+            return UnknownBooking<BookingView>(id);
+        }
+
+        return MayAct(actor, view.Booking) ? Result<BookingView>.Success(view) : Result<BookingView>.Failure(NotYoursToAct(verb));
+    }
+
     /// <summary>
     /// BOOK-10: who the booking is for. An Admin may name another user (404 when there is none); anyone else naming
     /// someone other than themselves is <c>Forbidden</c>.
diff --git a/src/Aries.Bookings.Services/IBookingService.cs b/src/Aries.Bookings.Services/IBookingService.cs
index 67026c4..f927a90 100644
--- a/src/Aries.Bookings.Services/IBookingService.cs
+++ b/src/Aries.Bookings.Services/IBookingService.cs
@@ -10,6 +10,12 @@ public interface IBookingService
     /// <summary>Owner or Admin; anyone else is <c>Forbidden</c>.</summary>
     Task<Result<BookingView>> GetAsync(Actor actor, Guid id, CancellationToken ct);
 
+    /// <summary>
+    /// BOOK-8 (api-contract C8.6.2): the booking an invite is made from. Owner or Admin, else <c>Forbidden</c> (BOOK-4); a
+    /// block, which has no invitee, is <c>NotFound</c>. Nothing is written.
+    /// </summary>
+    Task<Result<BookingView>> GetForInviteAsync(Actor actor, Guid id, CancellationToken ct);
+
     /// <summary>BOOK-2 and RES-2 collected, then BOOK-1 (409 with BOOK-9's alternatives); one <c>booking.created</c> entry (AUDIT-1).</summary>
     Task<Result<BookingView>> CreateAsync(Actor actor, Guid resourceId, BookingDetails details, CancellationToken ct);
 
@@ -25,6 +31,20 @@ public interface IBookingService
     /// <summary>CON-9: an admin rejects a pending booking with a reason, freeing its slot; one <c>booking.rejected</c> entry with the reason.</summary>
     Task<Result<BookingView>> RejectAsync(Actor actor, Guid id, string reason, CancellationToken ct);
 
+    /// <summary>
+    /// BOOK-7 (api-contract C8.6.1): the owner (the booking's for user or its booker) checks in inside the window; one
+    /// <c>booking.checked_in</c> entry on the request's channel, in the same save. Anyone else is <c>Forbidden</c> (BOOK-4).
+    /// </summary>
+    Task<Result<BookingView>> CheckInAsync(Actor actor, Guid id, CancellationToken ct);
+
+    /// <summary>
+    /// BOOK-7's auto-release, one run at the clock's now (api-contract C8.6.1.3): every due booking (a <c>Confirmed</c>
+    /// room booking not checked in and still running, start + 15 min &lt; now &lt; end) set to <c>Released</c>,
+    /// its open catering cancelled with it, one <c>booking.released</c> entry each on channel <c>System</c> with no actor.
+    /// Returns the ids released; a run that finds nothing writes nothing.
+    /// </summary>
+    Task<Result<IReadOnlyList<Guid>>> ReleaseDueAsync(Actor actor, CancellationToken ct);
+
     /// <summary>
     /// Assistant C2 (<c>propose_booking</c>): <see cref="CreateAsync"/>'s every check, the same violations (BOOK-1 with
     /// BOOK-9's alternatives included), and on success the booking that would be made. Nothing is saved, no audit entry.
diff --git a/src/Aries.Bookings.Services/Ports/IBookingRepository.cs b/src/Aries.Bookings.Services/Ports/IBookingRepository.cs
index 3ea3edb..f4d4dcb 100644
--- a/src/Aries.Bookings.Services/Ports/IBookingRepository.cs
+++ b/src/Aries.Bookings.Services/Ports/IBookingRepository.cs
@@ -34,6 +34,14 @@ public interface IBookingRepository
     /// </summary>
     Task<IReadOnlyList<Booking>> ListActiveFutureForUserOfTypeAsync(Guid userId, string typeCode, DateTimeOffset now, CancellationToken ct);
 
+    /// <summary>
+    /// BOOK-7's auto-release (api-contract C8.6.1): the <c>Confirmed</c> bookings (not blocks) on rooms with
+    /// <c>checked_in_at</c> null that are still running: start + 15 minutes &lt; <paramref name="now"/> &lt; end, strictly
+    /// (C8.6.1.3); an ended booking is never listed. Tracked, as
+    /// <see cref="GetByIdAsync"/>, so a later <see cref="Update"/> changes these very records.
+    /// </summary>
+    Task<IReadOnlyList<BookingView>> ListDueForReleaseAsync(DateTimeOffset now, CancellationToken ct);
+
     /// <summary>Stages the insert; the use case's one <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
     void Add(Booking booking);
 
diff --git a/src/Aries.Bookings.Web/src/app/core/api/bookings.service.ts b/src/Aries.Bookings.Web/src/app/core/api/bookings.service.ts
index 49e83de..4e45e16 100644
--- a/src/Aries.Bookings.Web/src/app/core/api/bookings.service.ts
+++ b/src/Aries.Bookings.Web/src/app/core/api/bookings.service.ts
@@ -5,7 +5,7 @@ import { IDEMPOTENCY_KEY } from '../write/idempotency.interceptor';
 import { Page } from './page';
 import type { ResourceType } from './resources.service';
 
-// api-contract C8.6, C9 (BOOK-1, BOOK-2, BOOK-4, BOOK-5, BOOK-6), C11 (API-5). Bookings are never cached (UX-3).
+// api-contract C8.6, C8.6.1, C8.6.2, C9 (BOOK-1, BOOK-2, BOOK-4, BOOK-5, BOOK-6, BOOK-7, BOOK-8), C11 (API-5). Bookings are never cached (UX-3).
 
 export type BookingKind = 'Booking' | 'Block';
 export type BookingStatus = 'Active' | 'Pending' | 'Cancelled';
@@ -51,6 +51,10 @@ export interface Booking {
   cancelledBy: Person | null;
   cancelReason: string | null;
   createdAt: string;
+  /** BOOK-7: set by the check-in, null otherwise (api-contract C9). */
+  checkedInAt: string | null;
+  /** BOOK-7: the instant the auto-release job released it, null otherwise. A released row's `status` is `Cancelled` (C8.6.1.4). */
+  releasedAt: string | null;
 }
 
 /** `catering` of the create and change bodies (api-contract C8.6, RES-4): an add-on to a room booking. */
@@ -137,4 +141,19 @@ export class BookingsService {
   reject(id: string, reason: string): Observable<Booking> {
     return this.http.post<Booking>(`/api/bookings/${id}/rejection`, { reason });
   }
+
+  /** `POST /api/bookings/{id}/check-in`, no body (BOOK-7; not a C11 route, so no Idempotency-Key). */
+  checkIn(id: string): Observable<Booking> {
+    return this.http.post<Booking>(`/api/bookings/${id}/check-in`, null);
+  }
+
+  /** The route of the booking's calendar invite (api-contract C8.6.2); it needs the bearer token, so `invite` fetches it. */
+  inviteHref(id: string): string {
+    return `/api/bookings/${id}/calendar-invite`;
+  }
+
+  /** `GET /api/bookings/{id}/calendar-invite` (BOOK-8): the `.ics` text, through the app's client so the token rides. */
+  invite(id: string): Observable<string> {
+    return this.http.get(this.inviteHref(id), { responseType: 'text' });
+  }
 }
diff --git a/src/Aries.Bookings.Web/src/app/core/download/save-text-file.ts b/src/Aries.Bookings.Web/src/app/core/download/save-text-file.ts
new file mode 100644
index 0000000..e2d1fa5
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/core/download/save-text-file.ts
@@ -0,0 +1,9 @@
+/** Saves `text` as the file `fileName` through the browser's own download (BOOK-8): a short-lived object URL on a hidden link. */
+export function saveTextFile(text: string, fileName: string, mimeType: string): void {
+  const url = URL.createObjectURL(new Blob([text], { type: mimeType }));
+  const link = document.createElement('a');
+  link.href = url;
+  link.download = fileName;
+  link.click();
+  URL.revokeObjectURL(url);
+}
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
index d0c70a7..8b631cf 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.html
@@ -73,7 +73,7 @@
           </div>
         </div>
       }
-      <article class="k-booking-card" [class.k-booking-card--cancelled]="state() === 'cancelled'" [class.k-booking-card--block]="state() === 'block'"
+      <article class="k-booking-card" [class.k-booking-card--cancelled]="state() === 'cancelled'" [class.k-booking-card--released]="state() === 'released'" [class.k-booking-card--block]="state() === 'block'"
         [attr.data-comp]="'booking-card · pattern · ' + state()" role="article" aria-labelledby="bk-card-name">
         <div class="k-booking-card__when">
           <p class="k-booking-card__date k-num">{{ when(current).date }}</p>
@@ -95,6 +95,8 @@
           }
           @if (state() === 'cancelled') {
             <p class="k-booking-card__note k-num">{{ cancelledNote(current) }}</p>
+          } @else if (state() === 'released') {
+            <p class="k-booking-card__note k-num">{{ releasedNote(current) }}</p>
           } @else if (state() === 'pending') {
             <p class="k-booking-card__note">Needs an admin’s approval <span class="k-rule-chip">CON-9</span></p>
           }
@@ -104,6 +106,9 @@
             @case ('cancelled') {
               <span class="k-status-tag k-status-tag--cancelled"><ng-container *ngTemplateOutlet="banIcon" />Cancelled</span>
             }
+            @case ('released') {
+              <span class="k-status-tag k-status-tag--released"><span class="k-icon" data-icon="circle-minus" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="M8 12h8" /></svg></span>Released</span>
+            }
             @case ('pending') {
               <span class="k-status-tag k-status-tag--pending">Pending</span>
             }
@@ -280,6 +285,7 @@
       </section>
     }
 
+    @if (state() !== 'released') {
     <section class="s-stack-tight" data-region="cancel" data-req="BOOK-4 UX-2" [attr.aria-label]="isAsking() ? 'Cancel this booking' : null"
       [attr.aria-labelledby]="isAsking() ? null : 'cnl-title'">
       @if (state() === 'cancelled') {
@@ -346,6 +352,27 @@
         </div>
       }
     </section>
+    }
+
+    @if (hasInvite()) {
+      <div class="s-stack-tight" data-region="calendar-invite" data-req="BOOK-8">
+        <div class="s-cluster">
+          <a class="k-link" [href]="inviteHref(current)" download data-comp="link · primitive · default" (click)="downloadInvite($event, current)"><span class="k-icon" data-icon="calendar" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M8 2v3" /><path d="M16 2v3" /><rect x="3" y="3" width="18" height="18" rx="2" /><path d="M3 9h18" /></svg></span>Download the calendar invite (.ics)</a>
+        </div>
+        @if (inviteProblem(); as problem) {
+          <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+            <ng-container *ngTemplateOutlet="alertIcon" />
+            <div class="k-inline-alert__body">
+              <p class="k-inline-alert__title">The calendar invite didn’t download.</p>
+              <p class="k-inline-alert__text">{{ problem.detail ?? problem.title }}</p>
+              @if (problem.traceId) {
+                <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
+              }
+            </div>
+          </div>
+        }
+      </div>
+    }
 
     <div class="s-cluster" data-region="history-link" data-req="AUDIT-2">
       <a class="k-link" routerLink="/activity" [queryParams]="{ entityId: current.id }" data-comp="link · primitive · default"><span class="k-icon" data-icon="file-text" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M6 22a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h8a2.4 2.4 0 0 1 1.704.706l3.588 3.588A2.4 2.4 0 0 1 20 8v12a2 2 0 0 1-2 2z" /><path d="M14 2v5a1 1 0 0 0 1 1h5" /><path d="M10 9H8" /><path d="M16 13H8" /><path d="M16 17H8" /></svg></span>See this booking’s history</a>
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.invite.spec.ts b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.invite.spec.ts
new file mode 100644
index 0000000..25c4eb1
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.invite.spec.ts
@@ -0,0 +1,288 @@
+import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
+import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
+import { ComponentFixture, TestBed } from '@angular/core/testing';
+import { provideRouter } from '@angular/router';
+import { ids, people, serverError } from '../../../../testing/f4-bookings';
+import { sessionOf, users } from '../../../../testing/f5-constraints';
+import { f8, inviteUrl } from '../../../../testing/f8-check-in';
+import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
+import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
+import { authInterceptor } from '../../../core/auth/auth.interceptor';
+import { SessionStore } from '../../../core/auth/session.store';
+import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
+import { errorInterceptor } from '../../../core/problem/error.interceptor';
+import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
+import { BookingDetail } from './booking';
+
+// BOOK-8 (calendar invite, mocked) and BOOK-7's released state on the booking screen (docs/design/screens/booking:
+// calendar-invite is signed in ready only; released draws page-header, booking-detail and history-link). The invite is
+// api-contract C8.6.2's `GET /api/bookings/{id}/calendar-invite` (Owner/Admin, `text/calendar`, a Block 404). The
+// signed link reads "Download the calendar invite (.ics)" and carries `download`. The route needs the bearer token
+// (C8.6: Owner/Admin), which the app sends only on its own HTTP client's requests (web-architecture C6), so a click
+// fetches the invite through that client and the browser's own navigation to the href is prevented. Seed rows: 820
+// (Board Room, for Jordan Lee, booked by Priya Shah), read as Priya; 770 (Thames, Maya Chen's Sprint planning, released
+// 20/11/2026 10:30), read as Maya. The browser is en-US in New York (UX-1).
+
+/** A C9 Booking of kind Block on Kew by Priya Shah, Thu 26/11/2026 09:00–13:00 (seed-shaped id, no seed row). */
+const kewBlock = {
+  id: '00000000-0000-4000-8000-4000000f8808', kind: 'Block', status: 'Active',
+  resource: { id: ids.kew, name: 'Kew', type: 'Room', seats: 6, plate: null },
+  start: '2026-11-26T09:00:00Z', end: '2026-11-26T13:00:00Z', attendees: null, title: null, catering: null,
+  bookedFor: null, bookedBy: people.priya,
+  cancelledAt: null, cancelledBy: null, cancelReason: null, createdAt: '2026-11-23T10:00:00Z', checkedInAt: null, releasedAt: null,
+};
+
+const INVITE_WORDS = 'Download the calendar invite (.ics)';
+
+describe('BookingDetail · F8 calendar invite (BOOK-8) and released (BOOK-7)', () => {
+  asAnEnUsBrowserInNewYork();
+
+  let fixture: ComponentFixture<BookingDetail>;
+  let backend: HttpTestingController;
+  let s: ReturnType<typeof screenOf<BookingDetail>>;
+
+  const readOf = (id: string) => (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === `/api/bookings/${id}`;
+
+  async function show(body: { id: string }) {
+    fixture.componentRef.setInput('id', body.id);
+    await s.settle();
+    for (const read of backend.match(readOf(body.id))) read.flush(body);
+    await s.settle();
+  }
+
+  async function openAs(who: (typeof users)[keyof typeof users], body: { id: string }) {
+    sessionStorage.clear();
+    TestBed.configureTestingModule({
+      imports: [BookingDetail],
+      providers: [
+        provideRouter([{ path: '**', children: [] }]),
+        provideHttpClient(withInterceptors([authInterceptor, idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
+        provideHttpClientTesting(),
+      ],
+    });
+    TestBed.inject(SessionStore).set(sessionOf(who));
+    backend = TestBed.inject(HttpTestingController);
+    fixture = TestBed.createComponent(BookingDetail);
+    s = screenOf(fixture);
+    await show(body);
+  }
+
+  beforeEach(() => {
+    vi.useFakeTimers({ toFake: ['Date'] });
+    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
+  });
+
+  afterEach(() => {
+    vi.useRealTimers();
+    sessionStorage.clear();
+  });
+
+  const invite = () => s.region('calendar-invite');
+  const inviteLinks = () => s.links(s.host(), /^Download the calendar invite \(\.ics\)$/);
+  const inviteLink = () => s.mustFind(inviteLinks()[0], `the link ${INVITE_WORDS}`);
+  const inviteReads = () => backend.match((r) => r.method === 'GET' && r.url === inviteUrl(f8.boardMeeting.id));
+
+  it('BOOK-8 · 820’s calendar-invite region has the link Download the calendar invite (.ics) to GET /api/bookings/820/calendar-invite, with download', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+
+    const region = s.mustFind(invite(), 'the calendar-invite region');
+    expect(region.getAttribute('data-req')).toBe('BOOK-8');
+    const link = inviteLink();
+    expect(region.contains(link), 'the link is inside the calendar-invite region').toBe(true);
+    expect(link.getAttribute('href')).toBe(inviteUrl(f8.boardMeeting.id));
+    expect(link.hasAttribute('download'), 'the link has a download attribute').toBe(true);
+    expect(link.getAttribute('data-comp')).toBe('link · primitive · default');
+  });
+
+  it('BOOK-8 · a click on the invite link fetches GET /api/bookings/820/calendar-invite once through the app’s client, with the bearer token, and does not navigate', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+
+    const click = new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 });
+    const navigated = inviteLink().dispatchEvent(click);
+    await s.settle();
+
+    expect(navigated, 'the browser’s own navigation to the href (it would carry no token) is prevented').toBe(false);
+    const reads = inviteReads();
+    expect(reads.length, `GET ${inviteUrl(f8.boardMeeting.id)} requests`).toBe(1);
+    expect(reads[0].request.headers.get('Authorization')).toBe(`Bearer ${sessionOf(users.priya).accessToken}`);
+  });
+
+  it('BOOK-8 · moving from 820 to a Block (Kew, 26/11/2026 09:00–13:00) takes the invite link away: a block has no invitee (C8.6.2: 404)', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+    expect(inviteLinks().length, 'invite links on 820').toBe(1);
+
+    await show(kewBlock);
+
+    expect(words(s.region('booking-detail'))).toContain('Kew');
+    expect(inviteLinks().length, 'invite links on the block').toBe(0);
+    expect(invite(), 'the calendar-invite region on the block').toBeNull();
+  });
+
+  it('BOOK-8 · moving from 820 to its cancelled read takes the invite link away (signed cancelled state: no calendar-invite)', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+    expect(inviteLinks().length, 'invite links on 820').toBe(1);
+
+    // 820 becomes cancelled the way the signed cancelled state does: Cancel booking, confirm, the server's 200 with the
+    // cancelled booking, then any fresh read of it answered the same. (setInput('id') with 820's own id changes nothing.)
+    s.button(s.region('cancel'), /^Cancel booking$/).click();
+    await s.settle();
+    const dialog = s.mustFind(s.region('cancel')?.querySelector('[data-comp^="confirm-dialog"]'), 'the confirm dialog');
+    s.button(dialog, /^Cancel booking$/).click();
+    await s.settle();
+    const cancellations = backend.match((r) => r.method === 'POST' && r.url === `/api/bookings/${f8.boardMeeting.id}/cancellation`);
+    s.mustFind(cancellations[0], 'the cancellation POST').flush(f8.boardMeetingCancelled);
+    await s.settle();
+    for (const read of backend.match(readOf(f8.boardMeeting.id))) read.flush(f8.boardMeetingCancelled);
+    await s.settle();
+
+    expect(words(s.region('booking-detail'))).toContain('Cancelled');
+    expect(inviteLinks().length, 'invite links on the cancelled 820').toBe(0);
+    expect(invite(), 'the calendar-invite region on the cancelled 820').toBeNull();
+  });
+
+  it('BOOK-7 · Maya’s released 770 reads Released 10:30: not checked in. with the Released tag, never Cancelled, in London time', async () => {
+    await openAs(users.maya, f8.sprintPlanningReleased);
+
+    const card = s.mustFind(s.region('booking-detail')?.querySelector('[data-comp^="booking-card"]'), 'the booking card');
+    expect(card.getAttribute('data-comp')).toBe('booking-card · pattern · released');
+    expect(words(card)).toContain('Released 10:30: not checked in.');
+    expect(words(card.querySelector('.k-status-tag'))).toBe('Released');
+    expect(words(card)).not.toContain('Cancelled');
+    expect(words(card)).not.toContain('05:30');
+  });
+
+  it('BOOK-7 · F6/10 · a released booking (770) draws no change form, no cancel and no invite link; its history link stays', async () => {
+    await openAs(users.maya, f8.sprintPlanningReleased);
+
+    expect(s.region('booking-detail'), 'the booking-detail region').toBeTruthy();
+    expect(s.region('change-form'), 'the change-form region').toBeNull();
+    expect(s.region('cancel'), 'the cancel region').toBeNull();
+    expect(invite(), 'the calendar-invite region').toBeNull();
+    expect(inviteLinks().length, 'invite links').toBe(0);
+    expect(s.region('history-link'), 'the history-link region').toBeTruthy();
+  });
+
+  // --- David's ruling, 2026-11-22, "Data decides": the invite link shows on every loaded Booking page (ready, busy,
+  // confirm, clash, success, pending, violation) and never for a Block, cancelled, released, loading, error or
+  // forbidden. The states are reached as the signed pages draw them: 828 (Ben Carter's, read by the admin) for busy,
+  // clash, success and violation; 820 for confirm; 821 (Aisha Rahman's, Pending) for pending. -------------------------
+
+  const changeForm = () => s.region('change-form');
+  const cancelRegion = () => s.region('cancel');
+  const putsOf = (id: string) => backend.match((r) => r.method === 'PUT' && r.url === `/api/bookings/${id}`);
+
+  /** The invite link of booking `id` is drawn, inside the calendar-invite region, to its C8.6.2 route. */
+  function expectInviteFor(id: string, state: string) {
+    const links = inviteLinks();
+    expect(links.length, `invite links in ${state}`).toBe(1);
+    expect(invite()?.contains(links[0] ?? null), `the ${state} invite link is inside the calendar-invite region`).toBe(true);
+    expect(links[0]?.getAttribute('href'), `the ${state} invite link`).toBe(inviteUrl(id));
+  }
+
+  /** As the admin, 828 moved to Tue 24/11/2026 `start`–`end` with Save change pressed; the PUT is left in flight. */
+  async function moveBen(start: string, end: string) {
+    await openAs(users.priya, f8.thamesSupplier);
+    s.type(s.control(changeForm(), 'Date'), '24/11/2026');
+    s.type(s.control(changeForm(), 'Start'), start);
+    s.type(s.control(changeForm(), 'End'), end);
+    await s.settle();
+    s.button(changeForm(), /^Save change$/).click();
+    await s.settle();
+  }
+
+  it('BOOK-8 · data decides: busy (828’s Save change in flight) still shows the invite link', async () => {
+    await moveBen('13:00', '14:00');
+    expect(putsOf(f8.thamesSupplier.id).length, 'the PUT in flight').toBe(1);
+
+    expectInviteFor(f8.thamesSupplier.id, 'busy');
+  });
+
+  it('BOOK-8 · data decides: confirm (820’s cancel dialog open) still shows the invite link', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+    s.button(cancelRegion(), /^Cancel booking$/).click();
+    await s.settle();
+    expect(cancelRegion()?.querySelector('[data-comp^="confirm-dialog"]'), 'the confirm dialog').toBeTruthy();
+
+    expectInviteFor(f8.boardMeeting.id, 'confirm');
+  });
+
+  it('BOOK-8 · data decides: clash (828’s PUT refused with 409 BOOK-1) still shows the invite link', async () => {
+    await moveBen('14:00', '15:00');
+    s.mustFind(putsOf(f8.thamesSupplier.id)[0], 'the PUT')
+      .flush({ ...PINNED.bookingClash, instance: `/api/bookings/${f8.thamesSupplier.id}` }, { status: 409, statusText: 'Conflict' });
+    await s.settle();
+    expect(changeForm()?.querySelector('[data-comp^="clash-panel"]'), 'the clash panel').toBeTruthy();
+
+    expectInviteFor(f8.thamesSupplier.id, 'clash');
+  });
+
+  it('BOOK-8 · data decides: success (828 moved, Booking changed) still shows the invite link', async () => {
+    await moveBen('13:00', '14:00');
+    s.mustFind(putsOf(f8.thamesSupplier.id)[0], 'the PUT').flush(f8.thamesSupplierMoved);
+    await s.settle();
+    for (const read of backend.match(readOf(f8.thamesSupplier.id))) read.flush(f8.thamesSupplierMoved);
+    await s.settle();
+    expect(words(s.region('booking-detail')?.querySelector('.k-inline-alert__title'))).toBe('Booking changed');
+
+    expectInviteFor(f8.thamesSupplier.id, 'success');
+  });
+
+  it('BOOK-8 · data decides: violation (828’s PUT refused with 422 CON-1 and CON-4) still shows the invite link', async () => {
+    await moveBen('16:00', '21:00');
+    s.mustFind(putsOf(f8.thamesSupplier.id)[0], 'the PUT')
+      .flush({ ...PINNED.twoRulesBroken, instance: `/api/bookings/${f8.thamesSupplier.id}` }, { status: 422, statusText: 'Unprocessable Entity' });
+    await s.settle();
+    expect(words(changeForm())).toContain('CON-4');
+
+    expectInviteFor(f8.thamesSupplier.id, 'violation');
+  });
+
+  it('BOOK-8 · data decides: pending (Aisha Rahman’s 821, Pending) shows the invite link', async () => {
+    await openAs(users.aisha, f8.aishaPending);
+    expect(words(s.region('booking-detail'))).toContain('Pending');
+
+    expectInviteFor(f8.aishaPending.id, 'pending');
+  });
+
+  it('BOOK-8 · data decides: moving from 820 to another booking still loading takes the invite link away', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+    expect(inviteLinks().length, 'invite links on 820').toBe(1);
+
+    fixture.componentRef.setInput('id', f8.thamesSupplier.id);
+    await s.settle();
+    expect(backend.match(readOf(f8.thamesSupplier.id)).length, 'the read of 828 in flight').toBe(1);
+
+    expect(inviteLinks().length, 'invite links while 828 loads').toBe(0);
+    expect(invite(), 'the calendar-invite region while 828 loads').toBeNull();
+  });
+
+  it('BOOK-8 · data decides: moving from 820 to a booking whose read fails (500) shows no invite link', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+    expect(inviteLinks().length, 'invite links on 820').toBe(1);
+
+    fixture.componentRef.setInput('id', f8.thamesSupplier.id);
+    await s.settle();
+    for (const read of backend.match(readOf(f8.thamesSupplier.id))) read.flush(serverError('00-f8-invite-500'), { status: 500, statusText: 'Server Error' });
+    await s.settle();
+
+    expect(words(s.region('booking-detail'))).toContain('The booking didn’t load.');
+    expect(inviteLinks().length, 'invite links after a failed read').toBe(0);
+    expect(invite(), 'the calendar-invite region after a failed read').toBeNull();
+  });
+
+  it('BOOK-8 · data decides: moving from 820 to a booking that isn’t yours (403 BOOK-4) shows no invite link', async () => {
+    await openAs(users.priya, f8.boardMeeting);
+    expect(inviteLinks().length, 'invite links on 820').toBe(1);
+
+    fixture.componentRef.setInput('id', f8.thamesSupplier.id);
+    await s.settle();
+    for (const read of backend.match(readOf(f8.thamesSupplier.id))) {
+      read.flush({ ...PINNED.notYours, instance: `/api/bookings/${f8.thamesSupplier.id}` }, { status: 403, statusText: 'Forbidden' });
+    }
+    await s.settle();
+
+    expect(words(s.region('booking-detail'))).toContain('This booking isn’t yours.');
+    expect(inviteLinks().length, 'invite links on a forbidden booking').toBe(0);
+    expect(invite(), 'the calendar-invite region on a forbidden booking').toBeNull();
+  });
+});
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.ts b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.ts
index afc9cc9..5f3e9cd 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.ts
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/booking/booking.ts
@@ -5,6 +5,7 @@ import {
 import { RouterLink } from '@angular/router';
 import { Booking, BookingChange, BookingsService } from '../../../core/api/bookings.service';
 import { SessionStore } from '../../../core/auth/session.store';
+import { saveTextFile } from '../../../core/download/save-text-file';
 import { FieldEntry, resolveInstant } from '../../../core/forms/field-entry';
 import { Alternative, ApiProblem } from '../../../core/problem/problem';
 import { fieldIssues, isBookingClash } from '../../../core/problem/problem-issues';
@@ -16,7 +17,7 @@ const NO_PEOPLE = 'Enter the number of people, 1 or more';
 const NO_REASON = 'Enter a reason';
 
 /** What the booking card looks like: the sink's `booking-card` states a single booking can be in. */
-type CardState = 'upcoming' | 'cancelled' | 'pending' | 'block';
+type CardState = 'upcoming' | 'cancelled' | 'released' | 'pending' | 'block';
 
 /** A line the page shows above the booking after a write or a stale read: the API's own words or the screen's signed
  * words for the outcome. */
@@ -94,17 +95,22 @@ export class BookingDetail {
 
   protected readonly state = computed<CardState>(() => {
     const current = this.booking();
+    if (current?.releasedAt) return 'released';
     if (current?.status === 'Cancelled') return 'cancelled';
     if (current?.kind === 'Block') return 'block';
     return current?.status === 'Pending' ? 'pending' : 'upcoming';
   });
-  protected readonly isActive = computed(() => this.booking() !== null && this.state() !== 'cancelled');
+  protected readonly isActive = computed(() => this.booking() !== null && this.state() !== 'cancelled' && this.state() !== 'released');
+  /** BOOK-8: the invite is for a Booking that is not cancelled or released; a Block has no invitee (api-contract C8.6.2). */
+  protected readonly hasInvite = computed(
+    () => this.isActive() && this.booking()?.kind !== 'Block' && !this.isLoading() && this.loadProblem() === null);
   /** BOOK-5: a maintenance block (RES-5) is cancelled, never changed. */
   protected readonly isChangeable = computed(() => this.isActive() && this.booking()?.kind !== 'Block');
   protected readonly cateringCancelled = computed(() => this.booking()?.catering?.status === 'Cancelled');
 
   protected readonly save = writeAction(() => this.bookings.change(this.id(), this.pendingChange));
   protected readonly cancellation = writeAction(() => this.bookings.cancel(this.id(), this.needsReason() ? this.reason().trim() : undefined));
+  protected readonly inviteProblem = signal<ApiProblem | null>(null);
   private pendingChange: BookingChange = { start: '', end: '', attendees: 0, title: '' };
 
   constructor() {
@@ -144,6 +150,11 @@ export class BookingDetail {
     return parts.filter((part) => part).join(' · ');
   }
 
+  /** "Released 10:30: not checked in.", the release time in London (BOOK-7, UX-1). */
+  protected releasedNote(current: Booking): string {
+    return `Released ${formatTime(current.releasedAt ?? '')}: not checked in.`;
+  }
+
   /** "Cancelled 23/11/2026 10:00 by Jordan Lee: reason", in London time. */
   protected cancelledNote(current: Booking): string {
     const when = current.cancelledAt ? ` ${formatDateTime(current.cancelledAt)}` : '';
@@ -308,6 +319,23 @@ export class BookingDetail {
     this.cancelProblem.set(problem);
   }
 
+  // --- calendar invite (BOOK-8) -----------------------------------------------------------------------------------------
+
+  protected inviteHref(current: Booking): string {
+    return this.bookings.inviteHref(current.id);
+  }
+
+  /** The route needs the bearer token, which only the app's own client sends (web-architecture C6): fetch the `.ics`
+   * through it and save it, instead of letting the browser navigate to the link. */
+  protected downloadInvite(event: Event, current: Booking): void {
+    event.preventDefault();
+    this.inviteProblem.set(null);
+    this.bookings.invite(current.id).subscribe({
+      next: (calendar) => saveTextFile(calendar, `aries-booking-${current.id}.ics`, 'text/calendar'),
+      error: (problem: ApiProblem) => this.inviteProblem.set(problem),
+    });
+  }
+
   // --- reading ---------------------------------------------------------------------------------------------------------
 
   /** What the server says the booking is: the card and the change form both follow it. */
@@ -323,6 +351,7 @@ export class BookingDetail {
     this.people.set(current.attendees === null ? '' : String(current.attendees));
     this.peopleError.set(null);
     this.changeProblem.set(null);
+    this.inviteProblem.set(null);
   }
 
   /** Reads the booking again after a refusal that says it changed under us, keeping the notice on screen. */
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.check-in.spec.ts b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.check-in.spec.ts
new file mode 100644
index 0000000..7cf2f07
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.check-in.spec.ts
@@ -0,0 +1,340 @@
+import { HttpRequest, provideHttpClient, withInterceptors } from '@angular/common/http';
+import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
+import { ComponentFixture, TestBed } from '@angular/core/testing';
+import { provideRouter } from '@angular/router';
+import { page } from '../../../../testing/f4-bookings';
+import { sessionOf, users } from '../../../../testing/f5-constraints';
+import { checkInUrl, f8 } from '../../../../testing/f8-check-in';
+import { PINNED_PROBLEMS as PINNED } from '../../../../testing/pinned-problems';
+import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../../testing/screen-harness';
+import { SessionStore } from '../../../core/auth/session.store';
+import { cacheInterceptor } from '../../../core/cache/cache.interceptor';
+import { errorInterceptor } from '../../../core/problem/error.interceptor';
+import { idempotencyInterceptor } from '../../../core/write/idempotency.interceptor';
+import { MyBookings } from './my-bookings';
+
+// BOOK-7 (check-in and auto-release, COULD) and UX-2 on my-bookings' check-in region (docs/design/screens/my-bookings:
+// ready, busy, released). The app's clock is the design now, Mon 23/11/2026 10:00 London; the browser is en-US in New
+// York (UX-1). api-contract C8.6.1.1: check-in is open from 15 min before a booking's start to 15 min after it, both
+// inclusive, for an owner's (the for user's or the booker's) Confirmed room booking (not a car, not a block). The
+// check-in is `POST /api/bookings/{id}/check-in` with no body (C8.6 names none; it is not a C11 route, so no
+// Idempotency-Key). The signed words: ready and busy draw "Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in
+// yet. If you don’t check in within 15 min of the start, the booking is released." with "Check in to Focus Pod 1"
+// (busy: "Checking in…", disabled, aria-busy); released draws "Thames · Fri 20/11/2026 · 10:15–12:15. Released 10:30:
+// not checked in within 15 min of the start." and the released card's "Released 10:30: not checked in.".
+describe('MyBookings · F8 check-in (BOOK-7)', () => {
+  asAnEnUsBrowserInNewYork();
+
+  let fixture: ComponentFixture<MyBookings>;
+  let backend: HttpTestingController;
+  let s: ReturnType<typeof screenOf<MyBookings>>;
+
+  /** Opens My bookings as `who`; `pastPage` is the query parameter the past list's pager sets (page 1 unless given). */
+  async function open(who: (typeof users)[keyof typeof users], pastPage?: number) {
+    sessionStorage.clear();
+    TestBed.configureTestingModule({
+      imports: [MyBookings],
+      providers: [
+        provideRouter([{ path: '**', children: [] }]),
+        provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
+        provideHttpClientTesting(),
+      ],
+    });
+    TestBed.inject(SessionStore).set(sessionOf(who));
+    backend = TestBed.inject(HttpTestingController);
+    fixture = TestBed.createComponent(MyBookings);
+    if (pastPage !== undefined) fixture.componentRef.setInput('pastPage', pastPage);
+    s = screenOf(fixture);
+    await s.settle();
+  }
+
+  beforeEach(() => {
+    vi.useFakeTimers({ toFake: ['Date'] });
+    vi.setSystemTime(new Date('2026-11-23T10:00:00Z'));
+  });
+
+  afterEach(() => {
+    vi.useRealTimers();
+    sessionStorage.clear();
+  });
+
+  const isRead = (r: HttpRequest<unknown>) => r.method === 'GET' && r.url === '/api/bookings';
+  const isUpcoming = (r: HttpRequest<unknown>) => isRead(r) && r.params.get('sort') !== '-start';
+  const isPast = (r: HttpRequest<unknown>) => isRead(r) && r.params.get('sort') === '-start';
+  const isCheckIn = (r: HttpRequest<unknown>) => r.method === 'POST' && /^\/api\/bookings\/[^/]+\/check-in$/.test(r.url);
+
+  /** Answers every pending list read: the upcoming read with `upcoming`, the past read with `past`. */
+  async function answer(upcoming: unknown[], past: unknown[] = []) {
+    for (const r of backend.match(isUpcoming)) r.flush(page(upcoming));
+    for (const r of backend.match(isPast)) r.flush(page(past));
+    await s.settle();
+  }
+
+  const checkIn = () => s.region('check-in');
+  const list = () => s.region('booking-list');
+  const cards = () => [...(list()?.querySelectorAll('[data-comp^="booking-card"]') ?? [])];
+  const cardOf = (title: string) => s.mustFind(cards().find((c) => words(c).includes(title)), `the booking card of ${title}`);
+  const checkInButtons = () => s.buttons(s.host(), /^Check in to /);
+  const checkInButton = (resource: string) => s.button(checkIn(), new RegExp(`^Check in to ${resource}$`));
+  const checkIns = (): TestRequest[] => backend.match(isCheckIn);
+
+  // --- who and when: the window, the owner, a room, Confirmed -------------------------------------------------------
+
+  it('BOOK-7 · Sam’s Confirmed room booking 838 at 10:15 offers Check in to Focus Pod 1 at 10:00, 15 min before its start, with the signed line', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep]);
+
+    const region = s.mustFind(checkIn(), 'the check-in region');
+    expect(region.getAttribute('data-req')).toBe('BOOK-7');
+    expect(checkInButton('Focus Pod 1')).toBeTruthy();
+    expect(words(region)).toContain(
+      'Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet. If you don’t check in within 15 min of the start, the booking is released.');
+  });
+
+  it('BOOK-7 · a room booking that started at 09:45 still offers check-in at 10:00, 15 min after its start', async () => {
+    await open(users.sam);
+    await answer([f8.oneToOneNow]);
+
+    expect(checkInButton('Hampstead')).toBeTruthy();
+    expect(words(checkIn())).toContain('Hampstead · Mon 23/11/2026 · 09:45–10:45. Not checked in yet.');
+  });
+
+  // F6/10: each row below would trigger the region but for one thing; 838 beside it shows the region is drawn, so the
+  // row's own absence is the test.
+  const offered = () => checkInButtons().map((b) => words(b));
+
+  it('BOOK-7 · beside 838, a room booking starting at 10:30 (30 min ahead) is offered no check-in', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);
+
+    expect(cards().length, 'booking cards').toBe(2);
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
+    expect(words(checkIn())).not.toContain('Hampstead');
+  });
+
+  it('BOOK-7 · beside 838, a room booking that started at 09:30 (30 min ago) is offered no check-in', async () => {
+    await open(users.sam);
+    await answer([f8.oneToOneTooLate, f8.interviewPrep]);
+
+    expect(cards().length, 'booking cards').toBe(2);
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
+    expect(words(checkIn())).not.toContain('Hampstead');
+  });
+
+  it('BOOK-7 · beside 838, a car booking inside the window (Pool Car 1 from 09:45) is offered no check-in', async () => {
+    await open(users.sam);
+    await answer([f8.carNow, f8.interviewPrep]);
+
+    expect(words(cardOf('Budget review'))).toContain('Pool Car 1');
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
+    expect(words(checkIn())).not.toContain('Pool Car 1');
+  });
+
+  it('BOOK-7 · beside 838, a Pending room booking inside the window is offered no check-in', async () => {
+    await open(users.sam);
+    await answer([f8.oneToOnePending, f8.interviewPrep]);
+
+    expect(cards().length, 'booking cards').toBe(2);
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
+    expect(words(checkIn())).not.toContain('Hampstead');
+  });
+
+  it('BOOK-7 · beside 838, a cancelled room booking inside the window is offered no check-in', async () => {
+    await open(users.sam);
+    await answer([f8.oneToOneCancelled, f8.interviewPrep]);
+
+    expect(cards().length, 'booking cards').toBe(2);
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
+    expect(words(checkIn())).not.toContain('Hampstead');
+  });
+
+  it('BOOK-7 · an admin’s list: Priya is offered check-in for her own Hampstead booking, not for Sam’s 838 (not hers)', async () => {
+    await open(users.priya);
+    await answer([f8.priyaNow, f8.interviewPrep]);
+
+    expect(words(cardOf('Interview prep'))).toContain('Focus Pod 1');
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Hampstead']);
+    expect(words(checkIn())).not.toContain('Focus Pod 1');
+  });
+
+  it('BOOK-7 · beside 838, a booking already checked in (checkedInAt 09:45) is offered no check-in and says Checked in', async () => {
+    await open(users.sam);
+    await answer([f8.oneToOneCheckedIn, f8.interviewPrep]);
+
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
+    expect(words(s.host())).toContain('Checked in');
+  });
+
+  // David's ruling, 2026-11-22, "Data decides": the region shows for every qualifying row in every state, the signed
+  // cancelled state included (Sam's past list on page 2, with 740 cancelled; his upcoming list still holds 838).
+  it('BOOK-7 · data decides: on the cancelled state (past page 2, 740 cancelled) Sam’s 838 in Upcoming still offers Check in to Focus Pod 1', async () => {
+    await open(users.sam, 2);
+    const pastReads = backend.match(isPast);
+    expect(pastReads.map((r) => r.request.params.get('page')), 'the past read asks for page 2').toStrictEqual(['2']);
+    for (const r of pastReads) r.flush({ items: [f8.cancelledRetro], page: 2, pageSize: 5, totalCount: 6 });
+    await answer([f8.interviewPrep]);
+
+    expect(words(cardOf('Retrospective'))).toContain('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
+    expect(offered(), 'Check in to … buttons').toStrictEqual(['Check in to Focus Pod 1']);
+    expect(words(checkIn())).toContain('Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet.');
+  });
+
+  // A guard (it holds before green too): with no booking to check in and none released, the region is not drawn.
+  it('BOOK-7 · F6/10 · with only rows outside the window, a car, a Pending and a cancelled booking, no check-in region is drawn', async () => {
+    await open(users.sam);
+    await answer([f8.oneToOneTooLate, f8.carNow, f8.oneToOnePending, f8.oneToOneCancelled, f8.oneToOneTooEarly]);
+
+    expect(cards().length, 'booking cards').toBe(5);
+    expect(checkInButtons().length, 'Check in to … buttons').toBe(0);
+    expect(checkIn(), 'the check-in region').toBeNull();
+  });
+
+  // --- the write (UX-2): one POST, busy, no optimistic change ------------------------------------------------------
+
+  it('BOOK-7 · Check in to Focus Pod 1 sends exactly one POST /api/bookings/838/check-in, with no body and no Idempotency-Key', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep]);
+
+    checkInButton('Focus Pod 1').click();
+    await s.settle();
+
+    const sent = checkIns();
+    expect(sent.length, 'POST …/check-in requests').toBe(1);
+    expect(sent[0].request.url).toBe(checkInUrl(f8.interviewPrep.id));
+    expect(sent[0].request.body).toBeNull();
+    expect(sent[0].request.headers.has('Idempotency-Key'), 'an Idempotency-Key header').toBe(false);
+  });
+
+  it('UX-2 · while the check-in is in flight its button reads Checking in…, is disabled and aria-busy, and the line still says Not checked in yet.', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep]);
+
+    checkInButton('Focus Pod 1').click();
+    await s.settle();
+
+    const busy = [...(checkIn()?.querySelectorAll('button[aria-busy="true"]') ?? [])] as HTMLButtonElement[];
+    expect(busy.length, 'aria-busy buttons in the check-in region').toBe(1);
+    expect(words(busy[0])).toBe('Checking in…');
+    expect(busy[0].disabled, 'the busy button is disabled').toBe(true);
+    expect(words(checkIn())).toContain('Not checked in yet.');
+    expect(words(checkIn())).not.toContain('Checked in');
+  });
+
+  it('UX-2 · F4/9 · with two bookings in the window, a click on Check in to Hampstead while Focus Pod 1’s is in flight sends nothing: both are disabled', async () => {
+    await open(users.sam);
+    await answer([f8.oneToOneNow, f8.interviewPrep]);
+    expect(checkInButtons().length, 'Check in to … buttons before any click').toBe(2);
+
+    checkInButton('Focus Pod 1').click();
+    await s.settle();
+    const hampstead = checkInButton('Hampstead');
+    expect(hampstead.disabled, 'Check in to Hampstead while Focus Pod 1’s check-in is in flight').toBe(true);
+    hampstead.click();
+    await s.settle();
+
+    const sent = checkIns();
+    expect(sent.map((r) => r.request.url), 'POST …/check-in requests').toStrictEqual([checkInUrl(f8.interviewPrep.id)]);
+    for (const button of [...(checkIn()?.querySelectorAll('button') ?? [])] as HTMLButtonElement[]) {
+      expect(button.disabled, `the check-in region's button "${words(button)}" while one check-in is in flight`).toBe(true);
+    }
+  });
+
+  it('UX-2 · a double click on Check in to Focus Pod 1 sends one POST', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep]);
+
+    const button = checkInButton('Focus Pod 1');
+    button.click();
+    button.click();
+    await s.settle();
+
+    expect(checkIns().length, 'POST …/check-in requests').toBe(1);
+  });
+
+  it('BOOK-7 · after the API’s 200 (checkedInAt 10:00) the region says Checked in and offers no Check in to Focus Pod 1; the list keeps 838', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep]);
+
+    checkInButton('Focus Pod 1').click();
+    await s.settle();
+    s.mustFind(checkIns()[0], 'the check-in POST').flush(f8.interviewPrepCheckedIn);
+    await s.settle();
+    // A fresh read after the write (web-architecture C5a) is answered with the booking as the API now holds it.
+    await answer([f8.interviewPrepCheckedIn]);
+
+    expect(s.buttons(s.host(), /^(Check in to Focus Pod 1|Checking in…)$/).length, 'Check in to Focus Pod 1 buttons').toBe(0);
+    expect(words(s.host())).toContain('Checked in');
+    expect(words(s.host())).not.toContain('Not checked in yet.');
+    expect(words(cardOf('Interview prep'))).toContain('Focus Pod 1');
+  });
+
+  // --- refusals (C7, F3/11: show the error, keep the list) ---------------------------------------------------------
+
+  /** Whether one line (a p or li) of the check-in region shows a 422's violation `detail`, word for word, with its rule
+   * ID BOOK-7 (C2.8; web-architecture C7: "detail · RULE-ID"). */
+  const oneLineWith = (detail: string) => [...(checkIn()?.querySelectorAll('p, li') ?? [])]
+    .some((line) => words(line).includes(detail) && words(line).includes('BOOK-7'));
+
+  it('BOOK-7 · a 409 BOOK-7 (already checked in) shows the API’s detail with BOOK-7 in the check-in region and keeps the list', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);
+
+    checkInButton('Focus Pod 1').click();
+    await s.settle();
+    s.mustFind(checkIns()[0], 'the check-in POST').flush(PINNED.alreadyCheckedIn, { status: 409, statusText: 'Conflict' });
+    await s.settle();
+    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);
+
+    const region = words(s.mustFind(checkIn(), 'the check-in region'));
+    expect(region).toContain(PINNED.alreadyCheckedIn.title);
+    expect(region).toContain(PINNED.alreadyCheckedIn.detail);
+    expect(region).toContain('BOOK-7');
+    expect(cards().length, 'booking cards').toBe(2);
+    expect(words(list())).not.toContain('The bookings didn’t load.');
+  });
+
+  it('BOOK-7 · a 422 BOOK-7 (too late) shows the violation’s detail with BOOK-7 in the check-in region and keeps the list', async () => {
+    await open(users.sam);
+    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);
+
+    checkInButton('Focus Pod 1').click();
+    await s.settle();
+    s.mustFind(checkIns()[0], 'the check-in POST').flush(PINNED.checkInClosed, { status: 422, statusText: 'Unprocessable Entity' });
+    await s.settle();
+    await answer([f8.interviewPrep, f8.oneToOneTooEarly]);
+
+    const region = words(s.mustFind(checkIn(), 'the check-in region'));
+    expect(oneLineWith(PINNED.checkInClosed.violations[0].detail), 'one line of the region shows the C2.8 detail with BOOK-7').toBe(true);
+    expect(region).toContain('BOOK-7');
+    expect(cards().length, 'booking cards').toBe(2);
+    expect(words(list())).not.toContain('The bookings didn’t load.');
+  });
+
+  // --- auto-release: the released line and card (UX-1 times) --------------------------------------------------------
+
+  it('BOOK-7 · UX-1 · Maya’s released 770 shows Released 10:30: not checked in within 15 min of the start. in the check-in region, in London time', async () => {
+    await open(users.maya);
+    await answer([], [f8.sprintPlanningReleased]);
+
+    const region = s.mustFind(checkIn(), 'the check-in region');
+    expect(words(region)).toContain('Thames · Fri 20/11/2026 · 10:15–12:15. Released 10:30: not checked in within 15 min of the start.');
+    expect(words(region)).toContain('Released');
+    expect(words(region)).not.toContain('05:30');
+    expect(s.buttons(region, /^Check in to /).length, 'Check in to … buttons').toBe(0);
+  });
+
+  it('BOOK-7 · a released 770 is a released card in the past list (Released 10:30: not checked in. and the Released tag); a cancelled 740 stays Cancelled', async () => {
+    await open(users.maya);
+    await answer([], [f8.sprintPlanningReleased, f8.cancelledRetro]);
+
+    const released = cardOf('Sprint planning');
+    expect(released.getAttribute('data-comp')).toBe('booking-card · pattern · released');
+    expect(words(released)).toContain('Released 10:30: not checked in.');
+    expect(words(released.querySelector('.k-status-tag'))).toBe('Released');
+    expect(words(released)).not.toContain('Cancelled');
+    const cancelled = cardOf('Retrospective');
+    expect(cancelled.getAttribute('data-comp')).toBe('booking-card · pattern · cancelled');
+    expect(words(cancelled)).toContain('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
+    expect(words(cancelled)).not.toContain('Released');
+  });
+});
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
index 44b0980..26e3946 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.html
@@ -107,4 +107,49 @@
       }
     }
   </section>
+
+  @if (checkInRows().length > 0 || checkInProblem()) {
+    <section class="s-stack-tight" data-region="check-in" data-req="BOOK-7" aria-labelledby="mb-check-in">
+      <h2 class="s-section-title" id="mb-check-in">Check in</h2>
+      @if (checkInProblem(); as problem) {
+        <div class="k-inline-alert k-inline-alert--error" role="alert" data-comp="inline-alert · pattern · error">
+          <ng-container *ngTemplateOutlet="alertIcon" />
+          <div class="k-inline-alert__body">
+            <p class="k-inline-alert__title">{{ problem.title }}</p>
+            @if (problem.detail) {
+              <p class="k-inline-alert__text">{{ problem.detail }}@if (problem.ruleId) { <span class="k-rule-chip k-rule-chip--violated">{{ problem.ruleId }}</span>}</p>
+            }
+            @if (problem.traceId) {
+              <p class="k-inline-alert__trace">Trace ID <span class="k-num">{{ problem.traceId }}</span></p>
+            }
+          </div>
+        </div>
+      }
+      @for (row of checkInRows(); track row.booking.id) {
+        <div class="s-stack-tight">
+          @switch (row.state) {
+            @case ('open') {
+              <p><strong>{{ row.booking.resource.name }}</strong> · <span class="k-num">{{ whenOf(row.booking) }}</span>. Not checked in yet. If you don’t check in within 15 min of the start, the booking is released.</p>
+              <div class="s-cluster">
+                @if (checkingIn() === row.booking.id) {
+                  <button type="button" class="k-button k-button--primary" disabled aria-busy="true" data-comp="button · primitive · busy"><span class="k-spinner"><span class="k-icon" data-icon="loader-circle" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 12a9 9 0 1 1-6.219-8.56" /></svg></span></span>Checking in…</button>
+                } @else {
+                  <button type="button" class="k-button k-button--primary" [disabled]="checkIn.busy()" data-comp="button · primitive · default" (click)="checkInTo(row.booking)">Check in to {{ row.booking.resource.name }}</button>
+                }
+              </div>
+            }
+            @case ('checked-in') {
+              <p><strong>{{ row.booking.resource.name }}</strong> · <span class="k-num">{{ whenOf(row.booking) }}</span>. Checked in <span class="k-num">{{ timeOf(row.booking.checkedInAt) }}</span>.</p>
+            }
+            @case ('released') {
+              <div class="s-cluster">
+                <span class="k-status-tag k-status-tag--released" data-comp="status-tag · primitive · released"><span class="k-icon" data-icon="circle-minus" aria-hidden="true"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10" /><path d="M8 12h8" /></svg></span>Released</span>
+              </div>
+              <p><strong>{{ row.booking.resource.name }}</strong> · <span class="k-num">{{ whenOf(row.booking) }}</span>. Released <span class="k-num">{{ timeOf(row.booking.releasedAt) }}</span>: not checked in within 15 min of the start.</p>
+            }
+          }
+        </div>
+      }
+    </section>
+  }
 </div>
diff --git a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts
index 224adc3..b2af791 100644
--- a/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts
+++ b/src/Aries.Bookings.Web/src/app/features/bookings/my-bookings/my-bookings.ts
@@ -5,7 +5,8 @@ import { Booking, BookingsService } from '../../../core/api/bookings.service';
 import { Page } from '../../../core/api/page';
 import { SessionStore } from '../../../core/auth/session.store';
 import { ApiProblem } from '../../../core/problem/problem';
-import { shiftDay, toLondonParts } from '../../../core/time/london-time';
+import { formatTime, formatWeekdayDate, shiftDay, toLondonParts } from '../../../core/time/london-time';
+import { writeAction } from '../../../core/write/write-action';
 import { BookingCard } from '../../../kit';
 
 /** Bookings a page lists (api-contract C4, API-4). */
@@ -18,6 +19,15 @@ interface Listing {
   problem: ApiProblem | null;
 }
 
+/** BOOK-7: check-in is open from this long before a booking's start to this long after it, both inclusive (api-contract C8.6.1.1). */
+const CHECK_IN_WINDOW_MS = 15 * 60_000;
+
+/** A booking the check-in region speaks of: one to check in to, one checked in, or one the job released. */
+interface CheckInRow {
+  booking: Booking;
+  state: 'open' | 'checked-in' | 'released';
+}
+
 const loading: Listing = { phase: 'loading', page: null, problem: null };
 
 /** Page numbers to link: the first, the last and the current one with its neighbours; `null` is a gap. */
@@ -26,6 +36,21 @@ function pageLinks(current: number, last: number): (number | null)[] {
   return shown.flatMap((n, i) => (i > 0 && n - (shown[i - 1] ?? 0) > 1 ? [null, n] : [n]));
 }
 
+/** Whether `booking` is a room booking the member owns (as the one it is for or its booker) and that is Confirmed. */
+function isOwnConfirmedRoom(booking: Booking, userId: string | undefined): boolean {
+  const owns = booking.bookedFor?.id === userId || booking.bookedBy?.id === userId;
+  return owns && booking.kind === 'Booking' && booking.status === 'Active' && booking.resource.type === 'Room';
+}
+
+/** The check-in region's row for `booking` at `now`, or null when it has nothing to say about it. */
+function checkInRowOf(booking: Booking, userId: string | undefined, now: number): CheckInRow | null {
+  if (booking.releasedAt) return { booking, state: 'released' };
+  if (!isOwnConfirmedRoom(booking, userId)) return null;
+  const start = Date.parse(booking.start);
+  if (booking.checkedInAt) return Date.parse(booking.end) > now ? { booking, state: 'checked-in' } : null;
+  return Math.abs(now - start) <= CHECK_IN_WINDOW_MS ? { booking, state: 'open' } : null;
+}
+
 /** The my-bookings screen (docs/design/screens/my-bookings): the signed-in user's upcoming and past bookings,
  * cancelled ones included (BOOK-6, BOOK-4), read fresh from the API with the London office dates of api-contract C1.4. */
 @Component({
@@ -37,6 +62,7 @@ function pageLinks(current: number, last: number): (number | null)[] {
 export class MyBookings {
   private readonly bookings = inject(BookingsService);
   private readonly router = inject(Router);
+  private checkInTarget = '';
 
   /** Query parameter `upcomingPage` (withComponentInputBinding). */
   readonly upcomingPage = input(1, { transform: (value: unknown) => numberAttribute(value, 1) });
@@ -52,6 +78,18 @@ export class MyBookings {
   protected readonly isEmpty = computed(() =>
     this.upcoming().page?.totalCount === 0 && this.past().page?.totalCount === 0);
 
+  /** BOOK-7: one check-in at a time (UX-2); `checkingIn` is the booking whose POST is in flight. */
+  protected readonly checkIn = writeAction(() => this.bookings.checkIn(this.checkInTarget));
+  protected readonly checkingIn = signal<string | null>(null);
+  protected readonly checkInProblem = signal<ApiProblem | null>(null);
+
+  protected readonly checkInRows = computed<CheckInRow[]>(() => {
+    const userId = this.userName()?.id;
+    const now = Date.now();
+    const listed = [...(this.upcoming().page?.items ?? []), ...(this.past().page?.items ?? [])];
+    return listed.flatMap((booking) => checkInRowOf(booking, userId, now) ?? []);
+  });
+
   constructor() {
     effect(() => {
       const page = this.upcomingPage();
@@ -77,6 +115,33 @@ export class MyBookings {
     void this.router.navigate(['/bookings', id]);
   }
 
+  protected whenOf(booking: Booking): string {
+    return `${formatWeekdayDate(booking.start)} · ${formatTime(booking.start)}–${formatTime(booking.end)}`;
+  }
+
+  protected timeOf(instant: string | null): string {
+    return instant ? formatTime(instant) : '';
+  }
+
+  /** BOOK-7: checks in to `booking`; the list changes only from the fresh read after the API's 200 (UX-2). */
+  protected checkInTo(booking: Booking): void {
+    if (this.checkIn.busy()) return;
+    this.checkInTarget = booking.id;
+    this.checkingIn.set(booking.id);
+    this.checkInProblem.set(null);
+    this.checkIn.run().subscribe({
+      next: () => {
+        this.checkingIn.set(null);
+        this.refresh();
+      },
+      error: (problem: ApiProblem) => {
+        this.checkingIn.set(null);
+        this.checkInProblem.set(problem);
+        if (problem.status === 409) this.refresh();
+      },
+    });
+  }
+
   protected pagesOf(listing: Listing): { current: number; last: number; links: (number | null)[]; from: number; to: number } | null {
     const page = listing.page;
     if (!page || page.totalCount <= page.pageSize) return null;
@@ -85,14 +150,28 @@ export class MyBookings {
     return { current: page.page, last, links: pageLinks(page.page, last), from, to: Math.min(page.page * page.pageSize, page.totalCount) };
   }
 
+  /** Reads both lists again without blanking them, so the check-in region keeps its rows and its problem (F3/11). */
+  private refresh(): void {
+    this.readUpcoming(this.upcomingPage());
+    this.readPast(this.pastPage());
+  }
+
   private loadUpcoming(page: number): void {
     this.upcoming.set(loading);
-    const from = toLondonParts(new Date()).date;
-    this.read(this.upcoming, { from, sort: 'start', page, pageSize: PAGE_SIZE });
+    this.readUpcoming(page);
   }
 
   private loadPast(page: number): void {
     this.past.set(loading);
+    this.readPast(page);
+  }
+
+  private readUpcoming(page: number): void {
+    const from = toLondonParts(new Date()).date;
+    this.read(this.upcoming, { from, sort: 'start', page, pageSize: PAGE_SIZE });
+  }
+
+  private readPast(page: number): void {
     const to = shiftDay(toLondonParts(new Date()).date, -1);
     this.read(this.past, { to, sort: '-start', page, pageSize: PAGE_SIZE });
   }
diff --git a/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.data.ts b/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.data.ts
index 602077d..86c7813 100644
--- a/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.data.ts
+++ b/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.data.ts
@@ -1,4 +1,5 @@
-// Generated from docs/design/fixture/seed.json (seed rows 819, 774, 740, 821, 818, 820; the Room horizon and CON-4 window; the design now)
+// Generated from docs/design/fixture/seed.json (seed rows 819, 774, 740, 770, 821, 818, 820, with 770 released as
+// api-contract C8.6.1.4 puts it on the wire; the Room horizon and CON-4 window; the design now)
 // and api-contract C2.8's clash-409 alternatives; the proposals from variants/proposal.json, assistant-confirmed.json,
 // assistant-refused.json and assistant-change.json, their resources from seed.json; as the kit's API shapes. The /kit
 // page's data only.
@@ -51,7 +52,9 @@ export const sinkData = {
       cancelledAt: null,
       cancelledBy: null,
       cancelReason: null,
-      createdAt: '2026-11-23T09:13:00Z'
+      createdAt: '2026-11-23T09:13:00Z',
+      checkedInAt: null,
+      releasedAt: null
     },
     past: {
       id: '00000000-0000-4000-8000-400000000774',
@@ -80,7 +83,9 @@ export const sinkData = {
       cancelledAt: null,
       cancelledBy: null,
       cancelReason: null,
-      createdAt: '2026-11-14T17:30:00Z'
+      createdAt: '2026-11-14T17:30:00Z',
+      checkedInAt: null,
+      releasedAt: null
     },
     cancelled: {
       id: '00000000-0000-4000-8000-400000000740',
@@ -112,7 +117,40 @@ export const sinkData = {
         name: 'Sam Okafor'
       },
       cancelReason: 'Meeting moved online',
-      createdAt: '2026-11-13T09:15:00Z'
+      createdAt: '2026-11-13T09:15:00Z',
+      checkedInAt: null,
+      releasedAt: null
+    },
+    released: {
+      id: '00000000-0000-4000-8000-400000000770',
+      kind: 'Booking',
+      status: 'Cancelled',
+      resource: {
+        id: '00000000-0000-4000-8000-200000000002',
+        name: 'Thames',
+        type: 'Room',
+        seats: 8,
+        plate: null
+      },
+      start: '2026-11-20T10:15:00Z',
+      end: '2026-11-20T12:15:00Z',
+      attendees: 4,
+      title: 'Sprint planning',
+      catering: null,
+      bookedFor: {
+        id: '00000000-0000-4000-8000-100000000003',
+        name: 'Maya Chen'
+      },
+      bookedBy: {
+        id: '00000000-0000-4000-8000-100000000003',
+        name: 'Maya Chen'
+      },
+      cancelledAt: null,
+      cancelledBy: null,
+      cancelReason: null,
+      createdAt: '2026-11-14T10:15:00Z',
+      checkedInAt: null,
+      releasedAt: '2026-11-20T10:30:00Z'
     },
     pending: {
       id: '00000000-0000-4000-8000-400000000821',
@@ -141,7 +179,9 @@ export const sinkData = {
       cancelledAt: null,
       cancelledBy: null,
       cancelReason: null,
-      createdAt: '2026-11-22T16:00:00Z'
+      createdAt: '2026-11-22T16:00:00Z',
+      checkedInAt: null,
+      releasedAt: null
     },
     block: {
       id: '00000000-0000-4000-8000-400000000818',
@@ -167,7 +207,9 @@ export const sinkData = {
       cancelledAt: null,
       cancelledBy: null,
       cancelReason: null,
-      createdAt: '2026-11-16T09:00:00Z'
+      createdAt: '2026-11-16T09:00:00Z',
+      checkedInAt: null,
+      releasedAt: null
     },
     catering: {
       id: '00000000-0000-4000-8000-400000000820',
@@ -202,7 +244,9 @@ export const sinkData = {
       cancelledAt: null,
       cancelledBy: null,
       cancelReason: null,
-      createdAt: '2026-11-23T09:30:00Z'
+      createdAt: '2026-11-23T09:30:00Z',
+      checkedInAt: null,
+      releasedAt: null
     }
   },
   alternatives: {
diff --git a/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.html b/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.html
index a4031e2..65e24b6 100644
--- a/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.html
+++ b/src/Aries.Bookings.Web/src/app/features/kit-sink/kit-sink/kit-sink.html
@@ -77,6 +77,7 @@
         <ab-booking-card [booking]="cards['pending']" [href]="'/bookings/' + cards['pending'].id" (opened)="open('/bookings/' + $event)" />
         <ab-booking-card [booking]="cards['past']" [past]="true" [href]="'/bookings/' + cards['past'].id" (opened)="open('/bookings/' + $event)" />
         <ab-booking-card [booking]="cards['cancelled']" [href]="'/bookings/' + cards['cancelled'].id" (opened)="open('/bookings/' + $event)" />
+        <ab-booking-card [booking]="cards['released']" [past]="true" [href]="'/bookings/' + cards['released'].id" (opened)="open('/bookings/' + $event)" />
         <ab-booking-card [booking]="cards['block']" [href]="'/bookings/' + cards['block'].id" (opened)="open('/bookings/' + $event)" />
       </div>
     </section>
diff --git a/src/Aries.Bookings.Web/src/app/kit/api-shapes.ts b/src/Aries.Bookings.Web/src/app/kit/api-shapes.ts
index 00ff905..d8bb72e 100644
--- a/src/Aries.Bookings.Web/src/app/kit/api-shapes.ts
+++ b/src/Aries.Bookings.Web/src/app/kit/api-shapes.ts
@@ -29,7 +29,8 @@ export interface BookingCatering {
   status: string;
 }
 
-/** api-contract C9 `Booking`; `start`, `end`, `createdAt` and `cancelledAt` are UTC instants (ISO 8601). */
+/** api-contract C9 `Booking`; `start`, `end`, `createdAt`, `cancelledAt`, `checkedInAt` and `releasedAt` are UTC
+ * instants (ISO 8601). A released row's `status` is `Cancelled` on the wire, told apart by `releasedAt` (C8.6.1.4). */
 export interface Booking {
   id: string;
   kind: BookingKind;
@@ -46,6 +47,11 @@ export interface Booking {
   cancelledBy: Person | null;
   cancelReason: string | null;
   createdAt: string;
+  /** Set by `POST /api/bookings/{id}/check-in` (BOOK-7), null otherwise. Optional only until `core/api`'s `Booking`
+   * carries it: the screens pass that one in. */
+  checkedInAt?: string | null;
+  /** The instant the auto-release job released it (BOOK-7), null otherwise. Optional as `checkedInAt`. */
+  releasedAt?: string | null;
 }
 
 /** One item of a 409 or 422's `alternatives[]` (api-contract C2.5, BOOK-9); `start` and `end` are UTC instants. */
diff --git a/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.html b/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.html
index fa0c808..eb071b5 100644
--- a/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.html
+++ b/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.html
@@ -21,6 +21,9 @@
     @case ('cancelled') {
       <p class="k-booking-card__note k-num">{{ cancelledNote() }}</p>
     }
+    @case ('released') {
+      <p class="k-booking-card__note k-num">{{ releasedNote() }}</p>
+    }
     @case ('pending') {
       <p class="k-booking-card__note">Needs an admin’s approval <span class="k-rule-chip">CON-9</span></p>
     }
@@ -31,6 +34,9 @@
     @case ('cancelled') {
       <span class="k-status-tag k-status-tag--cancelled"><span class="k-icon" data-icon="ban" aria-hidden="true"><svg class="lucide lucide-ban" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><path d="M4.929 4.929 19.07 19.071"></path></svg></span>Cancelled</span>
     }
+    @case ('released') {
+      <span class="k-status-tag k-status-tag--released"><span class="k-icon" data-icon="circle-minus" aria-hidden="true"><svg class="lucide lucide-circle-minus" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><path d="M8 12h8"></path></svg></span>Released</span>
+    }
     @case ('block') {
       <span class="k-status-tag k-status-tag--block"><span class="k-icon" data-icon="lock" aria-hidden="true"><svg class="lucide lucide-lock" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="18" height="11" x="3" y="11" rx="2" ry="2"></rect><path d="M7 11V7a5 5 0 0 1 10 0v4"></path></svg></span>Block</span>
     }
diff --git a/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.ts b/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.ts
index ca86958..9258fb3 100644
--- a/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.ts
+++ b/src/Aries.Bookings.Web/src/app/kit/booking-card/booking-card.ts
@@ -2,13 +2,14 @@ import { ChangeDetectionStrategy, Component, computed, input, output } from '@an
 import { formatDateTime, formatTime, formatWeekdayDate, toLondonParts } from '../../core/time/london-time';
 import type { Booking } from '../api-shapes';
 
-/** The sink's states (docs/design/components.md); `released` (BOOK-7) waits for a status the API's `Booking` has. */
-type CardState = 'upcoming' | 'past' | 'cancelled' | 'pending' | 'block';
+/** The sink's states (docs/design/components.md). */
+type CardState = 'upcoming' | 'past' | 'cancelled' | 'released' | 'pending' | 'block';
 
 let nextId = 0;
 
-/** `ab-booking-card` (design-system C7, C8; BOOK-6, BOOK-4, RES-5): one `Booking` as the sink's `article`, its state
- * read from the booking (`status` Cancelled → cancelled, `kind` Block → block, Pending → pending) and `past`; times
+/** `ab-booking-card` (design-system C7, C8; BOOK-6, BOOK-4, BOOK-7, RES-5): one `Booking` as the sink's `article`, its
+ * state read from the booking (`releasedAt` set → released, before `status` Cancelled → cancelled, since a released
+ * row's wire status is Cancelled; `kind` Block → block, Pending → pending) and `past`; times
  * in London through `core/time/london-time.ts` (UX-1). The resource name links to `href`; a plain click emits
  * `opened` so the screen navigates (the kit reads no router). The host is the article (`role="article"`); the signed
  * parts are docs/design/stylekit/components/booking-card/*.html. */
@@ -24,6 +25,7 @@ let nextId = 0;
     '[attr.data-comp]': 'dataComp()',
     '[class.k-booking-card--past]': "state() === 'past'",
     '[class.k-booking-card--cancelled]': "state() === 'cancelled'",
+    '[class.k-booking-card--released]': "state() === 'released'",
     '[class.k-booking-card--block]': "state() === 'block'",
   },
   changeDetection: ChangeDetectionStrategy.OnPush,
@@ -43,6 +45,7 @@ export class BookingCard {
 
   protected readonly state = computed<CardState>(() => {
     const b = this.booking();
+    if (b.releasedAt) return 'released';
     if (b.status === 'Cancelled') return 'cancelled';
     if (b.kind === 'Block') return 'block';
     if (b.status === 'Pending') return 'pending';
@@ -82,13 +85,19 @@ export class BookingCard {
   /** "Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online", in London time. */
   protected readonly cancelledNote = computed(() => {
     const b = this.booking();
-    if (b.status !== 'Cancelled') return null;
+    if (b.releasedAt || b.status !== 'Cancelled') return null;
     const when = b.cancelledAt ? ` ${formatDateTime(b.cancelledAt)}` : '';
     const who = b.cancelledBy ? ` by ${b.cancelledBy.name}` : '';
     const why = b.cancelReason ? `: ${b.cancelReason}` : '';
     return `Cancelled${when}${who}${why}`;
   });
 
+  /** "Released 10:30: not checked in.", the release time in London (BOOK-7, UX-1). */
+  protected readonly releasedNote = computed(() => {
+    const at = this.booking().releasedAt;
+    return at ? `Released ${formatTime(at)}: not checked in.` : null;
+  });
+
   /** A plain left click lets the screen navigate; a modified or middle click is the browser's (a new tab). */
   protected onLink(event: MouseEvent): void {
     if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
diff --git a/src/Aries.Bookings.Web/src/testing/f8-check-in.ts b/src/Aries.Bookings.Web/src/testing/f8-check-in.ts
new file mode 100644
index 0000000..058eb53
--- /dev/null
+++ b/src/Aries.Bookings.Web/src/testing/f8-check-in.ts
@@ -0,0 +1,91 @@
+// F8 web test data (BOOK-7 check-in and auto-release, BOOK-8 calendar invite): seed.json rows
+// (docs/design/fixture/seed.json) as api-contract C9 shapes them, with C9's two F8 fields, `checkedInAt` and
+// `releasedAt` (null unless set). Test data only: no app code imports this.
+//
+// "Now" is the design now, Mon 23/11/2026 10:00 London (GMT, so 10:00Z). BOOK-7's window (api-contract C8.6.1.1) is
+// from 15 min before a booking's start to 15 min after it, both inclusive. The rows that are not seed rows carry ids
+// shaped like the seed's booking ids (…4000000f8xxx) and are seed rows moved in time or status, each said below.
+//
+// Problem words: BOOK-7's check-in problems and the invite's 403 are api-contract C2.8 rows (commit 3b9f505), in
+// pinned-problems.ts with the other pinned rows; web specs mock only those.
+
+import { bookings, ids, people } from './f4-bookings';
+import { bookingRows } from './f6-utilisation';
+
+/** api-contract C9 `Booking` with F8's two fields: `checkedInAt` and `releasedAt` null unless given. */
+const wire = <T extends object>(row: T, extra: Record<string, unknown> = {}) => ({ ...row, checkedInAt: null, releasedAt: null, ...extra });
+
+const thames = { id: ids.thames, name: 'Thames', type: 'Room', seats: 8, plate: null };
+const poolCar1 = { id: '00000000-0000-4000-8000-200000000007', name: 'Pool Car 1', type: 'Car', seats: 5, plate: 'AR24 BKA' };
+
+/** The design now: Mon 23/11/2026 10:00 London. */
+export const DESIGN_NOW = '2026-11-23T10:00:00Z';
+
+export const f8 = {
+  /** Seed 838: Focus Pod 1, Mon 23/11/2026 10:15–11:15, Sam Okafor's Interview prep. At 10:00 its window has just
+   * opened (start − 15 min, the first instant). */
+  interviewPrep: wire(bookings.interviewPrep),
+  /** 838 as `POST /api/bookings/838/check-in` returns it at the design now (C8.6: 200 with `checkedInAt` set). */
+  interviewPrepCheckedIn: wire(bookings.interviewPrep, { checkedInAt: DESIGN_NOW }),
+
+  /** Seed 819 (Sam Okafor's 1:1 on Hampstead) moved to Mon 23/11/2026 09:45–10:45: at 10:00 its window is at its last
+   * instant (start + 15 min). */
+  oneToOneNow: wire({ ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8001', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z' }),
+  /** The same, checked in at its start, 09:45. */
+  oneToOneCheckedIn: wire(
+    { ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8001', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z' },
+    { checkedInAt: '2026-11-23T09:45:00Z' },
+  ),
+  /** Seed 819 moved to 10:30–11:30: at 10:00 it is 30 min before the start, the first grid start outside the window. */
+  oneToOneTooEarly: wire({ ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8002', start: '2026-11-23T10:30:00Z', end: '2026-11-23T11:30:00Z' }),
+  /** Seed 819 moved to 09:30–10:30: at 10:00 it is 30 min after the start, the first grid start outside the window. */
+  oneToOneTooLate: wire({ ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8003', start: '2026-11-23T09:30:00Z', end: '2026-11-23T10:30:00Z' }),
+
+  /** Seed 836 (Sam Okafor's Budget review, Pool Car 1, AR24 BKA) moved to 09:45–15:45: inside the window, but a car. */
+  carNow: wire({
+    ...bookings.interviewPrep, id: '00000000-0000-4000-8000-4000000f8004', resource: poolCar1,
+    start: '2026-11-23T09:45:00Z', end: '2026-11-23T15:45:00Z', attendees: 2, title: 'Budget review', createdAt: '2026-11-22T10:00:00Z',
+  }),
+  /** The 09:45 Hampstead booking above as a Pending booking (CON-9): inside the window, but not Confirmed. */
+  oneToOnePending: wire({
+    ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8005', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z', status: 'Pending',
+  }),
+  /** The 09:45 Hampstead booking above, cancelled by Sam Okafor at 09:00: inside the window, but not Confirmed. */
+  oneToOneCancelled: wire({
+    ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8006', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z',
+    status: 'Cancelled', cancelledAt: '2026-11-23T09:00:00Z', cancelledBy: people.sam, cancelReason: 'Plans changed',
+  }),
+  /** The 09:45 Hampstead booking above as Priya Shah's own (for her, booked by her): inside the window. */
+  priyaNow: wire({
+    ...bookings.oneToOne, id: '00000000-0000-4000-8000-4000000f8007', start: '2026-11-23T09:45:00Z', end: '2026-11-23T10:45:00Z',
+    title: 'Planning', bookedFor: people.priya, bookedBy: people.priya,
+  }),
+  /** Seed 740 (Sam Okafor's Retrospective, cancelled 17/11/2026 23:15) with F8's fields: cancelled, never released. */
+  cancelledRetro: wire(bookings.cancelledRetro),
+
+  /** Seed 770: Thames, Fri 20/11/2026 10:15–12:15, Maya Chen's Sprint planning, released by the job at 10:30 (its
+   * `booking.released` entry, seed activity 957). On the wire: status Cancelled, `releasedAt` set, no cancellation
+   * fields (C8.6.1.4). */
+  sprintPlanningReleased: wire({
+    id: '00000000-0000-4000-8000-400000000770', kind: 'Booking', status: 'Cancelled', resource: thames,
+    start: '2026-11-20T10:15:00Z', end: '2026-11-20T12:15:00Z', attendees: 4, title: 'Sprint planning', catering: null,
+    bookedFor: people.maya, bookedBy: people.maya, cancelledAt: null, cancelledBy: null, cancelReason: null,
+    createdAt: '2026-11-14T10:15:00Z',
+  }, { releasedAt: '2026-11-20T10:30:00Z' }),
+
+  /** Seed 820 (Board Room, Thu 03/12/2026 10:00–12:00, for Jordan Lee, booked by Priya Shah) with F8's fields. */
+  boardMeeting: wire(bookings.boardMeeting),
+  /** 820 cancelled by Jordan Lee at the design now (signed booking cancelled state). */
+  boardMeetingCancelled: wire(bookings.boardMeetingCancelled),
+  /** Seed 828: Thames, Wed 25/11/2026 15:00–17:00, Ben Carter's Supplier meeting for 6 (signed busy, clash, success). */
+  thamesSupplier: wire(bookings.thamesSupplier),
+  /** 828 moved to Tue 24/11/2026 13:00–14:00, as the PUT's 200 returns it (signed success state). */
+  thamesSupplierMoved: wire(bookings.thamesSupplierMoved),
+  /** Seed 821: Board Room, Thu 26/11/2026 14:00–16:00, Aisha Rahman's Design review for 9, Pending (signed pending). */
+  aishaPending: wire(bookingRows.aishaPending),
+};
+
+/** The check-in route of booking `id` (api-contract C8.6). */
+export const checkInUrl = (id: string) => `/api/bookings/${id}/check-in`;
+/** The calendar-invite route of booking `id` (api-contract C8.6, C8.6.2). */
+export const inviteUrl = (id: string) => `/api/bookings/${id}/calendar-invite`;
diff --git a/src/Aries.Bookings.Web/src/testing/pinned-problems.ts b/src/Aries.Bookings.Web/src/testing/pinned-problems.ts
index fbf574c..23b9e60 100644
--- a/src/Aries.Bookings.Web/src/testing/pinned-problems.ts
+++ b/src/Aries.Bookings.Web/src/testing/pinned-problems.ts
@@ -195,4 +195,49 @@ export const PINNED_PROBLEMS = {
     detail: "This booking is active, so it can't be approved or rejected. Only a pending booking can.",
     instance: '/api/bookings/00000000-0000-4000-8000-400000000821/approval', ruleId: 'CON-9', traceId: '00-c2-8-con-9-409',
   },
+
+  // --- F8 (api-contract C2.8, commit 3b9f505): check-in (BOOK-7) and the invite's 403 verb (BOOK-8). Seed 838 is Sam
+  // Okafor's Focus Pod 1, Mon 23/11/2026 10:15–11:15 (opens 10:00, closes 10:30, London HH:mm); a 422 carries its one
+  // violation at the top level and in `violations[]` (C2.4). --------------------------------------------------------
+
+  /** 409 BOOK-7, 838 checked in a second time; it was checked in at 10:00. */
+  alreadyCheckedIn: {
+    type: '/problems/book-7', title: 'Already checked in', status: 409,
+    detail: 'You checked in to Focus Pod 1 at 10:00, so nothing changed.',
+    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-7', traceId: '00-c2-8-book-7-409',
+  },
+  /** 422 BOOK-7, 838 checked in before 10:00. */
+  checkInNotOpen: {
+    type: '/problems/book-7', title: 'Check-in not open yet', status: 422,
+    detail: 'Check-in for Focus Pod 1 opens at 10:00, 15 min before the start. Check in from then.',
+    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-7',
+    violations: [{ ruleId: 'BOOK-7', detail: 'Check-in for Focus Pod 1 opens at 10:00, 15 min before the start. Check in from then.' }],
+    traceId: '00-c2-8-book-7-422-early',
+  },
+  /** 422 BOOK-7, 838 checked in after 10:30. */
+  checkInClosed: {
+    type: '/problems/book-7', title: 'Check-in closed', status: 422,
+    detail: 'Check-in for Focus Pod 1 closed at 10:30, 15 min after the start. Book it again if you still need it.',
+    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-7',
+    violations: [{ ruleId: 'BOOK-7', detail: 'Check-in for Focus Pod 1 closed at 10:30, 15 min after the start. Book it again if you still need it.' }],
+    traceId: '00-c2-8-book-7-422-late',
+  },
+  /** 422 BOOK-7, a check-in on a Pool Car 1 booking. */
+  checkInCar: oneViolation('BOOK-7', 'Pool Car 1 is a car, and only room bookings are checked in. Nothing to do.',
+    '/api/bookings/00000000-0000-4000-8000-4000000f8004/check-in', '00-c2-8-book-7-422-car'),
+  /** 422 BOOK-7, a check-in on seed 770, which the job released. */
+  checkInNotConfirmed: oneViolation('BOOK-7', "This booking is released, so it can't be checked in. Only a confirmed booking can.",
+    '/api/bookings/00000000-0000-4000-8000-400000000770/check-in', '00-c2-8-book-7-422-status'),
+  /** 403 BOOK-4, Priya Shah checking in to Sam Okafor's 838. */
+  checkInNotYours: {
+    type: '/problems/book-4', title: 'Not allowed', status: 403,
+    detail: 'This booking belongs to someone else, so only its booker can check in to it.',
+    instance: `/api/bookings/${bookings.interviewPrep.id}/check-in`, ruleId: 'BOOK-4', traceId: '00-c2-8-book-4-403-check-in',
+  },
+  /** 403 BOOK-4, a member asking for another user's invite, 820 ({verb} = download the invite for). */
+  inviteNotYours: {
+    type: '/problems/book-4', title: 'Not allowed', status: 403,
+    detail: 'This booking belongs to someone else, so only its booker or an admin can download the invite for it. Sign in as the booker, or as an Admin.',
+    instance: `/api/bookings/${bookings.boardMeeting.id}/calendar-invite`, ruleId: 'BOOK-4', traceId: '00-c2-8-book-4-403-invite',
+  },
 } as const;
diff --git a/tests/Aries.Bookings.Api.Tests/Bookings/AutoReleaseEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Bookings/AutoReleaseEndpointTests.cs
new file mode 100644
index 0000000..83bb884
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Bookings/AutoReleaseEndpointTests.cs
@@ -0,0 +1,292 @@
+using System.Diagnostics;
+using System.Globalization;
+using System.Net;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Services;
+using Microsoft.Extensions.DependencyInjection;
+
+namespace Aries.Bookings.Api.Tests.Bookings;
+
+/// <summary>
+/// BOOK-7's auto-release on real Postgres (api-contract C8.6.1.3 as amended 2026-11-21, C8.6.1.4): the hosted service
+/// runs once a minute on <see cref="TimeProvider"/>, so advancing the app's <see cref="ApiFactory.Clock"/> runs it. A
+/// <c>Confirmed</c> room booking not checked in and still running (start + 15 min &lt; now &lt; end) is released: the
+/// rest of its slot is bookable again, its open catering is cancelled with it, one <c>booking.released</c> entry is
+/// written on channel <c>System</c> with no actor, and it reads back as <c>status: Cancelled</c> with <c>releasedAt</c>
+/// set and no cancellation fields. A checked-in booking, a car booking, a block and a booking still inside its window
+/// stay. Each test's booking starts at the next quarter-hour (BOOK-2's grid); the clock is moved to exactly its start +
+/// 15 min (not yet due) and then one minute on, to start + 16 min, inside the booking, so the release instant is start
+/// + 16 min.
+/// </summary>
+public sealed class AutoReleaseEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private const int Class = 87;
+
+    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);
+
+    private static CancellationToken Ct => TestContext.Current.CancellationToken;
+
+    private static Guid Id(int n) => BookingApi.Id(Class, n);
+
+    private static string Wire(DateTimeOffset instant) =>
+        instant.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
+
+    /// <summary>A room of the test's own with one Confirmed booking on it from <paramref name="start"/>, by SQL.</summary>
+    private async Task<(TestResource Room, TestBooking Booking)> BookedAsync(
+        int n, string roomName, Guid forUserId, DateTimeOffset start, TimeSpan length, string title = "Sprint review")
+    {
+        var room = await BookingApi.InsertRoomAsync(factory, Id(n), roomName, 6, null, Ct);
+        var booking = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(start, start.Add(length)).For(forUserId)
+            .WithTitle(title).Build();
+        await BookingRows.InsertAsync(factory, booking, Ct);
+        return (room, booking);
+    }
+
+    /// <summary>The first quarter-hour at or after the app's now: a booking starting there is on BOOK-2's grid.</summary>
+    private DateTimeOffset NextQuarter()
+    {
+        var quarter = TimeSpan.FromMinutes(15).Ticks;
+        var now = factory.Clock.GetUtcNow();
+        return new DateTimeOffset((now.UtcTicks + quarter - 1) / quarter * quarter, TimeSpan.Zero);
+    }
+
+    /// <summary>The instant the job releases a booking starting at <paramref name="start"/> here: its start + 16 min.</summary>
+    private static DateTimeOffset ReleaseInstant(DateTimeOffset start) => start.AddMinutes(16);
+
+    /// <summary>
+    /// Moves the app's clock to exactly <paramref name="start"/> + 15 min (not yet due, C8.6.1.3) and then one minute on,
+    /// inside the still-running booking, which runs the once-a-minute job; then waits (at most 10 s) until it has released
+    /// <paramref name="due"/>. A job that never runs fails here, on an assertion.
+    /// </summary>
+    private async Task AdvancePastWindowAndAwaitReleaseAsync(Guid due, DateTimeOffset start)
+    {
+        var edge = start.AddMinutes(15);
+        Assert.True(edge > factory.Clock.GetUtcNow(), $"The booking from {start:o} must still be inside its check-in window.");
+        factory.Clock.Advance(edge - factory.Clock.GetUtcNow());
+        factory.Clock.Advance(TimeSpan.FromMinutes(1));
+        var watch = Stopwatch.StartNew();
+        while (watch.Elapsed < Limit)
+        {
+            if (await BookingRows.StatusAsync(factory, due, Ct) == "Released")
+            {
+                return;
+            }
+
+            await Task.Delay(50, Ct);
+        }
+
+        Assert.Fail($"The release job did not release booking {due} within 10 s of the clock reaching its start + 16 min, inside the booking (api-contract C8.6.1.3).");
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-6")]
+    public async Task A_room_booking_not_checked_in_by_start_plus_15_min_is_released_and_reads_back_Cancelled_with_releasedAt()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (room, booking) = await BookedAsync(1, "Aspen", member.User.Id, start, TimeSpan.FromHours(1), "Release check");
+
+        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);
+
+        var expected = new ExpectedBooking(
+            booking.Id, "Booking", "Cancelled", room, Wire(start), Wire(start.AddHours(1)), 4, "Release check",
+            Person.Of(member), Person.Of(member), null, null, null, "2026-11-23T09:00:00Z", ReleasedAt: Wire(ReleaseInstant(start)));
+        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-1")]
+    public async Task After_the_release_the_rest_of_its_slot_is_bookable_again_201()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (room, booking) = await BookedAsync(2, "Banksia", member.User.Id, start, TimeSpan.FromHours(2));
+        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);
+
+        var rebooked = await BookingApi.CreateAsync(
+            member.Client, BookingApi.CreateBody(room.Id, Wire(start.AddMinutes(30)), Wire(start.AddHours(2)), 3, "Took the freed room"), Ct);
+
+        Assert.Equal("Active", Json.String(rebooked, "status"));
+        Assert.Equal(Wire(start.AddMinutes(30)), Json.String(rebooked, "start"));
+        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, room.Id, start, start.AddHours(2), Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "RES-4")]
+    public async Task The_release_cancels_the_bookings_open_catering_order()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, booking) = await BookedAsync(3, "Cypress", member.User.Id, start, TimeSpan.FromHours(1));
+        var itemId = Id(53);
+        await CateringRows.InsertItemAsync(factory, itemId, "Release-test pastries", "Pastries for the release test", false, Ct);
+        await CateringRows.InsertActiveOrderAsync(factory, Id(63), booking.Id, itemId, 4, TestClock.Now.AddDays(-2), Ct);
+
+        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);
+
+        var order = Assert.Single(await CateringRows.OrdersForBookingAsync(factory, booking.Id, Ct));
+        Assert.Equal("Cancelled", order.Status);
+        Assert.Equal(ReleaseInstant(start), order.CancelledAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "AUDIT-1")]
+    public async Task The_release_writes_one_booking_released_entry_on_channel_System_with_no_actor()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (room, booking) = await BookedAsync(4, "Dacrydium", member.User.Id, start, TimeSpan.FromHours(1));
+
+        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);
+
+        var entry = Assert.Single(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
+        Assert.Equal("booking.released", entry.Action);
+        Assert.Equal("Booking", entry.EntityType);
+        Assert.Null(entry.ActorUserId);
+        Assert.Null(entry.OnBehalfOfUserId);
+        Assert.Equal("System", entry.Channel);
+        Assert.Equal(ReleaseInstant(start), entry.OccurredAt);
+        Assert.Equal(room.Id, entry.ResourceId);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "AUDIT-2")]
+    public async Task The_activity_route_shows_the_booking_released_entry_with_no_actor()
+    {
+        var admin = await factory.SharedAdminAsync();
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, booking) = await BookedAsync(5, "Eucalypt", member.User.Id, start, TimeSpan.FromHours(1));
+
+        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);
+
+        var page = await ActivityApi.ReadAsync(admin.Client, $"{ActivityApi.Path}?entityId={booking.Id}", Ct);
+        var entry = Assert.Single(page.Items);
+        Assert.Equal("booking.released", entry.Action);
+        Assert.Equal("Booking", entry.EntityType);
+        Assert.Equal(booking.Id, entry.EntityId);
+        Assert.Equal("System", entry.Channel);
+        Assert.Null(entry.ActorId);
+        Assert.Equal(Wire(ReleaseInstant(start)), entry.At);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-6")]
+    public async Task The_released_booking_stays_in_its_owners_list_as_Cancelled_with_releasedAt()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, booking) = await BookedAsync(6, "Feijoa", member.User.Id, start, TimeSpan.FromHours(1));
+
+        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);
+
+        var listed = await DesignSeedApiFactory.AllPagesAsync(member.Client, "/api/bookings?status=Cancelled", Ct);
+        var item = Assert.Single(listed, row => Json.Property(row, "id").GetGuid() == booking.Id);
+        Assert.Equal("Cancelled", Json.String(item, "status"));
+        Assert.Equal(Wire(ReleaseInstant(start)), Json.String(item, "releasedAt"));
+        Assert.Null(Json.String(item, "cancelledAt"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_checked_in_booking_is_not_released()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, due) = await BookedAsync(7, "Gum", member.User.Id, start, TimeSpan.FromHours(1));
+        var (_, checkedIn) = await BookedAsync(8, "Horoeka", member.User.Id, start.AddMinutes(-15), TimeSpan.FromHours(1));
+        await BookingRows.SetCheckedInAtAsync(factory, checkedIn.Id, start.AddMinutes(-20), Ct);
+
+        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);
+
+        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, checkedIn.Id, Ct));
+        var body = await Json.ReadAsync(await member.Client.GetAsync($"/api/bookings/{checkedIn.Id}", Ct), Ct);
+        Assert.Equal("Active", Json.String(body, "status"));
+        Assert.Equal(Wire(start.AddMinutes(-20)), Json.String(body, "checkedInAt"));
+        Assert.Null(Json.String(body, "releasedAt"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_car_booking_is_never_released()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, due) = await BookedAsync(9, "Ironbark", member.User.Id, start, TimeSpan.FromHours(1));
+        var car = new TestResourceBuilder().WithId(Id(10)).WithName("Test Wagon").AsCar("TE26 REL", 5).Build();
+        await factory.InsertResourceAsync(car, Ct);
+        var trip = new TestBookingBuilder().WithId(Id(10)).OnResource(car.Id).From(start.AddMinutes(-15), start.AddHours(4)).For(member.User.Id)
+            .WithTitle("Client visit").Build();
+        await BookingRows.InsertAsync(factory, trip, Ct);
+
+        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);
+
+        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, trip.Id, Ct));
+        Assert.Empty(await AuditRows.ForEntityAsync(factory, trip.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "RES-5")]
+    public async Task A_block_is_never_released()
+    {
+        var admin = await factory.SharedAdminAsync();
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, due) = await BookedAsync(11, "Jarrah", member.User.Id, start, TimeSpan.FromHours(1));
+        var room = await BookingApi.InsertRoomAsync(factory, Id(12), "Karri", 6, null, Ct);
+        var block = new TestBookingBuilder().WithId(Id(12)).OnResource(room.Id).From(start.AddMinutes(-15), start.AddHours(3))
+            .AsBlock(admin.User.Id, "Refit: new lights").Build();
+        await BookingRows.InsertAsync(factory, block, Ct);
+
+        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);
+
+        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, block.Id, Ct));
+        Assert.Empty(await AuditRows.ForEntityAsync(factory, block.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_booking_still_inside_its_check_in_window_is_not_released()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, due) = await BookedAsync(13, "Kanuka", member.User.Id, start, TimeSpan.FromHours(1));
+        var (_, open) = await BookedAsync(14, "Lacebark", member.User.Id, start.AddMinutes(15), TimeSpan.FromHours(1));
+
+        await AdvancePastWindowAndAwaitReleaseAsync(due.Id, start);
+
+        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, open.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_booking_released_once_is_not_released_again_by_the_next_run()
+    {
+        var member = await factory.SharedMemberAsync();
+        var start = NextQuarter();
+        var (_, booking) = await BookedAsync(15, "Manuka", member.User.Id, start, TimeSpan.FromHours(1));
+        await AdvancePastWindowAndAwaitReleaseAsync(booking.Id, start);
+
+        IReadOnlyList<Guid> released;
+        using (var scope = factory.Services.CreateScope())
+        {
+            var run = await scope.ServiceProvider.GetRequiredService<IBookingService>().ReleaseDueAsync(Actor.System, Ct);
+            Assert.True(run.IsSuccess);
+            released = run.Value;
+        }
+
+        Assert.DoesNotContain(booking.Id, released);
+        Assert.Single(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
+        var response = await member.Client.GetAsync($"/api/bookings/{booking.Id}", Ct);
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        Assert.Equal(Wire(ReleaseInstant(start)), Json.String(await Json.ReadAsync(response, Ct), "releasedAt"));
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Bookings/CalendarInviteEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Bookings/CalendarInviteEndpointTests.cs
new file mode 100644
index 0000000..4f1452e
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Bookings/CalendarInviteEndpointTests.cs
@@ -0,0 +1,459 @@
+using System.Net;
+using System.Text;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Bookings;
+
+/// <summary>
+/// <c>GET /api/bookings/{id}/calendar-invite</c> (BOOK-8, api-contract C8.6, C8.6.2): mocked, nothing is sent anywhere.
+/// The owner or an admin gets 200 <c>text/calendar; charset=utf-8</c> as the attachment
+/// <c>aries-booking-&lt;id&gt;.ics</c>: one <c>VCALENDAR</c> (<c>VERSION:2.0</c>, <c>PRODID:-//Aries bookings//EN</c>,
+/// <c>METHOD:PUBLISH</c>, CRLF line endings, lines folded at 75 octets) holding one <c>VEVENT</c> with <c>UID</c>,
+/// <c>DTSTAMP</c> (now), <c>DTSTART</c> and <c>DTEND</c> in UTC, <c>SUMMARY</c>, <c>LOCATION</c> and <c>STATUS</c>, text
+/// escaped per RFC 5545. Another member's booking is 403 BOOK-4; a block and an unknown id are 404. The app's clock stays
+/// at Tue 24/11/2026 09:00 in this class.
+/// </summary>
+public sealed class CalendarInviteEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private const int Class = 86;
+    private const string Dot = "·";
+
+    private static readonly DateTimeOffset Tomorrow10 = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
+
+    private static CancellationToken Ct => TestContext.Current.CancellationToken;
+
+    private static Guid Id(int n) => BookingApi.Id(Class, n);
+
+    private static Task<HttpResponseMessage> InviteAsync(HttpClient client, Guid id) =>
+        client.GetAsync($"/api/bookings/{id}/calendar-invite", Ct);
+
+    /// <summary>A room of the test's own (name and location its own) and one booking on it for <paramref name="forUserId"/>, by SQL.</summary>
+    private async Task<(TestResource Room, TestBooking Booking)> BookedAsync(
+        int n, string roomName, Guid forUserId, Func<TestBookingBuilder, TestBookingBuilder>? shape = null, string location = "Test floor 3")
+    {
+        var room = new TestResourceBuilder().WithId(Id(n)).WithName(roomName).WithLocation(location).WithSeats(6).Build();
+        await factory.InsertResourceAsync(room, Ct);
+        var builder = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(Tomorrow10, Tomorrow10.AddHours(1)).For(forUserId)
+            .WithTitle("Supplier visit");
+        var booking = (shape is null ? builder : shape(builder)).Build();
+        await BookingRows.InsertAsync(factory, booking, Ct);
+        return (room, booking);
+    }
+
+    /// <summary>The owner's 200 invite for a booking of the test's own, read as RFC 5545 content lines.</summary>
+    private async Task<Ics> OwnersInviteAsync(int n, string roomName, Func<TestBookingBuilder, TestBookingBuilder>? shape = null, string location = "Test floor 3")
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(n, roomName, member.User.Id, shape, location);
+        var response = await InviteAsync(member.Client, booking.Id);
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        return Ics.Read(await response.Content.ReadAsByteArrayAsync(Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task The_owner_gets_200_text_calendar_in_utf_8_as_the_attachment_aries_booking_id_ics()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(1, "Alder Court", member.User.Id);
+
+        var response = await InviteAsync(member.Client, booking.Id);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var contentType = response.Content.Headers.ContentType;
+        Assert.Equal("text/calendar", contentType?.MediaType);
+        Assert.Equal("utf-8", contentType?.CharSet, ignoreCase: true);
+        var disposition = response.Content.Headers.ContentDisposition;
+        Assert.NotNull(disposition);
+        Assert.Equal("attachment", disposition.DispositionType);
+        Assert.Equal($"aries-booking-{booking.Id}.ics", disposition.FileName?.Trim('"'));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task The_body_is_one_VCALENDAR_version_2_0_from_Aries_bookings_published_holding_one_VEVENT()
+    {
+        var ics = await OwnersInviteAsync(2, "Birch Court");
+
+        Assert.Equal("BEGIN:VCALENDAR", ics.Lines[0]);
+        Assert.Equal("END:VCALENDAR", ics.Lines[^1]);
+        Assert.Equal(1, ics.Lines.Count(line => line == "BEGIN:VCALENDAR"));
+        Assert.Equal(1, ics.Lines.Count(line => line == "BEGIN:VEVENT"));
+        Assert.Equal(1, ics.Lines.Count(line => line == "END:VEVENT"));
+        Assert.Equal("2.0", ics.CalendarValue("VERSION"));
+        Assert.Equal("-//Aries bookings//EN", ics.CalendarValue("PRODID"));
+        Assert.Equal("PUBLISH", ics.CalendarValue("METHOD"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task Every_line_ends_in_CRLF_and_none_is_longer_than_75_octets()
+    {
+        var ics = await OwnersInviteAsync(3, "Cherry Court");
+
+        ics.AssertCrlfOnly();
+        Assert.All(ics.PhysicalLineOctets, octets => Assert.True(octets <= 75, $"A content line of {octets} octets is not folded at 75 (RFC 5545 3.1)."));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task UID_is_the_booking_id_at_aries_bookings()
+    {
+        var ics = await OwnersInviteAsync(4, "Dogwood Court");
+
+        Assert.Equal($"{Id(4)}@aries-bookings", ics.EventValue("UID"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task DTSTAMP_is_the_apis_now_in_UTC()
+    {
+        var ics = await OwnersInviteAsync(5, "Elder Court");
+
+        Assert.Equal("20261124T090000Z", ics.EventValue("DTSTAMP"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task DTSTART_and_DTEND_are_the_bookings_start_and_end_in_UTC()
+    {
+        var ics = await OwnersInviteAsync(6, "Fig Court", builder => builder.From(Tomorrow10.AddMinutes(30), Tomorrow10.AddHours(2)));
+
+        Assert.Equal("20261125T103000Z", ics.EventValue("DTSTART"));
+        Assert.Equal("20261125T120000Z", ics.EventValue("DTEND"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "UX-1")]
+    public async Task In_British_Summer_Time_DTSTART_and_DTEND_stay_in_UTC_not_London_time()
+    {
+        var summer = new DateTimeOffset(2027, 6, 15, 9, 0, 0, TimeSpan.Zero);
+
+        var ics = await OwnersInviteAsync(7, "Gorse Court", builder => builder.From(summer, summer.AddMinutes(90)));
+
+        Assert.Equal("20270615T090000Z", ics.EventValue("DTSTART"));
+        Assert.Equal("20270615T103000Z", ics.EventValue("DTEND"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task SUMMARY_is_the_title_then_the_resource_name()
+    {
+        var ics = await OwnersInviteAsync(8, "Hazel Court", builder => builder.WithTitle("Quarterly supplier review"));
+
+        Assert.Equal($"Quarterly supplier review {Dot} Hazel Court", ics.EventValue("SUMMARY"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task SUMMARY_of_a_booking_with_no_title_is_just_the_resource_name()
+    {
+        var ics = await OwnersInviteAsync(9, "Holly Court", builder => builder.WithoutTitle());
+
+        Assert.Equal("Holly Court", ics.EventValue("SUMMARY"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task LOCATION_is_the_resource_name_then_its_location()
+    {
+        var ics = await OwnersInviteAsync(10, "Ivy Court", location: "Test floor 7");
+
+        Assert.Equal("Ivy Court, Test floor 7", Ics.Unescape(ics.EventValue("LOCATION")));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task A_confirmed_booking_is_STATUS_CONFIRMED()
+    {
+        var ics = await OwnersInviteAsync(11, "Juniper Court");
+
+        Assert.Equal("CONFIRMED", ics.EventValue("STATUS"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "CON-9")]
+    public async Task A_pending_booking_is_STATUS_TENTATIVE()
+    {
+        var ics = await OwnersInviteAsync(12, "Kauri Court", builder => builder.WithStatus("Pending"));
+
+        Assert.Equal("TENTATIVE", ics.EventValue("STATUS"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "BOOK-4")]
+    public async Task A_cancelled_booking_is_STATUS_CANCELLED()
+    {
+        var member = await factory.SharedMemberAsync();
+
+        var ics = await OwnersInviteAsync(
+            13, "Larch Court", builder => builder.Cancelled(member.User.Id, TestClock.Now.AddHours(-1), "Plans changed"));
+
+        Assert.Equal("CANCELLED", ics.EventValue("STATUS"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_released_booking_is_STATUS_CANCELLED()
+    {
+        var ics = await OwnersInviteAsync(14, "Maple Court", builder => builder.WithStatus("Released"));
+
+        Assert.Equal("CANCELLED", ics.EventValue("STATUS"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "CON-9")]
+    public async Task A_rejected_booking_is_STATUS_CANCELLED()
+    {
+        var ics = await OwnersInviteAsync(15, "Nikau Court", builder => builder.WithStatus("Rejected"));
+
+        Assert.Equal("CANCELLED", ics.EventValue("STATUS"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task Text_in_SUMMARY_is_escaped_per_RFC_5545()
+    {
+        var ics = await OwnersInviteAsync(16, "Oak Court", builder => builder.WithTitle("Budget, Q1; plan\\draft\nday two"));
+
+        Assert.Equal($"Budget\\, Q1\\; plan\\\\draft\\nday two {Dot} Oak Court", ics.EventValue("SUMMARY"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task Text_in_LOCATION_is_escaped_per_RFC_5545()
+    {
+        var ics = await OwnersInviteAsync(17, "Poplar Court", location: "Floor 4; east wing");
+
+        var raw = ics.EventValue("LOCATION");
+        Assert.Contains("Floor 4\\; east wing", raw, StringComparison.Ordinal);
+        Assert.Equal("Poplar Court, Floor 4; east wing", Ics.Unescape(raw));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task A_long_SUMMARY_is_folded_at_75_octets_and_unfolds_to_the_whole_text()
+    {
+        const string title = "Cross-team planning for the spring release with the delivery leads, the support desk and finance";
+
+        var ics = await OwnersInviteAsync(18, "Quince Court", builder => builder.WithTitle(title));
+
+        Assert.Equal($"{title.Replace(",", "\\,", StringComparison.Ordinal)} {Dot} Quince Court", ics.EventValue("SUMMARY"));
+        Assert.All(ics.PhysicalLineOctets, octets => Assert.True(octets <= 75, $"A content line of {octets} octets is not folded at 75."));
+        Assert.True(ics.FoldCount > 0, "A SUMMARY over 75 octets must be folded onto a continuation line (RFC 5545 3.1).");
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "BOOK-4")]
+    public async Task Another_members_booking_is_403_BOOK_4()
+    {
+        var member = await factory.SharedMemberAsync();
+        var other = await BookingApi.InsertMemberAsync(factory, Ct);
+        var (_, booking) = await BookedAsync(19, "Rata Court", other.Id);
+
+        var response = await InviteAsync(member.Client, booking.Id);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task An_admin_may_download_another_users_invite_200()
+    {
+        var admin = await factory.SharedAdminAsync();
+        var other = await BookingApi.InsertMemberAsync(factory, Ct);
+        var (_, booking) = await BookedAsync(20, "Sycamore Court", other.Id, builder => builder.WithTitle("Board prep"));
+
+        var response = await InviteAsync(admin.Client, booking.Id);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        Assert.Equal("text/calendar", response.Content.Headers.ContentType?.MediaType);
+        var ics = Ics.Read(await response.Content.ReadAsByteArrayAsync(Ct));
+        Assert.Equal($"{booking.Id}@aries-bookings", ics.EventValue("UID"));
+        Assert.Equal($"Board prep {Dot} Sycamore Court", ics.EventValue("SUMMARY"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "RES-5")]
+    public async Task A_block_has_no_invite_404()
+    {
+        var admin = await factory.SharedAdminAsync();
+        var room = await BookingApi.InsertRoomAsync(factory, Id(21), "Tawa Court", 6, null, Ct);
+        var block = new TestBookingBuilder().WithId(Id(21)).OnResource(room.Id).From(Tomorrow10, Tomorrow10.AddHours(3))
+            .AsBlock(admin.User.Id, "Refit: new carpet").Build();
+        await BookingRows.InsertAsync(factory, block, Ct);
+
+        var response = await InviteAsync(admin.Client, block.Id);
+
+        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
+        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "The 404 names its rule (C2.4).");
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    public async Task An_unknown_booking_has_no_invite_404()
+    {
+        var admin = await factory.SharedAdminAsync();
+
+        var response = await InviteAsync(admin.Client, Id(99));
+
+        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
+        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "The 404 names its rule (C2.4).");
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-8")]
+    [Trait("Rule", "AUDIT-1")]
+    public async Task Downloading_an_invite_writes_nothing()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(22, "Ulmus Court", member.User.Id);
+        var entriesBefore = await AuditRows.CountAsync(factory, Ct);
+
+        var response = await InviteAsync(member.Client, booking.Id);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
+        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task An_invite_without_a_token_is_401_USER_2()
+    {
+        var response = await InviteAsync(factory.CreateClient(), Id(98));
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
+    }
+
+    /// <summary>
+    /// An RFC 5545 body: its physical lines (octets each, CRLF excluded), how many folds it has, and its content lines
+    /// unfolded at the octet level (a CRLF followed by a space or a tab removed before UTF-8 decoding, so a fold inside a
+    /// multi-octet character still unfolds to the right text; RFC 5545 3.1).
+    /// </summary>
+    private sealed class Ics
+    {
+        private readonly byte[] body;
+
+        private Ics(byte[] body, IReadOnlyList<int> physicalLineOctets, int foldCount, IReadOnlyList<string> lines)
+        {
+            this.body = body;
+            PhysicalLineOctets = physicalLineOctets;
+            FoldCount = foldCount;
+            Lines = lines;
+        }
+
+        public IReadOnlyList<int> PhysicalLineOctets { get; }
+
+        public int FoldCount { get; }
+
+        public IReadOnlyList<string> Lines { get; }
+
+        public static Ics Read(byte[] body)
+        {
+            Assert.NotEmpty(body);
+            var octets = new List<int>();
+            var unfolded = new List<byte>();
+            var folds = 0;
+            var lineLength = 0;
+            for (var i = 0; i < body.Length; i++)
+            {
+                if (body[i] == '\r' && i + 1 < body.Length && body[i + 1] == '\n')
+                {
+                    octets.Add(lineLength);
+                    lineLength = 0;
+                    if (i + 2 < body.Length && body[i + 2] is (byte)' ' or (byte)'\t')
+                    {
+                        folds++;
+                        i += 2;
+                        lineLength = 1;
+                        continue;
+                    }
+
+                    unfolded.Add((byte)'\r');
+                    unfolded.Add((byte)'\n');
+                    i++;
+                    continue;
+                }
+
+                unfolded.Add(body[i]);
+                lineLength++;
+            }
+
+            if (lineLength > 0)
+            {
+                octets.Add(lineLength);
+            }
+
+            var text = Encoding.UTF8.GetString([.. unfolded]);
+            var lines = text.Split("\r\n").ToList();
+            if (lines.Count > 0 && lines[^1].Length == 0)
+            {
+                lines.RemoveAt(lines.Count - 1);
+            }
+
+            Assert.NotEmpty(lines);
+            return new Ics(body, octets, folds, lines);
+        }
+
+        /// <summary>RFC 5545's TEXT unescaping: <c>\\</c>, <c>\;</c>, <c>\,</c>, <c>\n</c> or <c>\N</c>.</summary>
+        public static string Unescape(string value)
+        {
+            var text = new StringBuilder();
+            for (var i = 0; i < value.Length; i++)
+            {
+                if (value[i] == '\\' && i + 1 < value.Length)
+                {
+                    var next = value[++i];
+                    text.Append(next is 'n' or 'N' ? '\n' : next);
+                    continue;
+                }
+
+                text.Append(value[i]);
+            }
+
+            return text.ToString();
+        }
+
+        /// <summary>Every line break is CRLF (no bare LF, no bare CR) and the body ends with one.</summary>
+        public void AssertCrlfOnly()
+        {
+            for (var i = 0; i < body.Length; i++)
+            {
+                if (body[i] == '\n')
+                {
+                    Assert.True(i > 0 && body[i - 1] == '\r', $"A bare LF at octet {i}: RFC 5545 lines end in CRLF.");
+                }
+
+                if (body[i] == '\r')
+                {
+                    Assert.True(i + 1 < body.Length && body[i + 1] == '\n', $"A bare CR at octet {i}: RFC 5545 lines end in CRLF.");
+                }
+            }
+
+            Assert.True(body.Length >= 2 && body[^2] == '\r' && body[^1] == '\n', "The body's last line ends in CRLF.");
+        }
+
+        /// <summary>The value of the one <c>NAME:value</c> line outside the VEVENT.</summary>
+        public string CalendarValue(string name) => ValueIn(Lines.TakeWhile(line => line != "BEGIN:VEVENT"), name, "VCALENDAR");
+
+        /// <summary>The value of the one <c>NAME:value</c> line inside the VEVENT.</summary>
+        public string EventValue(string name) =>
+            ValueIn(Lines.SkipWhile(line => line != "BEGIN:VEVENT").TakeWhile(line => line != "END:VEVENT"), name, "VEVENT");
+
+        private static string ValueIn(IEnumerable<string> lines, string name, string component)
+        {
+            var matches = lines.Where(line => line.StartsWith(name + ":", StringComparison.Ordinal)).ToList();
+            Assert.True(matches.Count == 1, $"Expected one {name}: line in the {component}, found {matches.Count}.");
+            return matches[0][(name.Length + 1)..];
+        }
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Bookings/CheckInEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Bookings/CheckInEndpointTests.cs
new file mode 100644
index 0000000..b5696db
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Bookings/CheckInEndpointTests.cs
@@ -0,0 +1,303 @@
+using System.Net;
+using Aries.Bookings.Api.Tests.Builders;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Bookings;
+
+/// <summary>
+/// <c>POST /api/bookings/{id}/check-in</c> (BOOK-7, api-contract C8.6, C8.6.1): the owner (the booking's for user or its
+/// booker) checks in from 15 minutes before the start to 15 minutes after it; 200 the <c>Booking</c> with
+/// <c>checkedInAt</c> set and one <c>booking.checked_in</c> entry on the request's channel (AUDIT-1). Another member or
+/// an admin who is neither is 403 BOOK-4; an unknown id 404; a second check-in 409 BOOK-7 (C5.2); too early, too late,
+/// a car, a block or a booking that is not <c>Confirmed</c> 422 BOOK-7. The app's clock stays at Tue 24/11/2026 09:00
+/// in this class: a booking starting 09:15 has its window open, 09:30 is too early, 08:30 too late.
+/// </summary>
+public sealed class CheckInEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private const int Class = 85;
+    private const string NowText = "2026-11-24T09:00:00Z";
+
+    private static readonly DateTimeOffset QuarterPast = TestClock.Now.AddMinutes(15);
+
+    private static CancellationToken Ct => TestContext.Current.CancellationToken;
+
+    private static Guid Id(int n) => BookingApi.Id(Class, n);
+
+    private static Task<HttpResponseMessage> CheckInAsync(HttpClient client, Guid id, bool fromWebApp = false)
+    {
+        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/bookings/{id}/check-in");
+        if (fromWebApp)
+        {
+            request.Headers.Add("X-Client", "web");
+        }
+
+        return client.SendAsync(request, Ct);
+    }
+
+    /// <summary>A room of the test's own and one booking on it, inserted by SQL, starting at <paramref name="start"/> for an hour.</summary>
+    private async Task<(TestResource Room, TestBooking Booking)> BookedAsync(
+        int n, string roomName, Guid forUserId, DateTimeOffset start, Func<TestBookingBuilder, TestBookingBuilder>? shape = null)
+    {
+        var room = await BookingApi.InsertRoomAsync(factory, Id(n), roomName, 6, null, Ct);
+        var builder = new TestBookingBuilder().WithId(Id(n)).OnResource(room.Id).From(start, start.AddHours(1)).For(forUserId)
+            .WithTitle("Morning stand-up");
+        var booking = (shape is null ? builder : shape(builder)).Build();
+        await BookingRows.InsertAsync(factory, booking, Ct);
+        return (room, booking);
+    }
+
+    /// <summary>
+    /// A 422 BOOK-7 with BOOK-7 alone in <c>violations[]</c>, and the booking left as it was: not checked in, no
+    /// <c>booking.checked_in</c> entry. (Only that action is looked for: a row already past its start + 15 min may also
+    /// meet the release job, which writes its own entry.)
+    /// </summary>
+    private async Task<string?> AssertRefused422Async(HttpResponseMessage response, Guid bookingId)
+    {
+        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "BOOK-7", Ct);
+        Assert.Equal(["BOOK-7"], Problem.ViolationRuleIds(problem));
+        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "detail")), "A BOOK-7 refusal says which rule in plain words (C8.6.1.2).");
+        Assert.Null(await BookingRows.CheckedInAtAsync(factory, bookingId, Ct));
+        Assert.DoesNotContain(await AuditRows.ForEntityAsync(factory, bookingId, Ct), entry => entry.Action == "booking.checked_in");
+        return Json.String(problem, "detail");
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task The_owner_checks_in_15_minutes_before_the_start_200_with_checkedInAt_and_reads_it_back()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (room, booking) = await BookedAsync(1, "Acacia", member.User.Id, QuarterPast);
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var expected = new ExpectedBooking(
+            booking.Id, "Booking", "Active", room, "2026-11-24T09:15:00Z", "2026-11-24T10:15:00Z", 4, "Morning stand-up",
+            Person.Of(member), Person.Of(member), null, null, null, "2026-11-23T09:00:00Z", CheckedInAt: NowText);
+        BookingReadBack.AssertBooking(await Json.ReadAsync(response, Ct), expected);
+        await BookingReadBack.AssertBookingAsync(member.Client, expected, Ct);
+        Assert.Equal(TestClock.Now, await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "AUDIT-1")]
+    public async Task A_check_in_writes_one_booking_checked_in_entry_on_the_requests_channel()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (room, booking) = await BookedAsync(2, "Beech", member.User.Id, QuarterPast);
+
+        var response = await CheckInAsync(member.Client, booking.Id, fromWebApp: true);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var entry = Assert.Single(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
+        Assert.Equal("booking.checked_in", entry.Action);
+        Assert.Equal("Booking", entry.EntityType);
+        Assert.Equal(member.User.Id, entry.ActorUserId);
+        Assert.Equal("Ui", entry.Channel);
+        Assert.Equal(TestClock.Now, entry.OccurredAt);
+        Assert.Equal(room.Id, entry.ResourceId);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-10")]
+    public async Task The_admin_who_booked_it_for_a_member_is_its_booker_and_checks_in_200()
+    {
+        var admin = await factory.SharedAdminAsync();
+        var other = await BookingApi.InsertMemberAsync(factory, Ct);
+        var (_, booking) = await BookedAsync(3, "Cedar", other.Id, QuarterPast, builder => builder.MadeBy(admin.User.Id));
+
+        var response = await CheckInAsync(admin.Client, booking.Id);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        Assert.Equal(NowText, Json.String(await Json.ReadAsync(response, Ct), "checkedInAt"));
+        Assert.Equal(TestClock.Now, await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-4")]
+    public async Task Another_member_checking_in_is_403_BOOK_4_and_nothing_changes()
+    {
+        var member = await factory.SharedMemberAsync();
+        var other = await BookingApi.InsertMemberAsync(factory, Ct);
+        var (_, booking) = await BookedAsync(4, "Damson", other.Id, QuarterPast);
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
+        Assert.Null(await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
+        Assert.Empty(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-4")]
+    public async Task An_admin_who_is_neither_for_user_nor_booker_is_403_BOOK_4()
+    {
+        var admin = await factory.SharedAdminAsync();
+        var other = await BookingApi.InsertMemberAsync(factory, Ct);
+        var (_, booking) = await BookedAsync(5, "Elm Court", other.Id, QuarterPast);
+
+        var response = await CheckInAsync(admin.Client, booking.Id);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "BOOK-4", Ct);
+        Assert.Null(await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_an_unknown_booking_is_404_with_a_ruleId()
+    {
+        var member = await factory.SharedMemberAsync();
+
+        var response = await CheckInAsync(member.Client, Id(99));
+
+        var problem = await Problem.AssertAsync(response, HttpStatusCode.NotFound, Ct);
+        Assert.False(string.IsNullOrWhiteSpace(Json.String(problem, "ruleId")), "A 404 for an unknown booking names its rule (C2.4).");
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_second_check_in_is_409_BOOK_7_and_keeps_the_first_instant()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(6, "Fir", member.User.Id, QuarterPast);
+        var first = TestClock.Now.AddMinutes(-10);
+        await BookingRows.SetCheckedInAtAsync(factory, booking.Id, first, Ct);
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-7", Ct);
+        Assert.Equal(first, await BookingRows.CheckedInAtAsync(factory, booking.Id, Ct));
+        Assert.Empty(await AuditRows.ForEntityAsync(factory, booking.Id, Ct));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_30_minutes_before_the_start_is_422_BOOK_7_too_early()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(7, "Ginkgo", member.User.Id, TestClock.Now.AddMinutes(30));
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await AssertRefused422Async(response, booking.Id);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_30_minutes_after_the_start_is_422_BOOK_7_too_late()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(8, "Hawthorn", member.User.Id, TestClock.Now.AddMinutes(-30));
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await AssertRefused422Async(response, booking.Id);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_a_car_booking_is_422_BOOK_7()
+    {
+        var member = await factory.SharedMemberAsync();
+        var car = new TestResourceBuilder().WithId(Id(9)).WithName("Test Runabout").AsCar("TE26 CKI", 4).Build();
+        await factory.InsertResourceAsync(car, Ct);
+        var booking = new TestBookingBuilder().WithId(Id(9)).OnResource(car.Id).From(QuarterPast, QuarterPast.AddHours(3))
+            .For(member.User.Id).WithTitle("Site visit").Build();
+        await BookingRows.InsertAsync(factory, booking, Ct);
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await AssertRefused422Async(response, booking.Id);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_a_pending_booking_is_422_BOOK_7()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(10, "Juniper", member.User.Id, QuarterPast, builder => builder.WithStatus("Pending"));
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await AssertRefused422Async(response, booking.Id);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_a_cancelled_booking_is_422_BOOK_7()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(
+            11, "Kowhai", member.User.Id, QuarterPast, builder => builder.Cancelled(member.User.Id, TestClock.Now.AddHours(-1), "Plans changed"));
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await AssertRefused422Async(response, booking.Id);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_a_released_booking_is_422_BOOK_7()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, booking) = await BookedAsync(12, "Laurel", member.User.Id, TestClock.Now.AddMinutes(-15), builder => builder.WithStatus("Released"));
+
+        var response = await CheckInAsync(member.Client, booking.Id);
+
+        await AssertRefused422Async(response, booking.Id);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "RES-5")]
+    public async Task Checking_in_a_block_as_the_admin_who_made_it_is_422_BOOK_7()
+    {
+        var admin = await factory.SharedAdminAsync();
+        var room = await BookingApi.InsertRoomAsync(factory, Id(13), "Magnolia", 6, null, Ct);
+        var block = new TestBookingBuilder().WithId(Id(13)).OnResource(room.Id).From(QuarterPast, QuarterPast.AddHours(2))
+            .AsBlock(admin.User.Id, "Refit: new blinds").Build();
+        await BookingRows.InsertAsync(factory, block, Ct);
+
+        var response = await CheckInAsync(admin.Client, block.Id);
+
+        await AssertRefused422Async(response, block.Id);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Each_kind_of_BOOK_7_refusal_says_which_in_its_own_words()
+    {
+        var member = await factory.SharedMemberAsync();
+        var (_, early) = await BookedAsync(14, "Nutmeg", member.User.Id, TestClock.Now.AddMinutes(30));
+        var (_, late) = await BookedAsync(15, "Olive", member.User.Id, TestClock.Now.AddMinutes(-30));
+        var (_, pending) = await BookedAsync(16, "Pine", member.User.Id, QuarterPast, builder => builder.WithStatus("Pending"));
+        var car = new TestResourceBuilder().WithId(Id(17)).WithName("Test Shuttle").AsCar("TE26 CKJ", 4).Build();
+        await factory.InsertResourceAsync(car, Ct);
+        var carTrip = new TestBookingBuilder().WithId(Id(17)).OnResource(car.Id).From(QuarterPast, QuarterPast.AddHours(3))
+            .For(member.User.Id).WithTitle("Depot run").Build();
+        await BookingRows.InsertAsync(factory, carTrip, Ct);
+
+        string?[] details =
+        [
+            await AssertRefused422Async(await CheckInAsync(member.Client, early.Id), early.Id),
+            await AssertRefused422Async(await CheckInAsync(member.Client, late.Id), late.Id),
+            await AssertRefused422Async(await CheckInAsync(member.Client, pending.Id), pending.Id),
+            await AssertRefused422Async(await CheckInAsync(member.Client, carTrip.Id), carTrip.Id),
+        ];
+
+        Assert.Equal(4, details.Distinct(StringComparer.Ordinal).Count());
+    }
+
+    [Fact]
+    [Trait("Rule", "USER-2")]
+    public async Task Checking_in_without_a_token_is_401_USER_2()
+    {
+        var response = await CheckInAsync(factory.CreateClient(), Id(98));
+
+        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Bookings/SeededCheckInAndReleaseTests.cs b/tests/Aries.Bookings.Api.Tests/Bookings/SeededCheckInAndReleaseTests.cs
new file mode 100644
index 0000000..9eea988
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Bookings/SeededCheckInAndReleaseTests.cs
@@ -0,0 +1,157 @@
+using System.Globalization;
+using System.Net;
+using System.Text.Json;
+using Aries.Bookings.Api.Tests.Support;
+using Aries.Bookings.Services;
+using Microsoft.Extensions.DependencyInjection;
+
+namespace Aries.Bookings.Api.Tests.Bookings;
+
+/// <summary>
+/// BOOK-7 on the seeded app as e2e C1 runs it (data-model C10, api-contract C8.6.1.4, C9 amendment AC): seed.json's
+/// Released bookings 770 and 771 read back as <c>status: Cancelled</c> with <c>releasedAt</c> the seed's release instant
+/// (its <c>booking.released</c> entry's <c>occurredAt</c>) and no cancellation fields, in the booking and in the list
+/// (BOOK-6); and Sam Okafor's seeded booking 838 (Focus Pod 1, 10:15, a quarter after seed.json's <c>now</c>) can be
+/// checked in at <c>now</c>, the window's first instant. Expected values come from <see cref="DesignSeed"/>.
+/// </summary>
+public sealed class SeededCheckInAndReleaseTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
+{
+    private const string PriyaShah = "Priya Shah";
+    private const string MayaChen = "Maya Chen";
+    private const string SamOkafor = "Sam Okafor";
+
+    private static readonly Guid Released770 = new("00000000-0000-4000-8000-400000000770");
+    private static readonly Guid Released771 = new("00000000-0000-4000-8000-400000000771");
+    private static readonly Guid SamsInterviewPrep838 = new("00000000-0000-4000-8000-400000000838");
+
+    private static CancellationToken Ct => TestContext.Current.CancellationToken;
+
+    /// <summary>The instant the seed released <paramref name="bookingId"/>: its one <c>booking.released</c> entry in seed.json.</summary>
+    private static string SeedReleaseInstant(Guid bookingId) =>
+        DesignSeed.ActivityEntries.Single(entry => entry.Action == "booking.released" && entry.EntityId == bookingId).OccurredAt;
+
+    private static void AssertReleased(JsonElement booking, Guid id)
+    {
+        Assert.All(BookingReadBack.BookingFields, field => Assert.True(Json.Has(booking, field), $"A Booking carries '{field}' (api-contract C9): {booking}."));
+        var seeded = DesignSeed.Booking(id);
+        Assert.Equal("Released", seeded.Status);
+        Assert.Equal(id, Json.Property(booking, "id").GetGuid());
+        Assert.Equal("Cancelled", Json.String(booking, "status"));
+        Assert.Equal(seeded.Start, Json.String(booking, "start"));
+        Assert.Equal(seeded.Title, Json.String(booking, "title"));
+        Assert.Equal(SeedReleaseInstant(id), Json.String(booking, "releasedAt"));
+        Assert.Null(Json.String(booking, "cancelledAt"));
+        Assert.Equal(JsonValueKind.Null, Json.Property(booking, "cancelledBy").ValueKind);
+        Assert.Null(Json.String(booking, "cancelReason"));
+        Assert.Null(Json.String(booking, "checkedInAt"));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "DATA-2")]
+    public async Task Seeded_released_booking_770_reads_Cancelled_with_releasedAt_the_seeds_release_instant()
+    {
+        var priya = await factory.SignedInAsAsync(PriyaShah);
+
+        var response = await priya.GetAsync($"/api/bookings/{Released770}", Ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        AssertReleased(await Json.ReadAsync(response, Ct), Released770);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "DATA-2")]
+    public async Task Seeded_released_booking_771_reads_Cancelled_with_releasedAt_the_seeds_release_instant()
+    {
+        var priya = await factory.SignedInAsAsync(PriyaShah);
+
+        var response = await priya.GetAsync($"/api/bookings/{Released771}", Ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        AssertReleased(await Json.ReadAsync(response, Ct), Released771);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-6")]
+    public async Task The_owners_list_shows_the_released_booking_as_Cancelled_with_releasedAt()
+    {
+        var maya = await factory.SignedInAsAsync(MayaChen);
+        Assert.Equal(MayaChen, DesignSeed.User(DesignSeed.Booking(Released770).ForUserId!.Value).Name);
+
+        var listed = await DesignSeedApiFactory.AllPagesAsync(maya, "/api/bookings?status=Cancelled&from=2026-11-20&to=2026-11-20", Ct);
+
+        var item = Assert.Single(listed, row => Json.Property(row, "id").GetGuid() == Released770);
+        AssertReleased(item, Released770);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "DATA-2")]
+    public async Task Sam_checks_in_to_seeded_booking_838_at_the_seeds_now_15_minutes_before_its_start_200()
+    {
+        var seeded = DesignSeed.Booking(SamsInterviewPrep838);
+        Assert.Equal(SamOkafor, DesignSeed.User(seeded.ForUserId!.Value).Name);
+        Assert.Equal(DesignSeed.Now.AddMinutes(15), seeded.StartsAt);
+        var sam = await factory.SignedInAsAsync(SamOkafor);
+
+        var response = await sam.SendAsync(new HttpRequestMessage(HttpMethod.Post, $"/api/bookings/{SamsInterviewPrep838}/check-in"), Ct);
+
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var body = await Json.ReadAsync(response, Ct);
+        Assert.Equal(
+            DesignSeed.Now.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
+            Json.String(body, "checkedInAt"));
+        Assert.Equal("Active", Json.String(body, "status"));
+        Assert.Null(Json.String(body, "releasedAt"));
+    }
+
+    /// <summary>
+    /// C8.6.1.3 as amended 2026-11-21: the job never runs at host start-up, and a booking that has ended is history, never
+    /// released. The seeded app starts with every past <c>Confirmed</c> room booking never checked in (seed.json has no
+    /// <c>checkedInAt</c>); the latest of them to end still reads <c>Confirmed</c> after start-up and after one run at
+    /// seed.json's <c>now</c>, and the seed's Released count and that booking's entries are unchanged. This class never
+    /// moves <see cref="DesignSeedApiFactory.DesignClock"/>, so the one run is invoked directly, as the job would.
+    /// </summary>
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "DATA-2")]
+    public async Task Host_start_and_one_run_release_no_seeded_booking_that_has_ended()
+    {
+        var ended = DesignSeed.Bookings
+            .Where(booking => booking.Kind == "Booking" && booking.Status == "Confirmed"
+                && DesignSeed.Resource(booking.ResourceId).TypeCode == "Room" && booking.EndsAt <= DesignSeed.Now)
+            .MaxBy(booking => booking.EndsAt);
+        Assert.NotNull(ended);
+        var seededReleased = DesignSeed.Bookings.Count(booking => booking.Status == "Released");
+        var seededEntries = DesignSeed.ActivityEntries.Count(entry => entry.EntityId == ended.Id);
+        var owner = await factory.SignedInAsAsync(DesignSeed.User(ended.ForUserId!.Value).Name);
+
+        await AssertStillConfirmedAsync(owner, ended, seededReleased, seededEntries, "after host start-up");
+
+        IReadOnlyList<Guid> released;
+        using (var scope = factory.Services.CreateScope())
+        {
+            var run = await scope.ServiceProvider.GetRequiredService<IBookingService>().ReleaseDueAsync(Actor.System, Ct);
+            Assert.True(run.IsSuccess);
+            released = run.Value;
+        }
+
+        Assert.Empty(released);
+        await AssertStillConfirmedAsync(owner, ended, seededReleased, seededEntries, "after one run");
+    }
+
+    private async Task AssertStillConfirmedAsync(HttpClient owner, SeedBookingRow ended, int seededReleased, int seededEntries, string when)
+    {
+        Assert.True(await BookingRows.StatusAsync(factory, ended.Id, Ct) == "Confirmed", $"Seeded booking {ended.Id} (ended {ended.End}) was touched {when}.");
+        var response = await owner.GetAsync($"/api/bookings/{ended.Id}", Ct);
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        var body = await Json.ReadAsync(response, Ct);
+        Assert.Equal("Active", Json.String(body, "status"));
+        Assert.Null(Json.String(body, "releasedAt"));
+        Assert.Null(Json.String(body, "checkedInAt"));
+        Assert.Equal(seededReleased, await BookingRows.CountWithStatusAsync(factory, "Released", Ct));
+        Assert.Equal(seededEntries, (await AuditRows.ForEntityAsync(factory, ended.Id, Ct)).Count);
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Builders/TestBookingBuilder.cs b/tests/Aries.Bookings.Api.Tests/Builders/TestBookingBuilder.cs
index a605c20..3020cf8 100644
--- a/tests/Aries.Bookings.Api.Tests/Builders/TestBookingBuilder.cs
+++ b/tests/Aries.Bookings.Api.Tests/Builders/TestBookingBuilder.cs
@@ -85,6 +85,20 @@ public sealed class TestBookingBuilder
         return this;
     }
 
+    /// <summary>A booking with no title (data-model C6: <c>title</c> is nullable), as BOOK-8's invite summary meets it.</summary>
+    public TestBookingBuilder WithoutTitle()
+    {
+        title = null;
+        return this;
+    }
+
+    /// <summary>BOOK-10: made by <paramref name="userId"/> for the booking's for user (an admin booking on someone's behalf).</summary>
+    public TestBookingBuilder MadeBy(Guid userId)
+    {
+        madeByUserId = userId;
+        return this;
+    }
+
     public TestBookingBuilder WithStatus(string value)
     {
         status = value;
diff --git a/tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs b/tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs
index f9123db..e7831ee 100644
--- a/tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs
+++ b/tests/Aries.Bookings.Api.Tests/Constraints/FarFutureEndEndpointTests.cs
@@ -83,7 +83,17 @@ public sealed class FarFutureEndEndpointTests(ApiFactory factory) : IClassFixtur
 
         var warmUp = await member.Client.GetAsync("/api/availability?type=Room&start=2026-11-25T10:00:00Z&end=2026-11-25T11:00:00Z", Ct);
         Assert.Equal(HttpStatusCode.OK, warmUp.StatusCode);
-        Assert.Equal(Rooms.Length, (await Json.ReadAsync(warmUp, Ct)).GetArrayLength());
+        // The class shares one database (IClassFixture<ApiFactory>), so F5_2_4's room may be listed too: find this
+        // test's own six rooms by id, never by a total count (F8/1).
+        var warmUpBody = await Json.ReadAsync(warmUp, Ct);
+        Assert.Equal(JsonValueKind.Array, warmUpBody.ValueKind);
+        var warmUpIds = warmUpBody.EnumerateArray()
+            .Select(result => Json.Property(Json.Property(result, "resource"), "id").GetGuid())
+            .ToList();
+        for (var n = 0; n < Rooms.Length; n++)
+        {
+            Assert.Contains(Id(10 + n), warmUpIds);
+        }
 
         var (response, elapsed) = await TimedAsync(() =>
             member.Client.GetAsync($"/api/availability?type=Room&start={WednesdayMorning}&end={Year9999}", Ct));
diff --git a/tests/Aries.Bookings.Api.Tests/Platform/OpenApiCheckInAndInviteTests.cs b/tests/Aries.Bookings.Api.Tests/Platform/OpenApiCheckInAndInviteTests.cs
new file mode 100644
index 0000000..aa4a2ea
--- /dev/null
+++ b/tests/Aries.Bookings.Api.Tests/Platform/OpenApiCheckInAndInviteTests.cs
@@ -0,0 +1,109 @@
+using System.Net;
+using System.Text.Json;
+using Aries.Bookings.Api.Tests.Support;
+
+namespace Aries.Bookings.Api.Tests.Platform;
+
+/// <summary>
+/// The F8 routes in the OpenAPI document (api-contract C7, C10.2; lesson F7/2): <c>POST /api/bookings/{id}/check-in</c>
+/// and <c>GET /api/bookings/{id}/calendar-invite</c>, each with exactly its C8.6 statuses plus C3's 401, every refusal
+/// as <c>application/problem+json</c>, the invite's 200 as <c>text/calendar</c>, and no <c>Idempotency-Key</c> header
+/// on either (C11.1 names the only routes that read it).
+/// </summary>
+public sealed class OpenApiCheckInAndInviteTests(ApiFactory factory) : IClassFixture<ApiFactory>
+{
+    private const string CheckIn = "/api/bookings/{id}/check-in";
+    private const string Invite = "/api/bookings/{id}/calendar-invite";
+
+    private static CancellationToken Ct => TestContext.Current.CancellationToken;
+
+    private async Task<JsonElement> DocumentAsync()
+    {
+        var response = await factory.CreateClient().GetAsync("/openapi/v1.json", Ct);
+        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
+        return await Json.ReadAsync(response, Ct);
+    }
+
+    private static JsonElement Operation(JsonElement document, string path, string method)
+    {
+        var paths = Json.Property(document, "paths");
+        Assert.True(Json.Has(paths, path), $"OpenAPI has no path {path}.");
+        var item = Json.Property(paths, path);
+        Assert.True(Json.Has(item, method), $"OpenAPI has no {method.ToUpperInvariant()} {path}.");
+        return Json.Property(item, method);
+    }
+
+    private static JsonElement Responses(JsonElement document, string path, string method) =>
+        Json.Property(Operation(document, path, method), "responses");
+
+    private static IReadOnlyList<string> DeclaredStatuses(JsonElement document, string path, string method) =>
+        [.. Responses(document, path, method).EnumerateObject().Select(response => response.Name).Order(StringComparer.Ordinal)];
+
+    private static IReadOnlyList<string> ContentTypes(JsonElement document, string path, string method, string status)
+    {
+        var responses = Responses(document, path, method);
+        Assert.True(Json.Has(responses, status), $"{method.ToUpperInvariant()} {path} does not declare {status}.");
+        var response = Json.Property(responses, status);
+        Assert.True(Json.Has(response, "content"), $"{method.ToUpperInvariant()} {path} {status} declares no content.");
+        return [.. Json.Property(response, "content").EnumerateObject().Select(content => content.Name)];
+    }
+
+    private static bool DeclaresIdempotencyKey(JsonElement document, string path, string method)
+    {
+        var operation = Operation(document, path, method);
+        return Json.Has(operation, "parameters") && Json.Array(operation, "parameters").Any(parameter =>
+            Json.String(parameter, "in") == "header" && Json.String(parameter, "name") == Http.IdempotencyKey);
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    [Trait("Rule", "BOOK-7")]
+    public async Task OpenApi_lists_POST_check_in_with_exactly_200_401_403_404_409_422()
+    {
+        var document = await DocumentAsync();
+
+        Assert.Equal(["200", "401", "403", "404", "409", "422"], DeclaredStatuses(document, CheckIn, "post"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    [Trait("Rule", "BOOK-7")]
+    public async Task OpenApi_declares_the_check_in_200_as_a_json_Booking_and_its_refusals_as_problem_json()
+    {
+        var document = await DocumentAsync();
+
+        Assert.Contains("application/json", ContentTypes(document, CheckIn, "post", "200"));
+        Assert.All(["401", "403", "404", "409", "422"], status => Assert.Contains(Problem.MediaType, ContentTypes(document, CheckIn, "post", status)));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    [Trait("Rule", "BOOK-8")]
+    public async Task OpenApi_lists_GET_calendar_invite_with_exactly_200_401_403_404()
+    {
+        var document = await DocumentAsync();
+
+        Assert.Equal(["200", "401", "403", "404"], DeclaredStatuses(document, Invite, "get"));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-1")]
+    [Trait("Rule", "BOOK-8")]
+    public async Task OpenApi_declares_the_invite_200_as_text_calendar_only_and_its_refusals_as_problem_json()
+    {
+        var document = await DocumentAsync();
+
+        Assert.Equal(["text/calendar"], ContentTypes(document, Invite, "get", "200"));
+        Assert.All(["401", "403", "404"], status => Assert.Contains(Problem.MediaType, ContentTypes(document, Invite, "get", status)));
+    }
+
+    [Fact]
+    [Trait("Rule", "API-5")]
+    public async Task OpenApi_declares_no_Idempotency_Key_header_on_check_in_or_the_invite()
+    {
+        var document = await DocumentAsync();
+
+        Assert.False(DeclaresIdempotencyKey(document, CheckIn, "post"), "POST check-in reads no Idempotency-Key (C11.1).");
+        Assert.False(DeclaresIdempotencyKey(document, Invite, "get"), "GET calendar-invite reads no Idempotency-Key (C11.1).");
+    }
+}
diff --git a/tests/Aries.Bookings.Api.Tests/Support/BookingReadBack.cs b/tests/Aries.Bookings.Api.Tests/Support/BookingReadBack.cs
index 915fed3..0936068 100644
--- a/tests/Aries.Bookings.Api.Tests/Support/BookingReadBack.cs
+++ b/tests/Aries.Bookings.Api.Tests/Support/BookingReadBack.cs
@@ -31,7 +31,9 @@ public sealed record ExpectedBooking(
     Person? CancelledBy,
     string? CancelReason,
     string CreatedAt,
-    ExpectedCatering? Catering = null);
+    ExpectedCatering? Catering = null,
+    string? CheckedInAt = null,
+    string? ReleasedAt = null);
 
 /// <summary>Api-contract C9 amendment AC's <c>Booking.catering</c> = <c>{itemId, itemName, headcount, notes, status}</c> (RES-4).</summary>
 public sealed record ExpectedCatering(Guid ItemId, string ItemName, int Headcount, string? Notes, string Status);
@@ -39,11 +41,14 @@ public sealed record ExpectedCatering(Guid ItemId, string ItemName, int Headcoun
 /// <summary>Testing C2's shared read-back helper for bookings and blocks.</summary>
 public static class BookingReadBack
 {
-    /// <summary>Every field api-contract C9 gives a <c>Booking</c> (BOOK-7's <c>checkedInAt</c> belongs to its own node).</summary>
+    /// <summary>
+    /// Every field api-contract C9 gives a <c>Booking</c>, BOOK-7's <c>checkedInAt</c> and <c>releasedAt</c> included
+    /// (amendment AC; C8.6.1.4): null on a booking never checked in or released, but always on the wire.
+    /// </summary>
     public static readonly string[] BookingFields =
     [
         "id", "kind", "status", "resource", "start", "end", "attendees", "title", "catering", "bookedFor", "bookedBy",
-        "cancelledAt", "cancelledBy", "cancelReason", "createdAt",
+        "cancelledAt", "cancelledBy", "cancelReason", "createdAt", "checkedInAt", "releasedAt",
     ];
 
     /// <summary>A Member's booking made at the test clock and not cancelled.</summary>
@@ -97,6 +102,8 @@ public static class BookingReadBack
         AssertPerson(Json.Property(booking, "cancelledBy"), expected.CancelledBy);
         Assert.Equal(expected.CancelReason, Json.String(booking, "cancelReason"));
         Assert.Equal(expected.CreatedAt, Json.String(booking, "createdAt"));
+        Assert.Equal(expected.CheckedInAt, Json.String(booking, "checkedInAt"));
+        Assert.Equal(expected.ReleasedAt, Json.String(booking, "releasedAt"));
     }
 
     /// <summary>The booking's catering order (RES-4), or null when it has none.</summary>
diff --git a/tests/Aries.Bookings.Api.Tests/Support/BookingRows.cs b/tests/Aries.Bookings.Api.Tests/Support/BookingRows.cs
index b22498b..ea4f108 100644
--- a/tests/Aries.Bookings.Api.Tests/Support/BookingRows.cs
+++ b/tests/Aries.Bookings.Api.Tests/Support/BookingRows.cs
@@ -126,6 +126,39 @@ public static class BookingRows
         return await command.ExecuteScalarAsync(ct) as string;
     }
 
+    /// <summary>Every row in the class's database with this stored status, any kind (BOOK-7: how many are <c>Released</c>).</summary>
+    public static async Task<long> CountWithStatusAsync(ApiFactory factory, string status, CancellationToken ct)
+    {
+        await factory.AssertTableExistsAsync("bookings", ct);
+        await using var connection = await factory.OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand("SELECT count(*) FROM bookings WHERE status = @status", connection);
+        command.Parameters.AddWithValue("status", status);
+        return (long)(await command.ExecuteScalarAsync(ct))!;
+    }
+
+    /// <summary>BOOK-7: sets the row's <c>checked_in_at</c> (data-model C6), for a booking a test needs already checked in.</summary>
+    public static async Task SetCheckedInAtAsync(ApiFactory factory, Guid id, DateTimeOffset at, CancellationToken ct)
+    {
+        await factory.AssertTableExistsAsync("bookings", ct);
+        await using var connection = await factory.OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand("UPDATE bookings SET checked_in_at = @at WHERE id = @id", connection);
+        command.Parameters.AddWithValue("id", id);
+        command.Parameters.AddWithValue("at", at);
+        Assert.Equal(1, await command.ExecuteNonQueryAsync(ct));
+    }
+
+    /// <summary>BOOK-7: the row's stored <c>checked_in_at</c>, or null when it was never checked in.</summary>
+    public static async Task<DateTimeOffset?> CheckedInAtAsync(ApiFactory factory, Guid id, CancellationToken ct)
+    {
+        await factory.AssertTableExistsAsync("bookings", ct);
+        await using var connection = await factory.OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand("SELECT checked_in_at FROM bookings WHERE id = @id", connection);
+        command.Parameters.AddWithValue("id", id);
+        await using var reader = await command.ExecuteReaderAsync(ct);
+        Assert.True(await reader.ReadAsync(ct), $"No bookings row {id}.");
+        return reader.IsDBNull(0) ? null : reader.GetFieldValue<DateTimeOffset>(0);
+    }
+
     /// <summary>The row's stored CON-7 buffer and <c>occupied_until</c> (data-model C4), or null when there is no such row.</summary>
     public static async Task<(int BufferMinutes, DateTimeOffset OccupiedUntil)?> BufferAsync(ApiFactory factory, Guid id, CancellationToken ct)
     {
diff --git a/tests/Aries.Bookings.Api.Tests/Support/CateringRows.cs b/tests/Aries.Bookings.Api.Tests/Support/CateringRows.cs
index fefa433..98a4225 100644
--- a/tests/Aries.Bookings.Api.Tests/Support/CateringRows.cs
+++ b/tests/Aries.Bookings.Api.Tests/Support/CateringRows.cs
@@ -26,6 +26,26 @@ public static class CateringRows
         await command.ExecuteNonQueryAsync(ct);
     }
 
+    /// <summary>An active order on <paramref name="bookingId"/> (data-model C6), for a booking the test inserted by SQL.</summary>
+    public static async Task InsertActiveOrderAsync(
+        ApiFactory factory, Guid id, Guid bookingId, Guid itemId, int headcount, DateTimeOffset createdAt, CancellationToken ct)
+    {
+        await factory.AssertTableExistsAsync("catering_orders", ct);
+        await using var connection = await factory.OpenDatabaseAsync(ct);
+        await using var command = new NpgsqlCommand(
+            """
+            INSERT INTO catering_orders (id, booking_id, catering_item_id, headcount, notes, status, created_at, cancelled_at)
+            VALUES (@id, @booking, @item, @headcount, NULL, 'Active', @created, NULL)
+            """,
+            connection);
+        command.Parameters.AddWithValue("id", id);
+        command.Parameters.AddWithValue("booking", bookingId);
+        command.Parameters.AddWithValue("item", itemId);
+        command.Parameters.AddWithValue("headcount", headcount);
+        command.Parameters.AddWithValue("created", createdAt);
+        await command.ExecuteNonQueryAsync(ct);
+    }
+
     public static async Task<IReadOnlyList<CateringOrderRow>> OrdersForBookingAsync(ApiFactory factory, Guid bookingId, CancellationToken ct)
     {
         await factory.AssertTableExistsAsync("catering_orders", ct);
diff --git a/tests/Aries.Bookings.Domain.Tests/Bookings/BookingCheckInTests.cs b/tests/Aries.Bookings.Domain.Tests/Bookings/BookingCheckInTests.cs
new file mode 100644
index 0000000..a0fcc0b
--- /dev/null
+++ b/tests/Aries.Bookings.Domain.Tests/Bookings/BookingCheckInTests.cs
@@ -0,0 +1,207 @@
+using Aries.Bookings.Domain.Bookings;
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Domain.Tests.Builders;
+
+namespace Aries.Bookings.Domain.Tests.Bookings;
+
+/// <summary>
+/// BOOK-7's check-in (api-contract C8.6.1): open from 15 minutes before the start to 15 minutes after it, both
+/// inclusive, for a <c>Confirmed</c> booking (not a block) on a room. A second check-in is the conflict kind (C5.2);
+/// every other refusal is a business rule. The booking starts Wed 25/11/2026 10:00 (GMT, so UTC = London).
+/// </summary>
+public sealed class BookingCheckInTests
+{
+    private static readonly DateTimeOffset Start = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
+    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000a71");
+
+    private static Resource Room() => new ResourceBuilder().Build();
+
+    private static Booking Confirmed() => new BookingBuilder().Build();
+
+    private static RuleViolation SingleBook7(Result<Booking> result, ViolationKind kind)
+    {
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal("BOOK-7", violation.RuleId);
+        Assert.Equal(kind, violation.Kind);
+        Assert.False(string.IsNullOrWhiteSpace(violation.Message), "Every violation says what went wrong and how to fix it.");
+        return violation;
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_exactly_15_minutes_before_the_start_is_allowed_and_records_the_instant()
+    {
+        var at = Start.AddMinutes(-15);
+
+        var checkedIn = Confirmed().CheckIn(Room(), at);
+
+        Assert.True(checkedIn.IsSuccess);
+        Assert.Equal(at, checkedIn.Value.CheckedInAt);
+        Assert.Equal(BookingStatus.Confirmed, checkedIn.Value.Status);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_14_minutes_before_the_start_is_allowed()
+    {
+        var at = Start.AddMinutes(-14);
+
+        var checkedIn = Confirmed().CheckIn(Room(), at);
+
+        Assert.True(checkedIn.IsSuccess);
+        Assert.Equal(at, checkedIn.Value.CheckedInAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_16_minutes_before_the_start_is_too_early_a_BOOK_7_business_rule()
+    {
+        var checkedIn = Confirmed().CheckIn(Room(), Start.AddMinutes(-16));
+
+        SingleBook7(checkedIn, ViolationKind.BusinessRule);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_exactly_15_minutes_after_the_start_is_allowed_and_records_the_instant()
+    {
+        var at = Start.AddMinutes(15);
+
+        var checkedIn = Confirmed().CheckIn(Room(), at);
+
+        Assert.True(checkedIn.IsSuccess);
+        Assert.Equal(at, checkedIn.Value.CheckedInAt);
+        Assert.Equal(BookingStatus.Confirmed, checkedIn.Value.Status);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_14_minutes_after_the_start_is_allowed()
+    {
+        var at = Start.AddMinutes(14);
+
+        var checkedIn = Confirmed().CheckIn(Room(), at);
+
+        Assert.True(checkedIn.IsSuccess);
+        Assert.Equal(at, checkedIn.Value.CheckedInAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_16_minutes_after_the_start_is_too_late_a_BOOK_7_business_rule()
+    {
+        var checkedIn = Confirmed().CheckIn(Room(), Start.AddMinutes(16));
+
+        SingleBook7(checkedIn, ViolationKind.BusinessRule);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Too_early_and_too_late_say_different_things()
+    {
+        var early = SingleBook7(Confirmed().CheckIn(Room(), Start.AddMinutes(-16)), ViolationKind.BusinessRule);
+        var late = SingleBook7(Confirmed().CheckIn(Room(), Start.AddMinutes(16)), ViolationKind.BusinessRule);
+
+        Assert.NotEqual(early.Message, late.Message);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_a_car_booking_is_a_BOOK_7_business_rule()
+    {
+        var car = new ResourceBuilder().WithId(BookingBuilder.DefaultResourceId).AsCar("TE26 CHK").Build();
+
+        var checkedIn = Confirmed().CheckIn(car, Start);
+
+        SingleBook7(checkedIn, ViolationKind.BusinessRule);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "RES-5")]
+    public void Checking_in_a_block_is_a_BOOK_7_business_rule()
+    {
+        var block = new BookingBuilder().AsBlock(AdminId, "Refit: new blinds").Build();
+
+        var checkedIn = block.CheckIn(Room(), Start);
+
+        SingleBook7(checkedIn, ViolationKind.BusinessRule);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_a_pending_booking_is_a_BOOK_7_business_rule()
+    {
+        var pending = new BookingBuilder().WithStatus(BookingStatus.Pending).Build();
+
+        var checkedIn = pending.CheckIn(Room(), Start);
+
+        SingleBook7(checkedIn, ViolationKind.BusinessRule);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_a_cancelled_booking_is_a_BOOK_7_business_rule()
+    {
+        var cancelled = new BookingBuilder().Cancelled(BookingBuilder.OwnerId, Start.AddHours(-3), "Plans changed").Build();
+
+        var checkedIn = cancelled.CheckIn(Room(), Start);
+
+        SingleBook7(checkedIn, ViolationKind.BusinessRule);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_a_released_booking_is_a_BOOK_7_business_rule()
+    {
+        var released = new BookingBuilder().WithStatus(BookingStatus.Released).Build();
+
+        var checkedIn = released.CheckIn(Room(), Start.AddMinutes(15));
+
+        SingleBook7(checkedIn, ViolationKind.BusinessRule);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_second_check_in_is_a_BOOK_7_conflict_and_keeps_the_first_instant()
+    {
+        var first = Start.AddMinutes(-10);
+        var checkedIn = new BookingBuilder().CheckedIn(first).Build();
+
+        var again = checkedIn.CheckIn(Room(), Start);
+
+        SingleBook7(again, ViolationKind.Conflict);
+        Assert.Equal(first, checkedIn.CheckedInAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_second_check_in_after_the_window_closed_is_still_the_conflict()
+    {
+        var checkedIn = new BookingBuilder().CheckedIn(Start.AddMinutes(-10)).Build();
+
+        var again = checkedIn.CheckIn(Room(), Start.AddMinutes(30));
+
+        SingleBook7(again, ViolationKind.Conflict);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Checking_in_keeps_the_booking_itself_and_its_slot()
+    {
+        var booking = Confirmed();
+
+        var checkedIn = booking.CheckIn(Room(), Start);
+
+        Assert.True(checkedIn.IsSuccess);
+        Assert.Equal(booking.Id, checkedIn.Value.Id);
+        Assert.Equal(Start, checkedIn.Value.Start);
+        Assert.Equal(booking.End, checkedIn.Value.End);
+        Assert.Equal(booking.OccupiedUntil, checkedIn.Value.OccupiedUntil);
+        Assert.Equal(BookingBuilder.OwnerId, checkedIn.Value.ForUserId);
+        Assert.Equal("Design review", checkedIn.Value.Title);
+        Assert.True(checkedIn.Value.IsActive);
+    }
+}
diff --git a/tests/Aries.Bookings.Domain.Tests/Bookings/BookingReleaseTests.cs b/tests/Aries.Bookings.Domain.Tests/Bookings/BookingReleaseTests.cs
new file mode 100644
index 0000000..ded09b9
--- /dev/null
+++ b/tests/Aries.Bookings.Domain.Tests/Bookings/BookingReleaseTests.cs
@@ -0,0 +1,185 @@
+using Aries.Bookings.Domain.Bookings;
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Domain.Tests.Builders;
+
+namespace Aries.Bookings.Domain.Tests.Bookings;
+
+/// <summary>
+/// BOOK-7's auto-release (api-contract C8.6.1.3, amended 2026-11-21): a <c>Confirmed</c> room booking not checked in is
+/// due only while it is still running, start + 15 minutes &lt; now &lt; end, strictly on both sides. It then becomes
+/// <c>Released</c> and frees its slot (data-model C2). At exactly start + 15 minutes it is not yet due (a check-in then
+/// still wins); at its end instant and after, it is history and is never released. A checked-in booking, a car booking,
+/// a block and any booking that is not <c>Confirmed</c> are never released. The booking runs Wed 25/11/2026 10:00–11:00
+/// (GMT).
+/// </summary>
+public sealed class BookingReleaseTests
+{
+    private static readonly DateTimeOffset Start = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
+    private static readonly DateTimeOffset End = new(2026, 11, 25, 11, 0, 0, TimeSpan.Zero);
+    private static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000a72");
+
+    /// <summary>The first whole minute the booking is due: one minute past start + 15.</summary>
+    private static readonly DateTimeOffset Due = Start.AddMinutes(16);
+
+    private static Resource Room() => new ResourceBuilder().Build();
+
+    private static void AssertRefused(Result<Booking> result)
+    {
+        Assert.False(result.IsSuccess);
+        Assert.Equal("BOOK-7", Assert.Single(result.Violations).RuleId);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Exactly_15_minutes_after_the_start_the_booking_is_not_due_yet_and_a_check_in_then_still_wins()
+    {
+        var booking = new BookingBuilder().Build();
+        Assert.Equal(End, booking.End);
+
+        AssertRefused(booking.Release(Room(), Start.AddMinutes(15)));
+
+        var checkedIn = booking.CheckIn(Room(), Start.AddMinutes(15));
+        Assert.True(checkedIn.IsSuccess);
+        Assert.Equal(Start.AddMinutes(15), checkedIn.Value.CheckedInAt);
+        AssertRefused(checkedIn.Value.Release(Room(), Due));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Fourteen_minutes_after_the_start_the_booking_is_not_released_yet()
+    {
+        var released = new BookingBuilder().Build().Release(Room(), Start.AddMinutes(14));
+
+        AssertRefused(released);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Sixteen_minutes_after_the_start_the_booking_is_released()
+    {
+        var released = new BookingBuilder().Build().Release(Room(), Due);
+
+        Assert.True(released.IsSuccess);
+        Assert.Equal(BookingStatus.Released, released.Value.Status);
+        Assert.False(released.Value.IsActive);
+        Assert.Null(released.Value.CheckedInAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_minute_before_its_end_the_booking_is_still_running_and_is_released()
+    {
+        var released = new BookingBuilder().Build().Release(Room(), End.AddMinutes(-1));
+
+        Assert.True(released.IsSuccess);
+        Assert.Equal(BookingStatus.Released, released.Value.Status);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void At_its_end_instant_the_booking_is_not_due()
+    {
+        var booking = new BookingBuilder().Build();
+        Assert.Equal(End, booking.End);
+
+        AssertRefused(booking.Release(Room(), End));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_booking_that_has_ended_without_a_check_in_is_history_and_is_never_released()
+    {
+        var booking = new BookingBuilder().Build();
+
+        AssertRefused(booking.Release(Room(), Start.AddHours(3)));
+        Assert.Equal(BookingStatus.Confirmed, booking.Status);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void Releasing_keeps_the_booking_itself_in_history()
+    {
+        var booking = new BookingBuilder().WithAttendees(5).Build();
+
+        var released = booking.Release(Room(), Due);
+
+        Assert.True(released.IsSuccess);
+        Assert.Equal(booking.Id, released.Value.Id);
+        Assert.Equal(Start, released.Value.Start);
+        Assert.Equal(booking.End, released.Value.End);
+        Assert.Equal(5, released.Value.Attendees);
+        Assert.Equal(BookingBuilder.OwnerId, released.Value.ForUserId);
+        Assert.Null(released.Value.CancelledByUserId);
+        Assert.Null(released.Value.CancellationReason);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-1")]
+    public void A_released_booking_frees_its_slot()
+    {
+        var released = new BookingBuilder().Build().Release(Room(), Due);
+        Assert.True(released.IsSuccess);
+        var rest = new BookingBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000a73"))
+            .From(Start.AddMinutes(15), Start.AddHours(1)).Build();
+
+        Assert.Null(rest.FindClash([released.Value]));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_checked_in_booking_is_never_released()
+    {
+        var checkedIn = new BookingBuilder().CheckedIn(Start.AddMinutes(-5)).Build();
+
+        AssertRefused(checkedIn.Release(Room(), Due));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_car_booking_is_never_released()
+    {
+        var car = new ResourceBuilder().WithId(BookingBuilder.DefaultResourceId).AsCar("TE26 REL").Build();
+
+        AssertRefused(new BookingBuilder().Build().Release(car, Due));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "RES-5")]
+    public void A_block_is_never_released()
+    {
+        var block = new BookingBuilder().AsBlock(AdminId, "Refit: new blinds").Build();
+
+        AssertRefused(block.Release(Room(), Due));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_pending_booking_is_not_released()
+    {
+        var pending = new BookingBuilder().WithStatus(BookingStatus.Pending).Build();
+
+        AssertRefused(pending.Release(Room(), Due));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_cancelled_booking_is_not_released()
+    {
+        var cancelled = new BookingBuilder().Cancelled(BookingBuilder.OwnerId, Start.AddHours(-3), "Plans changed").Build();
+
+        AssertRefused(cancelled.Release(Room(), Due));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public void A_booking_released_once_is_never_released_again()
+    {
+        var once = new BookingBuilder().Build().Release(Room(), Due);
+        Assert.True(once.IsSuccess);
+
+        AssertRefused(once.Value.Release(Room(), Due.AddMinutes(1)));
+    }
+}
diff --git a/tests/Aries.Bookings.Domain.Tests/Builders/BookingBuilder.cs b/tests/Aries.Bookings.Domain.Tests/Builders/BookingBuilder.cs
index 04ec02f..91f9cfa 100644
--- a/tests/Aries.Bookings.Domain.Tests/Builders/BookingBuilder.cs
+++ b/tests/Aries.Bookings.Domain.Tests/Builders/BookingBuilder.cs
@@ -28,6 +28,7 @@ public sealed class BookingBuilder
     private DateTimeOffset? cancelledAt;
     private Guid? cancelledByUserId;
     private string? cancellationReason;
+    private DateTimeOffset? checkedInAt;
 
     public BookingBuilder WithId(Guid value)
     {
@@ -89,6 +90,13 @@ public sealed class BookingBuilder
         return this;
     }
 
+    /// <summary>BOOK-7: checked in at <paramref name="at"/> (api-contract C8.6.1).</summary>
+    public BookingBuilder CheckedIn(DateTimeOffset at)
+    {
+        checkedInAt = at;
+        return this;
+    }
+
     /// <summary>A block (RES-5): for nobody, no attendees or title, a reason, made by <paramref name="adminId"/>.</summary>
     public BookingBuilder AsBlock(Guid adminId, string why)
     {
@@ -123,5 +131,5 @@ public sealed class BookingBuilder
         cancellationReason,
         decidedAt: null,
         decidedByUserId: null,
-        checkedInAt: null);
+        checkedInAt);
 }
diff --git a/tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceCheckInTests.cs b/tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceCheckInTests.cs
new file mode 100644
index 0000000..bef646c
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceCheckInTests.cs
@@ -0,0 +1,213 @@
+using Aries.Bookings.Domain.Audit;
+using Aries.Bookings.Domain.Bookings;
+using Aries.Bookings.Domain.Common;
+using Aries.Bookings.Services.Tests.Builders;
+using Aries.Bookings.Services.Tests.Support;
+using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
+
+namespace Aries.Bookings.Services.Tests.Bookings;
+
+/// <summary>
+/// <c>POST /api/bookings/{id}/check-in</c>'s use case (BOOK-7, api-contract C8.6.1): only the owner, the booking's for
+/// user or its booker, may check in; anyone else, an admin included, is <c>Forbidden</c> with BOOK-4. A check-in sets
+/// <c>CheckedInAt</c> to now and writes one <c>booking.checked_in</c> entry on the actor's channel in the same save
+/// (AUDIT-1). The clock is Tue 24/11/2026 09:00; the booking starts at 09:15, so its window is open.
+/// </summary>
+public sealed class BookingServiceCheckInTests
+{
+    private static readonly DateTimeOffset QuarterPast = TestClock.Now.AddMinutes(15);
+
+    private static CancellationToken Ct => TestContext.Current.CancellationToken;
+
+    private static Booking Soon(Guid forUserId) => new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId)
+        .From(QuarterPast, QuarterPast.AddHours(1)).For(forUserId).Build();
+
+    private static void AssertForbiddenBook4(Result<BookingView> result)
+    {
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal("BOOK-4", violation.RuleId);
+        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task The_for_user_checks_in_inside_the_window_and_the_instant_is_saved()
+    {
+        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));
+
+        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(TestClock.Now, result.Value.Booking.CheckedInAt);
+        var stored = Assert.Single(harness.Bookings.Committed);
+        Assert.Equal(TestClock.Now, stored.CheckedInAt);
+        Assert.Equal(BookingStatus.Confirmed, stored.Status);
+        Assert.Equal(QuarterPast, stored.Start);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-10")]
+    public async Task The_admin_who_booked_it_for_a_member_is_its_booker_and_may_check_in()
+    {
+        var onBehalf = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(QuarterPast, QuarterPast.AddHours(1))
+            .For(BookingPeople.MemberId).MadeBy(ServiceHarness.AdminId).Build();
+        var harness = ServiceHarness.ForBookings(All(), onBehalf);
+
+        var result = await harness.BookingService().CheckInAsync(ServiceHarness.Admin, SecondBookingId, Ct);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(TestClock.Now, Assert.Single(harness.Bookings.Committed).CheckedInAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-4")]
+    public async Task Another_member_checking_in_is_forbidden_with_BOOK_4_and_nothing_is_written()
+    {
+        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));
+
+        var result = await harness.BookingService().CheckInAsync(BookingPeople.OtherMember, SecondBookingId, Ct);
+
+        AssertForbiddenBook4(result);
+        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
+        Assert.Empty(harness.AuditLog.Committed);
+        Assert.Equal(0, harness.UnitOfWork.SaveCount);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "BOOK-4")]
+    public async Task An_admin_who_is_neither_for_user_nor_booker_is_forbidden_with_BOOK_4()
+    {
+        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));
+
+        var result = await harness.BookingService().CheckInAsync(ServiceHarness.Admin, SecondBookingId, Ct);
+
+        AssertForbiddenBook4(result);
+        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
+        Assert.Empty(harness.AuditLog.Committed);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_an_unknown_booking_is_not_found()
+    {
+        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));
+
+        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, UnknownId, Ct);
+
+        Assert.False(result.IsSuccess);
+        Assert.Equal(ViolationKind.NotFound, Assert.Single(result.Violations).Kind);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "USER-3")]
+    public async Task A_deactivated_owner_checking_in_is_forbidden_with_USER_3()
+    {
+        var harness = ServiceHarness.ForBookings(All(), Soon(ServiceHarness.DeactivatedAdminId));
+
+        var result = await harness.BookingService().CheckInAsync(ServiceHarness.DeactivatedAdmin, SecondBookingId, Ct);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal("USER-3", violation.RuleId);
+        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
+        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "AUDIT-1")]
+    public async Task A_check_in_writes_one_booking_checked_in_entry_in_the_same_save()
+    {
+        var harness = ServiceHarness.ForBookings(All(), Soon(BookingPeople.MemberId));
+
+        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(1, harness.UnitOfWork.SaveCount);
+        Assert.Equal(0, harness.UnitOfWork.StagedCount);
+        var entry = Assert.Single(harness.AuditLog.Committed);
+        Assert.Equal("booking.checked_in", entry.Action);
+        Assert.Equal("Booking", entry.EntityType);
+        Assert.Equal(SecondBookingId, entry.EntityId);
+        Assert.Equal(LarchId, entry.ResourceId);
+        Assert.Equal(BookingPeople.MemberId, entry.ActorUserId);
+        Assert.Equal(Channel.Api, entry.Channel);
+        Assert.Equal(TestClock.Now, entry.OccurredAt);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "AUDIT-1")]
+    public async Task The_entry_carries_the_channel_the_owner_used()
+    {
+        var onBehalf = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(QuarterPast, QuarterPast.AddHours(1))
+            .For(BookingPeople.MemberId).MadeBy(ServiceHarness.AdminId).Build();
+        var harness = ServiceHarness.ForBookings(All(), onBehalf);
+
+        var result = await harness.BookingService().CheckInAsync(ServiceHarness.Admin, SecondBookingId, Ct);
+
+        Assert.True(result.IsSuccess);
+        var entry = Assert.Single(harness.AuditLog.Committed);
+        Assert.Equal(Channel.Ui, entry.Channel);
+        Assert.Equal(ServiceHarness.AdminId, entry.ActorUserId);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_second_check_in_is_a_BOOK_7_conflict_and_writes_nothing()
+    {
+        var first = TestClock.Now.AddMinutes(-5);
+        var checkedIn = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId).From(QuarterPast, QuarterPast.AddHours(1))
+            .For(BookingPeople.MemberId).CheckedIn(first).Build();
+        var harness = ServiceHarness.ForBookings(All(), checkedIn);
+
+        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal("BOOK-7", violation.RuleId);
+        Assert.Equal(ViolationKind.Conflict, violation.Kind);
+        Assert.Equal(first, Assert.Single(harness.Bookings.Committed).CheckedInAt);
+        Assert.Empty(harness.AuditLog.Committed);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_too_early_is_a_BOOK_7_business_rule_and_writes_nothing()
+    {
+        var later = new BookingBuilder().WithId(SecondBookingId).OnResource(LarchId)
+            .From(TestClock.Now.AddMinutes(30), TestClock.Now.AddMinutes(90)).For(BookingPeople.MemberId).Build();
+        var harness = ServiceHarness.ForBookings(All(), later);
+
+        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal("BOOK-7", violation.RuleId);
+        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
+        Assert.Null(Assert.Single(harness.Bookings.Committed).CheckedInAt);
+        Assert.Equal(0, harness.UnitOfWork.SaveCount);
+        Assert.Empty(harness.AuditLog.Committed);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task Checking_in_a_car_booking_is_a_BOOK_7_business_rule()
+    {
+        var car = new BookingBuilder().WithId(SecondBookingId).OnResource(CarId).From(QuarterPast, QuarterPast.AddHours(2))
+            .For(BookingPeople.MemberId).Build();
+        var harness = ServiceHarness.ForBookings(All(), car);
+
+        var result = await harness.BookingService().CheckInAsync(BookingPeople.Member, SecondBookingId, Ct);
+
+        Assert.False(result.IsSuccess);
+        var violation = Assert.Single(result.Violations);
+        Assert.Equal("BOOK-7", violation.RuleId);
+        Assert.Equal(ViolationKind.BusinessRule, violation.Kind);
+    }
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceReleaseTests.cs b/tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceReleaseTests.cs
new file mode 100644
index 0000000..6a68654
--- /dev/null
+++ b/tests/Aries.Bookings.Services.Tests/Bookings/BookingServiceReleaseTests.cs
@@ -0,0 +1,238 @@
+using Aries.Bookings.Domain.Audit;
+using Aries.Bookings.Domain.Bookings;
+using Aries.Bookings.Domain.Resources;
+using Aries.Bookings.Services.Tests.Builders;
+using Aries.Bookings.Services.Tests.Constraints;
+using Aries.Bookings.Services.Tests.Support;
+using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
+
+namespace Aries.Bookings.Services.Tests.Bookings;
+
+/// <summary>
+/// BOOK-7's auto-release, one run of the use case at the clock's now (api-contract C8.6.1.3, amended 2026-11-21): every
+/// <c>Confirmed</c> room booking not checked in that is still running (start + 15 minutes &lt; now &lt; end, strictly) is
+/// set to <c>Released</c>, its open catering cancelled with it, and one <c>booking.released</c> entry written for it on
+/// channel <c>System</c> with no actor (AUDIT-1). Not-yet-due, ended, checked-in, car, block, pending and cancelled rows
+/// stay as they are; a second run finds nothing and writes nothing. The clock is Tue 24/11/2026 09:00.
+/// </summary>
+public sealed class BookingServiceReleaseTests
+{
+    private static readonly Guid DueOnLarch = new("0193b2c0-0000-7000-8000-000000000c01");
+    private static readonly Guid DueOnRowan = new("0193b2c0-0000-7000-8000-000000000c02");
+    private static readonly Guid NotYetDue = new("0193b2c0-0000-7000-8000-000000000c03");
+    private static readonly Guid CheckedIn = new("0193b2c0-0000-7000-8000-000000000c04");
+    private static readonly Guid CarTrip = new("0193b2c0-0000-7000-8000-000000000c05");
+    private static readonly Guid Block = new("0193b2c0-0000-7000-8000-000000000c06");
+    private static readonly Guid Pending = new("0193b2c0-0000-7000-8000-000000000c07");
+    private static readonly Guid Cancelled = new("0193b2c0-0000-7000-8000-000000000c08");
+    private static readonly Guid EndedUnchecked = new("0193b2c0-0000-7000-8000-000000000c09");
+    private static readonly Guid OrderId = new("0193b2c0-0000-7000-8000-000000000c11");
+
+    private static readonly Guid HazelId = new("0193b2c0-0000-7000-8000-000000000c21");
+    private static readonly Guid HollyId = new("0193b2c0-0000-7000-8000-000000000c22");
+    private static readonly Guid JuniperId = new("0193b2c0-0000-7000-8000-000000000c23");
+
+    /// <summary>
+    /// The booking world's rooms and car, plus three rooms of this class's own so every row that would be due but for
+    /// what it is (checked in, a block, pending) is running at 09:00 on a room of its own.
+    /// </summary>
+    private static Resource[] Rooms() =>
+    [
+        .. All(),
+        new ResourceBuilder().WithId(HazelId).WithName("Hazel").WithSeats(6).Build(),
+        new ResourceBuilder().WithId(HollyId).WithName("Holly").WithSeats(6).Build(),
+        new ResourceBuilder().WithId(JuniperId).WithName("Juniper").WithSeats(6).Build(),
+    ];
+
+    private static CancellationToken Ct => TestContext.Current.CancellationToken;
+
+    private static DateTimeOffset Today(int hour, int minute = 0) => new(2026, 11, 24, hour, minute, 0, TimeSpan.Zero);
+
+    private static Booking Row(Guid id, Guid resourceId, DateTimeOffset start, DateTimeOffset end, Guid? forUserId = null) =>
+        new BookingBuilder().WithId(id).OnResource(resourceId).From(start, end).For(forUserId ?? BookingPeople.MemberId).Build();
+
+    /// <summary>
+    /// Due now, still running: Larch 08:30–10:00 (start + 15 = 08:45) and Rowan 08:15–09:30 (08:30). Not due: Birch
+    /// 09:00–10:00 (start + 15 = 09:15, not yet), Rowan 06:30–07:45 never checked in but ended, Hazel 08:30–09:45 checked
+    /// in at 08:25, the car 08:00–12:00, a block on Holly 08:00–12:00, a pending Juniper 08:15–09:45 and a Larch 08:30–09:30
+    /// cancelled at 05:00.
+    /// </summary>
+    private static Booking[] Morning() =>
+    [
+        Row(DueOnLarch, LarchId, Today(8, 30), Today(10)),
+        Row(DueOnRowan, RowanId, Today(8, 15), Today(9, 30), BookingPeople.OtherMemberId),
+        Row(NotYetDue, BirchId, Today(9), Today(10)),
+        Row(EndedUnchecked, RowanId, Today(6, 30), Today(7, 45)),
+        new BookingBuilder().WithId(CheckedIn).OnResource(HazelId).From(Today(8, 30), Today(9, 45)).For(BookingPeople.MemberId)
+            .CheckedIn(Today(8, 25)).Build(),
+        Row(CarTrip, CarId, Today(8), Today(12)),
+        new BookingBuilder().WithId(Block).OnResource(HollyId).From(Today(8), Today(12)).AsBlock(ServiceHarness.AdminId, "Deep clean").Build(),
+        new BookingBuilder().WithId(Pending).OnResource(JuniperId).From(Today(8, 15), Today(9, 45)).For(BookingPeople.MemberId)
+            .WithStatus(BookingStatus.Pending).Build(),
+        new BookingBuilder().WithId(Cancelled).OnResource(LarchId).From(Today(8, 30), Today(9, 30)).For(BookingPeople.MemberId)
+            .Cancelled(BookingPeople.MemberId, Today(5), "Plans changed").Build(),
+    ];
+
+    private static ServiceHarness Harness(params Booking[] bookings)
+    {
+        var harness = ServiceHarness.ForBookings(Rooms(), bookings);
+        harness.CateringItems.With(ConstraintWorld.Sandwiches());
+        return harness;
+    }
+
+    private static BookingStatus StatusOf(ServiceHarness harness, Guid id) => harness.Bookings.Committed.Single(booking => booking.Id == id).Status;
+
+    private static IReadOnlyList<AuditEntry> Releases(ServiceHarness harness) =>
+        [.. harness.AuditLog.Committed.Where(entry => entry.Action == "booking.released")];
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_run_releases_exactly_the_bookings_due_at_its_instant()
+    {
+        var harness = Harness(Morning());
+
+        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal([DueOnLarch, DueOnRowan], result.Value.Order());
+        Assert.Equal(BookingStatus.Released, StatusOf(harness, DueOnLarch));
+        Assert.Equal(BookingStatus.Released, StatusOf(harness, DueOnRowan));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_run_leaves_the_not_yet_due_ended_checked_in_car_block_pending_and_cancelled_rows_as_they_are()
+    {
+        var harness = Harness(Morning());
+
+        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(result.IsSuccess);
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, NotYetDue));
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, EndedUnchecked));
+        Assert.Null(harness.Bookings.Committed.Single(booking => booking.Id == EndedUnchecked).CheckedInAt);
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, CheckedIn));
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, CarTrip));
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, Block));
+        Assert.Equal(BookingStatus.Pending, StatusOf(harness, Pending));
+        Assert.Equal(BookingStatus.Cancelled, StatusOf(harness, Cancelled));
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "RES-4")]
+    public async Task A_released_booking_has_its_open_catering_order_cancelled_with_it()
+    {
+        var harness = Harness(Morning());
+        harness.CateringOrders.With(CateringOrder.Restore(
+            OrderId, DueOnLarch, ConstraintWorld.SandwichesId, 4, "No nuts", CateringOrderStatus.Active, TestClock.Now.AddDays(-2), null));
+
+        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(result.IsSuccess);
+        var order = Assert.Single(harness.CateringOrders.Committed);
+        Assert.Equal(CateringOrderStatus.Cancelled, order.Status);
+        Assert.Equal(TestClock.Now, order.CancelledAt);
+        Assert.Equal("No nuts", order.Notes);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "AUDIT-1")]
+    public async Task Each_release_writes_one_booking_released_entry_on_channel_System_with_no_actor()
+    {
+        var harness = Harness(Morning());
+
+        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(result.IsSuccess);
+        var entries = Releases(harness);
+        Assert.Equal([DueOnLarch, DueOnRowan], entries.Select(entry => entry.EntityId).Order());
+        Assert.All(entries, entry =>
+        {
+            Assert.Equal("Booking", entry.EntityType);
+            Assert.Null(entry.ActorUserId);
+            Assert.Null(entry.OnBehalfOfUserId);
+            Assert.Null(entry.AssistantMessageId);
+            Assert.Equal(Channel.System, entry.Channel);
+            Assert.Equal(TestClock.Now, entry.OccurredAt);
+        });
+        Assert.Equal(LarchId, entries.Single(entry => entry.EntityId == DueOnLarch).ResourceId);
+        Assert.Equal(RowanId, entries.Single(entry => entry.EntityId == DueOnRowan).ResourceId);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    [Trait("Rule", "AUDIT-1")]
+    public async Task Every_release_and_its_entry_are_committed_by_the_run()
+    {
+        var harness = Harness(Morning());
+
+        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(result.IsSuccess);
+        Assert.True(harness.UnitOfWork.SaveCount >= 1, "The run saved nothing.");
+        Assert.Equal(0, harness.UnitOfWork.StagedCount);
+        Assert.Equal(2, Releases(harness).Count);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_second_run_at_the_same_instant_releases_nothing_and_writes_nothing()
+    {
+        var harness = Harness(Morning());
+        var service = harness.ConstrainedBookingService();
+        var first = await service.ReleaseDueAsync(Actor.System, Ct);
+        Assert.True(first.IsSuccess);
+        var entriesAfterFirst = harness.AuditLog.Committed.Count;
+
+        var second = await service.ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(second.IsSuccess);
+        Assert.Empty(second.Value);
+        Assert.Equal(entriesAfterFirst, harness.AuditLog.Committed.Count);
+        Assert.Equal(0, harness.UnitOfWork.StagedCount);
+        Assert.Equal(2, Releases(harness).Count);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_run_at_exactly_start_plus_15_releases_nothing_and_a_run_one_minute_later_releases_only_that_booking()
+    {
+        var harness = Harness(Morning());
+        var service = harness.ConstrainedBookingService();
+        Assert.True((await service.ReleaseDueAsync(Actor.System, Ct)).IsSuccess);
+        harness.Clock.Advance(TimeSpan.FromMinutes(15));
+
+        var atTheEdge = await service.ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(atTheEdge.IsSuccess);
+        Assert.Empty(atTheEdge.Value);
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, NotYetDue));
+        harness.Clock.Advance(TimeSpan.FromMinutes(1));
+
+        var later = await service.ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(later.IsSuccess);
+        Assert.Equal([NotYetDue], later.Value);
+        Assert.Equal(BookingStatus.Released, StatusOf(harness, NotYetDue));
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, CheckedIn));
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, EndedUnchecked));
+        Assert.Equal(3, Releases(harness).Count);
+    }
+
+    [Fact]
+    [Trait("Rule", "BOOK-7")]
+    public async Task A_run_that_finds_nothing_due_writes_nothing()
+    {
+        var harness = Harness(Row(NotYetDue, BirchId, Today(9), Today(10)));
+
+        var result = await harness.ConstrainedBookingService().ReleaseDueAsync(Actor.System, Ct);
+
+        Assert.True(result.IsSuccess);
+        Assert.Empty(result.Value);
+        Assert.Empty(harness.AuditLog.Committed);
+        Assert.Equal(0, harness.UnitOfWork.StagedCount);
+        Assert.Equal(BookingStatus.Confirmed, StatusOf(harness, NotYetDue));
+    }
+}
diff --git a/tests/Aries.Bookings.Services.Tests/Builders/BookingBuilder.cs b/tests/Aries.Bookings.Services.Tests/Builders/BookingBuilder.cs
index 09190a5..64ee92d 100644
--- a/tests/Aries.Bookings.Services.Tests/Builders/BookingBuilder.cs
+++ b/tests/Aries.Bookings.Services.Tests/Builders/BookingBuilder.cs
@@ -25,6 +25,7 @@ public sealed class BookingBuilder
     private DateTimeOffset? cancelledAt;
     private Guid? cancelledByUserId;
     private string? cancellationReason;
+    private DateTimeOffset? checkedInAt;
 
     public BookingBuilder WithId(Guid value)
     {
@@ -79,6 +80,20 @@ public sealed class BookingBuilder
         return this;
     }
 
+    /// <summary>BOOK-10: made by <paramref name="userId"/> for the booking's for user (an admin booking on someone's behalf).</summary>
+    public BookingBuilder MadeBy(Guid userId)
+    {
+        madeByUserId = userId;
+        return this;
+    }
+
+    /// <summary>BOOK-7: checked in at <paramref name="at"/> (api-contract C8.6.1).</summary>
+    public BookingBuilder CheckedIn(DateTimeOffset at)
+    {
+        checkedInAt = at;
+        return this;
+    }
+
     /// <summary>A block (RES-5): for nobody, no attendees or title, a reason, made by <paramref name="adminId"/>.</summary>
     public BookingBuilder AsBlock(Guid adminId, string why)
     {
@@ -113,5 +128,5 @@ public sealed class BookingBuilder
         cancellationReason,
         decidedAt: null,
         decidedByUserId: null,
-        checkedInAt: null);
+        checkedInAt);
 }
diff --git a/tests/Aries.Bookings.Services.Tests/Fakes/FakeBookingRepository.cs b/tests/Aries.Bookings.Services.Tests/Fakes/FakeBookingRepository.cs
index 7461ca3..059f16b 100644
--- a/tests/Aries.Bookings.Services.Tests/Fakes/FakeBookingRepository.cs
+++ b/tests/Aries.Bookings.Services.Tests/Fakes/FakeBookingRepository.cs
@@ -104,6 +104,21 @@ public sealed class FakeBookingRepository(FakeUserRepository users, FakeResource
         ]);
     }
 
+    /// <summary>
+    /// BOOK-7's due bookings, as the database's query would answer (api-contract C8.6.1): kind <c>Booking</c>, status
+    /// <c>Confirmed</c>, on a room, not checked in, still running: start + 15 minutes &lt; <paramref name="now"/> &lt; end,
+    /// strictly on both sides (C8.6.1.3).
+    /// </summary>
+    public Task<IReadOnlyList<BookingView>> ListDueForReleaseAsync(DateTimeOffset now, CancellationToken ct) =>
+        Task.FromResult<IReadOnlyList<BookingView>>(
+        [
+            .. Visible()
+                .Where(booking => booking.Kind == BookingKind.Booking && booking.Status == BookingStatus.Confirmed && booking.CheckedInAt is null)
+                .Where(booking => ResourceOf(booking).TypeCode == Domain.Resources.ResourceTypeCodes.Room && booking.Start.AddMinutes(15) < now && now < booking.End)
+                .OrderBy(booking => booking.Start)
+                .Select(View),
+        ]);
+
     public void Add(Booking booking) => UnitOfWork.Stage(() => bookings.Add(booking));
 
     public void Update(Booking booking) =>
diff --git a/tests/Aries.Bookings.Web.UiCheck/journeys/check-in.spec.ts b/tests/Aries.Bookings.Web.UiCheck/journeys/check-in.spec.ts
new file mode 100644
index 0000000..7e82ed9
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/journeys/check-in.spec.ts
@@ -0,0 +1,108 @@
+import fs from 'node:fs';
+import { APIRequestContext, Page, expect, test } from '@playwright/test';
+import { SESSION_KEY, preparePage, signedInAs } from '../support/app';
+import { requestsTo } from '../support/bookings';
+import { resource } from '../support/fixture';
+
+// F8 journeys (BOOK-7, BOOK-8) against the real API and the seeded database, nothing intercepted. The app runs at the
+// design now, Mon 23/11/2026 10:00 London (Clock:FixedNow, so the release job never moves past it). F4/7: each journey
+// makes its own booking through the API, with a title of its own, and finds it by the id the API returned; neither
+// checks in, releases or changes a seeded row (the parity specs shoot Sam's 838 and Maya's 770).
+// - BOOK-7: Priya Shah (the demo admin) books Focus Pod 2 for herself at 10:00–10:30 today, inside the check-in window
+//   (from 15 min before the start to 15 min after, api-contract C8.6.1.1). She is its owner; Sam's seeded 838 (Focus
+//   Pod 1, 10:15), in her admin list too, is not hers. Booking as Priya keeps Sam's lists as F11/3 anchors them (838
+//   first in his Upcoming): no booking of Sam's starts on 23/11 before or with 838.
+// - BOOK-8: Sam (the demo member) books Hampstead, Fri 27/11/2026 11:00–12:00 (free in the seed; no other journey
+//   books it), and downloads its invite from the booking's page (api-contract C8.6.2).
+
+const focusPod2 = resource('focus-pod-2');
+const hampstead = resource('hampstead');
+/** Seed 838: Sam Okafor's Focus Pod 1, 10:15–11:15 today; never checked in by a test. */
+const SAMS_INTERVIEW_PREP = '00000000-0000-4000-8000-400000000838';
+const DESIGN_NOW = '2026-11-23T10:00:00Z';
+
+/** The bearer token the app stored for this page's session. */
+async function tokenOf(page: Page): Promise<string> {
+  const stored = await page.evaluate((key) => sessionStorage.getItem(key), SESSION_KEY);
+  const token = stored ? (JSON.parse(stored) as { accessToken?: string }).accessToken : undefined;
+  if (!token) throw new Error('no stored session to call the API with');
+  return token;
+}
+
+const bearer = (token: string) => ({ Authorization: `Bearer ${token}` });
+
+/** `POST /api/bookings` with the page's session; the id of the 201's booking. */
+async function book(request: APIRequestContext, token: string, body: Record<string, unknown>): Promise<string> {
+  const response = await request.post('/api/bookings', { headers: bearer(token), data: body });
+  expect(response.status(), `POST /api/bookings answered ${await response.text()}`).toBe(201);
+  return ((await response.json()) as { id: string }).id;
+}
+
+/** `GET path` with the page's session, as a check of what the server holds. */
+async function read(request: APIRequestContext, token: string, path: string): Promise<Record<string, unknown>> {
+  const response = await request.get(path, { headers: bearer(token) });
+  expect(response.status(), `GET ${path} answered ${await response.text()}`).toBe(200);
+  return (await response.json()) as Record<string, unknown>;
+}
+
+test('BOOK-7 · Priya books Focus Pod 2 23/11/2026 10:00–10:30 through the API, checks in from My bookings, and the API holds checkedInAt 2026-11-23T10:00:00Z', async ({ page, request }) => {
+  const seededCheckIns = requestsTo(page, 'POST', `/api/bookings/${SAMS_INTERVIEW_PREP}/check-in`);
+  await preparePage(page);
+  await signedInAs(page, 'Admin');
+  await page.goto('/find');
+  const token = await tokenOf(page);
+  const id = await book(request, token, {
+    resourceId: focusPod2.id, start: '2026-11-23T10:00:00Z', end: '2026-11-23T10:30:00Z', attendees: 1, title: 'Check-in journey',
+  });
+
+  await page.goto('/bookings');
+  const region = page.locator('[data-region="check-in"]');
+  const button = region.getByRole('button', { name: `Check in to ${focusPod2.name}`, exact: true });
+  await expect(button).toBeEnabled();
+  await expect(region.getByRole('button', { name: 'Check in to Focus Pod 1', exact: true }), 'Sam’s seeded 838 is not Priya’s').toHaveCount(0);
+
+  const checkedIn = page.waitForResponse((r) => r.request().method() === 'POST' && new URL(r.url()).pathname === `/api/bookings/${id}/check-in`);
+  await button.click();
+  const response = await checkedIn;
+  expect(response.status(), `POST /api/bookings/${id}/check-in answered ${await response.text()}`).toBe(200);
+  expect(((await response.json()) as { checkedInAt: unknown }).checkedInAt).toBe(DESIGN_NOW);
+
+  await expect(region).toContainText('Checked in');
+  await expect(button).toHaveCount(0);
+  const held = await read(request, token, `/api/bookings/${id}`);
+  expect(held['status']).toBe('Active');
+  expect(held['checkedInAt']).toBe(DESIGN_NOW);
+  expect(held['releasedAt']).toBeNull();
+
+  // A fresh load reads the check-in back from the API: it is still checked in, and offers no second check-in.
+  await page.reload();
+  await expect(page.locator(`[data-region="booking-list"] a[href="/bookings/${id}"]`)).toHaveCount(1);
+  await expect(page.getByRole('button', { name: `Check in to ${focusPod2.name}`, exact: true })).toHaveCount(0);
+  await expect(page.locator('main'), 'Checked in (case-sensitive: not the "Not checked in yet." line)').toContainText('Checked in');
+  expect(seededCheckIns.length, 'check-in POSTs for the seeded 838').toBe(0);
+});
+
+test('BOOK-8 · Sam books Hampstead 27/11/2026 11:00–12:00 through the API; the booking page’s invite link downloads aries-booking-<id>.ics holding UID:<id>@aries-bookings', async ({ page, request }) => {
+  await preparePage(page);
+  await signedInAs(page, 'Member');
+  await page.goto('/find');
+  const token = await tokenOf(page);
+  const id = await book(request, token, {
+    resourceId: hampstead.id, start: '2026-11-27T11:00:00Z', end: '2026-11-27T12:00:00Z', attendees: 3, title: 'Invite journey',
+  });
+
+  await page.goto(`/bookings/${id}`);
+  const link = page.locator('[data-region="calendar-invite"]').getByRole('link', { name: 'Download the calendar invite (.ics)', exact: true });
+  await expect(link).toHaveAttribute('href', `/api/bookings/${id}/calendar-invite`);
+  const downloaded = page.waitForEvent('download');
+  await link.click();
+  const download = await downloaded;
+
+  expect(download.suggestedFilename()).toBe(`aries-booking-${id}.ics`);
+  const lines = fs.readFileSync(await download.path(), 'utf8').split('\r\n');
+  expect(lines[0]).toBe('BEGIN:VCALENDAR');
+  expect(lines).toContain(`UID:${id}@aries-bookings`);
+  expect(lines).toContain('DTSTART:20261127T110000Z');
+  expect(lines).toContain('DTEND:20261127T120000Z');
+  expect(lines).toContain('STATUS:CONFIRMED');
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/parity/booking.spec.ts b/tests/Aries.Bookings.Web.UiCheck/parity/booking.spec.ts
index 6d418bf..0fda0b9 100644
--- a/tests/Aries.Bookings.Web.UiCheck/parity/booking.spec.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/parity/booking.spec.ts
@@ -1,4 +1,5 @@
 import { Page, expect, test } from '@playwright/test';
+import { signedInAsSeedUser } from '../support/accounts';
 import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
 import {
   BEN_SUPPLIER, BOARD_MEETING, alreadyCancelledVariant, apiBookingOf, bodyOf, clashVariant, requestsTo, seedBooking, setSlot, thames,
@@ -16,9 +17,17 @@ import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite'
 //   (variant clash-409), so clash is the real API's 409, which writes nothing. Busy holds the PUT at this worker's
 //   sink (bug1); success answers it with the moved booking (13:00–14:00), so the shared database keeps 828 as seeded.
 // The cancellation is always answered (cancelled, already-cancelled) or held, never sent, for the same reason.
-// States left: violation (CON-1, CON-4, F5), pending (CON-9, F5), released (BOOK-7).
+// States left: violation (CON-1, CON-4, F5), pending (CON-9, F5).
+// F8 regions: calendar-invite (BOOK-8; signed in ready only), reached by F4's ready (820, as above), unchanged. The
+// released state (BOOK-7): Maya Chen (not a demo account; the seed's email sign-in) opens her own 770 (Thames, Fri
+// 20/11/2026 10:15–12:15, released by the seed at 10:30) from the real API. Nothing is routed.
 const SCREEN = 'booking';
 
+/** Seed 770: Thames, Fri 20/11/2026 10:15–12:15, Maya Chen's Sprint planning, released by the seed at 10:30. */
+const MAYAS_RELEASED = '00000000-0000-4000-8000-400000000770';
+const invite = (page: Page) => page.locator('[data-region="calendar-invite"]');
+const inviteLink = (page: Page) => invite(page).getByRole('link', { name: 'Download the calendar invite (.ics)', exact: true });
+
 const board = seedBooking(BOARD_MEETING);
 const ben = seedBooking(BEN_SUPPLIER);
 const boardAsApi = apiBookingOf(board);
@@ -125,6 +134,12 @@ const states: Record<string, Reach> = {
     await confirmCancel(page).click();
     await expect(detail(page).locator('.k-inline-alert__title')).toHaveText('Booking already cancelled');
   },
+
+  released: async (page) => {
+    await signedInAsSeedUser(page, 'maya-chen');
+    await page.goto(`/bookings/${MAYAS_RELEASED}`);
+    await expect(detail(page).locator('[data-comp^="booking-card"]')).toContainText('Released');
+  },
 };
 
 parityTests(SCREEN, states);
@@ -199,3 +214,69 @@ test('UX-2 · booking · a double click on the cancel confirm sends one POST …
   expect(posts.length, 'cancellation POSTs').toBe(1);
   expect(posts[0].headers()['idempotency-key']).toBeUndefined();
 });
+
+// BOOK-8: the ready state's invite link is api-contract C8.6.2's route for 820, as the signed link reads it, with
+// `download`. (The signed page's own href, /api/bookings/<id>/invite.ics, predates C8.6.2; the contract's route wins.)
+test('BOOK-8 · booking · 820’s link Download the calendar invite (.ics) goes to /api/bookings/820/calendar-invite and has download', async ({ page }) => {
+  await preparePage(page);
+  await states.ready(page);
+
+  await expect(invite(page)).toHaveAttribute('data-req', 'BOOK-8');
+  await expect(inviteLink(page)).toHaveAttribute('href', `/api/bookings/${board.id}/calendar-invite`);
+  await expect(inviteLink(page)).toHaveAttribute('download');
+});
+
+// David's ruling, 2026-11-22, "Data decides": the invite link shows on every loaded Booking page and never for a
+// cancelled or released one, nor while loading, after a failed read or when forbidden. Each state this spec already
+// reaches is reached again on a page of its own (pending and violation are not reached here; the Vitest covers them).
+const INVITE_SHOWN: Record<string, string> = { busy: ben.id, confirm: board.id, clash: ben.id, success: ben.id };
+const INVITE_HIDDEN = ['loading', 'error', 'forbidden', 'cancelled', 'already-cancelled', 'released'] as const;
+
+test('BOOK-8 · booking · data decides: the invite link shows in busy, confirm, clash and success, and not in loading, error, forbidden, cancelled, already-cancelled or released', async ({ context }) => {
+  test.setTimeout((Object.keys(INVITE_SHOWN).length + INVITE_HIDDEN.length) * 30_000);
+  for (const [state, id] of Object.entries(INVITE_SHOWN)) {
+    const page = await context.newPage();
+    try {
+      await preparePage(page);
+      await states[state](page);
+      await expect(inviteLink(page), `the invite link in ${state}`).toHaveAttribute('href', `/api/bookings/${id}/calendar-invite`);
+      await expect(inviteLink(page), `the invite link in ${state}`).toHaveAttribute('download');
+    } finally {
+      await page.close();
+    }
+  }
+  for (const state of INVITE_HIDDEN) {
+    const page = await context.newPage();
+    try {
+      await preparePage(page);
+      await states[state](page);
+      await expect(invite(page), `the calendar-invite region in ${state}`).toHaveCount(0);
+    } finally {
+      await page.close();
+    }
+  }
+});
+
+// BOOK-7 auto-release against the real API: 770 reads as api-contract C8.6.1.4 puts it (Cancelled, releasedAt the seed's
+// release instant, no cancellation fields), the card says so in the signed words, and the released page draws only
+// page-header, booking-detail and history-link (screen.json): nothing to change, cancel or download.
+test('BOOK-7 · booking · Maya’s 770 reads Released 10:30: not checked in. from releasedAt, with no change form, cancel or invite link', async ({ page }) => {
+  await preparePage(page);
+  const read = page.waitForResponse((r) => r.request().method() === 'GET' && new URL(r.url()).pathname === `/api/bookings/${MAYAS_RELEASED}`);
+  await states.released(page);
+  const response = await read;
+
+  expect(response.status(), `GET /api/bookings/${MAYAS_RELEASED}`).toBe(200);
+  const body = (await response.json()) as Record<string, unknown>;
+  expect(body['status']).toBe('Cancelled');
+  expect(body['releasedAt']).toBe('2026-11-20T10:30:00Z');
+  expect(body['cancelledAt']).toBeNull();
+  const card = detail(page).locator('[data-comp^="booking-card"]');
+  await expect(card).toHaveAttribute('data-comp', 'booking-card · pattern · released');
+  await expect(card).toContainText('Released 10:30: not checked in.');
+  await expect(card.locator('.k-status-tag')).toHaveText('Released');
+  await expect(changeForm(page)).toHaveCount(0);
+  await expect(cancel(page)).toHaveCount(0);
+  await expect(invite(page)).toHaveCount(0);
+  await expect(page.locator('[data-region="history-link"]')).toHaveCount(1);
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts b/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts
index b1e85a3..1f2371b 100644
--- a/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/parity/my-bookings.spec.ts
@@ -1,6 +1,7 @@
 import { Page, expect, test } from '@playwright/test';
+import { signedInAsSeedUser } from '../support/accounts';
 import { answer, api, hold, preparePage, problem, signedInAs } from '../support/app';
-import { apiBookingOf } from '../support/bookings';
+import { apiBookingOf, requestsTo } from '../support/bookings';
 import { seed, variant } from '../support/fixture';
 import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite';
 
@@ -8,8 +9,13 @@ import { Reach, accessibilityOfEveryState, parityTests } from '../support/suite'
 // his own bookings from the seeded app: four upcoming (from Mon 23/11/2026, soonest first) and 111 past, five a page,
 // newest first. States taken: ready, loading, error (a 500 the seeded app can't give), empty (variant
 // empty-bookings: a member with no bookings is not in the seed), cancelled (the past list's page 2, reached with
-// Next: Sam's Retrospective, 740, cancelled 17/11/2026 23:15, BOOK-4). Left to later nodes: busy and released
-// (check-in, BOOK-7), pending (CON-9, F5), overflow (Tom Hughes, not a demo account; API-4 paging, F6).
+// Next: Sam's Retrospective, 740, cancelled 17/11/2026 23:15, BOOK-4). Left to later nodes: pending (CON-9, F5),
+// overflow (Tom Hughes, not a demo account; API-4 paging, F6).
+// F8 region: check-in (BOOK-7; signed in ready, busy, released). Ready is F4's reach, unchanged: at the design now
+// (10:00) Sam's seeded 838 (Focus Pod 1, 10:15) is inside its window, so the region is drawn from the real API. Busy:
+// the same, with Check in to Focus Pod 1 pressed and the POST held at this worker's sink, so 838 is never checked in.
+// Released: Maya Chen (not a demo account; the seed's email sign-in) reads her own lists from the real API; her past
+// page 1 holds 770 (Thames, Fri 20/11/2026 10:15–12:15), which the seed released at 10:30. Nothing is routed.
 const SCREEN = 'my-bookings';
 const emptyPage = variant<{ page: unknown }>('empty-bookings').page;
 
@@ -21,6 +27,23 @@ async function openMine(page: Page) {
   await page.goto('/bookings');
 }
 
+// --- F8 (BOOK-7) ---------------------------------------------------------------------------------------------------
+
+/** Seed 838: Focus Pod 1, Mon 23/11/2026 10:15–11:15, Sam Okafor's Interview prep; never checked in by a test. */
+const SAMS_INTERVIEW_PREP = '00000000-0000-4000-8000-400000000838';
+/** Seed 770: Thames, Fri 20/11/2026 10:15–12:15, Maya Chen's Sprint planning, released by the seed at 10:30. */
+const MAYAS_RELEASED = '00000000-0000-4000-8000-400000000770';
+
+const checkInRegion = (page: Page) => page.locator('[data-region="check-in"]');
+const checkInOf = (id: string) => api('POST', `/api/bookings/${id}/check-in`);
+const cardOf = (page: Page, id: string) => cards(page).filter({ has: page.locator(`a[href="/bookings/${id}"]`) });
+
+/** Maya Chen's /bookings, through the seed's email sign-in. */
+async function openMayas(page: Page) {
+  await signedInAsSeedUser(page, 'maya-chen');
+  await page.goto('/bookings');
+}
+
 /** Sam's past list, page 2 (Next from page 1), as the real API sends it: his Retrospective, 740, is on it. */
 async function openPastPageTwo(page: Page) {
   await openMine(page);
@@ -113,6 +136,21 @@ const states: Record<string, Reach> = {
     expect(withoutCatering(seen), 'every field but items[].catering is the API’s own').toEqual(withoutCatering(api));
     expect(seen.items.map((item) => item['catering']), 'items[].catering is seed.json’s').toEqual(api.items.map((item) => seedCateringOf(item['id'])));
   },
+
+  busy: async (page) => {
+    await openMine(page);
+    await expect(cards(page)).toHaveCount(9);
+    const post = await hold(page, checkInOf(SAMS_INTERVIEW_PREP));
+    await checkInRegion(page).getByRole('button', { name: 'Check in to Focus Pod 1', exact: true }).click();
+    await post.sent;
+    await expect(checkInRegion(page).getByRole('button', { name: 'Checking in…', exact: true })).toBeDisabled();
+  },
+
+  released: async (page) => {
+    await openMayas(page);
+    await expect(cards(page)).toHaveCount(8);
+    await expect(checkInRegion(page)).toContainText('Released');
+  },
 };
 
 parityTests(SCREEN, states);
@@ -153,3 +191,82 @@ test('BOOK-4 · my-bookings · Sam’s cancelled Retrospective stays in the past
   await expect(cards(page).filter({ hasText: 'Retrospective' }))
     .toContainText('Cancelled 17/11/2026 23:15 by Sam Okafor: Meeting moved online');
 });
+
+// BOOK-7 on the seeded app (F8): at 10:00 Sam's 838 (10:15) is the one booking of his inside the check-in window (from
+// 15 min before the start to 15 min after it, api-contract C8.6.1.1). The region says so in the signed ready words. The
+// expectParity checks do not read these words (they are no message line, e2e C1.7), so this test does.
+test('BOOK-7 · my-bookings · at 10:00 Sam’s 838 is the one booking offered check-in: Check in to Focus Pod 1, with the signed check-in line', async ({ page }) => {
+  await preparePage(page);
+  await states.ready(page);
+
+  const region = checkInRegion(page);
+  await expect(region).toHaveAttribute('data-req', 'BOOK-7');
+  await expect(region.getByRole('button', { name: /^Check in to / })).toHaveCount(1);
+  await expect(region.getByRole('button', { name: 'Check in to Focus Pod 1', exact: true })).toBeEnabled();
+  await expect(region).toContainText(
+    'Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet. If you don’t check in within 15 min of the start, the booking is released.');
+});
+
+// David's ruling, 2026-11-22, "Data decides": the check-in region shows for every qualifying row in every state. The
+// cancelled state (F4's reach, unchanged: Sam's past page 2) still lists 838 in Upcoming, so it is offered check-in
+// there too. expectParity does not check the region in cancelled (screen.json does not list it there), so this does.
+test('BOOK-7 · my-bookings · data decides: on the cancelled state Sam’s 838 still offers Check in to Focus Pod 1, with the signed check-in line', async ({ page }) => {
+  await preparePage(page);
+  await states.cancelled(page);
+
+  const region = checkInRegion(page);
+  await expect(region).toHaveCount(1);
+  await expect(region).toHaveAttribute('data-req', 'BOOK-7');
+  await expect(region.getByRole('button', { name: /^Check in to / })).toHaveCount(1);
+  await expect(region.getByRole('button', { name: 'Check in to Focus Pod 1', exact: true })).toBeEnabled();
+  await expect(region).toContainText('Focus Pod 1 · Mon 23/11/2026 · 10:15–11:15. Not checked in yet.');
+});
+
+// UX-2 and BOOK-7: a double click sends one check-in, held at the sink so the seeded 838 is never checked in (bug1).
+// api-contract C8.6 gives the route no body and C11 does not list it, so no Idempotency-Key. No optimistic change: the
+// line still says Not checked in yet. while the POST is in flight.
+test('UX-2 · my-bookings · a double click on Check in to Focus Pod 1 sends one POST /api/bookings/838/check-in, with no body and no Idempotency-Key; the button is busy', async ({ page }) => {
+  const posts = requestsTo(page, 'POST', /^\/api\/bookings\/[^/]+\/check-in$/);
+  await preparePage(page);
+  await openMine(page);
+  await expect(cards(page)).toHaveCount(9);
+  const post = await hold(page, checkInOf(SAMS_INTERVIEW_PREP));
+  await checkInRegion(page).getByRole('button', { name: 'Check in to Focus Pod 1', exact: true }).dblclick();
+  await post.sent;
+
+  const busy = checkInRegion(page).getByRole('button', { name: 'Checking in…', exact: true });
+  await expect(busy).toBeDisabled();
+  await expect(busy).toHaveAttribute('aria-busy', 'true');
+  await expect(checkInRegion(page)).toContainText('Not checked in yet.');
+  expect(posts.map((r) => new URL(r.url()).pathname), 'check-in POSTs').toStrictEqual([`/api/bookings/${SAMS_INTERVIEW_PREP}/check-in`]);
+  expect(posts[0].postData(), 'the check-in POST body').toBeNull();
+  expect(posts[0].headers()['idempotency-key'], 'an Idempotency-Key header').toBeUndefined();
+});
+
+// BOOK-7 auto-release on the seeded app: the real API's past list for Maya holds 770 as api-contract C8.6.1.4 puts it
+// (status Cancelled, releasedAt the seed's release instant, no cancellation fields), and the screen tells it from a
+// cancellation by releasedAt alone: the card's "Released 10:30: not checked in." and the region's signed line.
+test('BOOK-7 · my-bookings · Maya’s 770, released at 10:30 by the seed, reads Released 10:30: not checked in. on its card and the signed released line in check-in', async ({ page }) => {
+  await preparePage(page);
+  const past = page.waitForResponse((r) => {
+    const url = new URL(r.url());
+    return r.request().method() === 'GET' && url.pathname === '/api/bookings' && url.searchParams.get('sort') === '-start';
+  });
+  await states.released(page);
+
+  const body = (await (await past).json()) as { items: Record<string, unknown>[] };
+  const sent = body.items.find((item) => item['id'] === MAYAS_RELEASED);
+  expect(sent, 'the past read holds 770').toBeDefined();
+  expect(sent?.['status']).toBe('Cancelled');
+  expect(sent?.['releasedAt']).toBe('2026-11-20T10:30:00Z');
+  expect(sent?.['cancelledAt']).toBeNull();
+  const card = cardOf(page, MAYAS_RELEASED);
+  await expect(card).toHaveCount(1);
+  await expect(card).toHaveAttribute('data-comp', 'booking-card · pattern · released');
+  await expect(card).toContainText('Released 10:30: not checked in.');
+  await expect(card.locator('.k-status-tag')).toHaveText('Released');
+  const region = checkInRegion(page);
+  await expect(region).toContainText('Thames · Fri 20/11/2026 · 10:15–12:15. Released 10:30: not checked in within 15 min of the start.');
+  await expect(region.locator('[data-comp^="status-tag"]')).toHaveText('Released');
+  await expect(region.getByRole('button', { name: /^Check in to / })).toHaveCount(0);
+});
diff --git a/tests/Aries.Bookings.Web.UiCheck/support/accounts.ts b/tests/Aries.Bookings.Web.UiCheck/support/accounts.ts
new file mode 100644
index 0000000..ba63ccd
--- /dev/null
+++ b/tests/Aries.Bookings.Web.UiCheck/support/accounts.ts
@@ -0,0 +1,55 @@
+import { Browser, Page } from '@playwright/test';
+import { SESSION_KEY, contextOptions, preparePage } from './app';
+import { user } from './fixture';
+
+// F8: a seed account that is not a demo account (Maya Chen, whose Thames booking 770 the seed released), signed in
+// through the real email form on /sign-in, once per worker per account; each page then starts with the session the app
+// itself stored under `aries.session`, as signedInAs does for the demo roles. Every seeded account shares the run's seed
+// password, which `npm run e2e` makes at random and passes as E2E_SEED_PASSWORD; no password is written here.
+
+const SIGN_IN_STEP_MS = 10_000;
+
+const sessions = new Map<string, string>();
+
+function seedPassword(): string {
+  const value = (globalThis as { process?: { env: Record<string, string | undefined> } }).process?.env['E2E_SEED_PASSWORD'];
+  if (!value) throw new Error('E2E_SEED_PASSWORD is not set: run the UI check through `npm run e2e`');
+  return value;
+}
+
+async function signInWithEmail(browser: Browser, email: string, name: string): Promise<string> {
+  const context = await browser.newContext(contextOptions);
+  try {
+    const page = await context.newPage();
+    await preparePage(page);
+    await page.goto('/sign-in', { timeout: SIGN_IN_STEP_MS });
+    const form = page.locator('[data-region="sign-in-form"]');
+    await form.getByLabel('Email').fill(email);
+    await form.getByLabel('Password').fill(seedPassword());
+    await form.getByRole('button', { name: 'Sign in with email' }).click();
+    try {
+      const handle = await page.waitForFunction((key) => sessionStorage.getItem(key), SESSION_KEY, { timeout: SIGN_IN_STEP_MS });
+      return (await handle.jsonValue()) as string;
+    } catch (e) {
+      const why = e instanceof Error ? e.message.split('\n')[0] : String(e);
+      throw new Error(`the email sign-in did not store a session for ${name} within ${SIGN_IN_STEP_MS / 1000} s at ${page.url()} (${why})`);
+    }
+  } finally {
+    await context.close().catch(() => undefined);
+  }
+}
+
+/** Starts `page` signed in as the seed user `key` (`maya-chen`), through the real email sign-in once per worker. */
+export async function signedInAsSeedUser(page: Page, key: string) {
+  let stored = sessions.get(key);
+  if (!stored) {
+    const browser = page.context().browser();
+    if (!browser) throw new Error('no browser to sign in with');
+    const account = user(key);
+    stored = await signInWithEmail(browser, account.email, account.name);
+    sessions.set(key, stored);
+  }
+  await page.addInitScript(([storageKey, value]) => {
+    if (sessionStorage.getItem(storageKey) === null) sessionStorage.setItem(storageKey, value);
+  }, [SESSION_KEY, stored] as const);
+}
diff --git a/tests/Aries.Bookings.Web.UiCheck/support/app.ts b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
index b220319..ab9d4fc 100644
--- a/tests/Aries.Bookings.Web.UiCheck/support/app.ts
+++ b/tests/Aries.Bookings.Web.UiCheck/support/app.ts
@@ -13,7 +13,8 @@ export const SESSION_KEY = 'aries.session';
 export const WIDTHS = [1440, 390] as const;
 export type Width = (typeof WIDTHS)[number];
 
-const contextOptions = {
+/** The browser every test runs (e2e C1); support/accounts.ts signs seed users in with it too. */
+export const contextOptions = {
   baseURL: process.env['BASE_URL'],
   locale: 'en-US',
   timezoneId: 'America/New_York',
diff --git a/tests/postman/README.md b/tests/postman/README.md
index c4a138f..0e97e21 100644
--- a/tests/postman/README.md
+++ b/tests/postman/README.md
@@ -25,7 +25,7 @@ A refused sign-in is never stored as a token. On a 429 the script waits for `Ret
 is refused too, the later requests go without a token until `Retry-After` has passed, instead of each signing in
 again. Demo sign-ins per run: `F2 skeleton` 2, `F3 users and resources` 2, `F4 bookings` 2,
 `F5 constraints and catering` 2, `F6 utilisation and activity` 2, `F7 assistant` 2,
-`F10 skeleton live` 2, the whole collection 4. No password or key is stored in these files.
+`F8 check-in and invite` 2, `F10 skeleton live` 2, the whole collection 4. No password or key is stored in these files.
 
 ## From the command line (QA)
 
@@ -84,6 +84,15 @@ malformed key (API-5), and the status's 401 without a token (USER-2). It confirm
 and can run again. The tools, confirm-before-write, the caps and the expiries are pinned by the API tests against a
 scripted model, not here.
 
+`F8 check-in and invite` runs as Admin or Member through `X-Sign-In-As`, one sign-in each, and writes nothing, so it can
+run again and in any order. It uses seeded rows only, by fixed seed ids: the Admin's check-in on seed booking 820 (Board
+Room, booked by Priya Shah for Jordan Lee, days after the seed's start) is 422 BOOK-7 too early, and still 422 BOOK-7 on
+older data where 820 has started and been released; the Member's is 403 BOOK-4; an unknown id is 404 (BOOK-7). It reads
+seed booking 770 as `Cancelled` with `releasedAt` and no cancellation fields. It downloads 820's calendar invite as the
+Admin (200 `text/calendar`, the `aries-booking-<id>.ics` attachment, CRLF lines, its `UID` and `SUMMARY`), meets the
+Member's 403 BOOK-4 and the 404s for the seeded Kew block and an unknown id (BOOK-8). The check-in window, the release
+job and every field of the invite are pinned by the API tests, which fix the clock.
+
 `F10 skeleton live` is for the `live` environment, by hand: `/health` answers `{"status":"ok"}` without the database
 (UptimeRobot pings it every 5 minutes, so Neon stays idle), the live link serves the web app with no OpenAI key in its
 scripts, and the demo picker signs in as Priya Shah (Admin) and as Sam Okafor (Member), each landing signed in and
diff --git a/tests/postman/aries-bookings.postman_collection.json b/tests/postman/aries-bookings.postman_collection.json
index e464537..9b75ea0 100644
--- a/tests/postman/aries-bookings.postman_collection.json
+++ b/tests/postman/aries-bookings.postman_collection.json
@@ -7281,6 +7281,354 @@
         }
       ]
     },
+    {
+      "name": "F8 check-in and invite",
+      "description": "BOOK-7 and BOOK-8, and BOOK-4 where F8 touches it. Seeded data only: it writes nothing, so it can run again and in any order. Each request runs as Admin or Member through a disabled X-Sign-In-As header; the collection script signs in once per role for the run. It needs the demo seed: booking 820 (Board Room, Board meeting, booked by Priya Shah for Jordan Lee, days after the seed's start), the Released booking 770 and the Kew block 818. Check-in on 820 is refused as too early (422 BOOK-7; on older data where 820 has started and been released it is 422 BOOK-7 too). The check-in window, the release job, the invite's every field and its escaping are left to the API tests, which pin the clock.",
+      "item": [
+        {
+          "name": "BOOK-7 · Admin checks in to seed booking 820, days before it starts → 422 BOOK-7",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 422', () => pm.response.to.have.status(422));",
+                  "pm.test('problem+json with a traceId', () => { pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'); pm.expect(pm.response.json().traceId).to.be.a('string'); });",
+                  "pm.test('ruleId BOOK-7', () => pm.expect(pm.response.json().ruleId).to.eql('BOOK-7'));",
+                  "pm.test('violations[] holds BOOK-7', () => pm.expect(pm.response.json().violations.map(v => v.ruleId)).to.eql(['BOOK-7']));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "POST",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-400000000820/check-in",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-400000000820",
+                "check-in"
+              ]
+            }
+          }
+        },
+        {
+          "name": "BOOK-7 · Member checks in to seed booking 820 (Jordan Lee's) → 403 BOOK-4",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 403', () => pm.response.to.have.status(403));",
+                  "pm.test('problem+json with a traceId', () => { pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'); pm.expect(pm.response.json().traceId).to.be.a('string'); });",
+                  "pm.test('ruleId BOOK-4', () => pm.expect(pm.response.json().ruleId).to.eql('BOOK-4'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "POST",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-400000000820/check-in",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-400000000820",
+                "check-in"
+              ]
+            }
+          }
+        },
+        {
+          "name": "BOOK-7 · Admin checks in to an unknown booking → 404",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 404', () => pm.response.to.have.status(404));",
+                  "pm.test('problem+json with a traceId', () => { pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'); pm.expect(pm.response.json().traceId).to.be.a('string'); });",
+                  "pm.test('a ruleId', () => pm.expect(pm.response.json().ruleId).to.be.a('string').and.not.empty);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "POST",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-4000000009f8/check-in",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-4000000009f8",
+                "check-in"
+              ]
+            }
+          }
+        },
+        {
+          "name": "BOOK-7 · Admin reads seed booking 770 → 200 Cancelled with releasedAt, no cancellation",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "const booking = pm.response.json();",
+                  "pm.test('status Cancelled, released, not checked in', () => { pm.expect(booking.status).to.eql('Cancelled'); pm.expect(booking.releasedAt).to.be.a('string'); pm.expect(booking.checkedInAt).to.eql(null); });",
+                  "pm.test('no cancellation fields', () => { pm.expect(booking.cancelledAt).to.eql(null); pm.expect(booking.cancelledBy).to.eql(null); pm.expect(booking.cancelReason).to.eql(null); });"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-400000000770",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-400000000770"
+              ]
+            }
+          }
+        },
+        {
+          "name": "BOOK-8 · Admin downloads seed booking 820's invite → 200 text/calendar",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 200', () => pm.response.to.have.status(200));",
+                  "pm.test('text/calendar', () => pm.expect(pm.response.headers.get('Content-Type')).to.include('text/calendar'));",
+                  "pm.test('an attachment named aries-booking-00000000-0000-4000-8000-400000000820.ics', () => { const d = pm.response.headers.get('Content-Disposition'); pm.expect(d).to.include('attachment'); pm.expect(d).to.include('aries-booking-00000000-0000-4000-8000-400000000820.ics'); });",
+                  "const body = pm.response.text();",
+                  "const lines = body.replace(/\\r\\n[ \\t]/g, '').split('\\r\\n');",
+                  "pm.test('one VCALENDAR with CRLF line endings', () => { pm.expect(lines[0]).to.eql('BEGIN:VCALENDAR'); pm.expect(body.replace(/\\r\\n/g, '')).to.not.include('\\n'); });",
+                  "pm.test('UID is the booking id at aries-bookings', () => pm.expect(lines).to.include('UID:00000000-0000-4000-8000-400000000820@aries-bookings'));",
+                  "pm.test('SUMMARY is the title then the room', () => pm.expect(lines).to.include('SUMMARY:Board meeting \\u00b7 Board Room'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-400000000820/calendar-invite",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-400000000820",
+                "calendar-invite"
+              ]
+            }
+          }
+        },
+        {
+          "name": "BOOK-8 · Member downloads seed booking 820's invite (Jordan Lee's) → 403 BOOK-4",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 403', () => pm.response.to.have.status(403));",
+                  "pm.test('problem+json with a traceId', () => { pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'); pm.expect(pm.response.json().traceId).to.be.a('string'); });",
+                  "pm.test('ruleId BOOK-4', () => pm.expect(pm.response.json().ruleId).to.eql('BOOK-4'));"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Member",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Member, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-400000000820/calendar-invite",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-400000000820",
+                "calendar-invite"
+              ]
+            }
+          }
+        },
+        {
+          "name": "BOOK-8 · Admin downloads the seeded Kew block's invite → 404",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 404', () => pm.response.to.have.status(404));",
+                  "pm.test('problem+json with a traceId', () => { pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'); pm.expect(pm.response.json().traceId).to.be.a('string'); });",
+                  "pm.test('a ruleId', () => pm.expect(pm.response.json().ruleId).to.be.a('string').and.not.empty);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-400000000818/calendar-invite",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-400000000818",
+                "calendar-invite"
+              ]
+            }
+          }
+        },
+        {
+          "name": "BOOK-8 · Admin downloads an unknown booking's invite → 404",
+          "event": [
+            {
+              "listen": "test",
+              "script": {
+                "type": "text/javascript",
+                "exec": [
+                  "pm.test('status 404', () => pm.response.to.have.status(404));",
+                  "pm.test('problem+json with a traceId', () => { pm.expect(pm.response.headers.get('Content-Type')).to.include('application/problem+json'); pm.expect(pm.response.json().traceId).to.be.a('string'); });",
+                  "pm.test('a ruleId', () => pm.expect(pm.response.json().ruleId).to.be.a('string').and.not.empty);"
+                ]
+              }
+            }
+          ],
+          "request": {
+            "auth": {
+              "type": "noauth"
+            },
+            "method": "GET",
+            "header": [
+              {
+                "key": "X-Sign-In-As",
+                "value": "Admin",
+                "disabled": true,
+                "description": "Never sent (disabled). The collection pre-request script reads it and signs this request in as Admin, whatever {{role}} is."
+              }
+            ],
+            "url": {
+              "raw": "{{baseUrl}}/api/bookings/00000000-0000-4000-8000-4000000009f8/calendar-invite",
+              "host": [
+                "{{baseUrl}}"
+              ],
+              "path": [
+                "api",
+                "bookings",
+                "00000000-0000-4000-8000-4000000009f8",
+                "calendar-invite"
+              ]
+            }
+          }
+        }
+      ]
+    },
     {
       "name": "F10 skeleton live",
       "description": "The live skeleton, by hand against live.postman_environment.json (QA never runs Postman against live, e2e C3). Two demo sign-ins per run, one each as Admin and Member; every later request reuses them. On a cold Render instance the first request can take a minute.",
diff --git a/tests/rule-counts.json b/tests/rule-counts.json
index 614e474..8f9c48c 100644
--- a/tests/rule-counts.json
+++ b/tests/rule-counts.json
@@ -7,22 +7,24 @@
   "AGENT-5": 16,
   "AGENT-6": 26,
   "AGENT-7": 16,
-  "API-1": 28,
+  "API-1": 32,
   "API-2": 11,
   "API-3": 48,
   "API-4": 15,
-  "API-5": 67,
-  "AUDIT-1": 101,
-  "AUDIT-2": 87,
+  "API-5": 68,
+  "AUDIT-1": 108,
+  "AUDIT-2": 88,
   "AUDIT-3": 9,
   "AUDIT-4": 7,
-  "BOOK-1": 108,
-  "BOOK-10": 20,
+  "BOOK-1": 110,
+  "BOOK-10": 22,
   "BOOK-2": 55,
   "BOOK-3": 18,
-  "BOOK-4": 77,
+  "BOOK-4": 83,
   "BOOK-5": 50,
-  "BOOK-6": 51,
+  "BOOK-6": 54,
+  "BOOK-7": 106,
+  "BOOK-8": 41,
   "BOOK-9": 37,
   "CON-1": 54,
   "CON-10": 43,
@@ -34,22 +36,22 @@
   "CON-6": 31,
   "CON-7": 25,
   "CON-8": 26,
-  "CON-9": 40,
+  "CON-9": 42,
   "DATA-1": 8,
-  "DATA-2": 20,
+  "DATA-2": 24,
   "RES-1": 68,
   "RES-2": 59,
   "RES-3": 50,
-  "RES-4": 66,
-  "RES-5": 66,
+  "RES-4": 68,
+  "RES-5": 71,
   "USER-1": 68,
-  "USER-2": 156,
-  "USER-3": 60,
+  "USER-2": 158,
+  "USER-3": 61,
   "UTIL-1": 70,
   "UTIL-2": 22,
   "UTIL-3": 27,
   "UTIL-4": 49,
-  "UX-1": 78,
-  "UX-2": 68,
+  "UX-1": 79,
+  "UX-2": 72,
   "UX-3": 37
 }
```
