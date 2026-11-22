# 10 · investigator · bug3 · fail-1 · round 1

Node: bug3 · Backlog bundle: user-facing and safety fixes before handover
Worktree: .claude/worktrees/bug3 (HEAD 33f0564)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| AGENT-4 | SHOULD | The UI follows the agent | Proposals and results show in the normal UI (the slot highlighted, the booking card opened), not only as chat text. |
| UTIL-4 | MUST | Seat utilisation and a right-size nudge (N5) | For rooms and cars, also report attendees ÷ seats over the period. When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it. *Benefit:* finds rooms that are "always booked, half empty", which is the real-estate question, and frees big rooms for big meetings. |
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |

## Acceptance

- One finding JSON naming the root cause of gate g2's seven web test timeouts, with its kind.

## Task

Gate g2 failed at HEAD 33f0564: 7 of 647 web tests timed out at 5000 ms. They are spread across seven spec files,
five of which this node did not change. Evidence: `docs/trace/bug3/findings/1-evidence.md`, with the raw reports in
`docs/trace/bug3/findings/1-evidence/` (webtest.log, web.json). The full trail is `docs/trace/bug3/gates.log`, and the
prompts are in `docs/trace/bug3/prompts/`.

Decide whether this is `code`, `test` or `environment`. Read the timings in web.json, each failing test's own
duration, and the earlier passing runs in gates.log at the same code, and compare. Check whether this node's changes
(`git diff 1a35483..33f0564 -- src/Aries.Bookings.Web`) could slow those specs: for example, a new read in a shared
store or a timer that never settles.

Earlier findings with root-cause keys worth checking: F10 and F11 for the web, and the
"e2e-host-cross-process-stall-on-10s-grid-not-api-code" key (3 findings).

## Reply: one JSON object as your agent file says
