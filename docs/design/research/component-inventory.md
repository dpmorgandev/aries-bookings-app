# Component inventory

Screen by screen across Skedda, Robin, Outlook Room Finder / Microsoft Places, Google Workspace room booking, Envoy
and two fleet or car-pool bookers (fleetster, EROAD BookIt). Each entry names the `CP` entries it compares. The seeds
are CP-1 Skedda features, CP-2 Skedda activity feed, CP-3 Robin room scheduling, CP-4 Outlook Room Finder, CP-5 Google
Calendar autoreplace declined rooms, CP-6 Google room insights. Where no CP entry covers a product yet, the product is
named so the reviewer can map it. All pages were fetched on 2026-11-17.

## Availability grid or timeline

### CI-1 Skedda: five calendar views and a floor plan
Source: https://www.skedda.com/features
Fetched: 2026-11-17
Seen: Compares CP-1. "Toggle between the unique Day, Month, List, Grid and Map calendar views." Availability is also shown on an interactive floor plan to "view availability and book directly from a live, intuitive, interactive map." The page does not describe a timeline view.
→ Skedda offers one availability data set in several views; RES-3 needs only one read-only free/busy view per resource and time (RES-3, UX-2).

### CI-2 Outlook Scheduling Assistant: one row per person or room, colour-coded blocks
Source: https://support.microsoft.com/en-us/office/use-the-scheduling-assistant-and-room-finder-for-meetings-in-outlook-2e00ac07-cef1-47c8-9b99-77372434d3fa
Fetched: 2026-11-17
Seen: Compares CP-4. Each recipient in the To box gets a row; attendees are added by typing names "in any blank row." Busy times are dark blue, tentative appointments are a "light blue hashed block", and times outside working hours are light gray (the page has no separate legend component). "AutoPick" finds a common slot and "replaces the Suggested Times feature from earlier versions of Outlook."
→ A grid with one row per resource and distinct marking for busy, tentative and out-of-hours is an established pattern; because it leans on colour and hatching alone, each state needs a text label too (BOOK-1, CON-4, A11Y-1).

### CI-3 Outlook Room Finder pane: rooms listed only if open at the chosen time
Source: https://support.microsoft.com/en-us/office/find-a-conference-room-1d1c576f-c6e8-4c80-b200-9f55a940ca1f
Fetched: 2026-11-17
Seen: Compares CP-4. "Room Finder opens in the scheduling page of your meeting invitation." A room list is chosen from a "Choose a room list" dropdown; "Recent Rooms" shows rooms scheduled before; choosing a building displays its conference rooms open at the meeting time, each with a checkbox. Free/busy for a selected room appears in the scheduling grid. The article does not describe filters beyond the room list, and does not mention capacity.
→ Results already restricted to rooms free at the requested time, with a recent-rooms shortcut, is the shape RES-3 asks for; whether a result also shows why a room is not allowed is not shown here (RES-3, CON-10).

### CI-4 Google Calendar: scheduling grid with rooms toggled on
Source: https://support.google.com/calendar/answer/143753
Fetched: 2026-11-17
Seen: Compares CP-5, CP-6 (this page is not covered by them). "If a room you added has no visible schedule, open the scheduling grid, click Filter and view, and then choose 'Show rooms.'" Rooms are added with "Add rooms" or "Add room booking"; suggested rooms depend on who you invite, or you search for a different one. "Google Calendar checks for room conflicts up to 12 months in advance. Events scheduled further out aren't checked for conflicts." The page does not mention capacity or building filters.
→ The horizon is stated by the product itself as a boundary of conflict checking, which supports showing CON-3 as a visible limit rather than a silent failure (CON-3, RES-3, BOOK-3).

### CI-5 Envoy: per-room status indicators at the door and in the app
Source: https://envoy.com/products/rooms
Fetched: 2026-11-17
Seen: Compares CP-1 (Skedda) and CP-3 (Robin); Envoy has no CP entry yet. "Easily find an available space with green, yellow, and red indicators at each room." Upcoming schedules show outside each room. The page offers "Hide meeting names to protect sensitive meetings." The booking form fields are not described.
→ A three-level indicator per room is used as the at-a-glance availability signal; each level needs a word, not only a colour (RES-3, A11Y-1), and hiding who booked is a privacy control to weigh against what members may see of others' bookings (CON-6, AUDIT-2).

