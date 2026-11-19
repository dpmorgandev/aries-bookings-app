# F10 finding 2 · evidence

source: verdict · `docs/trace/F10/verdicts/1-reviewer.json` (FAIL, round 1, head 5085ca6); security
`docs/trace/F10/verdicts/1-security.json` PASS (P2s only).

## R1 (P1), verbatim

- file: `tests/postman/aries-bookings.postman_collection.json:26`
- what: "The sign-in now picks a role from a disabled X-Sign-In-As header. It adds variables adminToken,
  memberToken, their ExpiresAt pairs and signInBlockedUntil, and request test scripts write them."
- why: "e2e C3 lists the variables as baseUrl, role, token and tokenExpiresAt, all set only by the collection script,
  and says a folder that needs the other role sets role in its own pre-request script. The context file in this diff
  lists the gap as an open spec fix to offer, but no spec or contract change was made. The contract and the
  collection disagree until David rules."

## Background from the red step

The api-tester's red receipt (prompt `docs/trace/F10/prompts/01-api-tester.md`, commit d3c1e41) said: "e2e C3 says
'A folder that needs the other role sets `role` in its own pre-request script'. That cannot work, because folder
scripts run after the collection script, and F3 had already moved away from it. The X-Sign-In-As pin is what the
collection does now. e2e C3 may want a line about it; that is a spec change, outside my scope."

It also traced the F3 QA 429s to two causes: a 429 stored an undefined token, so every later request signed in again;
and role-pinned requests signed in fresh each time. After the change, measured against a real local API: F2 2,
F3 2, F10 2 demo sign-ins, F2 45/45 and F3 87/87 assertions, no 429.

## P2s in the same verdict (not failing)

- R2 `.github/workflows/ci.yml:55`: the DAG acceptance line says the hashFiles file check "moves from the job-level
  if into a step"; no step-level check was added (e2e C4 asks for none; brief 02 left it to the builder).
- R3 `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs:145`: AssertStepsInOrder's message says
  "in deployment C8's order" for the e2e job, whose steps e2e C4 owns.
