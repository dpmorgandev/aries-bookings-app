# 08 · api-builder · F5 · green-api · round 2 (B1: seed ids and menu order)

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD e619f6f)

## Rules

The rule rows are those of `docs/trace/F5/prompts/05-api-builder.md` § Rules, unchanged. This round touches RES-4
and DATA-2.

## Acceptance

Unchanged from 05.

## Task

The web-builder's e2e runs (`artifacts/e2e-runs/2026-11-20T18-27-24-524Z`, `…T18-37-18-322Z`) fail four RES-4 tests on
the API's seed, not on web code. Check each yourself:

1. `DemoSeed` gives the catering items `SeedId(6, n)` (`00000000-0000-4000-8000-6000000000nn`), but the design fixture
   `docs/design/fixture/seed.json` gives them kind 3 (`…-3000000000nn`), the same scheme as users (1), resources (2),
   bookings (4) and constraints (5). Use kind 3, so the ids match the fixture the web tests and the signed screens use.
2. `CateringItemRepository` lists items by name; the signed screens and `seed.json` list them in menu order (Coffee
   and tea, Breakfast pastries, Sandwich platter, Fruit bowl, Vegan lunch box). List by id, which is the order items
   were added (seed ids in fixture order, new items' v7 ids after them).

Failing because of it: parity admin-resources `catering menu lists…`, `Retire Fruit bowl`; book `RES-4 · the catering
add-on … in order`, `UX-2 · … Sandwich platter …`; journey `catering-cancelled` step 1.

Keep every test green: Domain, Services, Api, Architecture, and `dotnet build -warnaserror`. Do not edit tests; if a
test pins the old ids or order, say so in your notes. Nothing staged or committed.

## Lessons from earlier features

- F1/5: Draw each tagged rule's own data before the wave: a req on a region needs a fixture row that shows it.

## Reply: one JSON object as your agent file says