### CI-6 fleetster: timeline calendar and category availability for vehicles
Source: https://www.fleetster.net/fleet-software/pool-car-management
Fetched: 2026-11-17
Seen: Fleet booker; no CP entry yet (fleetster). The Booking Calendar is "A very useful way of visualising all your bookings with the aid of a timeline." A list view shows "when, where, and by whom vehicles were used, at a glance." Bookings can be imported into external calendars via ICS files. A second fleetster page (https://www.fleetster.net/corporate-carsharing, fetched the same day) says "Users can view the number of vehicles available within their desired categories for a specified time slot," with the system choosing the vehicle.
→ Cars are shown on the same timeline model as rooms, and a category count of available vehicles is a second way to present availability when the booker does not care which car (RES-3, BOOK-8).

## Resource card

### CI-7 Microsoft Places Finder: room card fields
Source: https://learn.microsoft.com/en-us/deployoffice/places/enabling-places-finder
Fetched: 2026-11-17
Seen: Compares CP-4. A table lists the room details for Room Finder as "NameAvailabilityCapacityCityFeatures: Standard properties with iconsFeatures: Custom properties (no icons)" and for Places Finder as "NameAvailabilityCapacityBuilding – Floor – CityPictureFeatures: Standard properties with iconsFeatures: Custom properties with icons". Filters are "capacity, standard properties, and custom tags"; standard meeting-room properties: Video, Display, Audio, Microsoft Teams Room, Wheelchair accessible.
→ A room card carries name, availability, capacity and a features list; Places adds a picture and location path, which are not data the requirements name, so RES-1 fields decide what a card can show (RES-1, RES-3).

### CI-8 Skedda: per-space photos and groups
Source: https://www.skedda.com/features
Fetched: 2026-11-17
Seen: Compares CP-1. Each space can have its own photo, "so people can pick a workspace visually" (page description). Spaces can be grouped by team or department, which the page calls "Neighborhoods."
→ Skedda's resource choice is image-led and grouped; grouping by type matches constraints set per resource or type, while images are not named in the requirements (RES-1, RES-3, CON-5).

### CI-9 EROAD BookIt: admin-ordered vehicle list
Source: https://www.eroad.com/en-au/products/eroad-bookit
Fetched: 2026-11-17
Seen: Fleet booker; no CP entry yet (EROAD BookIt). A screenshot caption refers to a "Make a booking screen with available vehicles." "You decide which car bookers see first," for example electric vehicles first or the least-used cars. Bookers can "book one for a colleague."
→ The order of cards is a product decision the admin can steer, for example towards least-used; UTIL-3 and UTIL-4 insights could inform it, and book-on-behalf sits on the same screen as the choice (RES-3, UTIL-3, BOOK-10).

## Booking form

### CI-10 Skedda: custom fields inside the New Booking window
Source: https://support.skedda.com/en/articles/2934389-custom-fields
Fetched: 2026-11-17
Seen: Compares CP-1. Field types are single or multi-line text, single or multi-select dropdown, number, or checkbox. "These fields appear in the 'New Booking' window and the information is saved with the booking." On required: "If this is selected then users will not be able to make a booking unless the field is completed." Each field can have a nickname, placeholder, help text shown behind a question mark icon, and visibility (admin-only or also visible to the booking holder).
→ Required marking and help text are field-level, and the form refuses a missing required field; the rules a member must meet (CON-10) are a different kind of content and are not shown by this pattern (BOOK-2, BOOK-3, CON-10).

### CI-11 Robin: the request begins as a description of the room needed
Source: https://robinpowered.com/platform/room-scheduling
Fetched: 2026-11-17
Seen: Compares CP-3. "Type in what type of room you're looking for" to get availability. Admins "Label spaces with equipment, capacity, amenities and furniture." Suggestions match rooms to "capacity, resources and technology."
→ The need (capacity, equipment) comes before the room choice in Robin's flow, which is the order RES-3 describes and the order an assistant request would follow (RES-3, AGENT-1).

### CI-12 EROAD BookIt: limited custom fields and notices after booking
Source: https://www.eroad.com/en-au/products/eroad-bookit
Fetched: 2026-11-17
Seen: Fleet booker; no CP entry yet (EROAD BookIt). The page does not list the form fields. Admins can add up to four custom fields. Each booking "comes with a calendar invite and an email"; bookers can change a booking or book for a colleague. The page does not mention an approval step.
→ A car booking form is described only by what it adds (custom fields, booking for a colleague); how any product presents the driver flag, buffer and quota checks was not seen (NEEDS CLARIFICATION) (CON-6, CON-7, CON-8, BOOK-8, BOOK-10).

## Add-on picker

### CI-13 Skedda: catering is a custom field, not an add-on
Source: https://www.skedda.com/features
Fetched: 2026-11-17
Seen: Compares CP-1. "Custom fields gather specific info and save it with bookings." The page's example is catering requests for an event space. The page does not mention add-ons or extras; payments and invoicing appear only as a link to a separate product.
→ The one catering example seen is a free-form request attached to a booking, with no quantity, lead time or seat check; no fetched page shows a picker with notice and seat rules, so the picker for RES-4 with CON-2 and CON-5 checks has no precedent here (NEEDS CLARIFICATION) (RES-4, CON-2, CON-5).

### CI-14 Envoy: bookable resources and "resource available" alerts
Source: https://envoy.com/products/rooms
Fetched: 2026-11-17
Seen: Compares CP-1, CP-3; Envoy has no CP entry yet. Bookable resources such as "displays, whiteboards, or projectors" appear in the FAQ. Smart notifications include "alerts when a resource becomes available." The page does not describe add-ons by name.
→ Equipment is a resource of its own in Envoy, not an add-on of a room; RES-4 treats catering as a room add-on, so a booking would carry its add-ons rather than book them separately (RES-4, BOOK-3).

## Clash and hold states

### CI-15 Skedda: double-booking prevented by sync, with approval and buffer settings
Source: https://www.skedda.com/features
Fetched: 2026-11-17
Seen: Compares CP-1. Double-booking is prevented through calendar sync, "ensuring meetings are synced, up-to-date, and double-booking free." Booking approval can be required for specific spaces, and buffer time can be set between bookings. The page does not mention holds.
→ Refusal, approval and buffer exist as settings; the page shows no clash screen or alternatives, so the content of a 409 view (BOOK-1, BOOK-9) and of a pending state (CON-9, CON-7) is not evidenced here (NEEDS CLARIFICATION on the clash view).

### CI-16 Google Calendar: a declined room is replaced by a similar one
Source: https://knowledge.workspace.google.com/admin/calendar/autoreplace-declined-meeting-rooms
Fetched: 2026-11-17
Seen: Compares CP-5. Calendar should "replace it with a similar room", looking in the same building, with the same equipment, and of a reasonable size for the attendees, for rooms up to 70 people. "If the new room is unreasonably large, it won't be booked as an automatic replacement." For events within the next 3 months Calendar emails the organizer and guests about the new room; with more than 20 guests only the organizer and creator are told.
→ This is an alternative chosen by the system after a refusal, with a stated size limit; BOOK-9 wants alternatives offered for one click rather than applied, and UTIL-4 treats a room that is too large as a nudge (BOOK-9, UTIL-4, BOOK-8).

### CI-17 Check-in and auto-release as a hold ending: Robin and Envoy
Source: https://robinpowered.com/platform/room-scheduling
Fetched: 2026-11-17
Seen: Compares CP-3. Attendees confirm a meeting by checking in at the room display; rooms with no check-in are released, and abandoned meetings are removed automatically (page description). The Envoy rooms page (https://envoy.com/products/rooms, fetched the same day; no CP entry yet) says users can check in from the tablet display or from Slack or Teams, and unused rooms are released automatically.
→ Release is shown as the result of no check-in; the state's name, text and who is told are not described on either page, so the released state has to be named by the requirement (BOOK-7).

### CI-18 fleetster: key release tied to the booking window, and approver per vehicle
Source: https://www.fleetster.net/fleet-software/pool-car-management
Fetched: 2026-11-17
Seen: Fleet booker; no CP entry yet (fleetster). "Booking Authorization lets you specify, per vehicle, a user who must approve bookings before they start." The key cabinet limits access to keys to the booking window, typically 15 minutes before the booking, and if keys are returned late the system reassigns the booking. "Vehicle Access Rules control which drivers can use which vehicle types." Booking Buffers (ENTERPRISE) block a time window after business or private bookings. Quotas and maintenance blocks are not described.
→ Per-vehicle approval, driver-type access and a post-booking buffer are named features for cars, matching CON-9, CON-6 and CON-7 as per-resource settings; blocks for maintenance and quotas were not seen (NEEDS CLARIFICATION for RES-5 and CON-8) (CON-6, CON-7, CON-9).

### CI-19 Skedda: an "Unavailable" booking type
Source: https://support.skedda.com/en/articles/2789101-quick-usage-metrics-booking-data-summary
Fetched: 2026-11-17
Seen: Compares CP-1. The usage total counts the total time booked, and bookings of the Unavailable type are excluded from it. The page does not describe how an Unavailable booking is drawn or why it is made.
→ A block is held as a booking-like record that is excluded from usage totals; UTIL-1 must say whether blocked time counts as available, and RES-5 needs a reason shown with it (RES-5, UTIL-1; NEEDS CLARIFICATION on how a block is drawn).

## Utilisation chart

### CI-20 Skedda Insights: KPIs, day-by-day line, time-of-week heat map
Source: https://support.skedda.com/en/articles/5807358-insights
Fetched: 2026-11-17
Seen: Compares CP-1. KPIs: Utilization %, Bookings, Users, Check-in rate (only if the venue has check-in rules; N/A with no data) and Busiest Time. The timeline "shows the evolution of utilization across time within your date range filter"; days with N/A utilisation are left off. The trend arrow shows the relative amount of change, not percentage points. Filters: date range (custom up to 6 months), days of the week, time of day, space tags, user tags; time and space-tag filters need "Apply filters." Hovering or tapping a timeline point, weekday bar, time-of-week cell or donut segment shows more information. The "Utilization by time of week" heat map uses darker colours for higher utilisation, and colours are normalised, so the maximum is always very dark even when the percentage is small.
→ Peak hours, most and least used and a percentage are all drawn from the same filtered data; a hover-only detail and a normalised scale are two traps when the figure must be read exactly (UTIL-1, UTIL-3, A11Y-1).

### CI-21 Google Room Insights: filter bar, date range, About-this-graph, CSV
Source: https://knowledge.workspace.google.com/admin/calendar/track-room-and-resource-use-in-google-calendar
Fetched: 2026-11-17
Seen: Compares CP-6. The dashboard answers "Are your rooms under-utilized or over-utilized?" Filters: room, building, floor, capacity, or feature; the filter control is on the left and the date range control is on the far right. A Download icon exports booking and occupancy data as a CSV file, reflecting the current filters and date range. Each graph has an explanation under an "About this graph" icon on hover. Usage data can take at least 24 hours to appear and bookings for past dates are not recorded. The page does not list each chart or describe tables.
→ A capacity filter on utilisation is the nearest sighting of a seat-based cut (UTIL-4); the data-lag notice shows a product stating how fresh its figures are, which UTIL-1 can state as an "as of" time (UTIL-1, UTIL-2, UTIL-4).

### CI-22 Envoy: colour block per room per weekday
Source: https://envoy.com/products/rooms
Fetched: 2026-11-17
Seen: Compares CP-1, CP-6; Envoy has no CP entry yet. "See how your rooms and resources are being used with easy-to-read dashboards that guide your workplace strategy." One usage chart shows "a color block indicating how heavily each room is used on any day of the week."
→ A room-by-weekday block is the Envoy form of "most and least used"; the figure behind each block is not described, so the number must sit beside the shade (UTIL-1, UTIL-3, A11Y-1).

### CI-23 EROAD BookIt: fleet dashboard of today, overdue and weekly utilisation
Source: https://www.eroad.com/en-au/products/eroad-bookit
Fetched: 2026-11-17
Seen: Fleet booker; no CP entry yet (EROAD BookIt). A daily view of "what's booked, what's overdue and what's coming up, for any period you choose." A dashboard caption lists "today's bookings, overdue vehicles, service reminders and weekly utilisation." Other reports cover user activity and fleet activity by branch.
→ Car utilisation sits beside operational lists (today, overdue) rather than apart from them; the requirements name only utilisation, usage history and insight, so overdue and service reminders are outside the named scope (UTIL-1, UTIL-2).

### CI-24 Skedda list view: usage totals for the current filter
Source: https://support.skedda.com/en/articles/2789101-quick-usage-metrics-booking-data-summary
Fetched: 2026-11-17
Seen: Compares CP-1. In list view, system users on desktop see "Total booking matches", "Total usage (hours & minutes)" and "Total price (if applicable)", optionally filtered by user, booking type or date range. A multi-space booking counts once per space, so two hours across two spaces totals four hours.
→ A summary over the same filter as the table keeps the table and the total in step; the counting rule is stated on the page, which booked ÷ available should also state (UTIL-1, UTIL-2).

## Activity log

### CI-25 Skedda activity feed: filterable log with event types
Source: https://support.skedda.com/en/articles/1658938-the-activity-feed
Fetched: 2026-11-17
Seen: Compares CP-2. "A detailed log of booking activity." "The activity feed provides you with a timestamp on all changes to bookings in your schedule." Event types: new, cancel, update, charge, check-in. "Filter by time range, activity type (new, update, cancel, charge, and check-in) as well as a general search term." Results export to XLSX and CSV. Only system users can open it. The article says the feed shows who has done what and when, but does not name the columns or a field for the person.
→ Time range, type and search are the three filters seen; AUDIT-2 needs those plus who and channel, and AUDIT-1's before and after, reason and triggering message are not shown by this page (AUDIT-1, AUDIT-2, AUDIT-4; NEEDS CLARIFICATION on columns).

### CI-26 fleetster booking list: when, where and by whom
Source: https://www.fleetster.net/fleet-software/pool-car-management
Fetched: 2026-11-17
Seen: Fleet booker; no CP entry yet (fleetster). A list view shows "when, where, and by whom vehicles were used, at a glance." Booking Exports lets you export past or future bookings. An audit feature is not described.
→ A booking list answers who used what and when, but it is a record of use, not of changes; a change log is separate from usage history (UTIL-2, AUDIT-1).

## Chat panel

### CI-27 Robin: room requested through a general AI assistant
Source: https://robinpowered.com/platform/room-scheduling
Fetched: 2026-11-17
Seen: Compares CP-3. "Ask any popular AI assistant like Microsoft Copilot, Claude or ChatGPT for a room." The assistant then adds the room to the meeting invite. No panel, proposal or confirmation step is described.
→ The booking request is made outside the booking product's own screens and the page shows no confirm step; AGENT-3 (confirm before write) and AGENT-4 (the UI follows the agent) have no precedent on this page (AGENT-1, AGENT-3, AGENT-4).

### CI-28 No in-app assistant panel seen on the other fetched pages
Source: https://www.skedda.com/features
Fetched: 2026-11-17
Seen: Compares CP-1, CP-3, CP-4, CP-6. Skedda: the page mentions no chat or assistant, only human support staff. Envoy (https://envoy.com/products/rooms): no room booking assistant is described; smart notifications send reminders and nudges. Microsoft Places (https://learn.microsoft.com/en-us/microsoft-365/places/places-overview) is described as "an AI-powered workplace app" with features embedded in Microsoft Teams and Outlook; the page does not describe a chat panel.
→ No chat panel with proposals, citations or an activity question was seen on any fetched page; AGENT-1..7 and AUDIT-3 have no inventory precedent here (NEEDS CLARIFICATION; any vendor chat panel is search-only) (AGENT-2, AGENT-5, AGENT-6, AUDIT-3).
