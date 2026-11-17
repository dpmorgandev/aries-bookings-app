# Screens wave preamble · member

The same text opens every screen prompt in this wave (screens C2). Read it as the rules you draw to.

## The picked direction

`dir-e` (Seat count), no borrows (docs/design/signoff.md D2). The kit was signed at D3 (docs/design/signoff.md).
Reference: docs/design/mockups/dir-e/book.html and docs/design/mockups/shots/dir-e-book-1440.png; the signed sink
docs/design/stylekit/kitchen-sink.html and its shots docs/design/stylekit/_shots/sink-{1440,390}.png.

```json
{
  "id": "dir-e",
  "name": "Seat count",
  "governingIdea": "Fit matters as much as free, so people against seats is a figure beside every resource and the right-sized choice is the obvious one.",
  "singleMindedProposition": "It shows me how many seats I'd fill before I pick a room.",
  "interfaceEmphasis": [
    "data-shape",
    "loudest-answer"
  ],
  "excludes": [
    "no shade without its figure beside it, and no scale normalised to its own maximum (CI-20, CI-22)",
    "no chart without the table of its values (PA-16)",
    "no ratio without the hours or seats behind it, and a null shown as a dash with its reason (DT-33)",
    "no cards around table rows: alternatives are rows with columns"
  ],
  "layoutArchetype": "comparison table: the asked-for resource and its alternatives as rows, with time, people and seats in aligned columns; regions stay in screens.json order",
  "toneRegister": "dry and numerate",
  "signatureMove": "The fit figure: people over seats in tabular numerals beside every resource name, e.g. 6 / 8; on the clash screen the clash panel and its alternatives line up as rows reading Thames 14:00–15:00 6 / 8 Booked, Thames 13:00–14:00 6 / 8, Thames 15:00–16:00 6 / 8, Thames 12:45–13:45 6 / 8 and Kew 14:00–15:00 6 / 6, figures from request.attendees and alternatives[].seats, no component added.",
  "world": "A depot tally board: counts in columns, figures chalked in, nothing decorative.",
  "derivedStyle": {
    "palette": {
      "--c-bg": "#121314",
      "--c-surface": "#1b1c1e",
      "--c-surface-sunken": "#0a0b0c",
      "--c-text": "#ebeced",
      "--c-text-muted": "#a2a5a9",
      "--c-border": "#2b2d30",
      "--c-border-strong": "#6c7076",
      "--c-primary": "#f4aa4a",
      "--c-on-primary": "#1f1203",
      "--c-focus": "#9fe7ff",
      "--c-danger": "#ff8aa0",
      "--c-on-danger": "#2a0710",
      "--c-success": "#6fd3a8",
      "--c-warning": "#e6d75c",
      "--c-info": "#8cb4ff"
    },
    "aaPairs": [
      {
        "fg": "--c-text",
        "bg": "--c-bg",
        "min": 4.5,
        "ratio": 15.7
      },
      {
        "fg": "--c-text",
        "bg": "--c-surface",
        "min": 4.5,
        "ratio": 14.4
      },
      {
        "fg": "--c-text",
        "bg": "--c-surface-sunken",
        "min": 4.5,
        "ratio": 16.7
      },
      {
        "fg": "--c-text-muted",
        "bg": "--c-bg",
        "min": 4.5,
        "ratio": 7.5
      },
      {
        "fg": "--c-text-muted",
        "bg": "--c-surface",
        "min": 4.5,
        "ratio": 6.9
      },
      {
        "fg": "--c-text-muted",
        "bg": "--c-surface-sunken",
        "min": 4.5,
        "ratio": 8
      },
      {
        "fg": "--c-primary",
        "bg": "--c-bg",
        "min": 4.5,
        "ratio": 9.5
      },
      {
        "fg": "--c-primary",
        "bg": "--c-surface",
        "min": 4.5,
        "ratio": 8.7
      },
      {
        "fg": "--c-primary",
        "bg": "--c-surface-sunken",
        "min": 4.5,
        "ratio": 10
      },
      {
        "fg": "--c-danger",
        "bg": "--c-bg",
        "min": 4.5,
        "ratio": 8.3
      },
      {
        "fg": "--c-danger",
        "bg": "--c-surface",
        "min": 4.5,
        "ratio": 7.6
      },
      {
        "fg": "--c-danger",
        "bg": "--c-surface-sunken",
        "min": 4.5,
        "ratio": 8.8
      },
      {
        "fg": "--c-success",
        "bg": "--c-bg",
        "min": 4.5,
        "ratio": 10.2
      },
      {
        "fg": "--c-success",
        "bg": "--c-surface",
        "min": 4.5,
        "ratio": 9.4
      },
      {
        "fg": "--c-success",
        "bg": "--c-surface-sunken",
        "min": 4.5,
        "ratio": 10.8
      },
      {
        "fg": "--c-warning",
        "bg": "--c-bg",
        "min": 4.5,
        "ratio": 12.6
      },
      {
        "fg": "--c-warning",
        "bg": "--c-surface",
        "min": 4.5,
        "ratio": 11.6
      },
      {
        "fg": "--c-warning",
        "bg": "--c-surface-sunken",
        "min": 4.5,
        "ratio": 13.4
      },
      {
        "fg": "--c-on-primary",
        "bg": "--c-primary",
        "min": 4.5,
        "ratio": 9.3
      },
      {
        "fg": "--c-on-danger",
        "bg": "--c-danger",
        "min": 4.5,
        "ratio": 8.3
      },
      {
        "fg": "--c-border-strong",
        "bg": "--c-bg",
        "min": 3,
        "ratio": 3.7
      },
      {
        "fg": "--c-border-strong",
        "bg": "--c-surface",
        "min": 3,
        "ratio": 3.4
      },
      {
        "fg": "--c-focus",
        "bg": "--c-bg",
        "min": 3,
        "ratio": 13.6
      },
      {
        "fg": "--c-focus",
        "bg": "--c-surface",
        "min": 3,
        "ratio": 12.5
      },
      {
        "fg": "--c-primary",
        "bg": "--c-bg",
        "min": 3,
        "ratio": 9.5
      },
      {
        "fg": "--c-primary",
        "bg": "--c-surface",
        "min": 3,
        "ratio": 8.7
      }
    ],
    "type": {
      "face": "Inter",
      "licence": "OFL-1.1",
      "tnum": true
    },
    "density": "compact"
  },
  "voiceSample": [
    "Book Kew, 6 seats",
    "Thames (8 seats) is booked 14:00–15:00. Kew (6 seats) is free then and fits your 6; pick it below, or Thames at 15:00–16:00.",
    "I'll book Kew, Tue 24/11/2026, 14:00–15:00, for 6 of its 6 seats. Confirm?"
  ],
  "citations": [
    "DT-29",
    "DT-33",
    "CP-6",
    "CI-16",
    "CI-20",
    "CI-22",
    "PA-11",
    "PA-16"
  ]
}
```

