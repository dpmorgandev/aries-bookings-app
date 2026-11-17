---
name: creative-direction
description: How the creative director writes the app's three design directions to docs/design/directions.json - concept before layout, each field defined and checkable, palette with WCAG AA pairs, every claim cited. Preloaded into creative-director.
user-invocable: false
---

# creative-direction

A direction is a point of view on how this **working application** answers its members and admins. It is
not a brand campaign and not a landing page: no hero, no story arc, no tagline for visitors. The screens are
tools; the direction decides what they make loud, what they refuse, and how they feel to use every day.

Contracts: `docs/contracts/ui-research.md` (C2, C8, C11), `docs/contracts/design-system.md` (C2 token names,
C4 contrast pairs, C5 fonts, C9 voice).

## Concept before layout

1. Read the four research files and the signed catalogues. List the tensions you see, each with the entry
   IDs that show it (for example: dense admin tables vs a member's one quick question, `CI-…`, `PA-…`).
2. Write the three `governingIdea`s first: one sentence each, each a different answer to "what should this
   tool make easy and obvious?". If two could swap names, rewrite one.
3. Only after the ideas: the rest of the fields. Style is **derived** from the idea, never chosen first.

## The fields (all required)

| Field | What it is | Check |
|---|---|---|
| `id` | `dir-a`, `dir-b`, `dir-c` | exactly three |
| `name` | a short plain name for the direction | not a vendor's name |
| `governingIdea` | one sentence: the idea the interface serves | one sentence |
| `singleMindedProposition` | one sentence a member would repeat after using it | in a member's words |
| `interfaceEmphasis` | which interface-craft levers it leans on: `question`, `place`, `data-shape`, `loudest-answer`, `signature`, `states`, `primary-action` | 1-3 levers, from that list |
| `excludes` | what it refuses, concretely ("no cards around table rows", "no charts without an observed value") | at least 3 |
| `layoutArchetype` | the structure it favours (for example: timeline-first, ledger, split question/answer) | distinct across the three |
| `toneRegister` | how it speaks and feels (for example: calm and exact, brisk and operational) | distinct across the three |
| `signatureMove` | one static move drawn from the data, recognisable on every screen | one move, no animation |
| `world` | the everyday setting it borrows its feel from, in one line | not a vendor's look |
| `derivedStyle.palette` | a value for **every** colour token below, dark theme only | all 15 tokens, hex |
| `derivedStyle.aaPairs` | every contrast pair below with its computed ratio | all pairs, at their minimum |
| `derivedStyle.type` | `face`, `licence`, `tnum: true` | Inter, or an OFL, self-hostable face with tabular numerals |
| `derivedStyle.density` | `compact`, `regular` or `airy` (rows 32 / 40 / 48 px) | one of the three |
| `voiceSample` | three lines: a button, an error with its fix, the assistant proposing | inside the voice rules |
| `citations` | research entry IDs behind the idea and its claims | at least 4; every one resolves |

## Palette tokens (design-system C2, dark only)

`--c-bg`, `--c-surface`, `--c-surface-sunken`, `--c-text`, `--c-text-muted`, `--c-border`,
`--c-border-strong`, `--c-primary`, `--c-on-primary`, `--c-focus`, `--c-danger`, `--c-on-danger`,
`--c-success`, `--c-warning`, `--c-info`.

## Contrast pairs (design-system C4), measured on the dark backgrounds

- 4.5:1: each of `--c-text`, `--c-text-muted`, `--c-primary`, `--c-danger`, `--c-success`, `--c-warning`
  on each of `--c-bg`, `--c-surface`, `--c-surface-sunken` (18 pairs).
- 4.5:1: `--c-on-primary` on `--c-primary`; `--c-on-danger` on `--c-danger` (2 pairs).
- 3:1: each of `--c-border-strong`, `--c-focus`, `--c-primary` on `--c-bg` and `--c-surface` (6 pairs).

Compute each ratio, don't guess: for each hex channel c (0-1), linear = c ≤ 0.04045 ? c/12.92 :
((c+0.055)/1.055)^2.4; L = 0.2126 R + 0.7152 G + 0.0722 B; ratio = (L_light + 0.05) / (L_dark + 0.05),
rounded to one decimal. The check script recomputes them from your hex values; a wrong ratio fails D2.
If a pair fails, change that colour's lightness, not its hue.

## Voice rules for `voiceSample` (design-system C9)

Sentence case. The domain's words: book, slot, seats, rule, block. No exclamation marks, no praise, no
"Oops". Buttons start with a verb and name the object ("Book Thames"). Errors say what went wrong, then how
to fix it. The assistant says what it will do, then asks ("I'll book Thames, Tue 24/11/2026, 14:00–15:00,
for 6. Confirm?"). Times 24-hour, dates dd/mm/yyyy (UX-1). Names come from the fixture.

## Divergence

- The three differ in idea first, then in `layoutArchetype` and `toneRegister` (each must be distinct), then
  in palette, type and density. Three palettes of one idea is one direction.
- Each must still fit every screen and every state the catalogues list. A direction that only works for the
  populated state fails.
- No direction adds a region or a screen. They lay out the regions `screens.json` has, in its order.
- No direction copies a vendor's look, name, colours or branding. The app gets a plain product name.

## Citations

Every claim a direction makes about users, patterns or accessibility cites a research ID (`CP-`, `CI-`,
`PA-`, `DT-`). An uncited claim is slop: cut it or find the entry. Never cite an ID that doesn't exist.

## Before you write the file

- [ ] Exactly three directions, ids `dir-a`, `dir-b`, `dir-c`, `"version": 1` at the top.
- [ ] Each `governingIdea` and `singleMindedProposition` is one sentence.
- [ ] `excludes` ≥ 3 each; `citations` ≥ 4 each, all resolving.
- [ ] `layoutArchetype` and `toneRegister` distinct across the three.
- [ ] All 15 colour tokens set; all 26 pairs listed with computed ratios at or above their minimum.
- [ ] `type.tnum` is `true`; the face is Inter or OFL and self-hostable.
- [ ] Nothing that reads as marketing: no hero, no slogan for strangers, no story beats.
- [ ] The JSON parses. Then write `docs/design/directions.json` and nothing else.
