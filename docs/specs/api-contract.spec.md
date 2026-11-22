---
spec: api-contract
status: decided
written: 2026-11-17
depends-on: [architecture, data-model, assistant, screens, deployment, e2e]
rules: [API-1, API-2, API-3, API-4, API-5, USER-1, USER-2, USER-3, RES-1, RES-2, RES-3, RES-4, RES-5, CON-1, CON-2, CON-3, CON-4, CON-5, CON-6, CON-7, CON-8, CON-9, CON-10, CON-11, BOOK-1, BOOK-2, BOOK-3, BOOK-4, BOOK-5, BOOK-6, BOOK-7, BOOK-8, BOOK-9, BOOK-10, UTIL-1, UTIL-2, UTIL-3, UTIL-4, AUDIT-2]
---

# api-contract.spec.md

> **DRAFT UNTIL CONFIRMED AFTER F1.** The ruled order is screens first, then this contract is confirmed against
> the signed screens. **Stable now** (agents may build on them in F0/F2): C1 conventions, C2 errors, C3 auth,
> C4 status codes and evaluation order, C5 naming rules, C6 health, C7 OpenAPI, C11 idempotency, and the F2 slice routes marked
> **[F2]** in C8. **Waits for the screens:** every other route in C8, every field list in C9, filter and sort
> names, page sizes. The confirm step may add, rename or drop those; it may not change C1–C7 without David.

## Dependencies

- ASSUMES (architecture): Services use cases return `Result<T>`; a failure is a list of `RuleViolation`, each with
  `RuleId`, `Kind` (`NotFound`, `Forbidden`, `Conflict`, `BusinessRule`; architecture C3), `Message` and optional `Extensions`. The
  domain collects every violation before returning (as uInsure). Controllers map with one `ToProblem` call.
- From architecture C8: Services take `Actor(UserId, Role, Channel, AssistantMessageId)`, built from the token.
- From architecture C5: Postgres `23P01` (BOOK-1) and `23505` (USER-1, RES-1) come back as the same Conflict
  violations the domain produces, BOOK-1 with the clash and BOOK-9 alternatives in `Extensions`.
- ASSUMES (data-model): ids are `Guid`; resource type is an enum `Room | Car` (catering is not a resource, RES-4).
- ASSUMES (deployment): the Render keep-warm pinger calls `GET /health`; Render's health check uses the same path.
- ASSUMES (assistant): owns the `/api/assistant/*` routes and payloads; this spec lists them (C8.9) and its
  errors follow C2.
- ASSUMES (web-architecture): the Angular app holds the token in memory plus `sessionStorage` and sends it as
  `Authorization: Bearer`; Angular routes are client-side, so every API route lives under `/api`.

## Research

