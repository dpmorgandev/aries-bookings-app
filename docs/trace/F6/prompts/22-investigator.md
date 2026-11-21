# 22 · investigator · F6 · fail-1 · round 2

Node: F6 · Utilisation and activity history
Worktree: .claude/worktrees/F6 (HEAD 84ef89c)

## Rules

The rule rows are those of `docs/trace/F6/prompts/05-api-builder.md` § Rules (UTIL-1 to UTIL-4, AUDIT-2, API-4,
DATA-2; touched BOOK-4, CON-9), unchanged.

## Acceptance

Unchanged from 01.

## Task

Finding F6/7, from blind review round 1 (head_sha 9559eb4). Evidence: `docs/trace/F6/findings/6-evidence.md` (row
k 7) and reviewer R1 in `docs/trace/F6/verdicts/1-reviewer.json`: the right-size nudge is withheld at exactly half
the seats (`src/Aries.Bookings.Domain/Utilisation/UtilisationCalculator.cs:51`, `>= 0.5` gives null), and no test
pins the edge. The reviewer says api-contract C8.4 sets smallerAlternative when attendees are at most 50% of seats,
while data-model C9.5 says attendees ÷ seats under 0.5.

Confirm or correct it: quote both contract lines exactly, say which the code and its tests follow, and what the
signed screens show at the edge (if any fixture or screen state draws a nudge for exactly half). If the contracts
conflict, the kind is `spec`: give `spec_fix` with the file, the exact quote and the new wording you recommend, with
the reason (the rule row reads "leaves most seats empty"). Return one finding. Do not cover S1 (F6/6) or R2 (F6/8).
Earlier findings and their keys: `docs/trace/F6/findings/1.json` to `6.json`.

## Lessons from earlier features

- F5/4: When a signed screen state depends on a rule's verdict, put that verdict (and any times it draws) in the api-contract route the state reads. Never leave the web to take it out of CON-10 words.
- F4/10: When a contract says two reads list the same rows, pin one bound, comparator and clock for both, and test it with a row before now on the clock's own day.
- F6/1: Before green, make data-model C10 name every seed row that a signed screen's fixture fields read, catering orders and every audit action and channel included, and take any seed gap a tester names to David first.

## Reply: one JSON object as your agent file says
