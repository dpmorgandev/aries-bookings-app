# Page directions (ui-research C8)

One entry per screen: the question it answers, its regions in `screens.json` order, one signature move drawn from the data, one primary action, and what it refuses. Application-screen directions (interface-craft), not a marketing story.

## sign-in

Question: Who am I signing in as?
Regions: page-header, demo-picker, sign-in-form
Signature: The two demo buttons, Admin and Member, sit above the form: one click signs a reviewer in.
Primary action: Sign in as Member
Excludes: any marketing copy or illustration; a sign-up or password-reset link (no self-service accounts)

## find

Question: What can I have at that time?
Regions: page-header, search-form, results
Signature: Each result carries its own rules in words beside the free slot, so the booker sees what applies before choosing.
Primary action: Choose a resource and slot
Excludes: resources that are busy or not allowed for this user; a drag-to-book timeline (OUT-5); prices or photos

## book

Question: Will this booking go through, and if not, what will?
Regions: page-header, error-summary, booking-form, rules-panel, violation-list, clash-panel, nudge, catering, book-for, success
Signature: A refusal turns into one-click alternatives in place: the clash is named and the nearest free slots sit right under it.
Primary action: Book
Excludes: an error that names no rule; hiding which constraint failed; a generic "something went wrong"

## my-bookings

Question: What have I booked, and what needs me?
Regions: page-header, booking-list, check-in
Signature: Status is a word on every card (Pending, Cancelled, Released), never colour alone.
Primary action: Open a booking
Excludes: other people's bookings; utilisation figures

## booking

Question: What is this booking, and can I change it?
Regions: page-header, booking-detail, change-form, cancel, calendar-invite, history-link
Signature: The booking card is the same card the assistant opens (AGENT-4), with its full history one link away.
Primary action: Change the booking
Excludes: editing someone else's booking without being an admin; silent cancellation (always confirmed)

## not-found

Question: Where did I end up?
Regions: page-header, message
Signature: One plain sentence saying whether the page is missing or not yours to see, and the way back.
Primary action: Go to find
Excludes: a stack trace or error code; a search box

## assistant

Question: What will the assistant do for me, and has it done it?
Regions: panel-header, chat-log, proposal, citations, composer
Signature: Every proposal is a card with the server-written summary and Confirm/Dismiss; nothing is booked from chat text.
Primary action: Confirm the proposal
Excludes: silent writes; answers without cited entries for activity questions; pretending to work with no key

## activity

Question: Who did what, when, why and how?
Regions: page-header, filters, entries
Signature: Each entry reads as one sentence with the before → after and the channel; assistant entries carry the message that caused them.
Primary action: Filter the history
Excludes: editing or deleting entries; members seeing other people's activity

## admin-resources

Question: What can people book, and what is retired?
Regions: page-header, resource-table, add-resource, catering-items
Signature: Rooms and cars in one dense table with seats, features or plate in their own columns.
Primary action: Add a resource
Excludes: bookings of a resource; charts

## admin-resource

Question: How is this resource set up, and what would a change break?
Regions: page-header, resource-form, constraints, constraint-preview, retire, block, utilisation-summary, history-link
Signature: Before a rule is tightened, a resource retired or a block placed, the bookings it affects are listed in place.
Primary action: Save the rules
Excludes: saving a tightened rule without showing what it breaks; deleting a resource (retire only)

## admin-users

Question: Who can sign in, and who may drive?
Regions: page-header, user-table, add-user, deactivate
Signature: The driver flag and active status are columns, one click each, with deactivation always confirmed.
Primary action: Add a user
Excludes: deleting users; passwords on screen

## admin-bookings

Question: What has been booked and cancelled, by whom and why?
Regions: page-header, filters, booking-table, cancel-any, approvals
Signature: Cancelled rows stay in the table with who cancelled them and why.
Primary action: Filter the bookings
Excludes: hiding cancelled bookings; cancelling without a reason

## admin-utilisation

Question: Which rooms and cars are used, and which sit half empty?
Regions: page-header, period-filter, utilisation-table, insights, ask-assistant
Signature: Booked hours against seats used side by side, so "always booked, half empty" shows on the first screen.
Primary action: Change the period
Excludes: bookings counted outside the open hours; a chart with no table behind it; invented targets
