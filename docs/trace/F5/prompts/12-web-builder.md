# 12 · web-builder · F5 · refactor · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 236f07c)

## Rules

The rule rows are those of `docs/trace/F5/prompts/06-web-builder.md` § Rules, unchanged.

## Acceptance

Unchanged from 06.

## Task

Refactor on the Angular side, from the candidates your green reply (prompt 06) listed. No behaviour change.

Do: `features/bookings/book/book.ts` is about 480 lines. Move its rules and catering state into child components, the
way `admin-resource/resource-rules` already does, so `book.ts` reads as one level of abstraction.

Keep the rendered DOM the same: the same `data-region` sections, their order, their text, their ARIA attributes and
their classes, because the parity specs compare it to the signed pages. Inputs and outputs only; no new service, no
new cache key, no change to any request.

Do not: the repeated icon templates across screens (a kit concern, not this node's).

The same tests must still pass: `npx -y -p node@24 npm test` 388/388 (read `numFailedTests` in the JSON report, not
the exit code), `npm run lint` and `npm run build` exit 0. Do **not** run the UiCheck e2e suite: the host's network
filter is on and would stall it; the orchestrator runs it at g4. No spec edits. Nothing staged or committed.

## Lessons from earlier features

The lessons of `docs/trace/F5/prompts/06-web-builder.md` § Lessons, unchanged.

## Reply: one JSON object as your agent file says
