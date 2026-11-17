# Build plan

The state lives in `build.dag.yaml`. This file holds the reasoning only (planning C1, C13).

## Why this order

- **S**: the 16 specs, first. Agents build from their contracts, never from guesses.
- **F0**: the harness. The loop, agents, hooks and checks have to exist before any feature runs through them.
- **F1**: design (research, catalogues, directions, kit, screens). The screens are signed before the API is fixed,
  so the contract serves what the screens show.
- **F2** (alongside F1): the skeleton, deployed and working. Every seam and the live infrastructure are proven
  early, so the first deploy isn't a headache at the end.
- **AC**: the api-contract is confirmed against the signed screens. It is one diff David reads, and F3 waits for it.
- **F3**: users and resources. The first node built from the kit; it owns audit writes, busy writes, the session
  cache, idempotency and A11Y-1.
- **F4**: bookings, BOOK-1 in the database, alternatives, blocks and the date field.
- **F5**: constraints and the rules preview.
- **F6**: utilisation and activity history. Both read data that F3–F5 write.
- **F7**: the assistant. It calls the same services as the controllers, so it comes after them.
- **F8**: polish (check-in and the calendar invite, both cuttable).
- **F9**: handover (README, live link, video). Always last.

## Rule map notes

The placement notes are in planning C9:
- UX-2, UX-3, API-5 and A11Y-1 are on F3, the first node built from the kit;
- UX-1 is on F4, which has the first date entry;
- AUDIT-1 is on F3, and every later node touches it;
- BOOK-3 is on F5, with the constraints;
- HAND-5 is F9's only cuttable rule.

60 rule IDs, each placed once.

## Cut order and checkpoints

`HAND-5, BOOK-7, CON-9, BOOK-8, CON-11, BOOK-10, AGENT-7, AGENT-5`.

At each loop node's start, the main session compares the hours left (`deadline − now − 4 h reserve`) with the budgets
not yet done. If they don't fit, it proposes the next cut and David rules (planning C7, Q20).

## Risks

- **The deadline.** The critical path from F0 is 31 h of budget: 3 + 10 + 0.5 + 2.5 + 3 + 3 + 2 + 3 + 2 + 2.
  - F1 (10 h, realistically 12–18 h of wall time) is on it.
  - The first lever is the cut order. The second is drawing the admin screens straight from the kit in F3+ instead
    of as signed mockups.
- **Hosting.** Render free sleeps after 15 min (handled by keep-warm on `/health`). Neon free has 100 CU-hours a
  month, so `/health` never touches the database.
- **Render `checksPass` on `live`.** F2 proves it, and the fallback (CI also triggers on `live`) is ready.
- **The OpenAI SDK's experimental Responses client.** It is pinned, and confined to one adapter behind `IChatModel`.

## Rulings

- 2026-11-17, David: Q1–Q21 answered one at a time (requirements §7). "approve counts for all specs": approving
  this plan approves all 16 specs.