## Composition rules (screens C2, C3)

### C2 The artifact

- **Pages.** `docs/design/screens/<id>/<state>.html`, one per state in the screen's `states`. A page is responsive:
  the same file is shot at 1440 and at 390, dark theme only (Q9). The assistant's states (`thinking`, `proposal`, `answer`,
  `misunderstood`, `no-key`, `member-own`) are pages of `assistant`, drawn open over the page its flow names.
- **Links.** A page links only `../../../../src/Aries.Bookings.Web/src/app/kit/tokens.css` and `kit.css`. No
  `<script>`, no `<style>`, no `style=` attribute and no external URL.
- **Composition.** A page starts from the `app-shell` snippet with that role's nav (`primaryNav`). Every component
  instance is pasted from its snippet for that state; only the text and the repeated children change. Elements
  outside components use only `s-*` layout classes. A page in the `busy` state shows the write's control in its
  kit `busy` snippet (UX-2); `loading` uses `skeleton` in each loading region.
- **One shared preamble** per wave, `docs/design/screens/_preamble.md`: the `app-shell` snippets as bytes and a
  linked index of every other snippet (id · state · path under `docs/design/stylekit/components/`), which the
  designer reads and pastes byte for byte (C5 check 3 fails any root or `k-*` class that differs; F1/2: all snippets
  as bytes made each prompt ~320 KB, too large to dispatch), design-system C9's voice rules, the picked direction (with D2's borrows), the fixture rules (C4), the composition
  rules above, and what the main session's look at the last wave found.
- **Per-screen prompt** `docs/design/screens/<id>/prompt.md` (saved, B4): the preamble by reference, the screen's
  `screens.json` entry, its `page-directions.md` entry, its flows, the fixture slice it shows, and for `book` the
  picked direction's canary mockup. The designer runs `interface-craft`.
- **No second manifest** while drawing. `screen.json` is generated at D4 (C7), never hand-written.

### C3 Region tagging

- Each region is one element carrying `data-region="<region id>"` and `data-req="<its req, space separated>"`,
  exactly as in `screens.json`, in `screens.json` order. Every component root keeps its `data-comp`.
- On each state's page, the regions are exactly those whose `states` include that state.
- COULD regions (`could: true`) are drawn and tagged like any other. If the cut order removes one, it is deleted
  through C9, and its IDs move to `notOnScreens` (ui-research C6).

Decisions for this stage:
- A page is `docs/design/screens/<id>/<state>.html`: `<!doctype html>`, `<html lang="en-GB">`, a `<title>`,
  `<link rel="icon" href="data:,">`, then exactly these two stylesheets in this order and nothing else in `<head>`:
  `<link rel="stylesheet" href="../../../../src/Aries.Bookings.Web/src/app/kit/tokens.css">` and
  `<link rel="stylesheet" href="../../../../src/Aries.Bookings.Web/src/app/kit/kit.css">`.
