# F3/13 evidence · source qa · qa row 7

QA run on HEAD 0fa6be3 (main dba4f12), app from that commit on http://localhost:5080 against a throwaway Postgres.
Table: `docs/qa/F3.md`, row 7. Every other row is pass, Postman is warn. Full suite g1–g5 green on 0fa6be3.

## The row, verbatim

| 7 | USER-3, RES-2 | `POST /api/users/{id}/deactivation` with `{}` and `POST /api/resources/{id}/retirement` with `{"reason":"  "}` → 400 with `errors` keyed `Reason` (the C# name), not the JSON path `reason` (C1.2 camelCase, C2.6, C8.2 "400 naming `reason`"); the Api tests pass only because `Problem.NamesField` matches case-insensitively by substring. Also: every unknown-field 400 carries a stray `request: ["The request field is required."]` beside the real `$.<field>` error | fail: a missing or blank reason is a 400 keyed `Reason`, not `reason` |

## Live calls

```text
$ curl -s -i -X POST http://localhost:5080/api/users/<Grace>/deactivation -H 'Authorization: Bearer $TOKEN' -H 'Content-Type: application/json' -d '{}'
HTTP/1.1 400 Bad Request
{"status":400,"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","errors":{"Reason":["The Reason field is required."]}}

$ curl -s -i -X POST http://localhost:5080/api/resources/00000000-0000-4000-8000-200000000003/retirement -H 'Authorization: Bearer $TOKEN' -H 'Content-Type: application/json' -d '{"reason":"  "}'
HTTP/1.1 400 Bad Request
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Reason":["The Reason field is required."]}}

$ curl -s -i -X POST http://localhost:5080/api/users -H 'Authorization: Bearer $TOKEN' -H 'Content-Type: application/json' -H 'Idempotency-Key: …' -d '{"name":"X Y","email":"x.y@example.com","role":"Member","isDriver":false,"active":false}'
HTTP/1.1 400 Bad Request
{"status":400,…,"errors":{"request":["The request field is required."],"$.active":["The JSON property 'active' could not be mapped to any .NET member contained in type 'Aries.Bookings.Api.Contracts…'"]}}

$ curl -s -i -X PUT http://localhost:5080/api/resources/<Richmond> … -d '{"name":"Richmond","type":"Room",…}'
HTTP/1.1 400 Bad Request
{"status":400,…,"errors":{"request":["The request field is required."],"$.type":["The JSON property 'type' could not be mapped …"]}}
```

## Contract lines (docs/contracts/api-contract.md)

- C1.2 (line 8): "JSON camelCase (System.Text.Json web defaults)."
- C2.6 (line 40-41): "400 shape errors are `ValidationProblemDetails` with `errors{}` keyed by JSON path
  (`Api/Errors/ValidationProblems.cs`, ported) and **no** `ruleId`. This includes unknown JSON fields"
- C8.2 (line 173): "`POST /api/users/{id}/deactivation` `{reason}` (required: missing or blank is 400 naming `reason`,
  as for retirement; David, 2026-11-18)"

## Why the gates passed

`tests/Aries.Bookings.Api.Tests/Support/Problem.cs:61-62`:
`errors.EnumerateObject().Any(error => error.Name.Contains(field, StringComparison.OrdinalIgnoreCase))`, used by
DeactivateUserEndpointTests.cs:128, :145 and RetireResourceEndpointTests.cs:98. `Reason` contains `reason` ignoring
case, so the test passes; it would also pass for `$.reason`, `Reason` or `request.reasonText`.
