# Patterns and accessibility research

Question group (c): date and time pickers, dense tables, charts from observed values, assistant conventions,
busy and loading states, WCAG 2.2 AA. Entries PA-1 to PA-5 are the seeds. Entries marked search-only or
NEEDS CLARIFICATION name facts not seen on a fetched page.

### PA-1 GOV.UK error summary
Source: https://design-system.service.gov.uk/components/error-summary/
Fetched: 2026-11-17
Seen: Place it at the top of the main content area; below breadcrumbs or a back link, above the page heading. "Keyboard focus must move to the error summary" (the page says the govuk-frontend javascript does this). Each error links to its answer; for several fields, "link to the first field that contains an error". Wording matches the inline message: "make sure the error messages in the error summary are worded the same as those which appear next to the inputs with errors." "Always show an error summary when there is a validation error, even if there's only one." Add "Error: " to the start of the page `<title>` so screen readers announce it early.
→ A booking that breaks several rules (BOOK-3) needs a summary that takes focus, links each violation to its field, repeats the inline wording and is shown even for one violation (API-2, A11Y-1).

### PA-2 WCAG 2.2 SC 3.3.3 Error Suggestion
Source: https://www.w3.org/WAI/WCAG22/Understanding/error-suggestion.html
Fetched: 2026-11-17
Seen: "If an input error is automatically detected and suggestions for correction are known," then "the suggestions are provided to the user, unless it would jeopardize the security or purpose of the content." Intent: error notification alone can leave people with cognitive or visual disabilities unsure how to fix a problem, so they may abandon a form.
→ When a clash or violation has a known fix, the fix is offered with it: BOOK-9's alternatives, the nearby slot (FL-4) and the right-size nudge (UTIL-4) (A11Y-1).

### PA-3 WCAG 2.2 SC 2.5.8 Target Size (Minimum)
Source: https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum.html
Fetched: 2026-11-17
Seen: "The size of the target for pointer inputs is at least 24 by 24 CSS pixels, except when:". First exception: undersized targets are positioned so that "if a 24 CSS pixel diameter circle is centered on the bounding box of each," "the circles do not intersect another target or the circle for another undersized target". Other exceptions listed: Equivalent, Inline, User Agent Control, Essential.
→ Slot chips and alternative cards at 390 px width are at least 24 by 24 CSS px, or spaced so the circles do not intersect (BOOK-2, BOOK-9, A11Y-1).

### PA-4 NN/g date input
Source: https://www.nngroup.com/articles/date-input/
Fetched: 2026-11-17
Seen: Re-fetched for round 1; quote marks below are only on words the page returned verbatim. "Calendar pickers should be used for events close to the present time — within less than a year." "We recommend that you allow users to type the date even if other input methods are available." "Do not require users to enter special characters to format dates." "Moreover, leftmost zeros should not affect the date." "Date-entry fields are culture dependent". Plain description, from the page: the same string such as 10/11/2016 can mean different dates by the reader's locale; pickers get tedious for distant dates. The article does not discuss format hints or input masks as such; it criticises a form that gave no format requirement before submit. Plain description, search-only (not seen on this fetch): greying out unavailable or illogical options, blocking a past date or a return before departure, accepting varied separators, labelling fields or spelling out month names for international users, avoiding split drop-downs for day, month and year.
→ Date entry offers both typing and a calendar, accepts a date typed without special characters or leading zeros, and states the dd/mm/yyyy order because the same string reads differently by locale (UX-1, BOOK-2, CON-3, CON-4); greying out dates outside the horizon and blocking past dates is search-only here and is backed by no fetched page.

### PA-5 MDN role="log"
Source: https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Reference/Roles/log_role
Fetched: 2026-11-17
Seen: "Examples include chat logs, messaging history, game log, or an error log." "Elements with the role `log` have an implicit `aria-live` value of `polite`, meaning screen readers will announce changes inside the log when the user is idle." Implicit `aria-atomic` is `false`. "The `log` is required to have an accessible name" (`aria-labelledby` or `aria-label`). New information is added only to the end of the log.
→ The assistant's message list is a log with an accessible name; new messages are announced politely without moving focus (AGENT-1, AGENT-3, A11Y-1).

