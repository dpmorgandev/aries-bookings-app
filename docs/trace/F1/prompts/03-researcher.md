# 03 · researcher · F1 · research c-patterns-accessibility

Stage: research (ui-research C1 stage 1, C2 row `patterns-accessibility.md`)

Inputs:
- docs/contracts/ui-research.md (C2: scope, entry format, seeds rule)
- docs/contracts/web-architecture.md, docs/contracts/design-system.md (for requirement context)

Task:
- Question group (c) patterns and accessibility. Write exactly one file: docs/design/research/patterns-accessibility.md,
  entry IDs `PA-<n>`.
- Scope: date and time pickers incl. typed dd/mm/yyyy entry and 24-hour times (UX-1), dense tables, charts drawn
  from observed values, assistant conventions (propose → confirm, cite sources, undo), busy and loading states
  (UX-2), WCAG 2.2 AA (A11Y-1).
- Copy these seed entries in first, unchanged in substance, in the C2 entry format (Source, Fetched 2026-11-17,
  Seen, →). Then add new entries from PA-6 on for what the scope still lacks:
  - PA-1 GOV.UK error summary (design-system.service.gov.uk). Top of `main`, takes focus, each error links to its
    field, wording matches the inline message, shown even for one error, title prefixed "Error: " (BOOK-3).
  - PA-2 WCAG 2.2 SC 3.3.3 Error Suggestion (w3.org). When a correction is known, offer it: BOOK-9's alternatives
    and the nudge.
  - PA-3 WCAG 2.2 SC 2.5.8 Target Size (w3.org). At least 24×24 CSS px, or spaced: slot chips at 390.
  - PA-4 NN/g date input (nngroup.com/articles/date-input). Pickers suit dates "within less than a year"; still
    "allow users to type"; grey out unavailable dates and "block illogical choices" (BOOK-2, CON-3, CON-4).
  - PA-5 MDN `role="log"`. "Examples include chat logs"; implicit `aria-live="polite"`.
- Every entry cited from a page you fetched; a fact not seen is `search-only` or `NEEDS CLARIFICATION`. No design
  proposed: no direction, layout, style, palette, type face or mood.
- Requirement IDs you may name in `→` lines: USER-1..3, RES-1..5, CON-1..11, BOOK-1..10, UTIL-1..4, AGENT-1..7,
  AUDIT-1..4, UX-1 (dd/mm/yyyy, 24-hour, Europe/London, whatever the browser locale; a native date input follows
  the browser's locale), UX-2 (writes confirmed before shown; the control disabled and busy in flight; reads show
  loading), UX-3, A11Y-1 (WCAG 2.2 AA), API-1..5, DATA-1..2, HAND-1..5. Titles: USER-1 admins add users; USER-2
  sign in, role limits; USER-3 deactivate; RES-1 add resources; RES-2 edit and retire; RES-3 find by need and time;
  RES-4 catering as a room add-on; RES-5 maintenance blocks; CON-1 max duration; CON-2 minimum notice; CON-3
  horizon; CON-4 availability window; CON-5 capacity; CON-6 who may book; CON-7 buffer; CON-8 quota; CON-9
  approval; CON-10 rules shown before submit; CON-11 preview a constraint change; BOOK-1 no double booking (409);
  BOOK-2 valid interval (15-minute grid); BOOK-3 all constraints; BOOK-4 cancel; BOOK-5 change; BOOK-6 my bookings;
  BOOK-7 check-in and auto-release; BOOK-8 calendar invite; BOOK-9 alternatives on a clash; BOOK-10 book on behalf;
  UTIL-1 utilisation; UTIL-2 usage history; UTIL-3 insight; UTIL-4 seat utilisation and right-size nudge; AGENT-1
  natural-language booking; AGENT-2 no extra powers; AGENT-3 confirm before write; AGENT-4 the UI follows the
  agent; AGENT-5 admin questions; AGENT-6 key safety and fallback; AGENT-7 change and cancel by text; AUDIT-1 every
  change recorded; AUDIT-2 browse and filter; AUDIT-3 ask the chat about it; AUDIT-4 assistant actions say what was
  asked.

Reply: one JSON object as your agent file says.
