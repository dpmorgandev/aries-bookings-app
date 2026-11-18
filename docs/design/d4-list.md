# D4 list · F1 screens

What D4 carries into the build nodes: review findings David sent here, gaps the looks named, and open questions.
Evidence: docs/design/reviews/screens-{member,admin,assistant}.md, docs/trace/F1/gates.log, docs/trace/F1/findings/.

## Kit

- `filter-bar` has no primary submit, so activity, admin-bookings and admin-utilisation have no filled button.
- Some snippets say "of 837"; the seed holds 838 bookings.
- No outlined danger button variant.
- `proposal-card`: no `failed` state (assistant C5.4 says a failed confirmation leaves the proposal Failed; pages show "Refused") (W3 r9 R4).
- `proposal-card`: no wording for a change or cancel proposal; the change page uses "Move booking" and "Confirm change" (W3 r10 R3).
- `proposal-card/proposed` and assistant C5.3 say a bare "Dismiss"; C9 wants verb plus object (W3 r9 R3).
- `citation-list` links `?entry=`; assistant C7.2 says `/activity?entryId=` (W3 r9 R8).
- `chat-message/refused.html` has a stray `</span>`.
- `assistant-panel`: every page pastes "side (1440)"; "sheet (390)" is never used, so a parity spec keyed on data-comp sees only side.
- booking.css holds the stacked clash-panel rules twice (below 48rem, and inside the assistant panel); check 11 passes through `:is()` scoping.
- W1 items: booking skeleton reads as rows; "Saving…" label; `s-section-title` size; the find nudge.

## Screens and fixture

- W2 R2: catering retire not drawn. R3: block placed / block with no reason not drawn. R4: admin-resources overflow has nothing to overflow. R5: admin-resource violation draws empty-field errors where the state means a 422.
- W3 r9 R5: violation shows a second assistant bubble quoting the API's CON-6 words, which the assistant has not said.
- W3 r9 R7: FL-19 step 1 (an admin asks who cancelled the Board Room) and step 3 (a member asking about others gets only their own) are not drawn.
- W3 r10 R1: FL-10 steps 2–4 (confirmed move, Dismiss outcome, cancel proposal, move that clashes) are not drawn.
- W3 r10 R2: change draws my-bookings under the panel, but assistant C7 sends openBooking for a passing change: settle before screen.json is generated.
- W3 r10 R4: the change card does not link the booking it moves (proposal.bookingId).
- change has two filled buttons: the page under's "Check in to Focus Pod 1" and the panel's "Confirm change".
- violation's page under is a room search while Jordan asks for a car (assistant-refused names no page).
- The chat log scrolls; still shots show only its top.

## Contracts and open questions

- Assistant navigate route `/utilisation` vs the shell's `/admin/utilisation` (assistant contract, F1/7).
- The clash detail reads "(including a 0 min buffer)": api-contract copy when the buffer is 0.
- ChangeBooking summary form is assumed (assistant C5.2 gives only the create form; F1/8).
- May an admin deactivate themselves? What happens to a deactivated user's future bookings? DT-9: retire with ticked cancels.
- Insights cover rooms only, so the builder must send `type=Room`.
