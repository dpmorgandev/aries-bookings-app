# Competitors (CP)

Teardown of booking products, from pages fetched on 2026-11-17. The product set is six: Skedda (CP-1, CP-2, CP-13),
Robin (CP-3, CP-7), Microsoft Outlook Room Finder and Microsoft Places (CP-4, CP-10), Google Workspace (CP-5, CP-6),
Envoy (CP-8, CP-9), and one fleet and car-pool booker, fleetster (CP-11). CP-12 (GPS Fleet) is out of the product set:
it is kept as extra evidence on vehicle buffers and is not counted. Strengths and weaknesses per product are in CP-15.
Gaps the pages did not fill are named in CP-14.

### CP-1 Skedda features: a typed set of rules
Source: https://www.skedda.com/features
Fetched: 2026-11-17
Seen: "Booking conditions define how and when users can book." "Booking windows limit how far in advance users can book." "Quotas can limit individuals or groups on how many times they can book." "Buffer time set gaps between two successive bookings." "Booking Requests control which spaces require approval to be booked." Access is described as "Access & visibility control who can access and book spaces." Views: "Toggle between the unique Day, Month, List, Grid and Map calendar views". The word "permissions" itself was not seen on this page (search-only). The page is silent on whether rules are shown to the booker before submitting.
→ Skedda's rules are a fixed, named set (conditions, access, windows, quotas, buffer, approval), a close match to CON-3, CON-6, CON-7, CON-8 and CON-9, not a rules engine. The page does not show the rules to the booker before submit; CON-10 does, and that is a gap to fill.

### CP-2 Skedda activity feed: bookings only
Source: https://support.skedda.com/en/articles/1658938-the-activity-feed
Fetched: 2026-11-17
Seen: "A detailed log of booking activity - new, cancelled, updated, charged, and check-in events." "Filter by time range, activity type (new, update, cancel, charge, and check-in) as well as a general search term." "You can also export the information to Excel (XLSX) and CSV formats." "Only system users can access the activity feed." Found "in the List view, under the dropdown next to the 'Filters' button."
→ The feed covers bookings only and is closed to ordinary users. AUDIT-1 also records users, resources, constraints and blocks, with why and channel, and AUDIT-2 lets a member see their own; neither is in this feed.

### CP-3 Robin room scheduling: space matching and release
Source: https://www.robinpowered.com/room-scheduling
Fetched: 2026-11-17
Seen: Space matching: "we'll tell you what's available based on your resource and capacity needs." "It prevents double bookings and empty reserved rooms." Abandoned meeting protection: "Save on unused space and automatically remove meetings that don't happen." "Repurpose underutilized rooms to better accommodate teams' needs." No clash workflow is described. The seed's wording "rooms nobody checks into are released" was not seen verbatim on this page (search-only); the page's wording is the quote above.
→ Matching by need and capacity is RES-3; removal of unused bookings is BOOK-7; repurposing is UTIL-3 and UTIL-4. Prevention is stated but no clash handling is described, so BOOK-1 and BOOK-9 (alternatives on a clash) have no observed counterpart here.

### CP-4 Outlook Room Finder: filters, and state by pattern as well as colour
Source: https://support.microsoft.com/office/use-the-scheduling-assistant-and-room-finder-for-meetings-in-outlook-2e00ac07-cef1-47c8-9b99-77372434d3fa
Fetched: 2026-11-17
Seen: Room Finder: "browse and filter the rooms in that building by Type, Capacity, Floor, and Features" (Mac section: Floor, Capacity, Features, Room). Building is the first step; the admin sets up the lists. Scheduling Assistant legend: "Times that your attendees are busy are shown in dark blue." "Times that your attendees have a tentative appointment are shown in a light blue hashed block." "times outside of your attendees' working hours are shown in light gray."
→ Finding by building, type, capacity, floor and feature is the shape of RES-3. Tentative differs from busy by hatching, not only hue, which bears on pending (CON-9), out-of-hours (CON-4) and A11Y-1. Outside-hours is a distinct state from busy.

### CP-5 Google Calendar autoreplace: replaces silently, with size limits
Source: https://knowledge.workspace.google.com/admin/calendar/autoreplace-declined-meeting-rooms
Fetched: 2026-11-17
Seen: A replacement room must be "In the same building", "With the same equipment" and "Of a reasonable size, depending on the number of attendees." "If the new room is unreasonably large, it won't be booked as an automatic replacement." "Calendar sends email notifications to the organizer and guests, informing them of the newly booked room." For more than 20 guests only the organizer and creator are notified.
→ BOOK-9's criteria (same kind, fits, not oversized) and UTIL-4's "fits, not oversized" have this precedent. Google books the replacement without asking; Aries offers alternatives and the member chooses (BOOK-9, AGENT-3).

