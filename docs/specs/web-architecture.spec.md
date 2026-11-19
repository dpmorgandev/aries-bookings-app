---
spec: web-architecture
status: decided
written: 2026-11-17
depends-on: [architecture, api-contract, assistant, design-system, screens, deployment, testing]
rules: [USER-2, API-2, API-5, BOOK-9, CON-10, UTIL-4, AGENT-1, AGENT-3, AGENT-4, AGENT-6, AUDIT-3, UX-1, UX-2, UX-3]
---

# web-architecture.spec.md

## Dependencies

- **architecture:** the API's layering and error path. The web app is one more caller of the HTTP API. It holds no
  business rules.
- **api-contract:** routes and response shapes. The web app calls them as published.
- **design-system:** the kit's tokens and components. This spec fixes only where they live and how screens may use them.
- **screens:** the screen list and routes. This spec fixes the folder per screen and the guards.
- **deployment:** the Dockerfile and `render.yaml`. This spec fixes the build output path and how the API serves it.
- **testing:** what web tests exist and where.

ASSUMES (architecture, as drafted): sign-in returns a JWT bearer (HS256, 8 h, claims `sub`, `name`, `email`, `role`
`Admin | Member`), held in `sessionStorage`. The web app never validates it. It reads the `user` and `expiresAt` the
API returns with it, for display and guards.

ASSUMES (api-contract, C3 and C8 as drafted): `POST /api/sessions` with `{ email, password }` returns a
`Session` `{ accessToken, expiresAt, user }`. The demo picker uses `GET /api/demo-accounts` (`[{ userId, name, role }]`)
and `POST /api/demo-sessions` `{ userId }` (201 `Session`; 404 when `Demo:PickerEnabled` is false). Every API route sits
under `/api`. Instants are ISO 8601 UTC strings (`2026-11-24T14:00:00Z`).

ASSUMES (api-contract, C2 as drafted): error bodies are RFC 9457 problem details with `ruleId`, `traceId`,
`violations[]` (each `{ ruleId, detail }`); a 409 BOOK-1 adds `conflict { start, end }`; BOOK-9 adds `alternatives[]`
(each `{ kind, resourceId, resourceName, start, end, seats }`). A 400 is `ValidationProblemDetails` with `errors{}`
and no `ruleId`. A 401 is `/problems/unauthenticated`; a 429 has `Retry-After`.

ASSUMES (api-contract, C8.4): `GET /api/resources/{id}/rules` returns CON-10's `[{ ruleId, text }]`, and each
search result carries `rules[]` and `smallerAlternative` (the UTIL-4 nudge). The UI only displays them.

ASSUMES (assistant; routes as listed in api-contract C8.9): the panel starts a conversation with
`POST /api/assistant/conversations` (returns `{ id }`), then sends `POST /api/assistant/conversations/{id}/messages`
`{ text }` and gets one JSON reply (no streaming): `{ reply, proposals[], uiActions[] }`. A proposal is
`{ id, kind, summary }`. Confirm is `POST /api/assistant/proposals/{id}/confirmation`; dismiss is
`POST /api/assistant/proposals/{id}/rejection`. `uiActions[]` items are one of
`{ type: "navigate", route, query? }`, `{ type: "highlightSlot", resourceId, start, end }`,
`{ type: "openBooking", bookingId }`. `GET /api/assistant/status` returns `{ enabled }` (AGENT-6).

ASSUMES (design-system): the kit is a folder of standalone Angular components with the selector prefix `ab-`, plus
`tokens.css` and `kit.css` (the `k-*` classes), at the paths in C3. The kitchen sink is a route, `/kit`, that renders every component in every state.

ASSUMES (design-system): the kit's `ab-date-field` is a text input (`inputmode="numeric"`, placeholder `dd/mm/yyyy`),
not a native date input; it shows and parses dd/mm/yyyy through `core/time/london-time.ts` and emits an ISO date
(`2026-11-24`). The kit's `ab-button` has a `busy` input that sets `disabled` and `aria-busy="true"` (UX-2).

ASSUMES (api-contract): the create calls that take `Idempotency-Key` are `POST /api/bookings`, `/api/blocks`,
`/api/users`, `/api/resources` and `/api/assistant/proposals/{id}/confirmation`; a reused key with a different body
is a 422 with type `/problems/idempotency-key-reused` and `ruleId` `API-5`. Keys are scoped to the signed-in user.