### PA-6 GOV.UK date input: three fields, not a picker
Source: https://design-system.service.gov.uk/components/date-input/
Fetched: 2026-11-17
Seen: Use it "when you're asking users for a date they'll already know". Format hint with an example, "For example, 27 3 2007"; "Make sure the example is valid for the question." Three fields for day, month and year in a fieldset with a legend; month names in full or abbreviated form are accepted. Errors: highlight the whole date when missing, only the field at fault when one part is wrong; show the highest-priority error first (missing or incomplete, then cannot be correct, then other validation); use specific messages such as "must include a month" or "must be a real date". The page does not explain why it avoids a calendar picker (NEEDS CLARIFICATION).
→ A typed date shows a worked example in dd/mm/yyyy order and gives specific messages ("must be a real date"), not a bare "invalid" (UX-1, BOOK-2, A11Y-1).

### PA-7 MDN input type=date: display follows the browser locale
Source: https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/input/date
Fetched: 2026-11-17
Seen: "The displayed date format will differ from the actual `value` — the displayed date is formatted based on the locale of the user's browser, but the parsed `value` is always formatted `yyyy-mm-dd`." "The appearance of the date picker input UI varies based on the browser and operating system." `min` and `max` use `yyyy-mm-dd`; dates outside them cannot be selected in the picker. The page does not say the display format cannot be controlled by the author.
→ A native date input cannot be relied on to show dd/mm/yyyy for every browser locale, so UX-1's rule (dd/mm/yyyy whatever the locale) needs a field that does not depend on the browser's display; the ISO value is the form's wire shape (UX-1, CON-3).

### PA-8 MDN input type=time: 24-hour value, locale-chosen display
Source: https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/input/time
Fetched: 2026-11-17
Seen: "The value is always a 24-hour `HH:mm` or `HH:mm:ss` formatted time, with leading zeros, regardless of the UI's input format." The input format "is likely to be selected based on the user's locale (or by the user agent)". `step` is in seconds, default 60; "most user agent time UIs display hours and minutes but not seconds". The page says "HTML form validation is not a substitute for scripts that ensure that the entered data is in the proper format." It does not list which locales show 12-hour (NEEDS CLARIFICATION). Whether a native time UI honours a 15-minute step in its picker was not seen (search-only).
→ The visible time can be 12-hour under a native input even though the value is 24-hour, so 24-hour entry (UX-1) and the 15-minute grid (BOOK-2) are checked by the field and the server, not left to the browser.

### PA-9 WCAG 2.2 SC 3.3.1 Error Identification
Source: https://www.w3.org/WAI/WCAG22/Understanding/error-identification.html
Fetched: 2026-11-17
Seen: When an input error is automatically detected, "the item that is in error is identified and the error is described to the user in text." Intent: "ensure that users are aware that an error has occurred and can determine what is wrong." Redisplaying the form with no visible hint does not meet it.
→ Every violation is named as text against its field, with its rule ID chip as text (API-2, BOOK-3, CON-10, A11Y-1).

### PA-10 WCAG 2.2 SC 1.4.1 Use of Color
Source: https://www.w3.org/WAI/WCAG22/Understanding/use-of-color.html
Fetched: 2026-11-17
Seen: Colour must not be the only visual means of "conveying information" or "indicating an action, prompting a response, or distinguishing a visual element." Intent: users with colour vision deficiency, partial sight or monochrome displays need a visible non-colour cue such as text, shape or pattern.
→ Free, busy, pending, cancelled, released and block states carry a word or shape as well as any colour (BOOK-1, BOOK-4, BOOK-7, CON-9, RES-5, A11Y-1).

### PA-11 WCAG 2.2 SC 1.4.3 Contrast (Minimum) and SC 1.4.11 Non-text Contrast
Source: https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html
Fetched: 2026-11-17
Seen: 1.4.11: "The visual presentation of the following have a contrast ratio of at least 3:1 against adjacent color(s)" for user interface components and graphical objects ("Parts of graphics required to understand the content"). "Not every graphical object needs to contrast with its surroundings." Chart lines that carry data should reach 3:1 against the background. Pie slice edges must be discernible unless each slice's value is shown with visible labels. 1.4.3 (from https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html, fetched 2026-11-17): normal text at least 4.5:1; large-scale text (18 point, or 14 point bold) at least 3:1.
→ Text, input borders, focus rings and the bars and meters of utilisation reach their minimum ratios on the app's backgrounds; the pair checks follow these numbers (UTIL-1, UTIL-4, A11Y-1).