### CP-6 Google room insights: capacity is a filter, not a metric
Source: https://knowledge.workspace.google.com/admin/calendar/track-room-and-resource-use-in-google-calendar
Fetched: 2026-11-17
Seen: "Are your rooms under-utilized or over-utilized?" "What are your most popular rooms?" "booking and occupancy rates for rooms" in the download section. "The dashboard exports data into a CSV file." "Add a filter" is how a dashboard filter is set by room, building, floor, capacity or feature. A booking rate defined as booked hours over a 10-hour day and an occupancy rate counted by sensors come from a Google Meet hardware page seen only in a search result (search-only).
→ UTIL-1 and UTIL-3 match the questions asked (under-used, most popular). Capacity appears as a filter; no attendees ÷ seats figure was seen. UTIL-4 (seats used) is a differentiator to state in the README (HAND-4).

### CP-7 Robin through an AI assistant connector
Source: https://www.robinpowered.com/room-scheduling
Fetched: 2026-11-17
Seen: "Ask any popular AI assistant like Microsoft Copilot, Claude or ChatGPT for a room." The page describes this as Robin's MCP connector. What the assistant shows before it books, and whether it confirms, was not seen (NEEDS CLARIFICATION).
→ Natural-language booking exists in the market (AGENT-1), but as an outside connector, not an in-app panel. Whether it proposes before it writes is unknown, so AGENT-3 and AGENT-4 have no observed counterpart here.

### CP-8 Envoy resource booking: one product for desks, rooms and parking
Source: https://envoy.com/products/resource-booking
Fetched: 2026-11-17
Seen: "Envoy allows employees to book desks, meeting rooms, and parking—all from one unified platform." Parking: employees "can reserve parking spaces in advance using live maps." "automatically reopening unused desks, rooms, and parking so resources don't sit idle." Admin: "Track how workplace resources are used and spot trends to guide proactive planning and workplace utilization." Admins manage resources "from a single dashboard". Rules: "Set seating policies, manage neighborhoods, and support flexible schedules"; "flexible check-in windows" for rooms. No list of rule settings, no delegated booking and no AI assistant were seen on this page.
→ Several resource types in one product matches RES-1 (rooms, desks, cars). Auto-release supports BOOK-7. Rule settings are not enumerated, so nothing here shows rules before submit (CON-10).

### CP-9 Envoy rooms: check-in and a display at the door
Source: https://envoy.com/product/rooms
Fetched: 2026-11-17
Seen: "green, yellow, and red indicators" per room. "Use Envoy Mobile, Google Calendar, Office 365, or the display by the door". "Check in from the tablet display, or directly in Slack or Teams." Rooms are released automatically or when a meeting is ended early. "See which rooms and resources get the most use". The page mentions "AI-powered desk placement" only in a teaser for a blog post; it describes no AI for room booking.
→ Check-in then release is BOOK-7. Indicators here are colours named without a second cue on the page; Aries states carry a word as well (A11Y-1). Most-used ranking is UTIL-3.

### CP-10 Microsoft Places: desks, workspaces and analytics
Source: https://support.microsoft.com/en-us/places/get-started-with-microsoft-places
Fetched: 2026-11-17
Seen: "Intelligent booking will help you discover available spaces with the right technology to match your meeting purpose". "workspaces can be booked by multiple people simultaneously based on a set capacity" with a minimum booking duration. Admins onboard buildings so the Explore page and analytics are available; analytics cover "space insights such as reservation data and occupancy trends." A help video "How to enable auto release for rooms" is listed with no detail. The page does not describe check-in or a Copilot assistant.
→ Matching by need is RES-3; a workspace with a shared capacity is a different model from a single-booker resource, relevant to CON-5 and UTIL-4. Auto-release is named but not explained (BOOK-7, NEEDS CLARIFICATION on its rule).

### CP-11 Fleetster car-sharing: booking for colleagues, licence control, key cabinet
Source: https://www.fleetster.net/corporate-carsharing
Fetched: 2026-11-17
Seen: "Users with this permission will have the ability to create and modify bookings for any other user." "CarSharing solution with electronic key cabinet, driver license control and single sign-on integration with Microsoft Azure AD." Category booking: users see how many vehicles are free in their chosen categories for a time slot, then the system assigns one (page summary, not a verbatim quote). A Reports and Analysis feature covers bookings and fleet utilization.
→ Booking on behalf is a permission, which matches BOOK-10. A driver check at booking is the precedent for CON-6 (driver flag). Category booking assigns a vehicle; Aries books a named resource (RES-3).

### CP-12 GPS Fleet booking module: a buffer after return (out of the product set; extra evidence only)
Source: https://swman.atlassian.net/wiki/spaces/GPSEN/pages/652312639/Booking+Module
Fetched: 2026-11-17
Seen: "Ignore loading time/buffer time after return": "If this field is checked, the returned vehicle can be booked once the booking is completed." "The driver and the booking location manager will receive a booking confirmation by email." Booking statistics under "Bookings >> Dashboard". The fetched text was partial; form fields, licence check and approval were not seen. A buffer in minutes and a licence check in this product appear only in a search result (search-only).
→ Not counted as a product; fleetster (CP-11) is the one fleet booker. Vehicle buffer is a per-resource setting that can be bypassed at return, the shape of CON-7. The booking form and approval were not seen (NEEDS CLARIFICATION for CON-6 and CON-9).

