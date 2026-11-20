# 14 · security · F5 · review · round 1

Node: F5 · Constraints, catering and the rules preview
Worktree: .claude/worktrees/F5 (HEAD 5f7b9da)

## Rules

The rule rows are in the packet's `## Rule rows` (owned, cuttable and touched rows).

## Acceptance

The node's acceptance lines are in the packet's `## Acceptance`.

## Task

Security review round 1 of F5 from the packet `docs/trace/F5/packet-1.md` (rule rows, commits, gates.log, the diff)
against `docs/contracts/`. head_sha is 5f7b9dae06f638ac2981da56bffda3e9bc0ba277 (the packet commit; the prompt commit
after it touches `docs/trace/` only). The diff leaves out the copied run logs in `docs/trace/F5/findings/1-evidence/`;
check those in place too.

In scope: object and function authorisation on every new route (resource and type constraints GET/PUT and previews,
the rules routes, catering items and retirement, booking approval and rejection, `forUserId` on create, catering on a
booking) and who may call each; a Member sending another user's `forUserId`; mass assignment through the new request
bodies (`ConstraintSetBody`, `CateringRequest`, `ApprovalRequest`, `RejectionRequest`, `forUserId` on PUT); input
bounds (headcount, notes, minutes, days, windows); the CON-8 `FOR UPDATE` lock and any raw SQL or interpolated query;
lean responses (what `GET /api/users?active=true` and the preview's broken bookings expose, and to whom); the
idempotency path with the new rollback; audit entries for every new write; XSS through the catering notes, rule words
and violation text in templates; and the committed trail (evidence, prompts, gates.log, context files): no machine
name, OS user name, local path, secret or token. Do not write any machine or user name you find into the verdict:
describe it and give file and line. Write your verdict to `docs/trace/F5/verdicts/1-security.json` with `head_sha` as
above.

## Reply: one JSON object as your agent file says