### PA-12 WCAG 2.2 SC 2.4.11 Focus Not Obscured (Minimum)
Source: https://www.w3.org/WAI/WCAG22/Understanding/focus-not-obscured-minimum.html
Fetched: 2026-11-17
Seen: "When a user interface component receives keyboard focus, the component is not entirely hidden due to author-created content." "Typical types of content that can overlap focused items are sticky footers, sticky headers, and non-modal dialogs." Authors can pass with CSS scroll padding so the focused item scrolls into view below a header.
→ A sticky header, a sticky submit bar at 390 or the side-by-side assistant panel at 1440 must not hide the focused field, row or chip (A11Y-1, AGENT-4).

### PA-13 WCAG 2.2 SC 2.5.7 Dragging Movements
Source: https://www.w3.org/WAI/WCAG22/Understanding/dragging-movements.html
Fetched: 2026-11-17
Seen: "All functionality that uses a dragging movement for operation can be achieved by a single pointer without dragging," unless dragging is essential or determined by the user agent. Intent: a single-pointer mode "without the need for the dexterity required to drag elements".
→ Availability is read-only and booking is by click or typing, so no drag alternative is owed (A11Y-1, RES-3, BOOK-2); any later drag control would need a single-pointer path.

### PA-14 WAI tables tutorial: headers, scope, caption
Source: https://www.w3.org/WAI/tutorials/tables/
Fetched: 2026-11-17
Seen: "Header cells must be marked up with `<th>`, and data cells with `<td>`." `scope` is `col` or `row`; `colgroup` and `rowgroup` for irregular tables. "A caption identifies the overall topic of a table." The tutorial covers one-header, two-header, irregular and multi-level tables, and captions and summaries.
→ Bookings, users, resources, usage history and activity lists are real tables with header cells, scope and a caption (BOOK-6, USER-1, RES-1, UTIL-2, AUDIT-2, A11Y-1).

### PA-15 WCAG 2.2 SC 1.4.10 Reflow: data tables excepted
Source: https://www.w3.org/WAI/WCAG22/Understanding/reflow.html
Fetched: 2026-11-17
Seen: Content is presented "without requiring scrolling in two dimensions for: Vertical scrolling content at a width equivalent to 320 CSS pixels." Exception for parts of the content which require two-dimensional layout for usage or meaning; "data tables (not individual cells)" are an example; each cell "would still need to meet this success criterion."
→ A wide table at 390 may scroll sideways as a table, but the page around it must not; the rest of each admin screen reflows (UTIL-2, AUDIT-2, API-4, A11Y-1).

### PA-16 W3C complex images: a chart needs a short and a long description
Source: https://www.w3.org/WAI/tutorials/images/complex/
Fetched: 2026-11-17
Seen: Two parts: a short description that identifies the chart (example: "Bar chart showing monthly and total visitors for the first quarter 2025 for sites 1 to 3") and a long description with "scales, values, relationships, and trends". "Make long descriptions available to everyone." Group the image and description in `<figure role="group">` with `<figcaption>`, which can hold a data table. Avoid `aria-describedby` where the description has a table or headings, because it is read as one paragraph.
→ Each utilisation chart (booked ÷ available, most and least used, peak hours) comes with its values as text or a table that everyone can see, drawn from the same observed figures (UTIL-1, UTIL-3, UTIL-4, A11Y-1).

### PA-17 WCAG 2.2 SC 4.1.3 Status Messages
Source: https://www.w3.org/WAI/WCAG22/Understanding/status-messages.html
Fetched: 2026-11-17
Seen: In markup content, "status messages can be programmatically determined through role or properties," so assistive technology can present them without moving focus. Intent: make users aware of important changes "that are not given focus," without unnecessarily interrupting. Examples: "5 results returned" after a search; "No results returned"; a "busy" indication announced as "application busy", with a non-visible "system available" when the busy state ends.
→ Search results found or none, booking confirmed, and the busy and done states of a write are announced without taking focus (RES-3, UX-2, BOOK-1, A11Y-1).