### CP-13 Skedda front page: map, rules and analytics together
Source: https://www.skedda.com/
Fetched: 2026-11-17
Seen: "Live, interactive office map" showing what is "open, reserved, or restricted". "One-tap booking from the map." Booking is governed by "Approvals, quotas, priority windows, and check-in rules", which can also "release seats that go unused." Analytics "filterable by day, user, and space". No AI assistant is mentioned.
→ Skedda has no assistant on this page (AGENT-1). A map is out of scope (OUT-5); Aries availability is read-only free and busy. Filters by day, user and space are the shape of UTIL-2.

### CP-14 Gaps: booking-form fields and visual style
Source: https://www.skedda.com/features, https://envoy.com/products/resource-booking, https://www.robinpowered.com/room-scheduling
Fetched: 2026-11-17
Seen: None of the fetched pages lists the fields of a booking form, shows its error states, or describes visual style in words. Product screenshots exist on some pages but were not seen. Booking-form fields: NEEDS CLARIFICATION. Visual style: NEEDS CLARIFICATION. Strengths and weaknesses (CP-15) are limited to what the entries above show.
→ BOOK-2, BOOK-3, CON-10 and UX-1 cannot cite a competitor form from this file; component evidence for forms must come from the other research files or a later fetch.

### CP-15 Strengths and weaknesses per product (analysis of CP-1 to CP-13)
Source: https://www.skedda.com/features, https://support.skedda.com/en/articles/1658938-the-activity-feed, https://www.skedda.com/, https://www.robinpowered.com/room-scheduling, https://support.microsoft.com/office/use-the-scheduling-assistant-and-room-finder-for-meetings-in-outlook-2e00ac07-cef1-47c8-9b99-77372434d3fa, https://support.microsoft.com/en-us/places/get-started-with-microsoft-places, https://knowledge.workspace.google.com/admin/calendar/autoreplace-declined-meeting-rooms, https://knowledge.workspace.google.com/admin/calendar/track-room-and-resource-use-in-google-calendar, https://envoy.com/products/resource-booking, https://envoy.com/product/rooms, https://www.fleetster.net/corporate-carsharing
Fetched: 2026-11-17
Seen: No new fact. This entry is analysis of what the cited entries show; each point names the entries it rests on.
- Skedda. Strengths: a typed, named rule set (CP-1); map plus approvals, quotas, priority windows and check-in release together (CP-13); a filterable activity log with export (CP-2). Weaknesses: rules not shown to the booker before submit (CP-1); the log is bookings only and closed to ordinary users (CP-2); no assistant on the pages seen (CP-13).
- Robin. Strengths: matching by resource and capacity, and removal of unused bookings (CP-3); an AI-assistant connector (CP-7). Weaknesses: no clash workflow described (CP-3); the connector's propose-before-write behaviour not seen, and it sits outside the app (CP-7).
- Microsoft (Outlook Room Finder and Places). Strengths: filtering by building, type, capacity, floor and feature; tentative shown by hatching and outside-hours as its own state (CP-4); intelligent booking and shared-capacity workspaces with analytics (CP-10). Weaknesses: the shared-capacity model differs from single-booker resources and auto-release is unexplained (CP-10); the state cues seen are for attendee availability, not room clashes (CP-4).
- Google Workspace. Strengths: replacement rules on same building, same equipment and reasonable size, with notification (CP-5); under- and over-use questions and CSV export (CP-6). Weaknesses: the replacement is booked without asking (CP-5); capacity is a filter and no seats-used figure was seen (CP-6).
- Envoy. Strengths: desks, rooms and parking in one product, with auto-reopening of unused resources (CP-8); check-in, release and a door display (CP-9). Weaknesses: rule settings not enumerated, so nothing shows rules before submit (CP-8); indicators named by colour only on the page (CP-9); no assistant seen (CP-8, CP-9).
- Fleetster (the fleet booker). Strengths: booking on behalf as a permission, driver licence control and a key cabinet (CP-11). Weaknesses: category booking assigns a vehicle rather than booking a named one (CP-11); the booking form and error states were not seen (CP-14).
→ Common weaknesses across the set are rules not shown before submit (CON-10), a silent or undescribed clash path (BOOK-1, BOOK-9), colour-only state naming (A11Y-1) and no in-app assistant that proposes first (AGENT-1, AGENT-3). Common strengths are a typed rule set (CON-3 to CON-9), auto-release (BOOK-7), filters by kind, capacity and feature (RES-3) and utilisation questions (UTIL-1, UTIL-3).
