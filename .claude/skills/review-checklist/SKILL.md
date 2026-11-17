---
name: review-checklist
description: The reviewer's node checklist - every rule has a success and a failure test, red before green from the Step trailers, no assertion weakened, stubs gone after green, status codes match the api-contract, and the slop list. Preloaded into reviewer.
user-invocable: false
---

# review-checklist

Walk every item, in order. Each is pass or a finding with `file:line`. Evidence is the packet's diff and
log, and the files at HEAD. Never a producer's JSON, a commit message's claim, or a gate summary.

## 1. Rules and tests

- [ ] For **every** node rule in the prompt: at least one **success** test and one **failure** test, each
  carrying `[Trait("Rule", "<ID>")]` or a `<ID> · ` title. Missing → `rules_missing` (and P1).
- [ ] Each acceptance criterion (Given/When/Then) has a test whose arrange, act and assert match it.
- [ ] Each test asserts the outcome the rule cares about (status **and** `ruleId`, the violation set, the
  read-back), not just "no exception". A test that would pass on a stub is P0.
- [ ] Boundaries: at, just inside and just outside each edge on the 15-minute grid; London time where
  the rule is office-local (BST and GMT).
- [ ] No random data, no real clock (`TestClock.Now`, `FakeTimeProvider`), builders valid by default,
  success tests assert a value they set.
- [ ] Every create or change test reads back with `GET` and compares.

## 2. TDD order (from the `Step:` trailers in the packet's log)

- [ ] A `Step: red` commit exists before any `Step: green` commit for this node.
- [ ] Red commits touch only tests, Postman, and throwing stubs in `src/`.
- [ ] Every test added at red still exists at HEAD with the same or a stronger assertion: compare the red
  commit's test diff with HEAD. A removed `Assert`, a loosened value, an added `Skip`/`.skip` is P0.
- [ ] `Step: refactor` commits change no test.
- [ ] Commits carry `Node:`, `Step:`, and `Rule:` on red and green.
- [ ] A FAIL-1 round's commits carry `Finding: <node>/<k>`, and the finding's criteria became tests.

## 3. Stubs

- [ ] The testers' `src/` changes at red are throwing stubs only: signatures and bodies of exactly
  `throw new NotImplementedException();` (shells on the web side render nothing or throw). Logic in a
  tester's stub is P1. (This is a review check; the write guard lets testers write stubs.)
- [ ] No `NotImplementedException` is left anywhere in `src/` at HEAD (grep). One left is P1.

## 4. API contract

- [ ] Each endpoint's status codes match `docs/contracts/api-contract.md` C2 and C4: 201 for creates with
  `Location`, 400 shape (no `ruleId`), 401/403 `USER-2`, 404, 409 with one violation, 422 with every
  violation in rule order.
- [ ] Problem bodies: `type`, `title`, `status`, `detail`, `instance`, `ruleId`, `traceId`; BOOK-9
  `alternatives[]` where C2.5 says.
- [ ] Evaluation order follows architecture C4: 422 rules collected before the BOOK-1 overlap check.
- [ ] Route names and JSON shapes match api-contract C1, C5, C8, C9. Instants are UTC with `Z`.
- [ ] Create routes carry `[Idempotent]` (API-5).

## 5. Architecture

- [ ] Layers as `architecture`: no Domain → outward reference, no port used from Api, `Actor` first,
  one `SaveChangesAsync` per use case, audit entry in the same save (AUDIT-1).
- [ ] No banned clock call; one `GetUtcNow()` per use case; instants offset 0.
- [ ] No new package or project reference in the diff (those come only through `requests[]`).
- [ ] Migrations: only new files; nothing under `Migrations/` that exists on `main` changed.

## 6. Web (UI nodes)

- [ ] Kit-only screens; screen CSS lays out only; no `styles`/`styleUrl` in kit components.
- [ ] No business logic in components; all numbers from the API.
- [ ] UX-1 dates through `london-time` only; UX-2 every write through `writeAction` with a busy control;
  UX-3 only the four cached keys.
- [ ] `data-region`, `data-req`, `data-comp` on the built DOM match the signed `screen.json`.
- [ ] No `innerHTML`, no `bypassSecurityTrust*`.

## 7. Code quality and slop (see `code-quality`)

- [ ] Dead code or commented-out code.
- [ ] Comments restating code.
- [ ] Speculative generality.
- [ ] **Invented requirements**: behaviour no rule row or criterion asks for.
- [ ] Catch-all handlers or swallowed errors.
- [ ] Duplicated blocks, magic numbers for rule limits, names that hide intent.
- [ ] N+1 queries, missing `AsNoTracking` on reads, missing `CancellationToken`.

## 8. Lessons

- [ ] Each "Lesson from earlier features" in the prompt that fits this node was applied. One ignored is a
  finding citing the lesson's finding ID.

## Severity

P0: a rule broken, or a test that proves nothing. P1: a contract item broken, a required test missing, a
stub left. P2: polish (never fails the node). Then write the verdict with `verdict-format`.