- The body is the `app-shell` snippet for the role (`member` or `admin`), with the regions inside its `<main>`.
  `sign-in` and `not-found` keep the shell as their screens.json entry lists it. Set `aria-current="page"` on
  the nav link for this screen (or none if the screen is not in the nav).
- Each region is one element, `<section>` or `<div class="s-…">`, carrying `data-region` and `data-req`
  (`data-req=""` when the region has no req), in screens.json order, holding only kit snippets and `s-*` layout.
- Paste a snippet for the state you need with its `data-comp` root unchanged in tag and classes; change only the
  text and repeat its children. Nested primitives inside a pattern stay as the pattern's snippet has them (no
  `data-comp` of their own). A component listed on the region but pasted on its own keeps its `data-comp`.
- `data-sink="…"` is a kitchen-sink device for pinning hover, focus and visited. Never put it on a screen page.
- `k-num` and `k-icon` may sit anywhere. Icons only as the kit pastes them (the 32 in sections/tokens.html).
- A busy page shows the write control as the kit's busy snippet: `disabled`, `aria-busy="true"`, label kept.
- No `<script>`, `<style>`, `style=` or external URL. No literal colour. No light theme.

## Voice (design-system C9)

### C9 Voice and microcopy

- **Case and tone.** Sentence case; the domain's words: book, slot, seats, rule, block. No exclamation marks, no
  praise, no "Oops". The picked direction's `voiceSample` sets the register inside these rules.
- **Buttons** start with a verb and name the object: "Book Thames", "Cancel booking", "Add user". Busy labels use
  the same verb: "Booking…", "Cancelling…" (C15).
- **Times and dates (UX-1).** Times 24-hour, joined with an en dash: "14:00–15:00". Dates dd/mm/yyyy, with a short
  weekday where it helps: "Tue 24/11/2026". Everything is Europe/London, said once ("Times are UK time").
  Durations "4 h", "30 min".
- **Errors say what went wrong, then how to fix it.** "Thames is booked 14:00–15:00. Pick another time or one of
  the free rooms below."
- **Violations name the rule in words first, then its ID as a `rule-chip`**: "Rooms can be booked for at most
  4 h. Shorten the booking to 4 h or less. `CON-1`". ASSUMES (api-contract): each violation `detail` ends with
  its fix.
- **Rules up front (CON-10)** join the API's `text` values with " · ": "Max 4 h · Book 24 h ahead · Mon–Fri
  08:00–19:00".
- **Empty states** say what to do next: "No bookings yet. Find a room."
- **Destructive confirmations** state the consequence, and ask for a reason where a rule needs one.
- **The assistant** says what it will do, then asks: "I'll book Thames, Tue 24/11/2026, 14:00–15:00, for 6.
  Confirm?" Misunderstood: "I didn't follow that. Which day, and for how many people?"
- **With no key (AGENT-6):** "The assistant is off: no API key is set. Everything else works."

## The fixture (screens C4)

### C4 The design fixture (`docs/design/fixture/`, written in stage 1b)

- **`seed.json`** is written by `fixture.mjs` from data-model C10: every named user, resource, type-default and
  override constraint, catering item, and named future booking, with C10's names, seats, features, plates, flags
  and reasons; 8 past weeks of bookings in C10's shape from a fixed seed (20261123), each on the 15-minute grid and
  inside the resource's CON-4 window, about 10% cancelled with C10's reasons; the activity entries for every created
  and cancelled booking (channel `System` for seeded rows); and a few entries showing the channels: one `Ui`, one
  `Assistant` with its message (AUDIT-4), one on-behalf booking (BOOK-10).
- **Design "now"** is Mon 23/11/2026 10:00 Europe/London, `2026-11-23T10:00:00Z`. "Tomorrow" is Tue 24/11/2026.
- **`derived.json`** holds the figures, computed with data-model C9's formulas over the 4 weeks before "now":
  utilisation, seat utilisation, most and least used, peak hours by weekday × hour, the right-size nudge. CON-10
  lines are in the API's `text` form. Labelled "design estimate: the API is the truth".
- **`variants/<name>.json`** hold the non-ready states: `violations-422`, `clash-409` (Thames tomorrow 14:00–15:00
  with `alternatives[]`), `preview-con11`, `retire-res2`, `block-res5`, `proposal` (AGENT-3), `misunderstood`,
  `no-key` (AGENT-6), `overflow` (long names, 60 results, five violations). Each has api-contract C2's shape and
  refers only to seed rows. `fixture.mjs` checks a clash really overlaps a seed booking and each alternative is
  really free; the reviewer checks each violation really breaks that resource's seed constraint.
- **`fixture.mjs` fails if** an id reference doesn't resolve; two active bookings (Blocks included) on one resource
  overlap, counting CON-7 buffers; an instant is off the 15-minute grid; a named C10 row is missing or differs.
- **Display form (UX-1).** `fixture.mjs` also writes each date as dd/mm/yyyy and each time as 24-hour `HH:mm` in
  Europe/London; pages use only those forms.
