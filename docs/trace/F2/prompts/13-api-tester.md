# 13 · api-tester · F2 · red-api · round 4 · after F2/4

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD 75ab82e)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

No password-shaped literal stays in `tests/`. Every test keeps exactly what it proves today.

## Task

David ruled on security finding S2 (docs/trace/F2/verdicts/1-security.json), verbatim: "Generate at run time
(Recommended)". His standing ruling for F2: "we dont want any password ending up in github". The widened scan
(harness e9f3837, finding F2/4) now runs `sh .githooks/pre-commit --all` and reports these lines:

```text
tests/Aries.Bookings.Api.Tests/Builders/TestUserBuilder.cs:26
tests/Aries.Bookings.Api.Tests/Sessions/SessionsEndpointTests.cs:29, 51, 68, 84, 86, 105, 107, 123
tests/Aries.Bookings.Api.Tests/Sessions/SessionsRateLimitTests.cs:16
tests/Aries.Bookings.Api.Tests/Support/PlatformFactories.cs:31
tests/Aries.Bookings.Services.Tests/Builders/UserBuilder.cs:8
```

1. Replace each literal password, wrong-password value and the test-only demo seed password with a value generated at
   run time, through one small helper per test project (for example `TestSecrets.NewPassword()`, random per call,
   meeting any shape the app checks). Keep each test's meaning: a wrong password is still a different value from
   the user's real one; the same-401-body comparisons still compare two refusals.
2. `ApiFactory.TestSigningKey` is not a password and the scan does not report it; leave it unless the scan does.
3. Change no assertion and nothing in `src/`.
4. Prove it: `dotnet build Aries.Bookings.sln -warnaserror`; `dotnet run --project` for Services.Tests and
   Api.Tests (`dotnet test` exits 35), with the same pass and fail counts as at HEAD (Api.Tests: the four F2-2.1 and
   F2-3.1 tests still fail, everything else passes); `sh .githooks/pre-commit --all` reports no `tests/` line.

## Lessons from earlier features

- F2/2: In every red brief, name at least one failure row for each node rule by its ID, platform rules such as
  API-1 and DATA-1 included, not only the routes' error statuses.
- F2/4: When a contract runs a harness script with a flag, check that the script implements the flag, and make the
  CI secrets scan read the tracked tree, not the staged diff.

## Reply: one JSON object as your agent file says
