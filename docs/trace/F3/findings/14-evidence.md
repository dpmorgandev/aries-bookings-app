# F3/14 evidence · source reviewer · review 5 R1

Review round 5 on adf437f: reviewer FAIL (`docs/trace/F3/verdicts/5-reviewer.json`), one P1 (R1) and P2s carried from
round 4; security PASS with P2s (`docs/trace/F3/verdicts/5-security.json`). Gates g1–g5 green on 9e14b08.

## R1, verbatim

"A null body keeps the stray 'request' key, and an empty body's root key '' becomes '$.' (lines 56, 76-77). Only
$-keys mark a refused body. No test covers either case." · file `src/Aries.Bookings.Api/Errors/ValidationProblems.cs`
line 47 · why: "api-contract C2.6 (API-3) and F3/13: every 400 errors{} key is a JSON path, and a refused body
reports no 'request' key. This hits the 6 F3 body routes." The reviewer reasoned from the code and did not run it.

## Reproduced by the orchestrator on adf437f (app from this commit, throwaway Postgres, Admin Priya's token)

```text
body      | route                                              | status, errors{} keys
(no body) | POST /api/users/{id}/deactivation                  | 400 ["$.","request"]
(no body) | POST /api/resources/{id}/retirement                | 400 ["$.","request"]
(no body) | PUT /api/users/{id}                                | 400 ["$.","request"]
(no body) | POST /api/users                                    | 400 ["$.","request"]
null      | the same four routes                               | 400 ["$.","request"] each
[]        | the same four routes                               | 400 ["$"] each
"x"       | the same four routes                               | 400 ["$"] each
```

Every request sent `Content-Type: application/json` (and an `Idempotency-Key`). `[]` and `"x"` give the root path
`$`, which is a JSON path; the empty and `null` bodies give `$.`, which is not one, plus `request`, the parameter-level
key F3/13 says a refused body never reports.

## Contract

api-contract C2.6 (docs/contracts/api-contract.md:40-41): "400 shape errors are `ValidationProblemDetails` with
`errors{}` keyed by JSON path ... and **no** `ruleId`."