### PA-18 MDN aria-busy
Source: https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Reference/Attributes/aria-busy
Fetched: 2026-11-17
Seen: "A global ARIA state that indicates whether an element is currently being modified." Values: `false` (default) and `true`. "When multiple parts of a live region need to be loaded before changes are announced to the user, set `aria-busy="true"` until loading is complete. Then set to `aria-busy="false"`." The page does not say aria-busy disables a control (search-only).
→ A region whose read is in flight is marked busy and then released; a write's disabled control is a separate state set on the control itself (UX-2, A11Y-1).

### PA-19 NN/g skeleton screens: thresholds
Source: https://www.nngroup.com/articles/skeleton-screens/
Fetched: 2026-11-17
Seen: Under 1 second: "skeleton screens or spinners aren't necessary". 2 to 10 seconds: spinners work best, especially for a single module such as a dashboard card; skeleton screens suit full-page loads under 10 seconds. Over 10 seconds: a progress bar, with "an explicit estimation of duration". Skeletons that show only a frame (header, footer, background) "should not be used as a progress indicator". The article says skeletons are for full-page loads, not downloads or uploads.
→ A page read shows a structural placeholder, a single card or button shows a spinner, and a placeholder that shows only the frame does not count as loading feedback (UX-2). The thresholds are NN/g's, not this app's.

### PA-20 WCAG 2.2 SC 3.3.4 Error Prevention (Legal, Financial, Data)
Source: https://www.w3.org/WAI/WCAG22/Understanding/error-prevention-legal-financial-data.html
Fetched: 2026-11-17
Seen: For pages that "modify or delete user-controllable data" (and legal or financial ones), at least one holds: "Submissions are reversible"; "Data entered by the user is checked for input errors and the user is provided an opportunity to correct them"; or "A mechanism is available for reviewing, confirming, and correcting information before finalizing the submission."
→ Booking, change, cancel and the assistant's writes each offer review and confirm, or a reversal, before they stand (BOOK-4, BOOK-5, AGENT-3, AGENT-7, A11Y-1).

### PA-21 Microsoft HAX guidelines for human-AI interaction
Source: https://www.microsoft.com/en-us/haxtoolkit/library/
Fetched: 2026-11-17
Seen: "Guideline 9: Support efficient correction. Make it easy to edit, refine, or recover when the AI system is wrong." "Guideline 11: Make clear why the system did what it did. Enable the user to access an explanation of why the AI system behaved as it did." "Guideline 12: Remember recent interactions. Maintain short-term memory and allow the user to make efficient references to that memory." "Guideline 17: Provide global controls." The overview page https://www.microsoft.com/en-us/haxtoolkit/ai-guidelines/ (fetched 2026-11-17) did not list the guidelines. The other guidelines were not seen.
→ The assistant's proposal can be edited or declined, says why it chose a slot, and keeps the thread so "move it to 3pm" can refer back (AGENT-1, AGENT-3, AGENT-7, AUDIT-4).

### PA-22 Google PAIR feedback and control chapter
Source: https://pair.withgoogle.com/chapter/feedback-controls/
Fetched: 2026-11-17
Seen: "When users have the right level of control over the system, they're more likely to trust it." Users should be able to "adapt the output to their needs, edit it, or turn it off." A manual, non-automated path is "a safe and useful fallback." The page does not use the word "undo" but says products should "allow for people to erase or update their previous selections". "Always provide a way to see, and ideally edit, data collected." The patterns index https://pair.withgoogle.com/guidebook/patterns (fetched 2026-11-17) returned only its title.
→ When the key is missing or the assistant fails, the normal booking form stays the working path (AGENT-6, AGENT-2); a proposal can be edited before confirm (AGENT-3).

### PA-23 Assistant conventions: citing sources and an undo control
Source: NEEDS CLARIFICATION
Seen: No fetched page stated a convention for citing sources in assistant replies or for an undo control after a confirmed assistant write. HAX G11 (PA-21) covers explanation; PAIR (PA-22) does not use the word "undo". Nothing else was fetched on these.
→ AUDIT-3's citations of entries and any undo of AGENT-7 changes have no research backing yet; the main session may commission a source, or proceed from the contracts alone (AUDIT-3, AUDIT-4, AGENT-7).