- **Nothing on a screen is typed in by hand.** Every name, number, time, date and email comes from `seed.json`,
  `derived.json` or the cited variant, or is fixed UI copy.

Fixed copy: phrases that name a figure but are UI copy, not data (such as "1 field to fix"), are listed in
docs/design/screens/_fixed-copy.txt. A new one goes in your reply's `notes` as `fixed-copy: "<phrase>"`; the
main session adds it. Every other name, number, time, date, percentage and email comes from the fixture.

## What the last look found

The look at the signed kit (docs/trace/F1/gates.log, 19:00 and D3) found it matches dir-e. Carry these into the screens:
- The seat signature is the fit figure (`__fit`, `__people`, `__of`) and the seat boxes (`__boxes`, `__person`,
  `__seat`) inside each component that names a resource. Show it wherever a resource is named; never invent a
  `k-fit` or `k-seats` class.
- In a `clash-panel`, the first free row's button is the one filled button (the kit does this in CSS). Do not add
  a second primary action on the page.
- `alternative-card` is a table row; it only appears inside `clash-panel`'s table.
- The `app-shell` Assistant opener has `aria-expanded="false"` on member and admin pages; only W3 opens it.
- The two shells use ids `main-member` and `main-admin` for the skip link; keep the one your role uses.
- `meter` low and high read "Least used" and "Most used"; they come from derived insights, not a threshold.
- `confirm-dialog` is a `<dialog>` shown in place; on a screen draw it open (as the snippet does) over the page.
- Gaps the kit left, not to be invented on a screen: `time-field` has no open listbox; `nudge` has no busy state.
- Dates dd/mm/yyyy with a short weekday where it helps; times 24-hour with an en dash; "Times are UK time" once.

## Self-check

Before you reply run `node .claude/scripts/design/audit-screens.mjs --screens <your id> --shots`, open your
shots in docs/design/screens/<id>/_shots/, fix what they show, and run it again until it exits 0. The run also
writes docs/design/screens/audit.json; that file is the main session's, so leave it as the run leaves it.
Write only inside docs/design/screens/<your id>/.

## The snippets

Signed at D3. Each lives at `docs/design/stylekit/components/<id>/<state>.html` (a state's spaces and brackets
become `-`). Read every snippet you paste from its file and paste it byte for byte: audit-screens check 3 fails any
component root whose tag or classes differ from its snippet, and any `k-*` class the component's snippets don't
use. Links below are relative to this file (docs/design/screens/_preamble.md).

