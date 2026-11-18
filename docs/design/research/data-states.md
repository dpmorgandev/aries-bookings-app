# Data shapes and domain states (DT)

Sources are requirement rows and contract items only; nothing here comes from the web. A state or field that no
source names is marked NEEDS CLARIFICATION. No design is proposed.

### DT-1 User: fields and the driver flag
Source: data-model C2
Seen: "`User` | entity | Id, Name, Email (normalised), PasswordHash, Role, Flags (`IReadOnlySet<string>`, e.g. `driver`), IsActive"; the API shape is "`User` = `{id, name, email, role, isDriver, active}`" (api-contract C9).
→ The users screen shows name, email, role (`Admin` or `Member`), a driver flag and an active/deactivated state; the password hash never reaches a screen (USER-1, CON-6). The wire shape has `isDriver` only: any other flag (the seed's `demo`) is not on the wire (NEEDS CLARIFICATION whether a screen ever shows it).

### DT-2 Duplicate email on user create
Source: USER-1
Seen: "Name, email (unique, case-insensitive, else **409**), role `Admin` or `Member`."
→ The add-user form needs a 409 state that names the email clash (USER-1); api-contract C8.2 lists "409 USER-1". The wording of the 409 detail is NEEDS CLARIFICATION (api-contract C2.4 says details say what went wrong and how to fix it, shown verbatim).

### DT-3 Sign-in: demo picker and session
Source: USER-2
Seen: "The login page has a **"sign in as" demo picker** (Admin, Member)"; `GET /api/demo-accounts` returns "`[{userId, name, role}]`"; "`Session` = `{accessToken, expiresAt, user: User}`"; "404 demo off" (api-contract C8.1).
→ The sign-in screen reads a short list of demo accounts (name, role) and has a "demo off" case where the picker routes return 404 (USER-2). What the screen shows when the picker is off is NEEDS CLARIFICATION.

### DT-4 Sign-in failures: wrong password and deactivated look the same
Source: api-contract C3
Seen: "Deactivated user (USER-3): sign-in → 401, the same body as a wrong password (no account probing)." Also "429 `/problems/rate-limited` + `Retry-After`" after 10 sign-ins a minute per IP.
→ The sign-in screen cannot tell a deactivated account from a wrong password; FL-1's "deactivated account" branch has one 401 state, not a separate message (USER-3). A rate-limited state (429 with a retry time) exists beside it (USER-2). Whether the 401 copy mentions deactivation is NEEDS CLARIFICATION.

### DT-5 Deactivated user already signed in
Source: USER-3
Seen: "A deactivated user can't sign in (401) or make any change (403); their history stays." api-contract C3.5: "A token issued before deactivation still reads, but every write use case re-loads the actor and refuses with 403 `ruleId: "USER-3"`."
→ The `deactivated` state has two faces: a status tag on the users list and history rows (Lucy Evans in the seed, data-model C10), and a 403 USER-3 on any write by a still-signed-in deactivated user (USER-3). Reads keep working, so screens render normally and only writes refuse.

### DT-6 Forbidden and not signed in
Source: USER-2
Seen: "401 not signed in, 403 wrong role"; api-contract C3.4: "No or bad token → **401** `/problems/unauthenticated`, `ruleId: "USER-2"`. Wrong role → **403** `/problems/user-2`, `ruleId: "USER-2"`." On ownership: "403 (ownership) | a Member acting on, or reading, another user's booking".
→ `forbidden` has three causes with the same status: admin route as Member, another user's booking, a deactivated writer (USER-3). A 401 sends the app back to sign-in (api-contract C3.1 "on 401 the Angular app returns to sign-in"). The `not-found` screen carries 404 and 403 (ui-research C5).

### DT-7 Resource: fields by type
Source: RES-1
Seen: "Name (unique per type), type (`Room`, `Car`, `Catering`, extensible), location, description, and type-specific attributes: rooms have seats and features (screen, VC, whiteboard); cars have seats and a plate." Wire: "`Resource` = `{id, name, type, location, description, seats, features[], plate, retired}` (`features` rooms only, `plate` cars only, else null)".
→ A resource card or form shows features only for rooms and a plate only for cars; the other is null and must not render an empty label (RES-1). Seats are > 0 (data-model C6). A duplicate name within a type is a 409 RES-1 (api-contract C4).

### DT-8 Catering is not a resource
Source: data-model C6
Seen: "No resource has type `Catering`: that row only holds catering's constraint defaults (CON-2); the API's resource `type` is `Room` or `Car`." RES-4: "catering is an **add-on to a room booking** (headcount, menu item, notes), not a time-exclusive resource."
→ The resource list, search type filter and utilisation never list Catering as a resource (RES-3, RES-4). Catering items are a separate list: `CateringItem` = Id, Name, Description, IsRetired (data-model C2).

### DT-9 Retired resource
Source: RES-2
Seen: "Retiring blocks new bookings; existing future bookings are listed for the admin to cancel or keep. History stays." api-contract C8.3: "`POST /api/resources/{id}/retirement` `{reason}` | 200 `{resource, affectedBookings: Booking[]}`; 409 RES-2"; "members never see retired"; data-model C5: "refuses new bookings (RES-2 violation)".
→ `retired` is a resource status tag for admins only. The retire flow has a `preview` state: the affected future bookings, each cancellable or kept (RES-2), and a reason is required (AUDIT-1). A second retirement is 409; booking a retired resource is 422 RES-2 (api-contract C4). Whether `affectedBookings` is shown before or after the write is NEEDS CLARIFICATION: the route returns it in the 200 of the retirement.

### DT-10 Maintenance block
Source: RES-5
Seen: "A block is stored as a booking of kind `Block`... future bookings that clash are listed for the admin first, and creating the block cancels them in the same transaction with the block's reason." api-contract C8.3: "`cancelClashes: false` (default) with clashes: 409 BOOK-1 listing `clashingBookings[]`, nothing written. `true`: 201 `{block: Booking, clashingBookings: Booking[]}`". data-model C6: "`kind='Block'` ⇒ for_user_id, attendees null and reason not null".
→ A `block` shows as a booking row with kind `Block` and a reason (RES-5, AUDIT-1); the Block check is quoted in full above from data-model C6. The block form has a `preview` state (clashes listed, from the 409) then a confirm that sends `cancelClashes: true` (RES-5, BOOK-1). A 422 BOOK-2 covers a bad interval.

### DT-11 Availability result
Source: RES-3
Seen: "results show only resources **free and allowed** for that slot." api-contract C8.4: "Each result: `{resource, rules: RuleText[], smallerAlternative: ResourceSummary | null}`", "Sorted by seats ascending", params "`type=&start=&end=&attendees=&features=`".
→ Search results are already filtered by the server; there is no "unavailable" row to draw (RES-3). Each result carries its rules text (CON-10) and may carry a smaller alternative (UTIL-4). A search with no matches is an `empty` state; its copy is NEEDS CLARIFICATION.

### DT-12 Rules in words
Source: CON-10
Seen: "the UI shows the constraints that apply in plain words ("max 4 h · book 24 h ahead · Mon–Fri 08:00–19:00"), read from the same typed constraints the domain checks." api-contract C8.5: "`RuleText[]`: `[{ruleId, text}]`, e.g. `{ "ruleId": "CON-1", "text": "Max 4 h" }`... only those that apply to this user".
→ The rules panel is a list of (rule ID, text) pairs, so each can carry a rule chip (API-2, CON-10). The list differs per user (e.g. the driver flag, CON-6) and may be empty if no constraint applies (NEEDS CLARIFICATION for empty copy).

### DT-13 Constraint kinds and their values
Source: data-model C3
Seen: kinds `MaxDuration` (minutes), `MinNotice` (minutes), `Horizon` (days), `AvailabilityWindow` (`window_days` ISO 1–7, `window_opens`, `window_closes`; "`closes = 00:00` means midnight"), `WhoMayBook` (`allowed_roles`, `required_flag`), `Buffer` (minutes), `Quota` (count), `RequiresApproval` (none). "The effective set for a resource is, per kind, the resource's own row if it has one, else its type's default row, else none."
→ The admin constraint form edits up to eight kinds, each with its own value fields; each is own-row or inherited from the type default, and that source (own or type) is data the screen can show (CON-1..9). CON-5 has no row: it uses the resource's seats. Whether the admin screen labels inherited values is NEEDS CLARIFICATION.

### DT-14 Booking: fields
Source: data-model C2
Seen: "`Booking` | entity | Id, Kind, ResourceId, Start, End, BufferMinutes, OccupiedUntil, Status, ForUserId?, MadeByUserId, Attendees?, SeatsAtBooking?, Title?, Reason?, cancellation, decision and check-in fields, CateringOrders". Wire: "`Booking` = `{id, kind: Booking|Block, status: Active|Pending|Cancelled, resource: ResourceSummary, start, end, attendees, title, catering, bookedFor: {id, name}, bookedBy: {id, name}, cancelledAt, cancelledBy, cancelReason, createdAt}`" (api-contract C9, marked draft).
→ A booking card can show resource, start, end, attendees, title, who it is for and who made it, and the cancellation record (BOOK-4, BOOK-10). `BufferMinutes` and `OccupiedUntil` exist but "The buffer ... is never shown as booked time" (data-model C4; CON-7). The wire status list (`Active|Pending|Cancelled`) disagrees with the domain list, which also has `Confirmed`, `Rejected` and `Released` (DT-15; CON-9, BOOK-7): NEEDS CLARIFICATION which the screens use.

### DT-15 Booking statuses
Source: data-model C2
Seen: "`BookingStatus` | enum | `Pending` (CON-9), `Confirmed`, `Cancelled` (BOOK-4), `Rejected` (CON-9), `Released` (BOOK-7). **Active** = `Pending`, `Confirmed`".
→ Five stored statuses (CON-9, BOOK-4, BOOK-7). ui-research C7's `status-tag` names Confirmed, Pending, Cancelled, Released, Block, Retired, Deactivated and no Rejected, though `Rejected` is a stored status (CON-9). Where `Rejected` is shown, and to whom, is NEEDS CLARIFICATION: no cited source says. Whether `Rejected` needs a tag and a `rejected` state is also NEEDS CLARIFICATION. `Block` is a kind, not a status.

### DT-16 Pending
Source: CON-9
Seen: "Booking starts `Pending`; an admin approves or rejects. Pending bookings hold the slot." data-model C9: "`Pending`... don't count" toward utilisation; api-contract C8.6: "`/approval`, `/rejection` `{reason}` | Admin".
→ `pending` is visible on my-bookings and admin-bookings with approve and reject actions for admins (CON-9). A pending booking blocks others (BOOK-1) but adds no booked hours (UTIL-1). A rejection carries a reason; whether the booker sees it is NEEDS CLARIFICATION. This is a COULD feature (region `could: true`).

### DT-17 Cancelled
Source: BOOK-4
Seen: "The booker cancels their own; an admin cancels any, with a reason. A cancelled booking frees its slot and stays in history. Cancelling twice → 409." data-model C7: "`cancelled_at`, `cancelled_by_user_id`, `cancellation_reason` (required when the canceller is an admin cancelling someone else's)"; api-contract C8.6: "409 BOOK-4 already cancelled; 422 BOOK-4 no reason".
→ A `cancelled` booking shows who cancelled, when and why (UTIL-2, AUDIT-1). The cancel dialog is `reason-required` for admins on others' bookings and has a 409 and a 422 state (BOOK-4). A cancelled booking never counts in UTIL-1. Cancelling a booking also cancels its catering orders (RES-4).

### DT-18 Released
Source: BOOK-7
Seen: "A room not checked in within 15 min of start is released." data-model C7: "BOOK-7 auto-release sets `Released` (actor `System`)"; booking fields include "checked_in_at".
→ `released` is a status with actor `System` (channel `System`, AUDIT-1) and frees the slot; `check-in` is an action for the owner (api-contract C8.6). The check-in window rule is "15 min of start"; whether a check-in button shows before start is NEEDS CLARIFICATION. COULD feature, "Needs a background job: spec decides if it's worth it."

### DT-19 Clash
Source: BOOK-1
Seen: "A clash returns **409** naming the conflicting slot." api-contract C2: `"ruleId": "BOOK-1", "conflict": { "start": "...", "end": "..." }, "alternatives": [...]`; detail "Room 3 is booked 14:00–15:00 on Thu 20 Nov (including a 0 min buffer). Pick another time or another room."
→ The `clash` state shows the conflicting slot (start, end) and the detail text verbatim, with alternatives (BOOK-1, BOOK-9). A clash can come from two requests at once, caught by the database (data-model C4, `23P01` becomes 409; BOOK-1) and also by an alternative taken meanwhile (FL-3, BOOK-9). The 409 `conflict` carries times only; whether it names who holds the slot is NEEDS CLARIFICATION (it must not leak another user's booking, not stated).

### DT-20 Alternatives
Source: BOOK-9
Seen: "`alternatives[]`: the nearest free slots on the same resource that day, and free resources of the same type that meet the seats and features asked for." api-contract C2.5: "`{ "kind": "SameResourceOtherTime" | "OtherResourceSameTime", "resourceId", "resourceName", "start", "end", "seats" }`. At most 3 of each kind"; "always present (maybe empty) on a 409 BOOK-1; present on a 422 when every violation is one of CON-4, CON-5, CON-6, CON-7."
→ An alternative card shows resource name, start, end, seats and its kind, with up to 3 + 3 per refusal. The list may be empty, so the clash panel needs a no-alternatives case (BOOK-9). `alternative-card` states default, busy, booked, gone (ui-research C7) correspond to "unless someone books it first". A 422 for CON-1, CON-2, CON-3 or BOOK-2 carries no alternatives.

### DT-21 Violations
Source: BOOK-3
Seen: "CON-1..8 checked on create and on change; every violation listed." api-contract C2.4: "A 422 lists **every** violation in rule-ID order in `violations[]` (present even with one entry); top-level `ruleId` is the first; `detail` is that violation's message when there is one, else `"N rules failed."`... Every violation's `detail` says what went wrong **and** how to fix it".
→ The `violation` state is a list of (rule ID, detail) in rule-ID order; the detail already contains the fix, so no screen writes its own (BOOK-3, API-2). The list length is open (FL-4); the five-violation fixture is the `overflow` case (screens C4). 400 shape errors have no `ruleId` and `errors{}` by field path, a different state from 422.

### DT-22 Out-of-hours
Source: CON-4
Seen: "Days of the week and hours the resource can be booked (e.g. rooms Mon–Fri 08:00–19:00). Outside → 422." Example violation: "Room 3 can be booked Mon–Fri 08:00–19:00; 18:00–23:00 ends outside it. Move it inside those hours."
→ `out-of-hours` is a CON-4 violation inside the 422 list, and the rules panel shows the window beforehand (CON-10). A booking that crosses midnight is allowed where the window joins days ("a midnight close joins the next open day", data-model C3). Cars have no CON-4 in the seed type defaults, so cars have no out-of-hours state in the seed (data-model C10).

### DT-23 Valid interval
Source: BOOK-2
Seen: "End after start, both on a 15-minute grid, start not in the past. Else 422."
→ Time entry is on a 15-minute grid (UX-1 time-field steps); end ≤ start, off-grid and past-start are three 422 BOOK-2 cases. A block with a bad interval is also 422 BOOK-2 (api-contract C8.3). Exact detail text per case is NEEDS CLARIFICATION.

### DT-24 Duration, notice, horizon
Source: CON-1
Seen: CON-1 "e.g. rooms 4 h, cars 3 days"; CON-2 "e.g. catering 24 h before the room booking starts"; CON-3 "No booking further ahead than N days (e.g. 60)"; seed: "Room: CON-1 240 min, CON-3 60 days... Car: CON-1 4320 min (3 days)... Focus Pod 1 and Focus Pod 2 ... override CON-1 120 min" (data-model C10).
→ Duration, notice and horizon violations are 422 entries with a rule chip; the pods show a 2 h cap that differs from other rooms' 4 h, so rules text is per resource, not per type (CON-1, CON-10). CON-1 has no alternatives; the date field disables past and beyond-horizon dates (ui-research C7).

### DT-25 Capacity
Source: CON-5
Seen: "Attendees ≤ seats (rooms, cars)." RES-4: "headcount ≤ the room's seats (CON-5)". data-model C7: "`attendees` is required (≥ 1) for bookings of a type with seats."
→ Attendees and catering headcount are number fields checked against seats; each has its own 422 (CON-5). A CON-5 refusal may carry alternatives (larger resources) per api-contract C2.5. `seats_at_booking` keeps history true when seats change (data-model C6).

### DT-26 Who may book and quota
Source: CON-6
Seen: CON-6 "Restrict to roles or flagged users (e.g. cars need a "driver" flag)"; CON-8 "Max active future bookings per user per resource type (e.g. 2 cars)"; data-model C3: "the **for** user (BOOK-10) has an allowed role and carries the flag"; Quota counts "the for user's active bookings with `start > now` on this resource **type** (excluding this one) `< count`".
→ The car booking flow has two user-specific refusals: not a driver (CON-6) and quota reached (CON-8). Both apply to the for-user, so an admin booking on behalf sees the other person's limits (BOOK-10). Whether the quota used (e.g. "2 of 2") is shown before a refusal is NEEDS CLARIFICATION; CON-10 shows rules text only.

### DT-27 Buffer
Source: CON-7
Seen: "e.g. a car needs 30 min turnaround. The buffer counts in the overlap check (BOOK-1)." data-model C4: "The buffer counts for clashes only: it is never shown as booked time and never counted in UTIL-1."
→ A clash can name a slot that includes the buffer ("including a 0 min buffer" in the 409 example) so the displayed conflict can extend past a booking's visible end (BOOK-1, CON-7). Booked time on timelines and utilisation excludes it.

### DT-28 Catering add-on
Source: RES-4
Seen: "headcount, menu item, notes... its own notice rule (CON-2, e.g. 24 h before the meeting starts), headcount ≤ the room's seats (CON-5), and it is cancelled with its room booking." data-model C2: "`CateringOrder` ... Id, CateringItemId, Headcount, Notes?, Status (`Active`, `Cancelled`)"; request shape "`catering` = `{itemId, headcount, notes}`".
→ The add-on picker shows only active menu items for members (api-contract C8.3), has headcount and notes fields, and two refusals: too late (CON-2) and too many (CON-5). On a booking card, catering orders carry their own Active or Cancelled status. Retired menu items are admin-visible only. The response shape of `Booking.catering` is NEEDS CLARIFICATION (api-contract C9 gives only the field name).

### DT-29 Right-size nudge
Source: UTIL-4
Seen: "When a booking leaves most seats empty (e.g. 2 people in 12 seats), the booking flow suggests a smaller free resource that fits; the user may ignore it." data-model C9: "when `attendees ÷ seats < 0.5`... the free resource of the same type with the fewest seats ≥ attendees and the features asked". api-contract C8.4: "`smallerAlternative: ResourceSummary | null`... `attendees ≤ 50%`".
→ The `nudge` state shows the chosen resource, the attendees and seats, and one smaller resource, with accept and ignore (UTIL-4). Data-model says "< 0.5", api-contract says "≤ 50%": NEEDS CLARIFICATION at exactly half (UTIL-4). No smaller room means no nudge (null; RES-3 search result).

### DT-30 Preview of a constraint change
Source: CON-11
Seen: "list the future active bookings it would break; the admin saves anyway (they stand) or cancels the change." api-contract C8.5: "`{brokenBookings: [{booking, violations: [{ruleId, detail}]}]}`, nothing saved". data-model C3: "a tightened constraint never rewrites stored rows."
→ The `preview` state is a list of bookings, each with its violations (rule ID and detail), with save and cancel actions; zero broken bookings is a valid result (CON-11). Same state name serves retire (DT-9) and block (DT-10) impact lists (ui-research C6). COULD feature.

### DT-31 Book on behalf
Source: BOOK-10
Seen: "The booking records who it is **for** (rules such as CON-5, CON-6, CON-8 apply to them) and who **made** it." Wire: "`bookedFor: {id, name}, bookedBy: {id, name}`"; "`forUserId` Admin only".
→ A booking card and history row show both names only when they differ (BOOK-10); the activity entry has `onBehalfOf` (AUDIT-1). The for-user picker lists active users only (USER-3, NEEDS CLARIFICATION: not stated). COULD feature.

### DT-32 My bookings: upcoming and past
Source: BOOK-6
Seen: "A user sees their upcoming and past bookings." api-contract C8.6: "`sort` = `start` (default for upcoming) or `-start`. Includes cancelled, with who and why"; "members get their own only (a `userId` other than self → 403)"; lists by `for_user_id` (data-model C7).
→ my-bookings holds paged lists of bookings of any status, each with a status tag (BOOK-6, BOOK-4, CON-9, BOOK-7). Past versus upcoming is a time split, not a status; how the screen splits them is NEEDS CLARIFICATION (one list or two). A booking made for the user by an admin appears here (data-model C7).

### DT-33 Utilisation row
Source: UTIL-1
Seen: "Booked hours ÷ **available** hours (inside CON-4's window), so a room open 55 h a week that's booked 22 h is 40%. Cancelled bookings excluded." api-contract C8.7: "`[{resourceId, resourceName, type, availableHours, bookedHours, utilisation, seatUtilisation, bookingCount}]`... Ratios are numbers 0–1, 3 dp"; data-model C9: "UTIL-1 = H ÷ A (null when A = 0)"; "`seatUtilisation`... null for no bookings".
→ A row shows hours and two ratios; either ratio can be null (resource with no open time, or no bookings), so the table needs a null cell form (UTIL-1, UTIL-4). Only `Confirmed` counts: `Pending`, `Cancelled`, `Rejected`, `Released` and buffers don't. Blocks reduce available hours (data-model C9). Range over 366 days is a 400.

### DT-34 Insights
Source: UTIL-3
Seen: "Most and least used resources, peak hours." api-contract C8.7: "`{mostUsed: [], leastUsed: [], peakHours: [{dayOfWeek, hour, bookedHours}], halfEmpty: []}`; lists hold up to 5 utilisation rows; `halfEmpty` = utilisation ≥ 0.5 and seatUtilisation < 0.5".
→ Charts and rankings draw from these observed rows: five-item ranks, a weekday × hour grid of booked hours (UTIL-3), and a half-empty list (UTIL-4). The seed story (pods most used, Hampstead least, Board Room half empty, peaks 10:00–12:00 and 14:00–16:00, data-model C10) is what the fixture's figures show. An empty period (no rows) is NEEDS CLARIFICATION for copy.

### DT-35 Activity entry
Source: AUDIT-1
Seen: "**who**..., **when**..., **what** (action, entity, and the fields before → after), **why**..., and **how** (channel: UI, API, assistant, or system...)". api-contract C8.8: "`ActivityEntry` = `{id, at, actor: {id, name}, onBehalfOf: {id, name} | null, action, entityType, entityId, entityLabel, changes: [{field, before, after}], reason, channel, assistantPrompt}`".
→ An entry row shows actor, time, action, entity label, channel and reason; the detail shows `changes` as field before → after, with `before` null on create (data-model C8). `reason` is null for most non-admin changes (AUDIT-1: required only for admin cancellations, blocks, retirements). `assistantPrompt` is present only on channel `Assistant` (AUDIT-4). Actor is null only for `System` in the table (data-model C8) while the wire shows `actor: {id, name}`: NEEDS CLARIFICATION how a System actor is sent (AUDIT-1, AUDIT-2). The password is never recorded.

### DT-36 Activity: filters, members own
Source: AUDIT-2
Seen: "filter by user, entity type, a specific resource or booking, action, channel and date range; newest first; paginated (API-4)... Members see only their own activity." data-model C8: "A Member's view filters `actor_user_id = me OR on_behalf_of_user_id = me`"; entity types "User|Resource|Constraint|Booking|Block|CateringOrder|CateringItem"; channels "Ui|Api|Assistant|System".
→ The `member-own` state is the same list without the user filter and with the member's own rows, including those made for them (AUDIT-2, BOOK-10). Action values are `<entity>.<verb>` from a fixed list (data-model C8; AUDIT-1). A `userId` other than self is 403 for a member (api-contract C8.8; USER-2). The wire query lists `entityId` but the filter by resource (data-model's `resource_id`) has no named query parameter: NEEDS CLARIFICATION (AUDIT-2).

### DT-37 Assistant status and no key
Source: AGENT-6
Seen: "Without a key, or when OpenAI is unreachable, the panel says so and the rest of the app still works." assistant C6: "`GET /api/assistant/status` ... 200 `{enabled, model, reason: null | "NoKey"}`"; C8.2: panel shows "The assistant is off because no OpenAI key is set. Everything else works." and "hides its input."
→ `no-key` is a panel state with fixed copy and no input (AGENT-6). The OpenAI-unreachable case is a different 503 with its own detail ("The assistant couldn't reach OpenAI just now; the rest of the app works.", assistant C8.3); whether the panel draws it as a distinct state from `no-key` is NEEDS CLARIFICATION (the vocabulary has `no-key` and `error` only).

### DT-38 Assistant turn, thinking, answer
Source: AGENT-1
Seen: "A chat panel... the agent searches, proposes, and books on confirmation." assistant C6: "`AssistantTurn` = `{conversationId, reply, proposals: Proposal[], uiActions: UiAction[], citations: Citation[]}`"; a turn can take up to "model calls per message | 6" within a "whole message | 45 s".
→ `thinking` is the wait for one turn of up to 45 s (UX-2); `answer` is a reply with optional citations and proposals. Reply text is rendered as plain text (assistant C10.4). The model is capped at 800 output tokens per call, so long answers may be cut as returned.

### DT-39 Assistant proposal
Source: AGENT-3
Seen: "The agent proposes; the user confirms in the UI. No silent bookings or cancellations." assistant C5: "`Proposal` (wire) = `{id, kind, summary, resourceId, start, end, attendees, bookingId, status, expiresAt}`"; "`summary` is **written by the server from the command**, never by the model"; statuses `Pending`, `Rejected`, `Failed`; "proposal expiry | 10 min | 409 AGENT-3"; "**Confirm** / **Dismiss**".
→ The proposal card shows the server summary, Confirm and Dismiss, and an expiry. Its states (proposed, confirming, confirmed, declined, refused: ui-research C7) map to Pending, in flight, success, Rejected and Failed. An expired or already-used proposal is 409 AGENT-3, "This proposal is no longer open". A confirmation refused by a rule returns the same 409 BOOK-1 or 422 as the booking form (AGENT-2). A proposal exists for create, change and cancel (AGENT-7).

### DT-40 Assistant misunderstood
Source: AGENT-1
Seen: assistant C4: "Ask when attendees or time are missing"; "On `ok: false`, explain each rule ID in plain words and offer the alternatives"; C9: "model calls per message | 6 | stop; reply "I couldn't finish that — try a narrower request.""; tool bad arguments → "`{ok: false, error: "invalid_arguments", detail}`; counts as a round."
→ `misunderstood` (the assistant asks again) has three data sources: a missing attendees or time prompt, a rule refusal explained in words, and the six-call stop reply (AGENT-1, AGENT-2). No source names a distinct flag or payload for "misunderstood": it is plain reply text, so the panel cannot detect it except by the reply; NEEDS CLARIFICATION how the fixture variant `misunderstood` (screens C4) is told apart.

### DT-41 Assistant limits
Source: assistant C9
Seen: "user turns per conversation | 20 | 409 `/problems/assistant-turn-limit`; panel offers "New conversation""; "messages per user | 20 per 10 min ... 429 `/problems/rate-limited` + `Retry-After`"; daily cap 50 per user and 500 global with details "You've used today's 50 assistant messages. It resets at midnight; the rest of the app works."; "conversation idle expiry | 30 min sliding | 404; panel starts a new one"; user message "1–1,000 chars | 400".
→ Panel states beyond the vocabulary: turn limit, rate limit, daily cap (user and global), expired conversation, over-long message (AGENT-6). None has a state name in ui-research C6; whether they fold into `error` is NEEDS CLARIFICATION. A restart forgets conversations and proposals while written data stays (assistant C9).

### DT-42 Citations and UI follow
Source: AUDIT-3
Seen: "cites the entries it used, and opens the filtered activity page so the answer can be checked (AGENT-4)". assistant C6: "`Citation` = `{ref, kind: ActivityEntry | UtilisationRow, id, label}`; `label` is server-written"; C7.2: "A `[ref]` in the reply that isn't in `citations[]` shows as plain text." UI actions: `navigate`, `highlightSlot`, `openBooking`.
→ The citation list is (ref, label) links to an activity entry or utilisation row; an unmatched ref is plain text, so the chat message must tell cited from uncited refs (AUDIT-3, AGENT-5). A member's activity question returns only their own entries (`member-own`). The assistant's UI action routes `/search` and `/utilisation` differ from ui-research C5's `/find` and `/admin/utilisation`: NEEDS CLARIFICATION.

### DT-43 Assistant-made change audit
Source: AUDIT-4
Seen: "When the assistant makes a change, the entry also stores the user's message that led to it." assistant C11: "the activity page shows it as "Asked: '…'"".
→ An activity entry with channel `Assistant` shows the original message beside before → after (AUDIT-4). The message is up to 1,000 characters (assistant C9), so it can overflow.

### DT-44 Overflow
Source: ui-research C6
Seen: "`overflow` (long names, 60 results, five violations)" (screens C4); "`overflow` (long names, many rows, many violations)"; `pageSize` "default 25, max 100" (api-contract C9); tool results "≤ 20 items, ≤ 8 KB JSON (`truncated: true` when cut)"; alternatives "At most 3 of each kind"; insights "up to 5 utilisation rows"; user message "1–1,000 chars".
→ Overflow has known upper bounds: pages up to 100 rows, at most six alternatives, five-row ranks, a 1,000-character prompt, and an open count of violations. Field length limits for names, titles, reasons and descriptions are NEEDS CLARIFICATION (no source gives a maximum). Free text is user-typed, so the long cases are titles, reasons, notes and descriptions (BOOK-2 title, RES-1 description, AUDIT-1 reason).

### DT-45 Reads and writes in flight
Source: UX-2
Seen: "The UI shows a new state only after the server confirms it (a rule or BOOK-1 may refuse). While a write is in flight its control is disabled and shows busy, so it can't be sent twice; reads show a loading state." api-contract C11: "The Angular app always sends one (a fresh UUID per create attempt, the same one on a retry)"; "409 `/problems/idempotency-key-in-progress`, `Retry-After: 2`"; "422 `/problems/idempotency-key-reused`".
→ `busy` and `loading` are the only in-flight states; there is no optimistic row (UX-2). A replay of a lost response returns the first body with `Idempotent-Replayed: true`, so a retry looks like a plain success. Two idempotency refusals have problem types but no rule ID (API-5); how they are shown is NEEDS CLARIFICATION. A 429 or 413 problem has no ruleId either.

### DT-46 Dates and times as data
Source: UX-1
Seen: "Dates show as dd/mm/yyyy and times as 24-hour (14:00), in Europe/London, everywhere... The API stays ISO-8601 UTC." api-contract C1: instants are "RFC 3339 with an explicit offset... `"2026-11-20T14:00:00Z"`"; filter dates are "`YYYY-MM-DD` office-local dates"; bookings are "half-open `[start, end)`"; the 409 example detail reads "Thu 20 Nov", not dd/mm/yyyy.
→ Every instant shown is converted from UTC to London time (so a UTC value can differ by an hour), and a booking ending at 15:00 and one starting at 15:00 do not clash (BOOK-1). Server-written details (violation, clash, proposal summary, citation label) contain their own date wording such as "Thu 20 Nov 14:00–15:00", which UX-1's dd/mm/yyyy rule does not obviously cover: NEEDS CLARIFICATION whether details are shown verbatim (api-contract C2.4 says "the UI shows it verbatim").

### DT-47 Pages and empty lists
Source: API-4
Seen: "`Page<T>` = `{items: T[], page, pageSize, totalCount}`; `page` from 1, `pageSize` default 25, max 100 (API-4)." AUDIT-2: "newest first; paginated (API-4)". UTIL-2: "All bookings, filterable by resource, user, type and date range".
→ History lists (admin-bookings, activity, my-bookings, users) carry total count and a page; a filtered list can return zero items, the `empty` state. Whether `empty` copy differs between "nothing yet" and "nothing matches the filter" is NEEDS CLARIFICATION. Seed data gives day-one history for activity (data-model C10: "so AUDIT-2 has history on day one").

### DT-48 Seed data that every state draws on
Source: data-model C10
Seen: "Priya Shah (Admin...), Sam Okafor (Member, flags `driver`, `demo`...), Maya Chen (Member, `driver`), Jordan Lee, Tom Hughes, Aisha Rahman, Ben Carter (Members), Lucy Evans (Member, deactivated, with past bookings)"; rooms Board Room (12), Thames (8), Kew (6), Hampstead (4), Focus Pod 1 and 2 (2); cars Pool Car 1, Pool Car 2, Van (3); "Thames tomorrow 14:00–15:00 (the double-booking demo) and a Block on Kew next week, reason "Refit: new screen""; "About 10% cancelled with reasons ("Meeting moved online", "Client postponed"), one cancelled by Priya for someone else"; "Catering on about 15% of room bookings".
→ The seed already has a clash (Thames), a block (Kew), a deactivated user (Lucy Evans), cancelled bookings with reasons, an admin cancellation, and a half-empty room (Board Room), so those states can be drawn from it (DATA-2). The seed names no pending, released, retired resource, rejected or retired catering item: those states have no seed row and are NEEDS CLARIFICATION for the fixture (Board Room "carries CON-9 only if CON-9 ships").
