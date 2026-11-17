---
name: code-quality
description: The code-quality bar for C# and TypeScript in this repo - small functions, intention-revealing names, no dead code, no comments restating code, guard clauses, one level of abstraction, no catch-all handlers. Preloaded into api-builder, web-builder and reviewer.
user-invocable: false
---

# code-quality

Each item is checkable. The reviewer marks any breach as a finding (P1 when it hides a bug, P2 otherwise).

## Functions

- **Small.** A function does one thing. Aim for under 20 lines; over 40 needs a reason.
- **One level of abstraction per function.** A use case reads as steps (`load`, `check`, `save`), not as a
  mix of steps and string handling. Push detail down into a named helper.
- **Guard clauses first.** Return early on the failure paths; keep the happy path unindented.
  No `else` after a `return`.
- At most three parameters, or a record. `Actor` and `CancellationToken` don't count.
- No boolean flag parameters that switch behaviour; write two functions.
- No side effects a name doesn't announce. A `Get…` never writes.

## Names

- **Intention-revealing.** Say what and why, in the domain's words: `booking`, `slot`, `seats`, `rule`,
  `block`, `quota`. Not `data`, `info`, `item`, `obj`, `temp`, `manager`, `helper`, `util`.
- Booleans read as questions: `isActive`, `hasDriverFlag`, `overlaps`.
- Units in names when a number has one: `bufferMinutes`, `noticeHours`.
- C#: PascalCase types and members, `camelCase` locals, `I` prefix only for interfaces, `Async` suffix on
  async methods. TypeScript: `camelCase`, kit selectors `ab-<id>`, classes `k-<id>`.

## No dead code

- No commented-out code, unused usings or imports, unused parameters, unreachable branches, or
  `NotImplementedException` left after green.
- No code for a requirement the node does not have. No "in case we need it later".

## Comments

- **No comment restates the code.** `// increment count` above `count++` is a finding.
- A comment says *why* when the code can't: a rule ID, a Postgres error code's meaning, a contract item.
  `// 23P01 = exclusion violation, BOOK-1` is fine.
- XML doc comments only on public surface that needs them. No banner comments, no change logs in files.

## Errors

- **No catch-all handlers.** No `catch (Exception)` or `catch { }` in feature code. Catch the specific
  exception you can handle (`PersistenceConflictException`, `DbUpdateConcurrencyException`) and nothing else.
  The one global handler is `UnexpectedExceptionHandler`.
- Never swallow: a caught exception is turned into a `Result` or rethrown, never ignored.
- TypeScript: no empty `catchError(() => EMPTY)` that hides a problem; problems reach the user (C7).
- Expected outcomes are `Result`s, not exceptions.

## Duplication and shape

- Rule of three: extract on the third copy, not the second.
- No speculative generality: no interface, base class, generic or option without a second real user.
- No magic numbers: rule limits come from the constraint data or a named constant with the rule ID.
- Prefer immutable records and `readonly`. No public setters on domain entities.
- Keep files focused: one public type per C# file, one component per folder.

## Formatting

- `dotnet format --verify-no-changes` and `npm run lint` pass. No suppressions without a comment naming
  why (and never `#pragma warning disable` for `RS0030`).

## Slop list (the reviewer looks for each)

1. Dead code or commented-out code.
2. Comments restating code.
3. Speculative generality.
4. Invented requirements: behaviour no rule row or criterion asks for.
5. Catch-all handlers.
6. Copy-pasted blocks with one value changed.
7. Names that hide intent (`Process`, `Handle`, `DoWork`, `Manager`).
