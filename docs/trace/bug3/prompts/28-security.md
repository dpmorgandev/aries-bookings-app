# 28 · security · bug3 · review · round 2

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (packet commit 160f168)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-1 | MUST | Natural-language booking | A chat panel. "Book a room for 6 tomorrow 2–3pm with a screen" → the agent searches, proposes, and books on confirmation. |
| AGENT-3 | MUST | Confirm before any write | The agent proposes; the user confirms in the UI. No silent bookings or cancellations. |
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| AGENT-5 | SHOULD | Admin questions | "Which rooms were least used last month?" answered from UTIL-1..3 data. |
| AGENT-6 | MUST | Key safety and fallback | The OpenAI key is server-side only. Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works. Model: `gpt-6-luna` (given). |
| AUDIT-2 | MUST | Admins browse and filter it | An admin-only activity page: filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4). A booking or resource page links to its own history. Members see only their own activity. |
| AUDIT-4 | SHOULD | Assistant actions say what was asked | When the assistant makes a change, the entry also stores the user's message that led to it. *Benefit:* an admin can see why the agent did something, which keeps trust in AI-made changes. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| API-4 | SHOULD | Pagination and filters on lists | History and bookings lists. |
| UX-1 | MUST | UK date and time format | Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere, whatever the browser's locale. The kit's date field shows dd/mm/yyyy itself (a native date input follows the browser's locale). The API stays ISO-8601 UTC. |
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |
| BOOK-6 | MUST | My bookings | A user sees their upcoming and past bookings. |
| BOOK-7 | COULD | Check-in and auto-release | A room not checked in within 15 min of start is released. *Benefit:* ghost bookings are the main reason rooms look full and sit empty. Needs a background job: spec decides if it's worth it. |
| BOOK-8 | COULD | Calendar invite (mocked) | An `.ics` download or a mocked calendar call. Brief allows mocking external systems. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| API-5 | MUST | No duplicate writes on retry | Create calls accept an `Idempotency-Key` header; a repeat with the same key returns the first result instead of a second write or a confusing 409 (David, 2026-11-17: "we need to plan for concurrency"). |

## Acceptance

The node's acceptance (the packet's DAG block and its plan section, including David's 2026-11-22 ruling that the check-in region has no age limit, owner only), the amended assistant C2, and David's rulings in the packet: the cards under their replies, the Resource chip's words, the migration backfill, and the assistant panel's height (finding bug3/3). The round 1 findings answered in this round: bug3/4 to bug3/8 (`docs/trace/bug3/findings/`).

## Task

Security review round 2 of bug3 from the packet `docs/trace/bug3/packet-2.md` against `docs/contracts/` and your checklist: OWASP API Security Top 10 (2023), web security, and for the assistant OWASP LLM Top 10 (2025). The code reviewed is the packet commit 160f168a79efe5fa48d959cc9f9b87f76d9495e5. Write `head_sha` as `git rev-parse HEAD` at your start (the stop hook requires HEAD).

Round 1 failed. Its P2s are in the Backlog section of docs/plans/build.plan.md and do not need raising again. In scope:
- every assistant tool that takes a date or instant, at the calendar's first and last day: never a 500 (bug3/4);
- the proposal claim after a write that throws or is cancelled: still exactly one write, and no double booking on retry (bug3/6);
- idempotency bookkeeping on its own connection (bug3/8): a key is still bound to its user, a replay still returns the first result, and no retry writes twice;
- everything round 1 checked that this round's diff touched;
- the committed trail (prompts, gates.log, packets, finding evidence): no machine name, OS user name, local path, secret or token. Round 1 found absolute paths in two evidence logs, and they were scrubbed.

Do not write any machine or user name you find into the verdict: describe it and give file and line. Write your verdict to `docs/trace/bug3/verdicts/2-security.json`.

## Reply: one JSON object as your agent file says