| Component | States |
|---|---|
| `activity-entry` | [default](../stylekit/components/activity-entry/default.html) · [expanded](../stylekit/components/activity-entry/expanded.html) · [assistant](../stylekit/components/activity-entry/assistant.html) |
| `alternative-card` | [default](../stylekit/components/alternative-card/default.html) · [busy](../stylekit/components/alternative-card/busy.html) · [booked](../stylekit/components/alternative-card/booked.html) · [gone](../stylekit/components/alternative-card/gone.html) |
| `assistant-panel` | [side (1440)](../stylekit/components/assistant-panel/side--1440-.html) · [sheet (390)](../stylekit/components/assistant-panel/sheet--390-.html) · [off](../stylekit/components/assistant-panel/off.html) |
| `availability-strip` | [free](../stylekit/components/availability-strip/free.html) · [busy](../stylekit/components/availability-strip/busy.html) · [out-of-hours](../stylekit/components/availability-strip/out-of-hours.html) · [block](../stylekit/components/availability-strip/block.html) |
| `booking-card` | [upcoming](../stylekit/components/booking-card/upcoming.html) · [past](../stylekit/components/booking-card/past.html) · [cancelled](../stylekit/components/booking-card/cancelled.html) · [pending](../stylekit/components/booking-card/pending.html) · [released](../stylekit/components/booking-card/released.html) · [block](../stylekit/components/booking-card/block.html) |
| `button` | [default](../stylekit/components/button/default.html) · [hover](../stylekit/components/button/hover.html) · [focus](../stylekit/components/button/focus.html) · [disabled](../stylekit/components/button/disabled.html) · [busy](../stylekit/components/button/busy.html) |
| `catering-addon` | [default](../stylekit/components/catering-addon/default.html) · [invalid](../stylekit/components/catering-addon/invalid.html) · [disabled](../stylekit/components/catering-addon/disabled.html) |
| `chat-log` | [empty](../stylekit/components/chat-log/empty.html) · [some](../stylekit/components/chat-log/some.html) |
| `chat-message` | [user](../stylekit/components/chat-message/user.html) · [assistant](../stylekit/components/chat-message/assistant.html) · [thinking](../stylekit/components/chat-message/thinking.html) · [misunderstood](../stylekit/components/chat-message/misunderstood.html) · [refused](../stylekit/components/chat-message/refused.html) |
| `checkbox` | [default](../stylekit/components/checkbox/default.html) · [focus](../stylekit/components/checkbox/focus.html) · [invalid](../stylekit/components/checkbox/invalid.html) · [disabled](../stylekit/components/checkbox/disabled.html) |
| `citation-list` | [default](../stylekit/components/citation-list/default.html) |
| `clash-panel` | [default](../stylekit/components/clash-panel/default.html) |
| `confirm-dialog` | [plain](../stylekit/components/confirm-dialog/plain.html) · [reason-required](../stylekit/components/confirm-dialog/reason-required.html) · [busy](../stylekit/components/confirm-dialog/busy.html) |
| `data-table` | [default](../stylekit/components/data-table/default.html) · [loading](../stylekit/components/data-table/loading.html) · [empty](../stylekit/components/data-table/empty.html) · [overflow](../stylekit/components/data-table/overflow.html) |
| `date-field` | [default](../stylekit/components/date-field/default.html) · [focus](../stylekit/components/date-field/focus.html) · [invalid](../stylekit/components/date-field/invalid.html) · [disabled](../stylekit/components/date-field/disabled.html) · [open](../stylekit/components/date-field/open.html) |
| `demo-picker` | [default](../stylekit/components/demo-picker/default.html) · [busy](../stylekit/components/demo-picker/busy.html) |
| `empty-state` | [default](../stylekit/components/empty-state/default.html) |
| `error-summary` | [one](../stylekit/components/error-summary/one.html) · [many](../stylekit/components/error-summary/many.html) |
| `field` | [default](../stylekit/components/field/default.html) · [invalid](../stylekit/components/field/invalid.html) · [disabled](../stylekit/components/field/disabled.html) |
| `filter-bar` | [default](../stylekit/components/filter-bar/default.html) · [applied](../stylekit/components/filter-bar/applied.html) |
| `form-with-aside` | [default](../stylekit/components/form-with-aside/default.html) · [stacked](../stylekit/components/form-with-aside/stacked.html) |
| `hour-bars` | [default](../stylekit/components/hour-bars/default.html) |
| `impact-list` | [empty](../stylekit/components/impact-list/empty.html) · [some](../stylekit/components/impact-list/some.html) · [many](../stylekit/components/impact-list/many.html) |
| `inline-alert` | [error](../stylekit/components/inline-alert/error.html) · [info](../stylekit/components/inline-alert/info.html) |
| `link` | [default](../stylekit/components/link/default.html) · [hover](../stylekit/components/link/hover.html) · [focus](../stylekit/components/link/focus.html) · [visited](../stylekit/components/link/visited.html) |
| `meter` | [default](../stylekit/components/meter/default.html) · [low](../stylekit/components/meter/low.html) · [high](../stylekit/components/meter/high.html) |
| `nudge` | [default](../stylekit/components/nudge/default.html) · [dismissed](../stylekit/components/nudge/dismissed.html) |
| `number-field` | [default](../stylekit/components/number-field/default.html) · [focus](../stylekit/components/number-field/focus.html) · [invalid](../stylekit/components/number-field/invalid.html) · [disabled](../stylekit/components/number-field/disabled.html) |
| `page-header` | [default](../stylekit/components/page-header/default.html) |
| `pagination` | [first](../stylekit/components/pagination/first.html) · [middle](../stylekit/components/pagination/middle.html) · [last](../stylekit/components/pagination/last.html) |
| `proposal-card` | [proposed](../stylekit/components/proposal-card/proposed.html) · [confirming](../stylekit/components/proposal-card/confirming.html) · [confirmed](../stylekit/components/proposal-card/confirmed.html) · [declined](../stylekit/components/proposal-card/declined.html) · [refused](../stylekit/components/proposal-card/refused.html) |
| `ranking-list` | [default](../stylekit/components/ranking-list/default.html) |
| `resource-card` | [default](../stylekit/components/resource-card/default.html) · [highlighted](../stylekit/components/resource-card/highlighted.html) · [smaller-alternative](../stylekit/components/resource-card/smaller-alternative.html) |
| `rule-chip` | [default](../stylekit/components/rule-chip/default.html) · [violated](../stylekit/components/rule-chip/violated.html) |
| `rules-preview` | [default](../stylekit/components/rules-preview/default.html) · [violated](../stylekit/components/rules-preview/violated.html) |
| `select` | [default](../stylekit/components/select/default.html) · [focus](../stylekit/components/select/focus.html) · [invalid](../stylekit/components/select/invalid.html) · [disabled](../stylekit/components/select/disabled.html) |
| `skeleton` | [default](../stylekit/components/skeleton/default.html) |
| `spinner` | [default](../stylekit/components/spinner/default.html) |
| `status-tag` | [confirmed](../stylekit/components/status-tag/confirmed.html) · [pending](../stylekit/components/status-tag/pending.html) · [cancelled](../stylekit/components/status-tag/cancelled.html) · [released](../stylekit/components/status-tag/released.html) · [block](../stylekit/components/status-tag/block.html) · [retired](../stylekit/components/status-tag/retired.html) · [deactivated](../stylekit/components/status-tag/deactivated.html) |
| `success-banner` | [default](../stylekit/components/success-banner/default.html) |
| `text-field` | [default](../stylekit/components/text-field/default.html) · [focus](../stylekit/components/text-field/focus.html) · [invalid](../stylekit/components/text-field/invalid.html) · [disabled](../stylekit/components/text-field/disabled.html) |
| `textarea` | [default](../stylekit/components/textarea/default.html) · [focus](../stylekit/components/textarea/focus.html) · [invalid](../stylekit/components/textarea/invalid.html) · [disabled](../stylekit/components/textarea/disabled.html) |
| `time-field` | [default](../stylekit/components/time-field/default.html) · [focus](../stylekit/components/time-field/focus.html) · [invalid](../stylekit/components/time-field/invalid.html) · [disabled](../stylekit/components/time-field/disabled.html) |
| `violation-list` | [one](../stylekit/components/violation-list/one.html) · [many](../stylekit/components/violation-list/many.html) |

