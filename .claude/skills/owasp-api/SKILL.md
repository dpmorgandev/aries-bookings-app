---
name: owasp-api
description: The prevention side of the OWASP API Security Top 10 (2023) for this API - authorisation on every object and function, DTOs only, input bounds, rate limits, lean responses, safe outbound calls. Preloaded into api-builder and security.
user-invocable: false
---

# owasp-api

Source list: OWASP API Security Top 10, 2023 edition (API1-API10). Owning contracts:
`docs/contracts/{architecture,api-contract,assistant}.md`. Build these in as you write; the `security`
agent checks them.

## API1:2023 Broken object level authorisation

- Every route with an `{id:guid}` loads the object in Services and checks who may act on it against the
  `Actor`: a Member may read and change only their own bookings and activity (BOOK-4, AUDIT-2); an Admin may
  act on any.
- Not yours → `Forbidden` (403) for an ownership rule the contract names, `NotFound` (404) where the contract
  hides existence (another user's assistant proposal).
- Lists filter by the actor in the query (`Where(b => b.ForUserId == actor.UserId)`), never after loading.

## API2:2023 Broken authentication

- JWT HS256, key ≥ 32 bytes from config, issuer and audience `aries-bookings`, 1 minute clock skew.
- `[Authorize]` is the fallback policy. `[AllowAnonymous]` only on `POST /api/sessions`,
  `GET /api/demo-accounts`, `POST /api/demo-sessions`, `/health`, static files.
- Wrong email and wrong password give the same 401. A deactivated user's writes get 403 USER-3.
- Never log or return a token. Passwords only as `PasswordHasher` hashes.

## API3:2023 Broken object property level authorisation

- **DTOs only.** Bind request records from `Api/Contracts/`, never a Domain type or a record. That stops
  mass assignment: a client cannot set `role`, `isActive`, `forUserId` (unless BOOK-10 allows it for Admins),
  `status` or ids.
- Unknown JSON fields are a 400 (`UnmappedMemberHandling.Disallow`, API-3).
- Responses are contract records with only the fields api-contract lists. Never a password hash, a token,
  another user's email to a Member, or an internal id the screen does not need.

## API4:2023 Unrestricted resource consumption

- Bodies ≤ 64 KB (413). `pageSize` bounded (out of range → 400). Search results and assistant tool results
  capped as the contracts say.
- Rate limits: sign-in and the assistant answer 429 with `Retry-After`; the assistant has daily caps per user
  and global (assistant C9).
- No unbounded query: every list is paged or capped.

## API5:2023 Broken function level authorisation

- Admin routes carry `[Authorize(Roles = "Admin")]`. Members never reach user, resource or constraint admin,
  utilisation or all-users activity.
- The Angular guards are for the user, not for security. The API must refuse on its own (USER-2).
- The assistant gets only the tools for the caller's role (members get only the M tools).

## API6:2023 Unrestricted access to sensitive business flows

- Booking quotas are enforced under a row lock (CON-8) so parallel requests cannot beat them.
- Creates take `Idempotency-Key` (API-5) so a retry never makes a second booking.
- The assistant never writes on its own: a write runs only on the person's Confirm (AGENT-3).

## API7:2023 Server side request forgery

- No route takes a URL from the client. The only outbound call is the OpenAI client to its fixed endpoint.
- Never build an outbound URL or host from request data.

## API8:2023 Security misconfiguration

- No CORS policy (same origin). Problem details never carry a stack trace or an exception message.
- `Cache-Control: no-store` on `/api/...`. The CSP header is set by deployment; do not weaken it.
- Test-only keys (`Clock:FixedNow`, `Assistant:Model=Scripted`, `Assistant:ScriptPath`) work only in the
  `E2e` environment; anywhere else the app refuses to start.
- Options validate on start: a missing secret stops the app at boot.

## API9:2023 Improper inventory management

- Every route is in OpenAPI (`/openapi/v1.json`), documented at `/docs`. No hidden or debug routes.
- No route that exists only for tests outside the `E2e` environment.

## API10:2023 Unsafe consumption of APIs

- Treat the model's output as untrusted input. Tool arguments are validated by strict schemas and then by
  the same Services rules a REST call gets.
- Never pass model text into SQL, a URL, a file path or HTML. The reply is shown as plain text.
- OpenAI errors become 503 `/problems/assistant-unavailable`, logged by status code only.
