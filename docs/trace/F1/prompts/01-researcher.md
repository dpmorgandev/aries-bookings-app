# 01 · researcher · F1 · research a-competitors

Stage: research (ui-research C1 stage 1, C2 row `competitors.md`)

Inputs:
- docs/contracts/ui-research.md (C2: scope, entry format, seeds rule)
- docs/contracts/data-model.md, docs/contracts/api-contract.md, docs/contracts/screens.md (for requirement context)

Task:
- Question group (a) competitors. Write exactly one file: docs/design/research/competitors.md, entry IDs `CP-<n>`.
- Scope: a teardown of 4–6 booking products (e.g. Robin, Envoy, Skedda, Microsoft Places, Google Workspace room
  booking, one fleet or car-pool booker). Per product: its screens, key flows, booking-form fields, how availability
  is shown, admin dashboards, any AI assistant, visual style, strengths and weaknesses.
- Copy these seed entries in first, unchanged in substance, in the C2 entry format (Source, Fetched 2026-11-17,
  Seen, →). Then add new entries from CP-7 on for what the scope still lacks:
  - CP-1 Skedda features (skedda.com/features). Rules are a fixed, named set: booking "conditions", "permissions",
    booking windows that "limit how far in advance users can book", "quotas", "buffer time" to "set gaps between
    two successive bookings", and "booking requests" for approval. Views: Day, Month, List, Grid, Map. CON-3, CON-6,
    CON-7, CON-8, CON-9 almost one for one: a typed set, not a rules engine. The page doesn't show rules to the
    booker before they submit; CON-10 does.
  - CP-2 Skedda activity feed (support.skedda.com, "The activity feed"). "A detailed log of booking activity - new,
    cancelled, updated, charged, and check-in events", filtered by time range, type and search, CSV export, admins
    only. Bookings only; AUDIT-1 also covers users, resources, constraints and blocks, with why and channel.
  - CP-3 Robin room scheduling (robinpowered.com/room-scheduling). "Space matching" by need, "prevents double
    bookings", "abandoned meeting protection" where "rooms nobody checks into are released" (BOOK-7), "repurpose
    underutilized rooms" (UTIL-3, UTIL-4). No clash workflow is described.
  - CP-4 Outlook Room Finder (support.microsoft.com, "Use the Scheduling Assistant and Room Finder"). Pick a
    building, then filter by type, capacity, floor, features (RES-3). Busy is dark blue, tentative a "light blue
    hashed block", outside hours light grey: state carried by pattern as well as colour.
  - CP-5 Google Calendar, autoreplace declined rooms (knowledge.workspace.google.com). A replacement must be "in the
    same building", "with the same equipment" and "of a reasonable size"; an "unreasonably large" room isn't used.
    BOOK-9's criteria and UTIL-4's "fits, not oversized". Google replaces silently; ours offers.
  - CP-6 Google room insights (knowledge.workspace.google.com, "Track room and resource use"). "Booking and
    occupancy rates", "under-utilized or over-utilized", "most popular rooms". Capacity is a filter, not a metric:
    UTIL-4's attendees ÷ seats is a differentiator for the README (HAND-4).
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