### The shell, as bytes

#### app-shell/admin.html

```html
<div class="k-app-shell" data-comp="app-shell · layout · admin">
          <a class="k-app-shell__skip" href="#main-admin">Skip to main content</a>
          <header class="k-app-shell__bar">
            <a class="k-app-shell__product" href="/find">Aries bookings</a>
            <nav class="k-app-shell__nav" aria-label="Primary">
              <ul class="k-app-shell__links">
                <li><a class="k-app-shell__link" href="/find">Find</a></li>
                <li><a class="k-app-shell__link" href="/bookings">My bookings</a></li>
                <li><a class="k-app-shell__link" href="/admin/bookings">All bookings</a></li>
                <li><a class="k-app-shell__link" href="/admin/resources">Resources</a></li>
                <li><a class="k-app-shell__link" href="/admin/users">Users</a></li>
                <li><a class="k-app-shell__link" href="/admin/utilisation" aria-current="page">Utilisation</a></li>
                <li><a class="k-app-shell__link" href="/activity">Activity</a></li>
              </ul>
            </nav>
            <div class="k-app-shell__tools">
              <button type="button" class="k-app-shell__assistant" aria-expanded="false"><span class="k-icon" data-icon="bot" aria-hidden="true"><svg class="lucide lucide-bot" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 8V4H8"></path><rect width="16" height="12" x="4" y="8" rx="2"></rect><path d="M2 14h2"></path><path d="M20 14h2"></path><path d="M15 13v2"></path><path d="M9 13v2"></path></svg></span>Assistant</button>
              <span class="k-app-shell__who">Priya Shah <span class="k-app-shell__role">· Admin</span></span>
              <button type="button" class="k-app-shell__signout"><span class="k-icon" data-icon="log-out" aria-hidden="true"><svg class="lucide lucide-log-out" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m16 17 5-5-5-5"></path><path d="M21 12H9"></path><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path></svg></span>Sign out</button>
            </div>
          </header>
          <main class="k-app-shell__main" id="main-admin" tabindex="-1">
            <header class="k-page-header">
              <div class="k-page-header__row"><div class="k-page-header__heading"><h1 class="k-page-header__title">Utilisation</h1></div></div>
              <p class="k-page-header__meta k-num">26/10/2026–22/11/2026 · Times are UK time.</p>
            </header>
          </main>
        </div>
```

#### app-shell/member.html

```html
<div class="k-app-shell" data-comp="app-shell · layout · member">
          <a class="k-app-shell__skip" href="#main-member">Skip to main content</a>
          <header class="k-app-shell__bar">
            <a class="k-app-shell__product" href="/find">Aries bookings</a>
            <nav class="k-app-shell__nav" aria-label="Primary">
              <ul class="k-app-shell__links">
                <li><a class="k-app-shell__link" href="/find" aria-current="page">Find</a></li>
                <li><a class="k-app-shell__link" href="/bookings">My bookings</a></li>
                <li><a class="k-app-shell__link" href="/activity">Activity</a></li>
              </ul>
            </nav>
            <div class="k-app-shell__tools">
              <button type="button" class="k-app-shell__assistant" aria-expanded="false"><span class="k-icon" data-icon="bot" aria-hidden="true"><svg class="lucide lucide-bot" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 8V4H8"></path><rect width="16" height="12" x="4" y="8" rx="2"></rect><path d="M2 14h2"></path><path d="M20 14h2"></path><path d="M15 13v2"></path><path d="M9 13v2"></path></svg></span>Assistant</button>
              <span class="k-app-shell__who">Sam Okafor <span class="k-app-shell__role">· Member</span></span>
              <button type="button" class="k-app-shell__signout"><span class="k-icon" data-icon="log-out" aria-hidden="true"><svg class="lucide lucide-log-out" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m16 17 5-5-5-5"></path><path d="M21 12H9"></path><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path></svg></span>Sign out</button>
            </div>
          </header>
          <main class="k-app-shell__main" id="main-member" tabindex="-1">
            <header class="k-page-header">
              <div class="k-page-header__row"><div class="k-page-header__heading"><h1 class="k-page-header__title">Find</h1></div></div>
              <p class="k-page-header__meta k-num">Times are UK time.</p>
            </header>
          </main>
        </div>
```

