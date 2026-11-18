# F3 finding 8 · evidence

Source: review (round 1). Blind review of packet `docs/trace/F3/packet-1.md` at HEAD 8bced90 (head_sha
8bced905a738fab6a91fbea28b6d16f39dbf5da6), after g1-g5 passed on 2c709d3 (gates.log 22:10-22:13).

## Verdicts

- `docs/trace/F3/verdicts/1-reviewer.json`: **FAIL**. P0 R1; P1 R2, R3, R4, R5; P2 R6-R14.
- `docs/trace/F3/verdicts/1-security.json`: PASS (P2 S1, S2 only; hardening).

## The failing findings, verbatim from 1-reviewer.json

### R1 · P0 · RES-2 · src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.ts:191

What: Save resource sends type in the PUT body. UpdateResourceRequest has no Type and the JSON options use UnmappedMemberHandling.Disallow, so every edit from the screen gets a 400.

Why: RES-2: admins edit resources. The signed admin-resource screen can't save an edit against the real API. The Vitest 'RES-1 · save puts the edited fields' (admin-resource.spec.ts:126) uses toMatchObject, so it passes on a body the API refuses. No UiCheck test saves an edit.

### R2 · P1 · USER-1 · src/Aries.Bookings.Services/UserService.cs:138

What: The duplicate-email 409 detail differs from the signed admin-users violation page ('maya.chen@example.com is already used by another user. Enter a different email.').

Why: Lesson F3/4 was not applied. The API sends 'A user with the email … already exists. Use a different email, or edit that user instead.' A detail a signed screen shows word for word must be pinned in api-contract and sent as is. The web shows the API detail verbatim (C7), so the live page differs from the signed page. Parity only passes because the email is a substring of both.

### R3 · P1 · RES-1 · src/Aries.Bookings.Services/ResourceService.cs:159

What: The duplicate-name 409 detail differs from the signed admin-resources violation page ('A resource called Thames already exists. Choose another name.').

Why: Lesson F3/4 was not applied. The API sends 'A Room named "Thames" already exists. Use a different name, or edit that Room instead.' The detail is not pinned in api-contract or sent word for word, so the violation state shown live won't match the signed page.

### R4 · P1 · RES-2 · src/Aries.Bookings.Web/src/app/core/api/resources.service.ts:104

What: futureBookings filters out cancelled bookings and recomputes totalCount in the browser. It sends from as a browser-clock ISO instant and turns any 404 into '0 future bookings affected'.

Why: web-architecture C4.3: the UI computes no numbers, the API does. api-contract C1.4: from is a YYYY-MM-DD office date. code-quality: a catchError that hides a problem is not allowed. The retire preview can tell an admin nothing is affected when the read failed.

### R5 · P1 · UX-1 · src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html:38

What: The retire impact list shows booking dates and times, but no 'UX-1 · ' Vitest or UiCheck test checks that they read dd/mm/yyyy and 24-hour under the en-US browser.

Why: The dispatch says UX-1 is touched and asks for web specs where F3 screens show it. The retire region's fixture fields hold names only, and the only UX-1 tests are the london-time unit tests, so the F3 screen's date display is unproven.

## P2 findings (do not fail the node; for the investigator only where they share a cause)

- R6 · USER-1 · src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.spec.ts:152: Web unit tests mock problem bodies with words the API never sends: RES-1 and RES-2 409s here, in problem.spec.ts and admin-resources.spec.ts, and USER-1 and USER-3 in admin-users.spec.ts.
- R7 · USER-1 · src/Aries.Bookings.Services/UserService.cs:12: A second public constructor passes null! for the audit log and unit of work, with TimeProvider.System, only so F2's tests compile. ResourceService.cs:16 does the same.
- R8 · AUDIT-1 · src/Aries.Bookings.Persistence/Repositories/UserRepository.cs:49: Add reads the clock again for created_at (ResourceRepository.cs:57 too), instead of using the use case's single now.
- R9 · A11Y-1 · tests/Aries.Bookings.Web.UiCheck/runner/runner.spec.ts:74: Harness plumbing tests (E2E_SHOTS filtering, the snapshot policy, the secure-origin switch, the session wait) carry 'A11Y-1 · ' and 'USER-2 · ' titles though they prove neither rule.
- R10 · USER-2 · src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html:70: On a 404 the screen renders a region 'message' with data-req USER-2. The signed admin-resource screen.json has no such region and no not-found state.
- R11 · USER-2 · src/Aries.Bookings.Api/Program.cs:32: In the E2e environment the sign-in rate limit is lifted to 1000 a minute. This environment-only behaviour is not among architecture C10's listed test-only settings.
- R12 · RES-2 · src/Aries.Bookings.Api/Contracts/ResourceRetirementResponse.cs:4: AffectedBookings is typed IReadOnlyList<object>, so the OpenAPI document gives it no Booking schema.
- R13 · RES-1 · src/Aries.Bookings.Services/ResourceService.cs:42: Create checks the unknown type (a 422) before the duplicate name (a 409).
- R14 · AUDIT-1 · src/Aries.Bookings.Persistence/Migrations/20261118165833_AuditEntries.cs:81: No test proves the append-only trigger refuses an UPDATE, DELETE or TRUNCATE on audit_entries.

## Not yet shown by the orchestrator

The reviewer's claims are not reproduced here. R1 names `admin-resource.ts:191` (the PUT body) against
UpdateResourceRequest and `UnmappedMemberHandling.Disallow`; R2 and R3 name the 409 details in `UserService.cs:138`
and `ResourceService.cs:159` against the signed violation pages; R4 names `resources.service.ts:104`. These look like
distinct causes; R6 may share R2/R3's. For the investigator to confirm, correct and split (at most three per event).
