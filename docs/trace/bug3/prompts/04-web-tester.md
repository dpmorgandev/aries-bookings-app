# 04 · web-tester · bug3 · red-web · round 1 (follow-up)

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 92a5e82)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |

## Acceptance

- The two rulings below are pinned exactly, before any builder runs.

## Task

Your red web commit is cf873bf. David ruled on the two open points in your notes (2026-11-22):

- **Item 4 · AUDIT-2 · signed words.** David: "\"Resource: Board Room\" (Recommended)". When Activity is opened with
  a resource's id as `entityId`, the filter chip reads exactly `Resource: <the resource's name>` (for the Board Room,
  `Resource: Board Room`), in the same chip style as the User and Channel chips. Extend
  `activity.resource-chip.spec.ts`: the chip's accessible name and text are exactly `Resource: Board Room`, and no
  chip names a booking. Take the name from the resources read the page already makes, or from the reference data
  cache (UX-3), whichever the page has, and assert the read exactly.
- **Item 2 · AGENT-4 · screen ruling.** David: "Cards under replies; signed states unchanged (Recommended)". Each
  proposal card sits directly after the reply that made it, inside the chat log. Each card keeps its
  `data-region="proposal"` wrapper, so existing helpers find it. Every signed state, which has one proposal, keeps its
  parity and baseline. Your `assistant-panel.follow.spec.ts` already pins the order. Add one check that, in the signed
  proposal state's data, exactly one `[data-region="proposal"]` exists and it follows its reply inside the log.

Same rules as before: titles start with the rule ID, the build and lint exit 0, the new assertions fail on HEAD, do
not run the UiCheck e2e, nothing staged or committed.

## Lessons from earlier features

- F8/3: When a C2.8 words row is signed after a red step, re-brief that side's tester to assert each title and detail exactly with Problem.AssertWords, with a BST date for any London HH:mm, before the builder is dispatched.

## Reply: one JSON object as your agent file says
