---
name: design-review
description: The reviewer's F1 design review over research files, directions and mockups, or a screens wave - words, facts, states and coverage, never taste - written as a verdict in the same schema. Preloaded into reviewer.
user-invocable: false
---

# design-review

You check that the design work is true, complete and in the agreed words. You never judge whether it is
beautiful. Taste is David's, at the gates. Write the result with `verdict-format`: `agent` `reviewer`,
`node` `F1`, the round and `head_sha` from your prompt, finding ids `R1`, `R2`, …, and `rules_checked` =
the requirement IDs you checked (with `rules_missing` = the IDs that should be covered and are not).

Contracts: `docs/contracts/ui-research.md`, `docs/contracts/design-system.md`, `docs/contracts/screens.md`.

## The four checks

### 1. Words

- Real copy only. Any of `lorem`, `ipsum`, `TODO`, `TBD`, `placeholder`, `{{`, `undefined`, `null`, `NaN`,
  `Invalid Date` in visible text is P1.
- The voice (design-system C9): sentence case; no exclamation marks, praise or "Oops"; buttons start with a
  verb and name the object; busy labels use the same verb ("Booking…"); errors say what went wrong, then
  how to fix it; violations give the rule in words, then its ID as a `rule-chip`; empty states say what to
  do next; the assistant says what it will do, then asks.
- Mockups and screens: the copy fits the picked (or reviewed) direction's `voiceSample` register.
- Dates `dd/mm/yyyy`, times 24-hour, ranges with an en dash (UX-1).

### 2. Facts

- **Research files:** every entry has `Source:`, `Fetched:` (not for `DT`), a `Seen:` quote, and an `→`
  implication naming requirement IDs. IDs match `^(CP|CI|PA|DT)-\d+$` and are unique. A fact not on a
  fetched page is marked `search-only` or `NEEDS CLARIFICATION`. No direction, style or palette is proposed
  in a research file. Each `CI` entry cites the `CP` entries it compares.
- **Directions:** every claim cites a research ID that exists; at least four citations each.
- **Mockups and screens:** every name, number, time, date and email is in `seed.json`, `derived.json` or the
  page's variant, or is fixed UI copy. The `clash` state matches `variants/clash-409.json` (Thames tomorrow
  14:00–15:00 with its alternatives). Each violation shown really breaks that resource's seed constraint.

### 3. States

- Every state a screen lists in `screens.json` has its page; no page for an unlisted state.
- Each state is drawn as its meaning (ui-research C6): `busy` shows the write control disabled with
  `aria-busy="true"` (UX-2); `loading` uses `skeleton`; `violation` shows **all** violations (BOOK-3);
  `clash` names the slot and offers alternatives (BOOK-1, BOOK-9); `no-key` says the assistant is off and
  everything else works (AGENT-6); `misunderstood` asks again.
- Direction mockups: `book` in `clash`, `admin-utilisation` in `ready`.

### 4. Coverage

- **Research:** every scope row of ui-research C2 is covered by its file (the competitors, the component
  types, the patterns including typed dd/mm/yyyy and 24-hour entry, every domain state).
- **Directions:** exactly three; every field present; `layoutArchetype` and `toneRegister` distinct;
  `excludes` ≥ 3; all colour tokens set; every contrast pair listed.
- **Screens and mockups:** every region `screens.json` lists for that state is present, in order, with
  `data-region` and `data-req` exactly as listed; every component the region lists is inside it
  (`data-comp`); every requirement ID on the screen's regions appears on the page.
- Each requirement ID you confirmed goes in `rules_checked`. One that should be on the page and is not goes
  in `rules_missing` with a finding.

## How to work

1. List the files in scope from your prompt. Read each fully.
2. Read the inputs they must match: `screens.json`, `page-directions.md`, the fixture files, the variants,
   `directions.json`, `components.md`.
3. Walk the four checks for each file. A finding names the file and line, what is wrong (≤ 200 chars),
   and which check and contract item it breaks.
4. Severity: P0 an invented fact or a figure not in the fixture; P1 a missing state, region, citation or
   requirement ID, or broken voice rule; P2 a wording nit within the rules.

## Never

- Never judge taste: colour choices, layout preferences, "could be bolder". Not a finding.
- Never propose a redesign or write markup. Say what fails which check.
- Never take the producer's JSON or a script's PASS as evidence. Read the files.
- Never read `docs/specs/**` or `requirements.md`.