---

# 30 · designer · F1 · screens member booking

Stage: screens, wave member (screens C1). Run interface-craft.

Inputs:
- docs/design/screens/_preamble.md (above, verbatim)
- docs/design/screens.json (`booking`, below), docs/design/page-directions.md (`booking`, below), docs/design/flows.md
- docs/design/fixture/seed.json, derived.json, variants/clash-409.json, variants/violations-422.json
- docs/design/stylekit/components/ (the snippets above)

Task:
- Screen `booking` (/bookings/:id, Member and Admin). Rules: BOOK-6, RES-4, AGENT-4, BOOK-10, UX-1, BOOK-5, BOOK-3, BOOK-1, BOOK-9, API-2, BOOK-4, UX-2, BOOK-8, AUDIT-2.
- Draw every state: docs/design/screens/booking/ready.html, docs/design/screens/booking/loading.html, docs/design/screens/booking/error.html, docs/design/screens/booking/busy.html, docs/design/screens/booking/confirm.html, docs/design/screens/booking/violation.html, docs/design/screens/booking/clash.html, docs/design/screens/booking/success.html, docs/design/screens/booking/pending.html, docs/design/screens/booking/cancelled.html, docs/design/screens/booking/released.html, docs/design/screens/booking/forbidden.html.
- Each page holds exactly the regions whose `states` include that state, in this order, tagged as screens C3 says.
- Fixture slice: seed.bookings, seed.cateringItems, derived.rules, variants/clash-409, variants/violations-422.
- Shoot at 1440 and 390 with `audit-screens.mjs --screens booking --shots`; it must exit 0.

screens.json entry:

```json
{
  "id": "booking",
  "title": "Booking",
  "route": "/bookings/:id",
  "roles": [
    "Member",
    "Admin"
  ],
  "flows": [
    "FL-8",
    "FL-9",
    "FL-10",
    "FL-16",
    "FL-20"
  ],
  "group": "member",
  "states": [
    "ready",
    "loading",
    "error",
    "busy",
    "confirm",
    "violation",
    "clash",
    "success",
    "pending",
    "cancelled",
    "released",
    "forbidden"
  ],
  "data": [
    "seed.bookings",
    "seed.cateringItems",
    "derived.rules",
    "variants/clash-409",
    "variants/violations-422"
  ],
  "components": [
    "app-shell",
    "page-header",
    "link",
    "booking-card",
    "status-tag",
    "inline-alert",
    "field",
    "date-field",
    "time-field",
    "number-field",
    "button",
    "violation-list",
    "rule-chip",
    "clash-panel",
    "alternative-card",
    "confirm-dialog",
    "textarea"
  ],
  "requirements": [
    "BOOK-6",
    "RES-4",
    "AGENT-4",
    "BOOK-10",
    "UX-1",
    "BOOK-5",
    "BOOK-3",
    "BOOK-1",
    "BOOK-9",
    "API-2",
    "BOOK-4",
    "UX-2",
    "BOOK-8",
    "AUDIT-2"
  ],
  "regions": [
    {
      "id": "page-header",
      "req": [],
      "could": false,
      "components": [
        "app-shell",
        "page-header",
        "link"
      ],
      "states": [
        "ready",
        "loading",
        "error",
        "busy",
        "confirm",
        "violation",
        "clash",
        "success",
        "pending",
        "cancelled",
        "released",
        "forbidden"
      ],
      "shows": [
        "booking.title"
      ],
      "actions": []
    },
    {
      "id": "booking-detail",
      "req": [
        "BOOK-6",
        "RES-4",
        "AGENT-4",
        "BOOK-10",
        "UX-1"
      ],
      "could": false,
      "components": [
        "booking-card",
        "status-tag",
        "inline-alert"
      ],
      "states": [
        "ready",
        "loading",
        "error",
        "busy",
        "confirm",
        "violation",
        "clash",
        "success",
        "pending",
        "cancelled",
        "released",
        "forbidden"
      ],
      "shows": [
        "booking.resource.name",
        "booking.start",
        "booking.end",
        "booking.attendees",
        "booking.status",
        "booking.catering",
        "booking.bookedFor.name",
        "booking.bookedBy.name",
        "booking.cancelReason"
      ],
      "actions": []
    },
    {
      "id": "change-form",
      "req": [
        "BOOK-5",
        "BOOK-3",
        "BOOK-1",
        "BOOK-9",
        "API-2"
      ],
      "could": false,
      "components": [
        "field",
        "date-field",
        "time-field",
        "number-field",
        "button",
        "violation-list",
        "rule-chip",
        "clash-panel",
        "alternative-card"
      ],
      "states": [
        "ready",
        "busy",
        "violation",
        "clash",
        "success"
      ],
      "shows": [
        "request.date",
        "request.start",
        "request.end",
        "request.attendees",
        "problem.violations[].detail",
        "alternatives[].resourceName"
      ],
      "actions": [
        "save the change (re-checked as new)"
      ]
    },
    {
      "id": "cancel",
      "req": [
        "BOOK-4",
        "UX-2"
      ],
      "could": false,
      "components": [
        "confirm-dialog",
        "textarea",
        "button"
      ],
      "states": [
        "ready",
        "confirm",
        "busy",
        "cancelled"
      ],
      "shows": [
        "booking.resource.name",
        "booking.start"
      ],
      "actions": [
        "cancel the booking (confirm first)"
      ]
    },
    {
      "id": "calendar-invite",
      "req": [
        "BOOK-8"
      ],
      "could": true,
      "components": [
        "link"
      ],
      "states": [
        "ready"
      ],
      "shows": [
        "booking.id"
      ],
      "actions": [
        "download the .ics invite"
      ]
    },
    {
      "id": "history-link",
      "req": [
        "AUDIT-2"
      ],
      "could": false,
      "components": [
        "link"
      ],
      "states": [
        "ready",
        "cancelled",
        "released"
      ],
      "shows": [
        "booking.id"
      ],
      "actions": [
        "open this booking's history"
      ]
    }
  ]
}
```

