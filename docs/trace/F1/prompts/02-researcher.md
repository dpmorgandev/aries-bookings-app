# 02 · researcher · F1 · research b-component-inventory

Stage: research (ui-research C1 stage 1, C2 row `component-inventory.md`)

Inputs:
- docs/contracts/ui-research.md (C2: scope, entry format)
- docs/contracts/screens.md, docs/contracts/data-model.md (for requirement context)

Task:
- Question group (b) component inventory. Write exactly one file: docs/design/research/component-inventory.md,
  entry IDs `CI-<n>` from CI-1. There are no seed entries for this file.
- Scope: screen by screen across 4–6 booking products (Skedda, Robin, Outlook Room Finder / Microsoft Places,
  Google Workspace room booking, Envoy, one fleet or car-pool booker): availability grid or timeline, resource
  card, booking form, add-on picker, clash and hold states, utilisation chart, activity log, chat panel.
- Each entry cites the `CP` entries it compares. The competitors file (CP-1…) is being written in parallel; the
  seeds CP-1 Skedda features, CP-2 Skedda activity feed, CP-3 Robin room scheduling, CP-4 Outlook Room Finder,
  CP-5 Google Calendar autoreplace declined rooms, CP-6 Google room insights exist. Cite those IDs, or the product
  page you fetched when no CP entry covers it yet (name the product so the reviewer can map it).
- Every entry cited from a page you fetched; a fact not seen is `search-only` or `NEEDS CLARIFICATION`. No design
  proposed: no direction, layout, style, palette, type face or mood.
- Requirement IDs you may name in `→` lines: USER-1..3, RES-1..5, CON-1..11, BOOK-1..10, UTIL-1..4, AGENT-1..7,
  AUDIT-1..4, UX-1 (dd/mm/yyyy, 24-hour, Europe/London), UX-2 (writes confirmed before shown; busy controls),
  UX-3, A11Y-1 (WCAG 2.2 AA), API-1..5, DATA-1..2, HAND-1..5. Titles: USER-1 admins add users; USER-2 sign in, role
  limits; USER-3 deactivate; RES-1 add resources; RES-2 edit and retire; RES-3 find by need and time; RES-4 catering
  as a room add-on; RES-5 maintenance blocks; CON-1 max duration; CON-2 minimum notice; CON-3 horizon; CON-4
  availability window; CON-5 capacity; CON-6 who may book; CON-7 buffer; CON-8 quota; CON-9 approval; CON-10 rules
  shown before submit; CON-11 preview a constraint change; BOOK-1 no double booking (409); BOOK-2 valid interval;
  BOOK-3 all constraints; BOOK-4 cancel; BOOK-5 change; BOOK-6 my bookings; BOOK-7 check-in and auto-release;
  BOOK-8 calendar invite; BOOK-9 alternatives on a clash; BOOK-10 book on behalf; UTIL-1 utilisation; UTIL-2 usage
  history; UTIL-3 insight; UTIL-4 seat utilisation and right-size nudge; AGENT-1 natural-language booking; AGENT-2
  no extra powers; AGENT-3 confirm before write; AGENT-4 the UI follows the agent; AGENT-5 admin questions; AGENT-6
  key safety and fallback; AGENT-7 change and cancel by text; AUDIT-1 every change recorded; AUDIT-2 browse and
  filter; AUDIT-3 ask the chat about it; AUDIT-4 assistant actions say what was asked.

Reply: one JSON object as your agent file says.
