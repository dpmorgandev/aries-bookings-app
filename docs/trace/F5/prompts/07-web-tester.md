# 07 · web-tester · F5 · red-web · round 3 (B1: test defects found at green)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD d64cec6; the web-builder's green work is uncommitted in the tree, leave it)

## Rules

The rule rows are those of `docs/trace/F5/prompts/02-web-tester.md` § Rules, unchanged.

## Acceptance

Unchanged from 02: one 422 lists every violated constraint (BOOK-3); CON-10's text is the API's words exactly.

## Task

The step 4 gate (`npm test`) fails on one red test, and the web-builder's e2e runs show test defects in the UiCheck
specs. Fix the tests only; do not touch `src/app/**` code other than `*.spec.ts`. Check each claim yourself first.

Raw gate output (gates.log 18:30:05, HEAD d64cec6, `artifacts/f5-redweb.json`): failed 1, passed 387.

```text
src/app/features/resources/admin-resources/admin-resources.spec.ts | UX-2 · Retire Fruit bowl is disabled and aria-busy while its POST is in flight, and a double click sends one | TypeError: Cannot read properties of undefined (reading 'request')
```

`admin-resources.spec.ts:373-374` calls `retirements()` twice; `HttpTestingController.match()` removes what it
returns, so the second call is empty. Match once.

UiCheck defects the builder reports (its runs: `artifacts/e2e-runs/2026-11-20T18-15-58-286Z`, `…T18-2*`,
`…T18-27-24-524Z`):
1. **Parity check 7** (`support/parity.ts` ~186-188) splits `region.innerText()` on newlines. A rule chip is
   inline-flex with an icon, so innerText gives `detail \nCON-1`; the signed `out-of-hours.html` gives the same, so
   the signed line `detail CON-1` can never match. This fails book · violation, out-of-hours and overflow at both
   widths. Make check 7 compare the way the signed page's own text reads, without weakening it for other lines.
2. **book · ready and book · busy** reach the screen as Sam (Member), but book-for is in scope and only an Admin sees
   it, while `BOOK-10 · a Member sees … no Book for` requires none. Reach the signed ready and busy states as the
   user the signed page shows (an Admin).
3. **admin-resource · preview** (F3's retire preview) now expects `constraint-preview`, which that signed state does
   not show. Check only the regions each signed state shows.
4. **BOOK-10 · book · as an Admin, Book for offers…** expects seed order; `GET /api/users` has listed by name since
   F3 (admin-users shows the same). Expect the API's order.
5. The catering seed ids and order are being fixed on the API side (it used a different id kind from seed.json);
   leave the catering tests' ids as seed.json has them.

Every changed test must still fail for the right reason where the app lacks the behaviour, and pass against the
builder's green tree where it has it. Run `npx -y -p node@24 npm test` in `src/Aries.Bookings.Web` and the touched
UiCheck specs with `--ignore-snapshots`; never write a baseline. Nothing staged or committed.

## Lessons from earlier features

- F11/1: When a node adds a region to regions_in_scope, run every existing parity state of the listed screens in red and name each newly checked fixture field the app cannot yet show, such as a page header that is only filled once a held read answers.
- F3/10: Pin every problem title and detail that a signed screen, a variant or a web mock shows in one api-contract table, send it word for word, and make parity compare each signed message line exactly.

## Reply: one JSON object as your agent file says