- R1 · **RFC 9457** (fetched https://www.rfc-editor.org/rfc/rfc9457.html): members `type`, `title`, `status`,
  `detail`, `instance`; media type `application/problem+json`; extension members allowed and clients "MUST
  ignore" ones they don't recognise; for several problems of different types it recommends naming "the most
  relevant or urgent problem". So `violations[]` is an extension and the top level names the first one.
- R2 · **uInsure's api-contract spec** (decided): shape → 400 `ValidationProblemDetails` with `errors{}` and no
  `ruleId`; numbered rule → 422 with `ruleId`; state conflicts → 409; one problem per response, top-level
  `ruleId` = first violation in rule-ID order, `detail` = "N rules failed.", `violations[{ruleId, detail}]`
  always present on a 422; `type` = `/problems/{rule-id-lowercase}`; enums as C# names, integers rejected;
  `UnmappedMemberHandling.Disallow` and an action filter rejecting unknown query parameters; no versioning.
  Its "Rule × status matrix" became the integration-test checklist. We port all of that.
- R3 · **uInsure's `ResultExtensions.ToProblem` and `ProblemCatalog`**: one static catalog maps rule ID →
  title and type, and violation kind → status (NotFound 404, Conflict 409, else 422); single violation copies
  its extensions to the top level. We port both files as they are, adding `Forbidden → 403` and BOOK-9's
  `alternatives`.
- R4 · **ASP.NET Core 10 OpenAPI** (fetched https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0):
  first-party `Microsoft.AspNetCore.OpenApi`, works with controllers; `AddOpenApi()` + `MapOpenApi()` serve the
  document as JSON; the template maps it in Development only "to minimize the risk of exposing sensitive
  information". No UI is bundled.
- R6 · **API-5** and David, 2026-11-17 (round 2): `Idempotency-Key` on the create calls, stored with the response
  for 24 h; same key + same body → the first response; same key + different body → 422
  `/problems/idempotency-key-reused`. IETF draft-ietf-httpapi-idempotency-key-header-08 (fetched
  https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/, 22 Oct 2026): 422 for reuse with a
  different payload, 409 while the first is still processing.
- R5 · Requirements: API-1..4 (routes, errors, strict input, pagination), USER-2 (401/403, demo picker),
  BOOK-9 (alternatives on 409/422), CON-10 (rules preview), CON-11 (constraint-change preview), UTIL-1..4,
  AUDIT-2, hosting fixed point (`/health` must not touch the database; Neon 100 CU-hours).

## Options

- O1 **Token.** (a) JWT bearer, HS256, signed with a server secret, in the `Authorization` header (rec.: what
  USER-2 says, works the same from Angular, curl and the OpenAPI doc, nothing stored server-side). (b) Cookie
  auth: safer against XSS but needs antiforgery for every write, more to explain.
- O2 **Base path.** (a) `/api/...`, no version (rec.: the same host serves Angular, so `/api` separates the two;
  uInsure had no prefix because it had no UI). (b) `/api/v1/...`: versioning with one client is YAGNI.
- O3 **Pagination.** (a) `page` + `pageSize`, response `{items, page, pageSize, totalCount}` (rec.: matches a
  paged table, one `COUNT`, explainable). (b) Keyset cursors: better for huge logs, not this size.
- O4 **Action success code.** (a) Action sub-resources (`/cancellation`, `/retirement`, …) return 200 with the
  updated parent (rec.: one shape for the UI to re-render; the action isn't separately addressable).
  (b) 201 as uInsure did for `/cancellation`.
- O5 **Member touching someone else's booking.** (a) 403 `Forbidden` for reads and writes alike (rec.: matches
  architecture C4's ownership step; a v7 GUID carries 74 random bits, so 403 reveals little). (b) 404 for reads only.
- O6 **OpenAPI exposure.** (a) Serve `/openapi/v1.json` in every environment, no UI package (reviewers can
  load it into any viewer; nothing sensitive in it). (b) Development only, as the template does. (c) (a) plus a
  Scalar reference page at `/docs` *(David's pick, Q11)*.

## Recommendation

O1a, O2a, O3a, O4a, O5a, O6c (David, Q11). Port uInsure's error path unchanged apart from 403 and `alternatives`. Run rule
checks before the overlap check, so a 409 BOOK-1 only happens on an otherwise valid request and its
alternatives are worth offering.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

- [ ] D1 JWT bearer (O1a) · [ ] D2 `/api`, no version (O2a) · [ ] D3 page/pageSize (O3a) · [ ] D4 200 + parent on
  actions (O4a) · [ ] D5 403 for others' bookings (O5a) · [ ] D6 OpenAPI public, no UI (O6a)

## Contract

### C1 Conventions [stable]

1. Base path `/api`. No version. Path segments lowercase kebab-case, collections plural nouns.
2. JSON camelCase (System.Text.Json web defaults). Enums are strings spelled as the C# names
   (`JsonStringEnumConverter(allowIntegerValues: false)`).
3. Instants are RFC 3339 with an explicit offset; the API always writes UTC with `Z`
   (`"2026-11-20T14:00:00Z"`). An instant sent without an offset is a 400 (custom `DateTimeOffset` converter).
4. Filter dates (`from`, `to` on history, activity, utilisation) are `YYYY-MM-DD` office-local dates
   (Europe/London); `from` inclusive, `to` inclusive. Bookings are half-open `[start, end)`.
5. Ids are GUIDs in the path. A malformed GUID in a path is 404 (route constraint `{id:guid}`).
6. Request bodies ≤ 64 KB (Kestrel `MaxRequestBodySize`); larger → 413.

### C2 Errors [stable] (API-2)

1. Every 4xx/5xx is `application/problem+json` (`AddProblemDetails`, `UseExceptionHandler`,
   `UseStatusCodePages`). Every problem carries `traceId` (`Activity.Current?.Id ?? HttpContext.TraceIdentifier`)
   and `instance` = request path.
2. Rule failures go through `Api/Errors/ResultExtensions.cs::ToProblem(this ControllerBase, IReadOnlyList<RuleViolation>)`
   and `Api/Errors/ProblemCatalog.cs`, ported from uInsure. The catalog is the **one** place a rule ID gets its
   title and type, and a kind gets its status: `NotFound` 404, `Forbidden` 403, `Conflict` 409, `BusinessRule` 422.
3. `type` = `/problems/{rule-id-lowercase}` (e.g. `/problems/con-4`). Non-rule problems use fixed slugs:
   `/problems/unauthenticated`, `/problems/rate-limited`, `/problems/assistant-unavailable`,
   `/problems/assistant-daily-cap`, `/problems/idempotency-key-reused`, `/problems/idempotency-key-in-progress`.
4. A 409 or 404 has one violation. A 422 lists **every** violation in rule-ID order in `violations[]` (present
   even with one entry); top-level `ruleId` is the first; `detail` is that violation's message when there is one,
   else `"N rules failed."`. With one violation its extensions sit at the top level. Every violation's `detail`
   says what went wrong **and** how to fix it, using the request's own values; the UI shows it verbatim. Where a
   screen shows the words, C2.8 pins them.
5. **BOOK-9 `alternatives[]`.** On `POST /api/bookings` and `PUT /api/bookings/{id}`: always present (maybe empty)
   on a 409 BOOK-1; present on a 422 when every violation is one of CON-4, CON-5, CON-6, CON-7. Each item:
   `{ "kind": "SameResourceOtherTime" | "OtherResourceSameTime", "resourceId", "resourceName", "start", "end", "seats" }`.
   At most 3 of each kind: the nearest free slots of the same length on the same resource that office day, then
   free resources of the same type with ≥ the attendees and every feature asked for (the C8.4 search). Each
   alternative is re-checked against every rule **for this user** before it is offered, so accepting it succeeds
   unless someone books it first.
6. 400 shape errors are `ValidationProblemDetails` with `errors{}` keyed by JSON path
   (`Api/Errors/ValidationProblems.cs`, ported) and **no** `ruleId`. This includes unknown JSON fields
   (`UnmappedMemberHandling.Disallow`), unknown query parameters (an action filter, as uInsure), integer or
   unknown enum values, missing required fields, wrong types, `pageSize` out of range (API-3).
7. 500: generic title and detail, details in logs only.
8. **Signed words (F3/10; David, 2026-11-18).** Where a signed screen state or a fixture variant
   (`docs/design/fixture/variants/*.json`) shows a problem's `title` or `detail`, the API sends those words exactly,
   with the request's own values in place of the fixture's. Every problem body a screen shows or a web test mocks is
   a row here, and web tests mock only these words. A new problem a screen shows adds its row before it is built.

   | Problem | `title` | `detail` |
   |---|---|---|
   | 401 sign-in (C3.5) | `Not signed in` | `Email or password not recognised` |
   | 409 USER-1, `POST`/`PUT /api/users` | `Email already used` | `{email} is already used by another user. Enter a different email.` ({email} = the request's email, trimmed) |
   | 409 RES-1, `POST`/`PUT /api/resources` | `Name already used` | `A resource called {name} already exists. Choose another name.` ({name} = the request's name, trimmed) |
   | 403 USER-2, wrong role (C3.4) | `Not allowed` | `Your role can't use this route. Sign in as an Admin to continue.` (a screen's forbidden state shows its own signed line instead, web-architecture C7) |
   | 403 USER-3, a write by a deactivated user (C3.5) | `Not allowed` | `Your account is deactivated, so it can't make changes. Sign in with an active account to continue.` |
   | 409 USER-3, `POST /api/users/{id}/deactivation` | `Conflict` | `{name} is already deactivated, so nothing changed. Pick an active user to deactivate.` |
   | 422 USER-3, own deactivation (C8.2) | `Rule not met` | `You can't deactivate your own account, {name}. Ask another admin to deactivate it.` |
   | 422 USER-1, own demotion (C8.2) | `Rule not met` | `You can't change your own role from Admin to Member, {name}. Ask another admin to change it.` |
   | 409 RES-2, `POST /api/resources/{id}/retirement` | `Conflict` | `{name} is already retired, so nothing changed. Pick a resource that is still active.` |
   | 409 BOOK-1, `POST /api/bookings`, `PUT /api/bookings/{id}` | `Resource already booked` | `{resource} is booked {slot} (including a {buffer} min buffer). Pick another time or another room.` ({slot} = the clashing row's own slot in London time, `14:00–15:00 on 24/11/2026`, or `24/11/2026 22:00–25/11/2026 02:00` across days; fixture `clash-409`) |
   | 409 BOOK-1, `POST /api/resources/{id}/blocks` with `cancelClashes: false` | `Bookings clash with the block` | `1 booking on {resource} clashes with this block. Cancel it with the block's reason, or pick another period.`, or `{n} bookings on {resource} clash with this block. Cancel them with the block's reason, or pick another period.` (fixture `block-res5`) |
   | 409 BOOK-4, `POST /api/bookings/{id}/cancellation` twice | `Booking already cancelled` | `This booking was already cancelled, so nothing changed.` (fixture `already-cancelled-409`) |
   | 409 RES-5, `PUT /api/bookings/{id}` on a block | `Conflict` | `This is a block on {resource}, so it can't be changed. Cancel the block to lift it, then add a new block for the new period.` (F4/8) |
   | 422 BOOK-4, an admin cancels another's booking without a reason | `Rule not met` | `A reason is needed to cancel someone else's booking. Add the reason and try again.` |
   | 403 BOOK-4, another user's booking (get, change, cancel) | `Not allowed` | `This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.` ({verb} = `view`, `change`, `cancel` or `download the invite for`) |
   | 422 BOOK-2, one violation each | `Rule not met` | `The start {at} has already passed. Choose a start from now on.` · `The booking ends at {end}, which is not after its start at {start}. Choose an end after the start.` (a block: `The block ends at …`) · `The start {at} is not on the 15-minute grid. Choose a start at :00, :15, :30 or :45.` · the same for `The end {at}` ({at} = London `24/11/2026 14:10`) |
   | 422 RES-2, a booking or block on a retired resource | `Rule not met` | `{name} is retired, so it can't be booked. Pick a resource that is still active.` |
   | 422 RES-1 attributes, one violation each | `Rule not met` | `A {type} needs at least 1 seat; none was given.` or `…; {seats} was given.`, then ` Give its seats as a whole number of 1 or more.` · `A {type} has no seats, but {seats} was given. Remove the seats.` · `A {type} has no features, but {features} was given. Remove the features.` · `A {type} needs a plate. Give its number plate.` · `A {type} has no plate, but "{plate}" was given. Remove the plate.` |
   | 422 CON-1, `POST`/`PUT /api/bookings` (F5, David 2026-11-20) | `Booking too long` | `{asked} h asked; {resource} allows at most {most} h. Shorten the booking or pick another room.` |
   | 422 CON-2, a booking's own notice | `Too little notice` | `{resource} needs {notice} h notice; this starts in {in} h. Pick a later start.` |
   | 422 CON-2, catering notice (RES-4) | `Too little notice` | `Catering needs {notice} h notice; this meeting starts in {in} h. Remove the catering or move the meeting.` |
   | 422 CON-3 | `Too far ahead` | `{resource} can be booked up to {days} days ahead; {date} is further. Pick an earlier date.` |
   | 422 CON-4 | `Outside booking hours` | `{resource} can be booked {window}; {slot} ends outside it. Move it inside those hours.` ({window} as CON-10 words it; {slot} in London time. Fixture `overflow`'s "runs outside it" is a known difference) |
   | 422 CON-5, attendees or catering headcount | `Too many people` | `{n} people asked; {resource} seats {seats}. Pick a larger room or invite fewer people.` |
   | 422 CON-6 | `Drivers only` | `{resource} can be booked by drivers only, and {user} is not marked as a driver. Ask an admin to mark you as a driver, or book a room.` ({user} = the for user's name) |
   | 422 CON-8 | `Booking limit reached` | `{user} already has {count} future {type} bookings, the most allowed. Cancel one, or pick another day.` |
   | 422 RES-4, a retired catering item | `Rule not met` | `{item} is no longer on the menu. Pick another item.` |
   | 422 RES-4, catering on a booking that is not a room | `Rule not met` | `Catering goes with a room booking, not a {type}. Remove the catering.` |
   | 409 CON-9, approval or rejection of a booking that is not pending | `Conflict` | `This booking is {status}, so it can't be approved or rejected. Only a pending booking can.` |
   | 409 RES-4, `POST /api/catering-items/{id}/retirement` twice | `Conflict` | `{item} is already retired, so nothing changed.` |
   | CON-11 preview violations | — | the same rows' details, with the proposed values. A single violation's top-level `detail` is its own message (C2.4); fixture `car-422`'s "1 rule failed." is a known difference. Fixture `overflow`'s BOOK-2 "ends on another day" has no rule behind it and is dropped from that state |
   | 409 BOOK-7, `POST /api/bookings/{id}/check-in` twice (F8, David 2026-11-22) | `Already checked in` | `You checked in to {resource} at {at}, so nothing changed.` ({at} = `checkedInAt` in London time, HH:mm) |
   | 422 BOOK-7, check-in too early | `Check-in not open yet` | `Check-in for {resource} opens at {opens}, 15 min before the start. Check in from then.` ({opens} = start − 15 min, London HH:mm) |
   | 422 BOOK-7, check-in too late | `Check-in closed` | `Check-in for {resource} closed at {closes}, 15 min after the start. Book it again if you still need it.` ({closes} = start + 15 min, London HH:mm) |
   | 422 BOOK-7, check-in on a car | `Rule not met` | `{resource} is a car, and only room bookings are checked in. Nothing to do.` |
   | 422 BOOK-7, check-in on a booking that is not Confirmed | `Rule not met` | `This booking is {status}, so it can't be checked in. Only a confirmed booking can.` ({status} = `pending`, `cancelled`, `rejected` or `released`; a Block is the same row with `a block` for `{status}`) |
   | 403 BOOK-4, check-in on another user's booking | `Not allowed` | `This booking belongs to someone else, so only its booker can check in to it.` |

**409 example** (BOOK-1):
```json
{ "type": "/problems/book-1", "title": "Resource already booked", "status": 409,
  "detail": "Room 3 is booked 14:00–15:00 on 20/11/2026 (including a 0 min buffer). Pick another time or another room.",
  "instance": "/api/bookings", "ruleId": "BOOK-1",
  "conflict": { "start": "2026-11-20T14:00:00Z", "end": "2026-11-20T15:00:00Z" },
  "alternatives": [ { "kind": "SameResourceOtherTime", "resourceId": "…", "resourceName": "Room 3",
                      "start": "2026-11-20T15:00:00Z", "end": "2026-11-20T16:00:00Z", "seats": 8 } ],
  "traceId": "00-…" }
```
**422 example** (CON-1 and CON-4):
```json
{ "type": "/problems/con-1", "title": "Booking too long", "status": 422, "detail": "2 rules failed.",
  "instance": "/api/bookings", "ruleId": "CON-1",
  "violations": [ { "ruleId": "CON-1", "detail": "5 h asked; Room 3 allows at most 4 h. Shorten the booking or pick another room." },
                  { "ruleId": "CON-4", "detail": "Room 3 can be booked Mon–Fri 08:00–19:00; 18:00–23:00 ends outside it. Move it inside those hours." } ],
  "traceId": "00-…" }
```
No `alternatives` here: CON-1 is not in C2.5's list, because another slot or resource wouldn't fix a too-long booking.

### C3 Auth [stable] (USER-2, USER-3)

1. JWT bearer, HS256, key from config `Auth:SigningKey` (env `Auth__SigningKey`, ≥ 32 bytes, Render secret).
   Lifetime `Auth:TokenHours` (8), no refresh: on 401 the Angular app returns to sign-in. Claims: `sub` (user id),
   `name`, `role` (`Admin | Member`). Issuer and audience `aries-bookings` (architecture C9).
2. Passwords hashed with ASP.NET Core `PasswordHasher<T>`. Seeded demo accounts only (no sign-up).
3. Every `/api` route requires a token except `POST /api/sessions`, `GET /api/demo-accounts`,
   `POST /api/demo-sessions`. Admin-only routes use `[Authorize(Roles = "Admin")]`.
4. No or bad token → **401** `/problems/unauthenticated`, `ruleId: "USER-2"`. Wrong role → **403**
   `/problems/user-2`, `ruleId: "USER-2"`. (The 401/403 come from the JWT handler's challenge/forbid; a
   `JwtBearerEvents` hook writes them as problem details.)
5. Deactivated user (USER-3): sign-in → 401, the same body as a wrong password (no account probing). For an unknown
   email, a wrong password and a deactivated user alike, the body is `/problems/unauthenticated`, `ruleId: "USER-2"`,
   `detail: "Email or password not recognised"`, the signed sign-in screen's summary title, word for word. The
   how-to-fix line ("Check your email and password, then sign in again") is the screen's own list item, so the detail
   does not repeat it (F3/4). A token
   issued before deactivation still reads, but every write use case re-loads the actor and refuses with 403
   `ruleId: "USER-3"` (Services, not a middleware).
6. Channel (AUDIT-1): the Angular app sends `X-Client: web` on every call → `Channel.Ui`; without it, `Channel.Api`
   (architecture C8). The assistant sets `Channel.Assistant` itself; a client header can't claim it.
7. Demo picker: `Demo:PickerEnabled` (true in the live app, the point of the demo). When false, the two demo
   routes return 404.
8. Rate limit (built-in middleware, per client IP): `POST /api/sessions` and `POST /api/demo-sessions` 10 per
   minute → 429 `/problems/rate-limited` + `Retry-After`. The assistant's per-user limit is in assistant.spec.

### C4 Status codes and evaluation order [stable]

| Status | When |
|---|---|
| 200 | read; update (`PUT`); action sub-resource (returns the updated parent, O4a) |
| 201 | create, with `Location` and the created body |
| 204 | not used |
| 400 | shape (C2.6), no `ruleId` |
| 401 / 403 | C3 |
| 404 | unknown id |
| 403 (ownership) | a Member acting on, or reading, another user's booking (`Forbidden`, BOOK-4 / USER-2) |
| 409 | state conflicts: USER-1 duplicate email, RES-1 duplicate name, BOOK-1 overlap, BOOK-4 already cancelled, USER-3 already deactivated, RES-2 already retired, RES-5 changing a block (F4/8), CON-9 approving or rejecting a booking that is not pending, RES-4 retiring a catering item already retired (F5, David 2026-11-20); an `Idempotency-Key` still in progress (C11) |
| 413 / 429 / 500 | C1.6, C3.8, C2.7 |
| 422 | every other numbered rule, all at once: BOOK-2, BOOK-3 (CON-1..8), BOOK-4 missing admin reason, RES-2 booking a retired resource, RES-4 catering rules, USER-3 own deactivation and USER-1 own demotion (C8.2) (USER-3 on a write is 403, C3.5); an `Idempotency-Key` reused with a different body (C11) |
| 503 | assistant without a key or OpenAI unreachable (assistant.spec) |

Order per request (each step returns on failure; architecture C4): 400 shape → 401 → 403 role → idempotency on
the C11 routes (400 bad key, replay, 409 in progress, 422 reused) → 404 → 403
ownership → 409 state conflict (already cancelled, duplicate) → 422 all rules → 409 BOOK-1 overlap (with
alternatives).

### C5 Naming rules [stable] (API-1)

1. Nouns only; standard verbs: `GET` read, `POST` create, `PUT` replace the editable fields.
2. A non-CRUD action is a **singular sub-resource noun** created by `POST`: `/cancellation`, `/retirement`,
   `/deactivation`, `/check-in`, `/approval`, `/rejection`, `/confirmation`. A second `POST` to a one-time action
   is 409.
3. A safe computation that needs a body (a preview) is `POST` to a `*-previews` collection; it persists nothing
   and returns 200.
4. No `DELETE`: nothing is deleted (USER-3, RES-2, AUDIT-1).

### C6 Health [stable]

`GET /health` (outside `/api`, anonymous, not rate-limited, not in OpenAPI) → 200 `{"status":"ok"}`. It touches
**no** database, no `DbContext`, no EF health check: it proves the process is up. A test asserts it answers 200
with the connection string pointing at a closed port. `/health/ready` (architecture) checks the database and is
never pinged.

### C7 OpenAPI [stable] (API-1)

`Microsoft.AspNetCore.OpenApi` (10.0.x, pinned by architecture): `builder.Services.AddOpenApi()`,
`app.MapOpenApi()` in **every** environment → `GET /openapi/v1.json`, with a bearer security scheme added by a
document transformer. Controllers declare `[ProducesResponseType]` for each success and each problem status
they return, so the document lists them. `Scalar.AspNetCore` (pinned by architecture C12) serves the API reference
at `GET /docs` over that document, in every environment, anonymous (Q11). The README links both on the live app.

### C8 Routes [F2] = stable now; the rest is draft until confirmed after F1

Roles: **Anon**, **Any** (signed in), **Admin**, **Owner/Admin** (the booker, or an admin).

**C8.1 Sessions and me (USER-2)**
| Route | Who | Success | Errors |
|---|---|---|---|
| `POST /api/sessions` `{email, password}` [F2] | Anon | 201 `Session` | 400, 401 bad credentials or deactivated, 429 |
| `GET /api/demo-accounts` [F2] | Anon | 200 `[{userId, name, role}]` | 404 demo off |
| `POST /api/demo-sessions` `{userId}` [F2] | Anon | 201 `Session` (only for seeded demo users) | 400, 404, 429 |
| `GET /api/me` [F2] | Any | 200 `User` | 401 |

**C8.2 Users (USER-1, USER-3)** — Admin
| Route | Success / errors |
|---|---|
| `GET /api/users?search=&role=&active=&page=&pageSize=` | 200 `Page<User>` |
| `POST /api/users` `{name, email, role, isDriver}` (`Idempotency-Key`, C11) | 201 `User`, `Location`; 409 USER-1 (title and detail per C2.8) |
| `GET /api/users/{id}` | 200 `User`; 404 |
| `PUT /api/users/{id}` `{name, email, role, isDriver}` | 200; 409 USER-1 (title and detail per C2.8); 422 USER-1 when `{id}` is the signed-in admin and the role changes from Admin to Member (C2.8). Any other change to your own account (name, email, driver flag, role kept Admin) is 200, and an admin may change another admin's role (David, 2026-11-18) |
| `POST /api/users/{id}/deactivation` `{reason}` (required: missing or blank is 400 naming `reason`, as for retirement; David, 2026-11-18) | 200 `User`; 409 USER-3; 422 USER-3 when `{id}` is the signed-in admin's own account (C2.8). An admin may deactivate another admin (David, 2026-11-18) |

**C8.3 Resources, blocks, catering (RES-1, RES-2, RES-4, RES-5)**
| Route | Who | Success / errors |
|---|---|---|
| `GET /api/resources?type=&location=&includeRetired=&page=&pageSize=` [F2] | Any (members never see retired) | 200 `Page<Resource>` |
| `GET /api/resources/{id}` | Any | 200 `Resource`; 404 |
| `POST /api/resources` `{name, type, location, description, seats, features, plate}` (`Idempotency-Key`, C11) | Admin | 201 `Resource`; 409 RES-1 (title and detail per C2.8) |
| `PUT /api/resources/{id}` `{name, location, description, seats, features, plate}` (the editable fields the signed admin-resource form shows; the type is set on create and is not in this body, so a `type` field is an unknown field and a 400, C2.6; F3/8) | Admin | 200 `Resource`; 409 RES-1 (title and detail per C2.8) |
| `POST /api/resources/{id}/retirement` `{reason}` | Admin | 200 `{resource, affectedBookings: Booking[]}`; 409 RES-2 |
| `POST /api/resources/{id}/blocks` `{start, end, reason, cancelClashes}` (`Idempotency-Key`, C11) | Admin | `cancelClashes: false` (default) with clashes: 409 BOOK-1 listing `clashingBookings[]`, nothing written. `true`: 201 `{block: Booking, clashingBookings: Booking[]}`, those bookings cancelled with the block's reason in the same transaction (RES-5, data-model C5); 422 BOOK-2 |
| `GET /api/catering-items` | Any | 200 `CateringItem[]` (active only for members) |
| `POST /api/catering-items`, `PUT /api/catering-items/{id}`, `POST /api/catering-items/{id}/retirement` | Admin | 201 / 200; the retirement body is `{reason?}`, reason optional (the signed catering-items region has no reason field; F5, David 2026-11-20) |

A block is a booking of kind `Block` (RES-5); it is lifted with `POST /api/bookings/{id}/cancellation` and is never changed. `PUT /api/bookings/{id}` on a block, active or not, is 409 `ruleId: "RES-5"`, title `Conflict`, detail `This is a block on {resource}, so it can't be changed. Cancel the block to lift it, then add a new block for the new period.` ({resource} = the block's resource name). It is checked after 404 and 403 ownership and before any other 409 or 422, with no `alternatives`, nothing written and no audit entry (F4/8).

**C8.4 Availability search (RES-3, UTIL-4 nudge)**
`GET /api/availability?type=&start=&end=&attendees=&features=` — Any → 200 `AvailabilityResult[]`: only
resources free for `[start, end)` and allowed for this user (every CON rule passes). Sorted by seats ascending.
`features` is comma-separated enum names (`Screen,VideoConference,Whiteboard`). Each result:
`{resource, rules: RuleText[], smallerAlternative: ResourceSummary | null}`; `smallerAlternative` is set when
`attendees ÷ seats < 0.5` (fewer than half the resource's seats, as data-model C9 step 5) and a smaller free, allowed
resource fits (UTIL-4). At exactly half (2 of 4, 3 of 6, 4 of 8, 6 of 12) it is null.

**C8.5 Rules and constraints (CON-1..11)**
| Route | Who | Success / errors |
|---|---|---|
| `GET /api/resources/{id}/rules` | Any | 200 `RuleText[]`: `[{ruleId, text}]`, e.g. `{ "ruleId": "CON-1", "text": "Max 4 h" }`, read from the same typed constraints the domain checks, only those that apply to this user (CON-10) |
| `GET /api/resources/{id}/constraints` | Admin | 200 `ConstraintSet` |
| `PUT /api/resources/{id}/constraints` | Admin | 200 `ConstraintSet`; 422 on an invalid value |
| `GET`/`PUT /api/resource-types/{type}/constraints` | Admin | the type defaults, same shapes |
| `POST /api/resources/{id}/constraint-previews` body `ConstraintSet` | Admin | 200 `{brokenBookings: [{booking, violations: [{ruleId, detail}]}]}`, nothing saved (CON-11) |
| `POST /api/resource-types/{type}/constraint-previews` body `ConstraintSet` | Admin | 200, the same shape: every resource of the type whose effective set takes the type default for a kind, checked with the proposed set (CON-11; F5, David 2026-11-20) |
| `GET /api/resource-types/{type}/rules?start=&end=` | Any | 200 `RuleText[]` of the type defaults (CON-10). `start` and `end` are optional. Send both or neither: one alone is 400 naming the missing one, and both are validated as C8.4's are. With no slot every item is `{ruleId, text}`. With a slot, the CON-4 item also carries `outside` (bool): the domain's own CON-4 check of `[start, end)` against the type's default window (open days, Europe/London, a midnight close joins the next open day). It also carries `opens` and `closes` (`HH:mm` London) of that window on the start's London day, both null when that day is closed. A type with no CON-4 default has no CON-4 item. Find's out-of-hours line shows only when the availability search is empty and this item says `outside: true`. It draws its strip from `opens` and `closes` and never reads times out of `text` (web-architecture C4.3; F5/4) |

`ConstraintSet` fields are owned by data-model (one optional field per CON rule).

**C8.6 Bookings (BOOK-1..10, UTIL-2)**
| Route | Who | Success / errors |
|---|---|---|
| `GET /api/bookings?resourceId=&userId=&type=&status=&kind=&from=&to=&startsAfterNow=&sort=&page=&pageSize=` | Any; members get their own only (a `userId` other than self → 403) | 200 `Page<Booking>`. `sort` = `start` (default for upcoming) or `-start`. Includes cancelled, with who and why (UTIL-2, BOOK-6). `status` is a comma-separated list of C9 `Booking.status` wire values: `Active` (stored Confirmed), `Pending`, `Cancelled` (stored Cancelled, Rejected or Released). A row matches when its wire status is in the list; any other value is 400 naming `status`. data-model C2's 'Active' (Pending and Confirmed, the rows that hold a slot) is asked for as `status=Active,Pending`. `startsAfterNow=true` keeps only rows whose start is after the API's own clock (`TimeProvider`, read once per request), the same bound `affectedBookings` uses; it combines with `from` and `to` (all apply). `false` or absent means no such bound, and any other value is 400 naming `startsAfterNow`. RES-2's retire preview sends `status=Active,Pending&startsAfterNow=true&sort=start` and no `from`, so it lists the same bookings that `POST /api/resources/{id}/retirement` returns in `affectedBookings`. Both mean 'future' as 'starts after now': a booking that started earlier today, ended or still running, is in neither (F4/4, F4/10) |
| `GET /api/bookings/{id}` | Owner/Admin | 200 `Booking`; 403; 404 |
| `POST /api/bookings` `{resourceId, start, end, attendees, title, catering?, forUserId?}` (`Idempotency-Key`, C11) | Any (`forUserId` Admin only, BOOK-10) | 201 `Booking`, `Location`; 409 BOOK-1 + alternatives; 422 + violations (+ alternatives per C2.5) |
| `PUT /api/bookings/{id}` same body minus `resourceId`, `forUserId` | Owner/Admin | 200; same errors, the booking itself ignored in the overlap (BOOK-5) |
| `POST /api/bookings/{id}/cancellation` `{reason?}` | Owner/Admin (reason required when an admin cancels another's) | 200 `Booking`; 409 BOOK-4 already cancelled; 422 BOOK-4 no reason |
| `POST /api/bookings/{id}/check-in` | Owner | 200 `Booking` with `checkedInAt` set; 403 BOOK-4 another user's booking; 404; 409 BOOK-7 already checked in (C5.2); 422 BOOK-7 outside the window, not a room, or not Confirmed (BOOK-7, COULD; C8.6.1) |
| `POST /api/bookings/{id}/approval`, `/rejection` `{reason}` | Admin | 200 (CON-9, COULD) |
| `GET /api/bookings/{id}/calendar-invite` | Owner/Admin | 200 `text/calendar`; 403 BOOK-4 another user's booking; 404, a Block included (BOOK-8, COULD; C8.6.2) |

`catering` = `{itemId, headcount, notes}` (RES-4). COULD routes are built only if their node survives the cut order.

**C8.6.1 Check-in and auto-release (BOOK-7, COULD)** (amended 2026-11-21, F8, David: "Yes, as proposed")
1. **Window.** Check-in is open from 15 minutes before a booking's start to 15 minutes after it, both inclusive,
   on the API's clock (`TimeProvider`). Only a `Booking` (not a `Block`) on a **room**, with stored status
   `Confirmed`, can be checked in. "Owner" here is the booking's `forUser` or its booker.
2. **Check-in.** Sets `checked_in_at` to now and writes one `booking.checked_in` activity entry (AUDIT-1, the
   request's channel), in the same transaction. A second check-in is 409 BOOK-7 (C5.2). Too early, too late, a car,
   or a booking that is not `Confirmed` is 422 BOOK-7, its `detail` saying which in plain words.
3. **Auto-release.** A hosted background service runs once a minute on `TimeProvider`, starting one interval after
   the host starts (never at start-up). Each run, every `Confirmed` room `Booking` with `checked_in_at` null that is
   **still running** — start + 15 minutes < now < end, strictly on both sides, so a check-in at exactly start + 15
   minutes still wins and a booking that has ended is history and is never touched (amended 2026-11-21, F8, David:
   "Only bookings still running (Recommended)") — is set to `Released`: its slot is
   free (it no longer holds the slot, data-model C2), its open catering orders are cancelled with it, and one
   `booking.released` entry is written per booking, channel `System`, no actor, in the same transaction. Car bookings
   are never released. A run that finds nothing writes nothing; a booking released once is never released again.
4. **Wire.** `Booking.status` for a released row stays `Cancelled` (C9's mapping of stored `Released`, so the
   C8.6 `status` filter is unchanged); C9 adds `Booking.releasedAt`, the release instant or null, beside
   `Booking.checkedInAt`. A released booking's `cancelledAt`, `cancelledBy` and `cancelReason` stay null, so the
   screens tell "Released 10:30: not checked in" from a cancellation by `releasedAt` alone.

**C8.6.2 Calendar invite (BOOK-8, COULD)** (amended 2026-11-21, F8, David: "Yes, as proposed")
1. `GET /api/bookings/{id}/calendar-invite` answers `text/calendar; charset=utf-8` with
   `Content-Disposition: attachment; filename="aries-booking-<id>.ics"`. It is mocked: nothing is sent anywhere.
2. The body is one `VCALENDAR` (`VERSION:2.0`, `PRODID:-//Aries bookings//EN`, `METHOD:PUBLISH`, CRLF line
   endings, lines folded at 75 octets) holding one `VEVENT`: `UID:<id>@aries-bookings`, `DTSTAMP` now,
   `DTSTART` and `DTEND` the booking's start and end in UTC (`yyyyMMddTHHmmssZ`), `SUMMARY:<title> · <resource
   name>` (just the resource name when there is no title), `LOCATION:<resource name>, <resource location>`, and
   `STATUS:CONFIRMED` for Confirmed, `TENTATIVE` for Pending, `CANCELLED` for Cancelled, Rejected or Released.
   Text values are escaped per RFC 5545 (`\\`, `\;`, `\,`, `\n`).
3. A `Block` is 404 (it has no invitee); another member's booking is 403 BOOK-4; an admin may download any booking's.

**C8.7 Utilisation (UTIL-1, UTIL-3, UTIL-4)** — Admin
- `GET /api/utilisation?from=&to=&type=&resourceId=` → 200 `[{resourceId, resourceName, type, availableHours,
  bookedHours, utilisation, seatUtilisation, bookingCount}]`. `utilisation` = booked ÷ available inside CON-4's
  window, cancelled excluded; `seatUtilisation` = Σ(attendees × hours) ÷ Σ(seats × hours), null for no bookings.
  Ratios are numbers 0–1, 3 dp. Range ≤ 366 days, else 400.
- `GET /api/utilisation/insights?from=&to=&type=` → 200 `{mostUsed: [], leastUsed: [], peakHours: [{dayOfWeek,
  hour, bookedHours}], halfEmpty: []}`; lists hold up to 5 utilisation rows; `halfEmpty` = utilisation ≥ 0.5 and
  seatUtilisation < 0.5 (UTIL-4's "always booked, half empty").

**C8.8 Activity (AUDIT-2)**
`GET /api/activity-entries?userId=&entityType=&entityId=&action=&channel=&from=&to=&page=&pageSize=` — Any;
members get their own entries only (another `userId` → 403). Newest first. 200 `Page<ActivityEntry>`.
`ActivityEntry` = `{id, at, actor: {id, name}, onBehalfOf: {id, name} | null, action, entityType, entityId,
entityLabel, changes: [{field, before, after}], reason, channel, assistantPrompt}`. A booking or resource page
links here with `entityId` set.

**C8.9 Assistant** — routes and payloads owned by assistant.spec (`/api/assistant/status`,
`/api/assistant/conversations`, `…/conversations/{id}/messages`, `/api/assistant/proposals/{id}/confirmation`,
`…/rejection`). They follow C1–C5; the confirmation route also follows C11.

### C9 Shapes (draft; field lists confirmed against the screens after F1)

- `Session` = `{accessToken, expiresAt, user: User}`.
- `User` = `{id, name, email, role, isDriver, active}`.
- `Resource` = `{id, name, type, location, description, seats, features[], plate, retired}` (`features` rooms only,
  `plate` cars only, else null).
- `Booking` = `{id, kind: Booking|Block, status: Active|Pending|Cancelled, resource: ResourceSummary, start, end,
  attendees, title, catering, bookedFor: {id, name}, bookedBy: {id, name}, cancelledAt, cancelledBy, cancelReason,
  createdAt}`.
- `Page<T>` = `{items: T[], page, pageSize, totalCount}`; `page` from 1, `pageSize` default 25, max 100 (API-4).
- No entity is serialised; DTOs live in `Aries.Bookings.Api/Contracts/` and map explicitly.

**Amendment AC, 2026-11-18 (confirmed against the signed screens, D4).** C8's routes cover every signed screen's
data and stand as written. C9 adds and sharpens these shapes, each named by the screen region that shows it:
- `ResourceSummary` = `{id, name, type, seats, plate}`: "People / seats" in book, booking, my-bookings,
  admin-bookings and admin-resource's retire and preview lists; the plate in my-bookings.
- `Booking.catering` = `{itemId, itemName, headcount, notes, status}` or null: booking.booking-detail and cancel
  name the item ("Sandwich platter for 10"); `status` is the order's own (data-model `CateringOrder`).
- `Booking.cancelledBy` = `{id, name}` or null: admin-bookings "Cancelled by". `Booking.checkedInAt` (BOOK-7,
  COULD) is set by `POST /api/bookings/{id}/check-in` and null otherwise: my-bookings.check-in.
  `Booking.releasedAt` (BOOK-7, COULD) is the instant the C8.6.1 job released it, null otherwise: the released
  states of my-bookings and booking.
- `CateringItem` = `{id, name, description, retired}`: admin-resources.catering-items ("Status", "Retire").
- `AvailabilityResult` and `RuleText` are as C8.4 and C8.5 give them; `ConstraintSet` stays data-model's.

### C10 What derives from this

1. Integration tests (`tests/Aries.Bookings.Api.Tests`, real Postgres via Testcontainers, `FakeTimeProvider`):
   one test per row of C4's status table per route group, each `[Trait("Rule", "<ID>")]`; error tests assert
   status, `application/problem+json`, `type`, `ruleId`, `violations[]`, `alternatives[]`.
2. A route-table test reads `/openapi/v1.json` and asserts every C8 route is present with its statuses.
3. QA (SIGN-1) runs the Postman collection against the local app as a smoke check (e2e C3); the `live`
   environment is for David by hand.

### C11 Idempotency-Key [stable] (API-5)

1. **Routes:** `POST /api/bookings`, `POST /api/resources/{id}/blocks` (the block create), `POST /api/users`,
   `POST /api/resources`, `POST /api/assistant/proposals/{id}/confirmation`. No other route reads the header.
2. **Header:** `Idempotency-Key: <1–64 chars of A–Z a–z 0–9 ->`, optional. The Angular app always sends one (a fresh
   UUID per create attempt, the same one on a retry of that attempt); curl and tests may leave it out, and then the
   request runs normally. A malformed key → 400 (`errors{"Idempotency-Key"}`, no `ruleId`).
3. **Scope:** a key belongs to the signed-in user (`sub`). It covers one request: method + path + body.
4. **Same key, same request, first one succeeded (2xx):** the stored first response is returned (same status,
   body and `Location`), plus `Idempotent-Replayed: true`. Nothing runs again, so no second write and no 409.
5. **Same key, different body or route:** 422 `/problems/idempotency-key-reused`, title "Idempotency key reused",
   detail "This Idempotency-Key was already used for a different request. Send a new key.", `ruleId` `API-5`
   (David, 2026-11-18: every refusal names its rule).
6. **Same key while the first is still running:** 409 `/problems/idempotency-key-in-progress`, `Retry-After: 2`.
7. **First one refused (4xx) or failed (5xx):** nothing is stored; the same key may be sent again and the request
   is checked afresh (it wrote nothing the first time).
8. **Expiry:** a stored response is kept 24 h, then the key is forgotten (data-model C12). The OpenAPI document
   declares the header on these five operations.
9. UX-2 (busy, disabled controls while a write is in flight) needs nothing else from the API. Optimistic
   concurrency on updates stays `xmin` → 409 `/problems/concurrency` (architecture C5.4).
10. Tests: per route, a repeat with the same key and body returns the first body with `Idempotent-Replayed` and the
    table holds one row; a different body → 422; each `[Trait("Rule", "API-5")]`.

## Open questions

- Decided by David, 2026-11-17 (Q10): C8/C9 are confirmed after F1 as their own short step (AC): one diff to this
  spec, David reads it, and F3 doesn't start until it's committed.
- Decided by David, 2026-11-17 (Q11): `/openapi/v1.json` is published in production, with a Scalar API reference
  page at `/docs` (C7).
