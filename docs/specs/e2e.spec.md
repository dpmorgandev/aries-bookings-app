---
spec: e2e
status: decided
written: 2026-11-17
depends-on: [testing, screens, planning, architecture, assistant, design-system, harness, branching, deployment]
rules: [UX-1, UX-2, BOOK-1, BOOK-6, BOOK-9, RES-5, AUDIT-1, AUDIT-2, UTIL-1, UTIL-3, UTIL-4, AGENT-1, AGENT-3, AGENT-4, A11Y-1]
---

# e2e.spec.md

The end-to-end tests: Playwright parity specs and pixel baselines for every signed screen, about six journeys, the
A11Y-1 axe check, and the Postman collection for by-hand calls and QA's smoke run. Split from testing.spec, which
keeps the unit, services, API-integration, architecture and rule-coverage tests, the ratchet and the QA table.

## Dependencies

- **testing:** the TDD order (C3), the rule-coverage check (C8) and the ratchet (C10a) count this spec's tests; the
  QA table (C11) shows their results; CI's other steps (C12).
- ASSUMES (harness): the `web-tester` writes `tests/Aries.Bookings.Web.UiCheck/**` and the `api-tester` writes
  `tests/postman/**`; the snapshot files `tests/Aries.Bookings.Web.UiCheck/**/*-snapshots/**` are written only by
  the orchestrator (harness G11).
- ASSUMES (screens): each signed screen has `docs/design/screens/<id>/screen.json` with `route`, `regions[]` in page
  order (each `{ id, req, components[], states[], fixture[] }`, where `fixture[]` names seed fields such as
  `resources.thames.name`), and `states[]`.
- ASSUMES (planning): each UI node in `docs/plans/build.dag.yaml` lists `screens: [<id>]` and
  `regions_in_scope: { <screen id>: [<region id>] }`.
- ASSUMES (architecture): with `ASPNETCORE_ENVIRONMENT=E2e` (and in no other environment) the API honours
  `Clock:FixedNow` (a fixed `TimeProvider`), so the e2e run sees the design "now", `2026-11-23T10:00:00Z`. In any
  other environment the app refuses to start if it, `Assistant:Model=Scripted` or `Assistant:ScriptPath` is set
  (architecture C10).
- ASSUMES (assistant): in the `E2e` environment, `Assistant:Model=Scripted` registers a scripted `IChatModel` that
  reads its turns from the file named by `Assistant:ScriptPath`. No e2e test calls OpenAI.
