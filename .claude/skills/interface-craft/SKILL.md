---
name: interface-craft
description: The method for drawing an application screen that answers its question - name the question, establish place, draw the data's own shape, make the answer loudest, one signature, every state, one primary action, then cut. Preloaded into designer.
user-invocable: false
---

# interface-craft

This app is a working tool for members and admins booking rooms, cars and catering. Every screen is an
**application surface**. There is no visitor to persuade, no hero, no story arc, no tagline. A screen is
good when the person gets their answer fast and the right action is obvious.

Contracts: `docs/contracts/ui-research.md` (C5-C8, C11-C12), `docs/contracts/design-system.md` (C2-C15),
`docs/contracts/screens.md` (C2-C5). Your inputs: the screen's `screens.json` entry, its
`page-directions.md` entry, its flows, the fixture slice, the picked direction.

## The method, in this order

Do the steps in order. Write a one-line note for each before you draw.

1. **Name the screen's one question.** Take it from `page-directions.md` (`Question:`). For `book`:
   "Can I have this room at this time, and if not, what can I have?" For `admin-utilisation`: "Which
   resources are used, which are wasted, and when?" Every region serves that question or leaves.

2. **Establish place, only where the user arrives.** Entry and empty states say where you are and what to do
   next ("No bookings yet. Find a room."). A populated screen spends no space on welcome.

3. **Draw the data's own shape, once, at feature scale.** Pick the one shape the data really has (a day's
   free/busy strip, hours by weekday, a ranking) and draw it big enough to read at a glance. Use **observed
   values only**, from `derived.json` or the seed. A gap is information: an empty hour is drawn as empty,
   never smoothed or filled. No decorative charts, no invented trend lines.

4. **Make the answer the loudest thing.** The figure or verdict that answers the question gets the largest
   type and the strongest contrast. Numbers, times and dates use tabular numerals (`k-num`). Status is a
   **glyph and a word** as well as a colour (`status-tag`), never colour alone (A11Y-1).

5. **One static signature per screen.** One move drawn from the data that makes this screen recognisable
   (`page-directions.md`'s `Signature:`, inside the direction's `signatureMove`). It does not animate. Only
   one.

6. **Draw every state the screen lists.** Populated (`ready`), `empty`, `loading` (skeleton in each
   loading region), `error`, `overflow` (long names, many rows, five violations), and the domain states it
   lists: `clash` (BOOK-1, BOOK-9), `violation` (all of them at once, BOOK-3), `pending` (CON-9),
   `cancelled`, `released` (BOOK-7), `out-of-hours` (CON-4), `busy` (UX-2), `preview`, `confirm`,
   `forbidden`, `deactivated`, `no-key` (AGENT-6), `thinking`, `proposal` (AGENT-3), `answer`,
   `misunderstood` (the assistant asks again). A state not drawn is a bug the builder will ship.

7. **One primary action.** One filled button per screen state (`page-directions.md`'s `Primary action:`).
   Its label starts with a verb and names the object ("Book Thames"). Everything else is secondary or a
   link. In `busy`, the primary shows its busy snippet: `disabled`, `aria-busy="true"`, the busy label
   ("Booking…").

8. **Cut the weakest 10%.** Look at the shots. Remove the element that does least for the question. Repeat
   until nothing else can go. **Never cut a state** and never cut a region `screens.json` lists.

## What every page must meet

- **Two widths.** Each page is shot at 1440 and 390, dark theme only. No sideways scroll at either. One
  breakpoint, 48rem: two columns at or above, stacked below.
- **Regions tagged.** Each region is one element with `data-region="<id>"` and `data-req="<IDs, space
  separated>"`, exactly as in `screens.json`, in its order. On each state's page, exactly the regions whose
  `states` include that state. Every component root keeps its `data-comp`.
- **Kit-only composition.** Start from the `app-shell` snippet with that role's nav. Paste each component
  instance from its snippet for that state (`docs/design/stylekit/components/<id>/<state>.html`); change only
  the text and the repeated children. Outside components use only `s-*` layout classes.
- **Hygiene.** Link only the kit's `tokens.css` and `kit.css`. No `<script>`, no `<style>`, no `style=`, no
  external URL, no literal colour, no image. Icons are Lucide 1.67.0 glyphs inside `k-icon`, never the only
  label.
- **Honest text.** Every name, number, time, date and email comes from `seed.json`, `derived.json` or the
  page's variant, or is fixed UI copy. Dates `dd/mm/yyyy`, times 24-hour `HH:mm`, ranges with an en dash
  (`14:00–15:00`), "Times are UK time" said once (UX-1). No lorem, TODO, TBD or placeholder words.
- **Voice** (design-system C9): sentence case, no exclamation marks, no praise. Errors say what went wrong,
  then how to fix it. Violations: the rule in words, then its ID as a `rule-chip`. The assistant says what it
  will do, then asks.
- **Accessibility** (A11Y-1): visible labels, focus visible, targets ≥ 24 × 24 px, landmarks from the shell,
  contrast from the tokens only.
- **Motion** marks a change of state only. Nothing loops but the spinner. Nothing needs dragging.

## Direction mockups (stage 3)

Same method, for the two canary screens: `book` in its `clash` state and `admin-utilisation` in `ready`,
at `docs/design/mockups/<dir>/`, with one `mockup.css` that expresses the direction (its palette, type,
density and signature). Regions tagged as above, fixture values only, no script, no external URL. The
direction's `interfaceEmphasis` tells you which steps above to push hardest.

## Screenshots from a script, then look

- Mockups: `node .claude/scripts/design/shots.mjs --mockups`.
- Screens: `node .claude/scripts/design/audit-screens.mjs --screens <id> --shots`, which also runs the audit.
- Kit: `node .claude/scripts/design/audit-kit.mjs`.
- Open every PNG you made. Compare it with the picked direction's canary mockups or the signed kit. Ask: is
  the answer the loudest thing? Is there one primary action? Is the signature there and only once? A script
  PASS is not a look. Fix, re-shoot, then stop.