page-directions.md entry:

## booking

Question: What is this booking, and can I change it?
Regions: page-header, booking-detail, change-form, cancel, calendar-invite, history-link
Signature: The booking card is the same card the assistant opens (AGENT-4), with its full history one link away.
Primary action: Change the booking
Excludes: editing someone else's booking without being an admin; silent cancellation (always confirmed)

Flows:

## FL-8 My bookings

Who: Member
Goal: See, change, cancel and check in to my own bookings.
Rules: BOOK-4..8, CON-9
Screens: my-bookings → booking

1. My bookings lists upcoming then past, each with its status as a word (DT-32, DT-15).
2. Open one: the booking screen shows its detail and the change form.
3. Change the time: it is re-checked as a new request, so violation and clash states can follow (DT-21, DT-19).
4. Cancel: the confirm dialog asks first, busy until the reply; the card then says Cancelled (DT-17).
5. Cancel twice (a second tab): the reply says it is already cancelled, shown as an inline alert, not an error page.
6. Check in near the start: the status changes; a booking not checked in in time shows Released (DT-18).
7. Download the .ics invite from the booking.
8. A booking that needs approval shows Pending until an admin decides (DT-16).

## FL-9 Assistant books

Who: Member
Goal: Ask the assistant for a booking and confirm its proposal.
Rules: AGENT-1..4, AGENT-6
Screens: assistant → find → booking

1. Open the assistant panel and type "a room for 6 tomorrow at 10": the log shows thinking, then the answer (DT-38).
2. The answer carries a proposal card with the server summary and Confirm / Dismiss; find highlights the same slot (DT-39, DT-42).
3. Confirm: busy, then success with a link to the booking; nothing was booked before Confirm (PA-21).
4. Failure, the proposal breaks a rule: the reply names the rule ID; nothing is booked (DT-21).
5. Failure, not understood: the misunderstood message asks one question back (DT-40).
6. Failure, no key configured: the panel says the assistant is off and the rest of the app works (DT-37).

## FL-10 Assistant moves or cancels

Who: Member
Goal: Ask the assistant to move or cancel a booking, confirming first.
Rules: AGENT-7, AGENT-3
Screens: assistant → booking

1. Ask "move my 10:00 to 14:00": the proposal card names the booking, old and new times.
2. Confirm: the booking screen opens on the moved booking; Dismiss leaves it as it was.
3. Ask to cancel: the proposal names the booking; confirm cancels it.
4. Failure, the new time clashes: the reply shows the clash and the alternatives.

## FL-16 Usage history

Who: Admin
Goal: Filter every booking, see cancellations with who and why, cancel any, and decide pending ones.
Rules: UTIL-2, BOOK-4, CON-9, API-4
Screens: admin-bookings → booking

1. Filter by resource, user, type, status and dates; cancelled rows stay with who cancelled and why.
2. Page through long results (DT-47).
3. Cancel any booking: the reason is required in the confirm dialog.
4. Approve or reject a pending booking; a rejection takes a reason.
5. Open a row: the booking screen.

## FL-20 Book on behalf

Who: Admin
Goal: Book for someone else, with that person's rules applied.
Rules: BOOK-10
Screens: find → book → booking

1. On book, an admin chooses the person to book for (DT-31).
2. The rules panel and checks use that person's rules (driver, quota).
3. The booking shows booked for and booked by.

Reply: one JSON object as your agent file says.