- ASSUMES (branching): CI runs on pushes to `main` only (`live` is added only if F2's proof shows Render needs it);
  feature branches are checked by the local gates.

## Research

- **Playwright** (npm, fetched 2026-11-17): `@playwright/test` is 1.65.1.
- **Playwright on Linux** (mcr.microsoft.com tag list, fetched 2026-11-17): `mcr.microsoft.com/playwright:v1.65.1-noble`
  exists, matching `@playwright/test` 1.65.1.
- **Postman runner** (fetched 2026-11-17): `newman` 6.2.3 on npm (published 2026-10-09, no deprecation, Node ≥16,
  open source, github.com/postmanlabs/newman) runs a collection file with no account. The Postman CLI
  (`postman-cli` 1.91.0) also runs a local file without signing in (learning.postman.com, "Run a collection"), but
  it is a closed binary. We take newman, run by `npx`, so no package is added.
- **axe** (design-system Research): `@axe-core/playwright` 4.14.0 runs the WCAG 2.2 AA tag set in Playwright.
- **David, 2026-11-17 ("apply"):** parity specs per screen and pixel baselines from the built app; ~6 e2e journeys
  run at QA and in CI on `main`; Postman restored as the by-hand tool (replacing `tests/qa/*.http`).
- **David, 2026-11-17 (Q7):** A11Y-1 (WCAG 2.2 AA) is a MUST, checked by the kit and screens audits and by this
  UI check. **(Q9):** dark theme only, so the UI check runs on the dark theme. **(Q21):** this spec is split out of
  testing.spec.
- **uInsure, kept lighter:** Postman as a by-hand smoke tool, not a gate (in uInsure it caught nothing the
  integration tests didn't); parity and pixel baselines on the node's own screens only.

## Options

**E1. Where the end-to-end tests run.** 1. **Locally at every UI node's QA, and in CI on `main`** (recommended,
David 2026-11-17): the node's own screens shot locally, every screen in CI. 2. On every branch in CI: browser
installs and flake on every push, and feature branches are never pushed. 3. Locally only: `main` would never prove
the whole set together.

## Recommendation

E1.1. One small Playwright project, Chromium only, Linux shots, one build per run, Postman as a smoke check only.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

## Contract

### C1. Parity specs and pixel baselines (screens signed in F1)

**Where and what.** `tests/Aries.Bookings.Web.UiCheck/` is its own small npm project (`package.json` with
`@playwright/test` 1.65.1 pinned, lockfile committed), Chromium only. `playwright.config.ts`: `workers: 2`,
`retries: 0`, `use: { baseURL: process.env.BASE_URL, locale: 'en-US', timezoneId: 'America/New_York' }` (the
browser is deliberately not British, so every date shown proves UX-1), projects at viewport 1440×900 and 390×844.

**One parity spec per screen**, `parity/<screen>.spec.ts`, written by the web-tester in the node that builds the
screen and extended by each later node that adds regions to it. One test per state × width, titled
`<screen> · <state> · <width>`. Each test reaches the state on the seeded app, then calls
`expectParity(page, screenId, state, regionsInScope)` from `parity.ts`. It reads
`docs/design/screens/<id>/screen.json` and the node's `regions_in_scope` for that screen from
`docs/plans/build.dag.yaml`; regions not in scope are not checked (a later node builds them). The checks, exactly:
1. **Present, in order.** Each in-scope region for that state is exactly one `[data-region="<id>"]`, and their
   document order equals `screen.json`'s order (`compareDocumentPosition`).
2. **Tags.** Each region's `data-req` equals its `req` in `screen.json`.
3. **Components.** Each component `screen.json` lists for the region has a `[data-comp="<name>"]` inside it.
4. **Visible.** Each region and component root passes `toBeVisible()`, has a box of at least 1×1 px, and lies inside
   the viewport width (no sideways scroll of the page: `document.documentElement.scrollWidth` is at most the
   viewport width). A component root inside a frame built to scroll sideways (its nearest ancestor with computed
   `overflow-x: auto` or `scroll`, such as the kit's `k-data-table` at 390) is first scrolled into view within that
   frame, then must lie inside both that frame's visible box and the viewport width. A component clipped by an
   ancestor that cannot scroll still fails. Region roots and the scrolling frame itself are always checked against
   the viewport width (F3/6).
5. **Not a placeholder.** After the page settles (no `[aria-busy="true"]`, no `ab-spinner`): each region's trimmed
   text is not empty (unless the state is `empty` for it); it contains none of `lorem`, `ipsum`, `TODO`, `TBD`,
   `placeholder`, `{{`, `undefined`, `null`, `NaN`, `Invalid Date`; every `img` has `naturalWidth > 0`.
6. **Text vs fixture.** Each `fixture[]` field of the region (a seed field, e.g. `resources.thames.name`), read from
   `docs/design/fixture/seed.json`, appears in the region's text. Dates and times are compared in UX-1's form
   (`24/11/2026`, `14:00`), formatted by `parity.ts`'s own en-GB formatter, never by importing the app's helper.
   Generated figures from `derived.json` are not compared.
7. **Signed message lines (F3/10).** Each message line of the signed state page (`.k-error-summary__title`,
   `.k-error-summary__list li`, `.k-field__error`, `.k-inline-alert__title`, `.k-inline-alert__text`; not
   `.k-inline-alert__trace`) appears, whitespace-normalised, as an exact sentence in the same `data-region` of the
   live page, or the check fails naming the line.

**The app under test.** One run builds once: `npm run e2e` (in the UiCheck folder) runs `npm run build` in
`src/Aries.Bookings.Web`, `dotnet publish src/Aries.Bookings.Api -c Release -o artifacts/e2e-app`, copies
`dist/aries-bookings-web/browser/` into its `wwwroot/`, then starts it once with `ASPNETCORE_ENVIRONMENT=E2e`,
`Seed:Enabled=true`, `Clock:FixedNow=2026-11-23T10:00:00Z` and a fresh database. Every test reuses that one server.
Never `ng serve`.

**Pixel baselines.**
- Each parity test of a screen in the node's own `screens` list ends with `await expect(page).toHaveScreenshot(
  '<screen>-<state>-<width>.png', { fullPage: true, animations: 'disabled', maxDiffPixelRatio: 0.001 })`. Other
  screens are not shot in that node's run (`E2E_SHOTS=<ids>`; CI on `main` shoots every screen with a baseline).
- **Linux only.** Shots run inside `mcr.microsoft.com/playwright:v1.65.1-noble`, locally through Docker
  (the app on the host at `E2E_APP_ORIGIN=http://host.docker.internal:<port>`, the browser on loopback as below) and in CI as the job's container, so fonts and
  anti-aliasing match. Baselines live where Playwright puts them, `parity/<screen>.spec.ts-snapshots/*-linux.png`.
- **Secure context (F3/2).** The browser must see the app's origin as a secure context, as CI on 127.0.0.1 and live
  over HTTPS do. On the Docker path the container forwards `127.0.0.1:<port>` to the app on the host
  (`scripts/loopback.mjs`, to `E2E_APP_ORIGIN`), so the browser's `BASE_URL` is `http://127.0.0.1:<port>` and
  secure-context APIs such as `crypto.randomUUID()` (web-architecture C5a) behave as they do in CI and on live.
  (Chromium's `--unsafely-treat-insecure-origin-as-secure` has no effect in the image's headless shell.) The run stops at once, naming
  the origin, if a page of the app reports `isSecureContext` false.
- **First baseline** for a screen is made at the node's QA (`--update-snapshots=missing`) and shown in the QA table
  next to the signed mockup shot; David's "sign off" accepts it.
- **A changed baseline** needs David's `baseline: <screen>` in the terminal. The orchestrator adds
  `baseline:<screen> · David, <date> · <his words>` to `tests/ratchet.rulings.txt`, then runs
  `npm run e2e -- --update-snapshots=changed --grep "^<screen> · "`. The ratchet (testing C10a) fails a branch that changes
  an existing snapshot file with no matching ruling.
- A signed screen itself changes only through a redraw (`/plan-feature` with `design: true`; screens C9).

**Accessibility (A11Y-1).** Each parity spec also has one test per screen, titled `A11Y-1 · <screen> · axe`, that
runs `new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']).analyze()`
(`@axe-core/playwright` 4.14.0, pinned in the UiCheck `package.json`) on every in-scope state at both widths, in the
dark theme, and expects no violations. It also checks that every interactive element's box is at least 24 × 24 px
and that a `Tab` from the top shows a visible focus outline. These titles count for rule coverage and the ratchet.

### C2. E2E journeys (about six)

`tests/Aries.Bookings.Web.UiCheck/journeys/`, written by the web-tester of the node that completes each journey.
Each test is titled `RULE-ID · what` (counted by testing's rule coverage and ratchet).

| File | Node | Rules | The journey |
|---|---|---|---|
| `member-books.spec.ts` | F4 | BOOK-6, UX-1, UX-2 | Demo picker as Member → find a room, date typed `24/11/2026`, 14:00–15:00 → **double-click** Book: exactly one `POST /api/bookings` (counted with `page.on('request')`), the button is `disabled` with `aria-busy="true"` while in flight, the booking shows only after the 201 → My bookings shows `24/11/2026 14:00–15:00` |
| `clash-alternative.spec.ts` | F4 | BOOK-1, BOOK-9 | Book the seed's taken slot (fixture variant: Thames tomorrow 14:00–15:00) → the clash panel names `14:00–15:00` → one click on an alternative → 201, shown in My bookings |
| `admin-block.spec.ts` | the node that builds RES-5 | RES-5, AUDIT-1 | Admin closes a room for a period with a reason → clashing future bookings are listed first → Admin confirms → they are cancelled with the block's reason, in the same transaction → search no longer offers the room in that period |
| `admin-utilisation.spec.ts` | F6 | UTIL-1, UTIL-3, UTIL-4 | Admin opens utilisation for the last 4 weeks → the figures shown equal the API's response for the same query (read by the test with `request`), not literals |
| `activity-filters.spec.ts` | F6 | AUDIT-2 | Admin filters by user and entity type → every row matches the filter; signed in as Member, only their own rows show |
| `assistant.spec.ts` | F7 | AGENT-1, AGENT-3, AGENT-4 | Scripted model: "a room for 6 tomorrow 2–3pm with a screen" → a proposal card, and **nothing booked** before Confirm (API read) → Confirm → the booking card opens and the slot is highlighted |

**Where they run.** Locally at every UI node's QA (all parity specs and every journey written so far; shots for the
node's own screens), and in CI on `main` (C4). Not on feature branches in CI.

### C3. Postman (by-hand exploration and a QA smoke check)

Replaces `tests/qa/*.http`. Kept current by the **api-tester** in each node's red step.
- Files: `tests/postman/aries-bookings.postman_collection.json` (Collection v2.1),
  `tests/postman/local.postman_environment.json` (`baseUrl` `http://localhost:5080`),
  `tests/postman/live.postman_environment.json` (`baseUrl` the Render URL), `tests/postman/README.md` (import the
  three files in Postman, pick an environment, set `role`, run a folder). No password or key is in any of them.
- Variables: `baseUrl` and `role` (`Member` or `Admin`), set by hand. Set only by the scripts: `token` and `tokenExpiresAt` (the token for `{{role}}`), `adminToken`, `adminTokenExpiresAt`, `memberToken` and `memberTokenExpiresAt` (one cached token per role for the run), and `signInBlockedUntil`.
- **Sign-in, pre-request.** Collection auth is Bearer `{{token}}`. The collection's pre-request script is the one sign-in path. Postman runs it before any folder or request script, so neither of those can choose the role for it. The script first picks the request's role. A request that must run as one role carries a **disabled** header `X-Sign-In-As: Admin` or `Member`. A disabled header is never sent; the script reads it and sets that role's token as the request's `Authorization` header. A request that inherits the collection auth runs as `{{role}}`. A `noauth` request with no such header signs in nothing. If the role's cached token is missing or expires in under a minute, the script calls `pm.sendRequest` `GET {{baseUrl}}/api/demo-accounts`, takes the entry with that `role`, and sends `POST {{baseUrl}}/api/demo-sessions` `{ userId }`. Only a 201 with a string `accessToken` is stored, as that role's `accessToken` and `expiresAt`; a refused sign-in is never stored. On a 429 the script waits `Retry-After` (at most 65 s) and tries once more. If that is refused too, it sets `signInBlockedUntil`, and later requests go without a token until then instead of each signing in again. A request that signs in through the demo picker itself stores its 201 session as that role's token in its tests. A folder run so signs in at most once per role and stays under api-contract C1.8's 10 a minute. No folder script sets `role`.
- **Structure.** One folder per node, in node order (`F2 skeleton`, `F3 users and resources`, …). Request names
  start with the rule ID: `BOOK-1 · same slot again → 409`. Each request has `pm.test`s for its status and `ruleId`.
  Create calls send `Idempotency-Key: {{$guid}}`; the API-5 pair stores one key in a collection variable and sends it
  twice.
- **Runner (no login).** At QA: `npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e
  tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:<port> --folder "<node folder>"`.
- **Not a hard gate.** The result goes in the QA table. A real defect becomes a FAIL-1 finding; a stale request goes
  back to the api-tester. QA never runs it against `live`; that environment is for David by hand.

### C4. E2E in CI

Deployment owns `.github/workflows/ci.yml` (testing C12 lists the other steps). **On pushes to `main` only**, a
separate job: `container: mcr.microsoft.com/playwright:v1.65.1-noble`, a `postgres:17` service container,
`actions/setup-dotnet` with `global-json-file: global.json`, `actions/setup-node` with `node-version-file: .nvmrc`,
`npm ci` in `src/Aries.Bookings.Web` (the web build that `npm run e2e` runs first, C1), then `npm ci` and
`npm run e2e` in `tests/Aries.Bookings.Web.UiCheck` (every parity spec,
every axe test, every journey, every baseline). Failure artefacts (`test-results/`, the HTML report) are uploaded.

## Open questions

None.
