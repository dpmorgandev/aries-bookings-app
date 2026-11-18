---
name: qa
description: SIGN-1's QA run for one node on its synced feature branch - the full suite, the app against its own Postgres, real API calls per rule, the Postman smoke, and the UI check for UI nodes - written as one table in docs/qa/<node>.md. Run by /feature after the sync step, or by David as /qa <node>.
argument-hint: "<node>"
---

# /qa <node>

Main session, inside `.claude/worktrees/<node>` on `feature/<node>`. Testing C11, e2e C1–C3, orchestration C5.
Claude runs QA and writes the results; only David's "sign off" closes the node. Claude never writes "signed off".

## Preconditions (refuse with the reason if any fails)

- `git branch --show-current` is `feature/<node>` and `git status --porcelain` is empty.
- `git merge-base --is-ancestor main HEAD` exits 0 (synced; else run /feature's SYNC step first).
- Docker is running (`docker info` exits 0); else it is an `environment` failure: say so and stop.

## Steps

1. **Slot and port.** Slot 0 for the `in_progress` node that comes first in DAG file order, slot 1 for the other.
   API port `5080 + slot`; Postgres port `5440 + slot`.
2. **Full suite on HEAD** (g1–g5, exactly as /feature's GATES step, every result appended to
   `docs/trace/<node>/gates.log`). A result is reused only when its logged HEAD equals the current HEAD. Any
   failure → stop QA; it goes to FAIL-1 (`source: gate`).
3. **Start the app** from this commit against a throwaway Postgres, demo seed on, real clock:
   - `docker run -d --rm --name aries-qa-<node> -e POSTGRES_PASSWORD=<a fresh random value> -p <pg port>:5432 postgres:17`,
     then wait until `docker exec aries-qa-<node> pg_isready -U postgres` exits 0.
   - In `src/Aries.Bookings.Web`: `npm run build`. Then `dotnet publish src/Aries.Bookings.Api -c Release -o
     artifacts/qa-app` and copy `src/Aries.Bookings.Web/dist/aries-bookings-web/browser/.` into
     `artifacts/qa-app/wwwroot/`.
   - From **inside `artifacts/qa-app`** (the content root must hold `wwwroot`, as the Dockerfile's `WORKDIR /app`
     does; from the repo root no SPA is served), run `dotnet Aries.Bookings.Api.dll` in the background with
     `ASPNETCORE_URLS=http://localhost:<port>`, `ConnectionStrings__Bookings` and `ConnectionStrings__Migrations`
     pointing at the container, `Seed__Enabled=true`, `Demo__PickerEnabled=true`, and fresh random
     `Auth__SigningKey` and `Seed__DemoPassword` values (never written to a file in the repo).
   - Ready when `curl -fsS http://localhost:<port>/health` answers 200 **and** `GET /` answers 200 `text/html`
     with `app-root` in the body. `/health` alone passes an API-only process: a failed `/` is a `fail:` row
     (start-up), never a workaround.
4. **Live API calls, one row per thing tried.** For every rule in the node's `rules` and `touches`, and every
   criterion of its fixed findings: sign in with the demo picker (`curl -s http://localhost:<port>/api/demo-accounts`,
   then `curl -s -X POST http://localhost:<port>/api/demo-sessions -H 'Content-Type: application/json' -d
   '{"userId":"<id>"}'` → `accessToken`), then make the real call with `curl -s -i`. Record the command, the status
   line and the `ruleId` or key fields. A test re-run is not a QA row. Every table also has one `SPA` row: the
   status and content type of `/`, `/index.html` and `/login`.
5. **Postman smoke** (not a gate): for every node folder so far, in node order,
   `npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:<port> --folder "<folder>"`.
   A failed request is a `warn: <one line>` row, never `fail`.
6. **UI check** (only when the node has `screens`). In `tests/Aries.Bookings.Web.UiCheck`: `npm ci`, then
   `E2E_SHOTS=<the node's screens, comma-separated> npm run e2e -- --update-snapshots=missing`. It builds and starts
   its own app and runs every parity spec, every axe test and every journey written so far; shots only the node's
   screens. New baselines are made here (the orchestrator writes snapshot files; harness G11). Copy each of the
   node's `parity/<screen>.spec.ts-snapshots/*-linux.png` at 1440 and 390 to `docs/qa/<node>/`. Then
   `node scripts/test-ratchet.mjs artifacts/test-results` again, now with `e2e.json`. A changed baseline is a
   `fail` row unless David typed `baseline: <screen>` in this node (`tests/ratchet.rulings.txt` has the line).
7. **Stop** the app process and `docker stop aries-qa-<node>`. Always, even after a failure.
8. **Write `docs/qa/<node>.md`:**

   ```markdown
   # QA · <node> · <title>
   Commit: HEAD <sha7> on main <sha7> · Run: <yyyy-mm-dd HH:mm> Europe/London · App: http://localhost:<port>
   Suite: build ✓ · domain <p>/<t> · services <p>/<t> · architecture <p>/<t> (rule coverage ✓) · integration <p>/<t> · web <p>/<t> · ratchet ✓
   E2E: parity <p>/<t> · journeys <p>/<t> · shots <n> (new <n>, changed <n>) · Postman <node>: <p>/<t>

   | Rule | What was tried | Result |
   |---|---|---|
   | BOOK-1 | 9 tests; booked Thames tomorrow 14:00–15:00 as Member, again as Admin → 201, then 409 naming 14:00–15:00 | pass |

   ## Live API calls
   <each curl command as run, its status line, the ruleId or key fields>
   ## E2E
   <the npm run e2e command, pass counts, each new or changed baseline at 1440 and 390 beside its signed mockup shot>
   ## Postman smoke
   <each newman command and its summary>
   ## Sign-off
   Waiting for David: type "sign off".
   ```

   Result is exactly `pass`, `fail: <one line>`, or (Postman rows only) `warn: <one line>`. Each row cites the test
   count for that rule, the request and status, or the screenshot path. At least one row per node rule.
9. **Route the result.**
   - Any `fail:` row → do not commit a `Step: qa` commit. Save the row as evidence and hand it to /feature's
     FAIL-1 with `source: qa` and `source_ref: "qa row <k>"`. A finding from QA always re-runs QA after its fix.
   - All rows `pass` or `warn` → one commit:
     `git add docs/qa/<node>.md docs/qa/<node>/ tests/rule-counts.json <new snapshot files>` then
     `git commit -m "qa(<node>): table" --trailer "Node: <node>" --trailer "Step: qa"`. Then /feature's SIGN-OFF step prints the
     SIGN-OFF block and waits. When David ran `/qa` directly, follow that same step.

## Never

- Run QA against `live`, or pass a row whose call was not really made.
- Show David a sign-off request while any row is `fail`.
- Type, infer or write "sign off" or "signed off".