ASSUMES (deployment): the secret scan (privacy pre-commit and CI step) also runs over `dist/` after `ng build`.

ASSUMES (deployment): the Docker build has a Node stage that runs `npm ci && npm run build` in `src/Aries.Bookings.Web`
and copies `dist/aries-bookings-web/browser/` into the API image's `wwwroot/`, with Node from the root `.nvmrc` (24).

## Research

- **Angular version** (fetched 2026-11-17, https://angular.dev/reference/releases): v22 is the only **Active**
  major (released 2026-06-03, active until 2027-06, LTS until 2028-06). v21 is LTS until 2027-06; v20's LTS ends
  2026-11-28. Majors now ship every 12 months. npm (`registry.npmjs.org/@angular/core`, fetched 2026-11-17):
  `latest` is **22.2.6** (2026-11-12); `@angular/cli` and `@angular/build` are 22.2.7.
- **TypeScript pin:** `@angular/build` 22.2.7 declares `typescript: ">=6.0 <6.1"`. npm's `latest` TypeScript is
  7.0.2, which Angular does **not** support yet. Pin TypeScript **6.0.3**.
- **Node:** `@angular/core` 22.2.6 needs Node `^22.22.3 || ^24.15.0 || >=26.0.0`. Node 26 is the Active LTS
  (26.13.1, 2026-11-10, nodejs.org/dist/index.json); 24 is in maintenance LTS and is what deployment's Dockerfile
  already uses, so we take **24** (one fewer change).
- **Defaults in v22:** standalone components are the default. "Zoneless is the default in Angular v21+"
  (https://angular.dev/guide/zoneless). `ng test` runs **Vitest** by default; Karma "is still supported"
  (https://angular.dev/guide/testing). So a new app needs no `zone.js` and no Karma.
- **USER-2:** 401 when not signed in, 403 for the wrong role; the demo picker signs in as Admin or Member in one click.
- **API-2:** errors name the rule. **BOOK-9:** a refusal offers alternatives as one-click bookings. **CON-10:** rules
  are shown before submit, read from the API. **AGENT-4:** the normal UI follows the agent. **AGENT-6:** the app
  works with no key.
- **UX-1..3 and API-5** (requirements §2 and §3, David, 2026-11-17, "apply"): UK dates and 24-hour times whatever
  the browser's locale, writes shown only after the server confirms with busy controls, reference data cached in the
  session and cleared on any write, and an `Idempotency-Key` on create calls so a retry never writes twice. **No
  secrets in the bundle** (David, 2026-11-17, "apply"): the OpenAI key and the demo password live only on the server.
- **uInsure's web-architecture spec** (React, Vite): one project, folders by feature, kit consumed and never changed
  by feature work, import rules a linter enforces, a short approved-package list, same-origin dev proxy so the API
  needs no CORS, and the UI "computes no business windows". We carry over those principles, not its React code.
  Its separate kitchen-sink entry, trail compiler and hash routing don't apply: our API serves the app, so history
  routing works.

## Options

**W1. Component state.**
1. **Signals for state, RxJS only at the HTTP edge** (recommended). `HttpClient` returns Observables in the api
   services; a component subscribes once and writes into a `signal()`. Templates read signals. Easy to explain.
2. RxJS everywhere (`async` pipe, `BehaviorSubject` stores). David knows it, but it is more operators to explain.
3. NgRx. A state library for ~12 screens is weight with no payoff.

**W2. Token storage.**
1. **`sessionStorage`** (recommended). Survives a refresh, gone when the tab closes, one line to explain. XSS could
   read it; we limit that with no third-party scripts and a strict CSP.
2. Memory only. Safest, but a refresh signs you out, which is bad in a demo.
3. httpOnly cookie. Best against XSS, but needs CSRF handling in the API: more code than a demo needs.

**W3. Where the kitchen sink lives.** 1. **A `/kit` route in the app** (recommended): one build, easy for David and
reviewers to open. 2. A second Angular project in the workspace: a second build for no gain here.

## Recommendation

W1.1, W2.1, W3.1. Angular **22.2.x**, pinned exactly with a lockfile. Standalone components, zoneless, signals for
state, Reactive Forms for forms (David knows them; signal forms are newer and not worth the risk this week).
History routing, served by the API with an `index.html` fallback. Dev proxy, never CORS.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

## Contract

### C1. Versions (pinned exactly in `package.json`, `package-lock.json` committed)

| Package | Version |
|---|---|
| `@angular/core`, `common`, `compiler`, `forms`, `platform-browser`, `router` | 22.2.6 |
| `@angular/cli`, `@angular/build` (dev) | 22.2.7 |
| `rxjs` | 7.8.2 |
| `typescript` (dev) | 6.0.3 (Angular 22.2 needs `>=6.0 <6.1`; do not take 7.x) |
| `vitest` (dev), `jsdom` (dev) | 5.1.0, 31.0.1 |
| `angular-eslint`, `eslint` (dev) | 22.7.0, 10.15.0 |
| Node (local, CI and Docker build stage) | 24 LTS (`.nvmrc` at the repo root: `24`) |

A patch bump within 22.2 is allowed with a passing build. Anything else needs David's yes.

### C2. App shape

- One Angular app, `src/Aries.Bookings.Web/`, created with `ng new aries-bookings-web --routing --style=css
  --ssr=false`. No `zone.js` (`provideZonelessChangeDetection()` is the default; leave it).
- **Standalone components only.** No `NgModule`.
- **State:** `signal()`, `computed()`. RxJS only inside `core/api/*` services and where a component subscribes to
  them. No NgRx, no `BehaviorSubject` stores.
- **Forms:** Reactive Forms. Form validators check shape only (required, number, email). They never repeat a
  business rule.
- **Dates (UX-1):** no date library. **Every** date and time shown goes through one helper,
  `core/time/london-time.ts`, which uses `Intl.DateTimeFormat('en-GB', { timeZone: 'Europe/London' })` with fixed
  options, so the browser's locale never matters. It exports `formatDate(instant)` → `24/11/2026`,
  `formatTime(instant)` → `14:00` (24-hour), `formatDateTime(instant)` → `24/11/2026 14:00`,
  `parseUkDate('24/11/2026')` → `'2026-11-24' | null`, `toUtcInstant(date, time)` and `toLondonParts(instant)`. It
  is unit-tested across both clock changes (testing C9). Screens use it through two pipes in the same folder,
  `londonDate` and `londonTime`.
- **Banned for display:** Angular's `DatePipe` and `formatDate`, `toLocaleString()`/`toLocaleDateString()`/
  `toLocaleTimeString()`, any other `Intl.DateTimeFormat`, and a native `<input type="date">` or
  `type="datetime-local"` (they follow the browser's locale). Date entry is the kit's `ab-date-field`. Lint enforces
  it: `no-restricted-imports` names `DatePipe` and `formatDate` from `@angular/common`, and `no-restricted-syntax`
  bans `toLocale*String` calls and `Intl` outside `core/time/`. The API stays ISO 8601 UTC.

### C3. Folder tree (`src/Aries.Bookings.Web/`)

```text
package.json, package-lock.json, angular.json, tsconfig.json, eslint.config.js, proxy.conf.json
src/
  index.html, main.ts, styles.css           styles.css imports kit/tokens.css and kit/kit.css, nothing else global
  app/
    app.config.ts, app.routes.ts, app.ts    providers, routes, root component
    core/
      api/          one service per API area: auth, resources, bookings, constraints, utilisation, activity, assistant
      auth/         session.store.ts (signals), auth.guard.ts, role.guard.ts, auth.interceptor.ts
      problem/      problem.ts (ApiProblem type + toProblem()), error.interceptor.ts
      time/         london-time.ts, london-date.pipe.ts, london-time.pipe.ts (UX-1)
      write/        write-action.ts (UX-2, API-5), idempotency.interceptor.ts (API-5)
      cache/        session-cache.ts, cache.interceptor.ts (UX-3)
      follow/       ui-follow.store.ts (AGENT-4)
    kit/            the design kit (design-system owns its contents): tokens.css, kit.css + one folder per component
    shell/          app shell: top bar, nav by role, assistant panel host, sign-out
    features/
      sign-in/  resources/  bookings/  constraints/  utilisation/  activity/  assistant/  kit-sink/
        <screen>/<screen>.ts, .html, .css   one folder per screen in the screens spec
```

### C4. The three rules carried from uInsure (reviewer checks each)

1. **Kit-only screens.** A screen's template uses kit components (`ab-*`) and kit classes from `kit/kit.css`
   (`k-*`, and the `s-*` layouts) on native elements, and nothing else styles it. A screen's CSS may only lay out
   (grid, flex, gap, width) using `var(--token)` values; colour, type and borders come from the kit.
   A missing component is a kit change (design-system), never a one-off in a screen.
2. **Props in, markup out.** A kit component has `input()`s and `output()`s only. It injects no service, calls no
   API, reads no router. It renders what it is given and emits what the user did.
3. **No business logic in components.** Screens call `core/api` services and show the result. The UI never checks
   overlaps, constraints, quotas, roles-for-rules or utilisation maths. It shows what the API returns: the rules text
   (CON-10), violations, alternatives (BOOK-9), the right-size nudge (UTIL-4). If the UI needs a number, the API
   computes it.

Import rules (enforced by `no-restricted-imports` in `eslint.config.js`; `npm run lint` is a gate):

| From | May import | May not import |
|---|---|---|
| `app/kit/**` | `@angular/core`, `@angular/common`, other `app/kit/**`, `app/core/time/**` (pure functions, UX-1) | the rest of `app/core/**`, `app/features/**`, `app/shell/**`, `@angular/common/http`, `@angular/router` |
| `app/features/**` | `app/kit` (its index), `app/core/**` | another feature's folder |
| `app/core/**` | Angular, `rxjs` | `app/features/**`, `app/kit/**` |
| `app/core/time/**` | nothing (plain TypeScript; the two pipes import only `@angular/core`) | everything else |

### C5. Routes and guards (USER-2)

- History routing (`provideRouter(routes, withComponentInputBinding())`).
- `/sign-in` is public. Every other route has `canActivate: [authGuard]`.
- Admin-only routes add `canActivate: [roleGuard('Admin')]`: resource admin, constraints admin, user admin,
  utilisation, activity (all users). Members reach search, book, my bookings, their own activity, the assistant.
- `authGuard`: no live session → redirect to `/sign-in?returnUrl=…`. `roleGuard`: wrong role → redirect to
  `/forbidden?path=<url>`, the not-found screen's forbidden state, whose message names the path (the signed screen
  and flow FL-1; David, 2026-11-18).
- **Guards are for the user, not for security.** The API checks every route (401/403). A test proves the API refuses
  a Member token on an Admin route even if the guard is bypassed (testing C6).
- The nav in `shell/` shows only links the role may use, read from `session.store`.
- `/kit` (the kitchen sink) is public and unlisted in the nav.

### C5a. Writes, the cache and retries (UX-2, UX-3, API-5)

**Pessimistic writes (UX-2).** Every write a screen or the assistant panel makes goes through one helper,
`core/write/write-action.ts`:

```ts
const save = writeAction((key) => this.bookings.create(body, key)); // in the component
// template: <button ab-button [busy]="save.busy()" (click)="save.run()">Book</button>
```

- `writeAction(call)` returns `{ busy: Signal<boolean>, run(): Observable<T> }`. `run()` sets `busy` to true, calls
  once, and sets it back to false on success or error. A `run()` while `busy` is true does nothing (no second
  request). There are no automatic retries on writes (no `retry()` operator).
- The control shows `busy` through the kit's `ab-button [busy]`: `disabled` plus `aria-busy="true"`. A form's
  submit button is the control; the form stays readable.
- **No optimistic updates.** A screen changes what it shows only from the server's response (or a fresh `GET` after
  it). Until then the old state stays; on a problem C7 shows it and nothing has changed.
- Reads show a loading state: the region gets `aria-busy="true"` and the kit's `ab-spinner` until the data arrives.

**Idempotency key (API-5).** `writeAction` makes one key per user action and keeps it for a retry:
- `run()` uses the action's current key, or makes one with `crypto.randomUUID()` if it has none, and passes it to
  `call(key)`. The api service puts it on the request as the `HttpContext` token `IDEMPOTENCY_KEY`.
- The key is **kept** after a network failure (status 0) or a 502, 503 or 504, so the user's next click resends the
  same action with the same key. After any other response the key is dropped, so a corrected form after a 422 is a
  new action with a new key.
- `core/write/idempotency.interceptor.ts` copies the token to the `Idempotency-Key` header on the create calls in the
  api-contract ASSUMES line above, and on no other request. A create call with no token gets a fresh key there, so
  every create carries one.
- A one-click alternative (BOOK-9) and an assistant Confirm (AGENT-3) are each their own `writeAction`.

**Session cache (UX-3).** `core/cache/session-cache.ts`, `providedIn: 'root'`, memory only:
- `get(key, load)` returns the cached Observable (`shareReplay(1)`) or calls `load()` once. A failed load is not
  kept.
- Cached keys only: `me` (the signed-in user), `resources`, `rules:<resourceId>` (CON-10 text), `catering-items`.
- **Never cached:** availability and search, bookings, activity, utilisation, demo accounts, assistant calls. They
  are fetched fresh every time a screen shows them.
- `core/cache/cache.interceptor.ts` calls `clear()` after any **successful** (2xx) response to a non-`GET`
  `/api/...` request. Sign-out also clears it. Nothing goes to `localStorage` or `sessionStorage`.
- No HTTP-level caching: the api services send plain requests with no cache headers of their own, every `/api/...`
  response carries `Cache-Control: no-store` (C10), and there is no service worker.

### C6. Sign-in and the token (USER-2, W2.1)

- `/sign-in` has the email and password form (`POST /api/sessions`) and the **demo picker**: one button per entry of
  `GET /api/demo-accounts` ("Sign in as Admin", "Sign in as Member"), each calling `POST /api/demo-sessions`
  `{ userId }`. If `demo-accounts` returns 404 the picker is hidden and the form still works.
- `session.store.ts` holds `accessToken`, `user`, `expiresAt` as signals, and writes them to `sessionStorage` under one key,
  `aries.session`. On start it reads that key and drops it if `expiresAt` has passed.
- `auth.interceptor.ts` adds `Authorization: Bearer <accessToken>` to requests whose URL starts with `/api/`, and to no
  other URL.
- Sign-out clears the store and `sessionStorage`, then goes to `/sign-in`.
- **No secrets in the bundle.** `src/` holds no API key, signing key, password or connection string, and there is
  no `environment.ts` with any. The only setting the app needs is the relative base `/api`. The demo picker sends a
  `userId`, never a password. The OpenAI key never reaches the browser (AGENT-6). A secret pattern in `dist/` fails
  the secret scan (deployment).
- No third-party scripts at runtime. Fonts are self-hosted (design-system). The API sends
  `Content-Security-Policy: default-src 'self'; style-src 'self' 'unsafe-inline'` (deployment sets the header;
  `'unsafe-inline'` for styles because Angular adds component styles inline).

### C7. Errors reach the user (API-2, BOOK-9)

- `core/problem/problem.ts` defines
  `ApiProblem { status, title, detail?, ruleId?, traceId?, violations: { ruleId, detail }[], conflict?: { start, end },
  alternatives: Alternative[], errors: Record<string, string[]> }` and `toProblem(err: HttpErrorResponse): ApiProblem`
  (missing arrays and maps become empty; a 422 with one violation and no `violations[]` gets one built from the
  top-level `ruleId` and `detail`; a non-JSON body becomes `{ status, title: 'Something went wrong' }`).
- `error.interceptor.ts` does exactly two things: on **401** it clears the session and redirects to `/sign-in`; on
  any error it rethrows `toProblem(err)`. It shows nothing itself.
- Screens show problems with kit components:
  - **422** → `ab-violation-list`: every violation as "detail · RULE-ID", all at once (BOOK-3), then
    `ab-alternatives` if `alternatives[]` is not empty.
  - **409** → `ab-conflict`: the clashing slot from `conflict` (shown in London time) and `detail`, then
    `ab-alternatives`. Clicking one alternative sends the same create-booking request with that resource and slot.
    One click, no re-typing (BOOK-9).
  - **400** → each `errors{}` entry next to its form field (keys are JSON paths). **403** on a write → `detail`. **403** on a screen's own read (its
    forbidden state) → the title "You don’t have access to this." and that screen's own signed line, never the API's
    `detail` (one route-wide sentence cannot name the screen; F3/10, David 2026-11-18). **404** → "Not found". **429** → "Too many tries, wait N s" from `Retry-After`.
  - **401 on sign-in** (`POST /api/sessions`) → the sign-in error summary: `detail` as its title ("Email or password
    not recognised", api-contract C3.5) and the screen's own line "Check your email and password, then sign in
    again". No `traceId`: a refused sign-in is an expected answer, not a bug report (F3/4).
  - Any other status → a banner with the `traceId`, so a bug report can name the request.
- A screen never invents an error message for a rule. The words come from the API.

### C8. The assistant panel (AGENT-1, 3, 4, 6; AUDIT-3)

- The panel lives in `shell/` as a right-side drawer, open or closed, on every signed-in screen. Its feature code
  is `features/assistant/`. Width 400 px at 1440; full screen with a close button at 390.
- On sign-in the shell calls `GET /api/assistant/status`. If `enabled` is false the panel shows "The assistant is
  off: no OpenAI key is set. Everything else works." and the input is disabled (AGENT-6). The rest of the app is
  unchanged.
- Sending: on the first message the panel creates a conversation, then posts `{ text }` to its messages route through
  a `writeAction` (C5a), shows a busy state, then renders `reply` as plain text (never `innerHTML`). Sign-out forgets the conversation id.
- **Proposals (AGENT-3):** each proposal renders as a kit card (`ab-proposal-card`) with its `summary`, a
  **Confirm** and a **Dismiss** button. Only Confirm writes, via
  `POST /api/assistant/proposals/{id}/confirmation`, as its own `writeAction` with an `Idempotency-Key` (C5a); the
  card shows the result only after the server confirms it (UX-2). A problem from that call is shown with C7's components, inside
  the card. Dismiss calls `…/rejection`. The panel never writes on its own.
- **The UI follows the agent (AGENT-4):** `follow/ui-follow.store.ts` applies each item of `uiActions[]` in order:
  - `navigate` → `router.navigate([route], { queryParams: query })`. Used for "open the filtered activity page"
    (AUDIT-3) and "show search results for 2pm".
  - `highlightSlot` → sets the store's `highlight` signal; the search and resource screens read it and pass it to
    the kit as an input (the slot is outlined and scrolled into view).
  - `openBooking` → navigates to the booking's detail route, which opens its card.
  - An unknown `type` is ignored and logged to the console.
- The follow store is the only place assistant output touches the rest of the UI. Screens read its signals; they
  don't know the assistant exists.

### C9. Local development

- `npm start` = `ng serve --proxy-config proxy.conf.json` on port 4200.
- `proxy.conf.json`: `{ "/api": { "target": "http://localhost:5080", "secure": false } }`. The API runs with
  `dotnet run --project src/Aries.Bookings.Api` on 5080 (architecture's launch profile).
- Same origin in dev and in production, so **the API has no CORS policy**. Adding one is a reviewer finding.
- Scripts in `package.json`: `start`, `build` (`ng build`, production config), `test` (`ng test --watch=false`),
  `lint` (`ng lint`).

### C10. Served by the API in one container

- `ng build` writes to `dist/aries-bookings-web/browser/`. The Docker build copies that folder to the API's
  `wwwroot/` (deployment owns the Dockerfile).
- In `Program.cs`, in this order: `app.UseDefaultFiles(); app.UseStaticFiles();` … `app.MapControllers();`
  `app.MapGet("/health", …)`; then `app.MapFallbackToFile("index.html")` last.
- The fallback must not catch API calls: a request to an unknown `/api/...` path returns the API's 404 problem
  details, not `index.html`. One API test proves it (testing C6).
- `index.html` is served with `Cache-Control: no-cache`; hashed bundle files may be cached for a year. Every
  `/api/...` response carries `Cache-Control: no-store` (UX-3: no HTTP caching of API calls; no server cache).

### C11. Approved packages

The C1 list only. **Banned:** NgRx and other state libraries, Angular Material, PrimeNG and other component
libraries (the kit is ours), CSS frameworks, date libraries, analytics or telemetry, any runtime CDN script. A new
package needs David's yes.

## Open questions

Decided by David, 2026-11-17 (Q4): the token stays in `sessionStorage` (C6); the README names HttpOnly cookies and
SSO as the next step.
