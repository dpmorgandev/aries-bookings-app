---
name: security-checklist
description: The security agent's checklist - OWASP API1-API10 (2023) each marked In or Out with the search that checks it, OWASP LLM01/02/05/06/07 (2025) for the assistant node, secrets in the diff, raw SQL. Preloaded into security.
user-invocable: false
---

# security-checklist

For each item: decide **In** (this diff touches what it guards) or **Out** (say why in `notes[]`). For each
In item, run its search (Grep) over the changed files and the code they call, read every hit, and write a
finding or mark it checked. `rules_checked` = the In IDs. Prevention detail is in `owasp-api` and
`web-security`.

## OWASP API Security Top 10, 2023

| ID | In when the diff… | Search (Grep) and what to confirm |
|---|---|---|
| API1:2023 Object level authorisation | adds or changes a route with an id, or a list | `\{id:guid\}` in `src/Aries.Bookings.Api/Controllers`; the service method compares owner with `actor.UserId` or checks role; lists filter by actor in the query |
| API2:2023 Authentication | touches auth, sessions, tokens, `Program.cs` auth | `AllowAnonymous` (only the allowed routes); `AddJwtBearer`, `ValidateIssuer`, `ClockSkew`; same 401 for wrong email and password |
| API3:2023 Object property level authorisation | adds a request or response shape | `\[FromBody\]` parameter types are in `Api/Contracts/`, never Domain; responses have no `PasswordHash`, token, or fields api-contract doesn't list |
| API4:2023 Resource consumption | adds a list, search, upload or assistant call | `pageSize`, `Take\(`, `MaxRequestBodySize`, `AddRateLimiter`, `DailyCap`; every list paged or capped |
| API5:2023 Function level authorisation | adds an admin capability | `Authorize\(Roles = "Admin"\)` on each admin action; the assistant's member toolset excludes admin tools |
| API6:2023 Sensitive business flows | touches booking create/change, quotas, confirmations | `LockAsync` before the CON-8 count; `\[Idempotent\]` on creates; assistant writes only via confirmation |
| API7:2023 SSRF | adds an outbound HTTP call | `HttpClient`, `new Uri\(`, `BaseAddress`; no URL or host from request data |
| API8:2023 Misconfiguration | touches `Program.cs`, headers, options, error handling | `AddCors` (must be absent); `Cache-Control`; `Clock:FixedNow`/`ScriptPath` honoured only in `E2e`; no exception text in problem bodies |
| API9:2023 Inventory | adds routes | `MapGet\|MapPost\|\[Http(Get\|Post\|Put\|Delete)` all under `/api` and in OpenAPI; no debug routes |
| API10:2023 Unsafe consumption | touches the assistant adapter or tool handlers | `strict`, `additionalProperties`; model output never reaches SQL, a URL, a path or HTML |

Usually Out for a node with no API change: API7, API9. Say so.

## OWASP Top 10 for LLM Applications, 2025 (F7, the assistant node, and any later assistant change)

| ID | Check against | Search and what to confirm |
|---|---|---|
| LLM01:2025 Prompt injection | AGENT-2, assistant C10 | tools are the only power; each tool calls exactly one Services method with `Actor(…, Channel.Assistant, …)` from the caller's own claims; database text passed inside JSON fields; no web, file, code or URL tools |
| LLM02:2025 Sensitive information disclosure (key exposure) | AGENT-6 | `OpenAI__ApiKey`/`ApiKey` read only in `Api/Assistant/`; `status` returns only `enabled` and `model`; SDK errors through `SecretRedactor`; the model never sees tokens, hashes or out-of-role data |
| LLM05:2025 Improper output handling | AGENT-1, AGENT-4 | reply rendered as plain text (no `innerHTML`); `uiActions` typed and server-derived; unknown types ignored |
| LLM06:2025 Excessive agency | AGENT-2, AGENT-3 | writes only through `POST …/proposals/{id}/confirmation` by the owner; the proposal `summary` is written by the server from the command; confirmation re-runs every rule |
| LLM07:2025 System prompt leakage | AGENT-6, assistant C4 | `instructions.md` holds no secret, key, internal URL or credential; nothing relies on the prompt staying secret |

## Always (every node)

- **Secrets in the diff.** Look at added lines for: an OpenAI-style key (`sk-` then 20 or more key
  characters), an `OPENAI_API_KEY` assignment with a value, GitHub tokens (`ghp_`, `github_pat_`), a PEM
  private-key header, a connection-string password with a value, a signing key literal, a long base64
  literal, a committed `.env` file. Any hit is P0. (The pre-commit privacy scan is the backstop, not the check.)
- **Logging.** No token, password, header, key or assistant message text logged; logs use templates.
- **Raw SQL.** `FromSqlRaw`, `ExecuteSqlRaw`, `SqlQueryRaw`, string `+` or `$"…"` building SQL: P0 when
  request data can reach it. `FromSqlInterpolated` and `migrationBuilder.Sql` with constants are fine.
- **Web.** `innerHTML`, `bypassSecurityTrust`, `localStorage`, `eval(`, absolute URLs in `src/app/`, a
  token added outside `auth.interceptor.ts`.
- **Bundle.** No key, password or connection string under `src/Aries.Bookings.Web/`.
- **Packages.** A new package or reference in the diff that didn't come through David's yes: P1.

## Severity

P0: exploitable now (another user's data, a write without authorisation, a committed secret, injectable
SQL). P1: a control the contracts require is missing. P2: hardening. Then write the verdict with
`verdict-format`, finding ids `S1`, `S2`, ….
