# Aries bookings

Aries resource booking: a .NET 10 API and an Angular app for booking rooms, desks and cars, with an in-app booking
assistant. `requirements.md` is the single input; every rule has an ID (BOOK-1, UX-2, A11Y-1).

## Layout

- `src/` — `Aries.Bookings.Domain` → `Services` → `Persistence` → `Api`, and `Aries.Bookings.Web` (Angular).
- `tests/` — `Aries.Bookings.{Domain,Services,Api,Architecture}.Tests`, `Aries.Bookings.Web.UiCheck` (Playwright),
  `postman/`.
- `docs/specs/` decided specs · `docs/contracts/` their Contract sections, copied verbatim (what agents read) ·
  `docs/plans/` the DAG and plan · `docs/trace/` the trail · `docs/qa/` QA tables · `docs/design/` design work ·
  `docs/context/` session snapshots.

## Session ritual

- `/orient` first, every session.
- `/save-context` at each boundary the loop names (sign-off and merge, a finding, a stop for David, the time box).

## Commands David uses

- `/feature <node>`: run one DAG node through the loop.
- `/qa <node>`: the SIGN-1 QA run and table.
- `/plan-feature "<request>"`, `/plan-bug "<symptom>"`, `/plan-investigation "<question>"`.
- `/design research|catalogues|directions|kit|screens`: the F1 stages.
- `/harness-change <slug>`: a timed, approved harness change.

## Hard rules

- Claude never types, assumes or implies "sign off". Only David's words close a node.
- No force push, no `--no-verify`, no hook bypass. Always `git add <paths>`, never `git add -A` or `.`.
- Every push to GitHub is David's call.
- Agents never read `docs/specs/` or `requirements.md`. They read `docs/contracts/` and their dispatch prompt.
- Harness files (`.claude/`, `.githooks/`, this file) change only through `/harness-change`.
- A new package or project reference is a request in a receipt (`requests[]`). The orchestrator applies it only on
  David's yes.
- Nothing private ships: no local paths, no keys, no names of other projects. The pre-commit hook scans.
- The OpenAI key lives in `dotnet user-secrets` locally and as a Render secret. Never in the repo, bundle or logs.

## Build and test

```sh
dotnet build Aries.Bookings.sln -warnaserror
dotnet test --project tests/Aries.Bookings.Domain.Tests        # then Services.Tests, Architecture.Tests
dotnet test --project tests/Aries.Bookings.Api.Tests           # real Postgres; needs Docker
dotnet test --project tests/Aries.Bookings.Domain.Tests -- --filter-trait "Rule=CON-4"   # one rule
node scripts/test-ratchet.mjs artifacts/test-results
cd src/Aries.Bookings.Web && npm run lint && npm test && npm run build
cd tests/Aries.Bookings.Web.UiCheck && npm run e2e              # parity specs and journeys
dotnet run tools/trace/trace.cs -- plan-check                  # also: check-commits, matrix, time
node scripts/extract-contracts.mjs                             # after any spec change
node --test .claude/hooks/hooks.test.mjs                       # harness self-test
```
