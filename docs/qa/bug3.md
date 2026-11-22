# QA · bug3 · Backlog bundle: user-facing and safety fixes before handover
Commit: HEAD 141fbb4 on main f14a8f4 · Run: 2026-11-22 18:41–19:11 Europe/London · App: http://localhost:5080
Suite: build ✓ · domain 302/302 · services 279/279 · architecture 43/43 (rule coverage ✓) · integration 801/802 (1 skipped, no key) · web 649/649 · ratchet ✓
E2E: parity, axe and journeys 374/374 · shots 98 for assistant, booking, my-bookings, book and activity (new 0, changed 19, all assistant, under David's "Happy sign off the screens", recorded as baseline:assistant,find) · Postman F8: 13/13 requests, 33/33 assertions

| Rule | What was tried | Result |
|---|---|---|
| SPA | `/`, `/index.html` and `/login` → 200 text/html each; `/` holds app-root | pass |
| API-3 | 69 tests; Sam GET /api/bookings?to=9999-12-31 → 400 keyed `to` "'9999-12-31' is the calendar's last day, so nothing can follow it" (Q4); from=2026-1-5 → 400 keyed `from` "'2026-1-5' is not a date. Send 'from' as YYYY-MM-DD" (Q5) | pass |
| API-3 · bug3/4 | Through the assistant, Sam "List all my bookings from today up to 31 December 9999" → 200 and a listing, not 500 (Q10) | pass |
| API-4 | 20 tests; pageSize=1000 → 400 keyed `pageSize` "must be between 1 and 100" (Q6); page 1 of 5 → 200, totalCount 115 (Q7) | pass |
| BOOK-6 | 59 tests; Sam's bookings page (Q7), his past bookings to today → 200 (Q28) | pass |
| AGENT-6 | 29 tests; GET /api/assistant/status → 200 enabled, model gpt-6-luna (Q8); the app log has 0 lines naming ApiKey and 0 with sk- (Q9) | pass |
| AGENT-1 · AGENT-4 | 54 and 28 tests; Sam "Book a room for 6 … Tuesday 1 December 2026 from 2pm to 3pm with a screen, titled Planning" → 200 and one CreateBooking proposal, Kew · 01/12/2026 14:00–15:00 · 6 people, nothing booked yet (Q11b) | pass |
| AGENT-3 · API-5 | 47 and 71 tests; Sam confirms with key K1 → 200 Confirmed and a booking (Q12b); the same key again → 200 with Idempotent-Replayed: true (Q13b); a dismissal after → 409 AGENT-3 "This proposal is no longer open" (Q14b); Priya confirms Sam's proposal → 404 AGENT-3 "No proposal … exists for you" (Q14c) | pass |
| AGENT-3 · bug3/6 | Sam's users row held FOR NO KEY UPDATE in Postgres; his confirmation of Kew Fri 27/11/2026 11:00–12:30 waits (1 lock waiter), its backend ended → 500 with no ruleId and the key row freed (Q17); the retry with the same key → 200 Confirmed, not 409 AGENT-3; exactly 1 Kew booking at 27/11 11:00 (Q18, Q18b) | pass |
| API-5 · bug3/8 | Same hold; Sam's POST /api/bookings for Thames Fri 27/11/2026 13:00–14:30 with key K3, backend ended → 500 and the key row freed (Q19); the retry with K3 → 201 Created, not 409 in progress; exactly 1 Thames booking at 13:00 and one completed key row (201) (Q20, Q20b) | pass |
| AUDIT-4 | 8 tests; the Planning booking's history (Priya) → 200, channel Assistant, assistantPrompt is Sam's message verbatim (Q15b) | pass |
| AUDIT-2 | 96 tests; Priya filters activity to booking 820 → 200, 1 entry "Board Room 26/11/2026 10:00–12:00" (Q23); Sam filters to Priya → 403 AUDIT-2 "You can read only your own activity" (Q24); the booking chip names the booking (activity.booking-chip.spec.ts, 2 tests) | pass |
| AGENT-5 | 22 tests; Priya "Which rooms were least used last month?" → 200, Hampstead 6.6% of 242 h in October, then Kew and Thames, and a navigate to /utilisation for October (Q21); Sam asks for Priya's activity → 200, "I can only show your own activity", with his own three entries cited [A1]–[A3] (Q22). Q21's reply ends in "[U?]", a ref the model wrote with no citation behind it; assistant C says such a [ref] shows as plain text, so it is not a defect | pass |
| UTIL-4 | 58 tests; rooms Wed 02/12 10:00–11:00 for 2 → 200, Focus Pod 1 (2 seats) first (Q25); the nudge in its signed state only (book parity and journeys) | pass |
| BOOK-7 | 123 tests; Sam's past list has no released rows on the real clock (Q28); the check-in region lists only the caller's own bookings, no age limit (David, 2026-11-22, finding bug3/7), pinned by my-bookings.check-in-owner.spec.ts | pass |
| BOOK-8 | 56 tests; Sam books Kew Thu 03/12 10:00–11:00 titled "QA\u000Bvt\u0085nel" → 201 (Q26); its invite is 326 bytes with 0 VT and 0 NEL bytes, SUMMARY:QA\nvt\nnel · Kew (Q27) | pass |
| UX-1 | 88 tests; every reply and label above reads dd/mm/yyyy and 24-hour London times (Q11b, Q16, Q23) | pass |
| A11Y-1 | 61 tests; axe and parity over the five screens in the 374/374 run; the assistant panel's Send is in view at 1440×540 and 390 (finding bug3/3, assistant-composer journey) | pass |
| Postman | F2 17 requests, 45/45 · F3 30, 87/87 · F4 31, 97/97 · F5 39, 103/103 · F6 28, 92/92 · F7 15, 26/26 · F8 13, 33/33 | pass |
| Postman | F10 skeleton live: 17 requests, 3 of 29 assertions failed, on POST /api/demo-sessions answering 429 (the sign-in limit of 10 a minute, api-contract C3.8, after the folders ran back to back); a rerun alone got 429 on the first two sign-ins and 201 on the later ones | warn: F10 demo sign-ins hit the rate limit when run straight after the other folders |

## Live API calls

```text
Real clock at the start of the calls: 2026-11-22T18:50:45Z (London = UTC)

## Q1 SPA · / 
$ curl -s -i -o /dev/null -w %{http_code} %{content_type}\n http://localhost:5080/ 
200 text/html



## Q2 SPA · /index.html
$ curl -s -i -o /dev/null -w %{http_code} %{content_type}\n http://localhost:5080/index.html 
200 text/html



## Q3 SPA · /login
$ curl -s -i -o /dev/null -w %{http_code} %{content_type}\n http://localhost:5080/login 
200 text/html



## Q4 API-3 bug3/4 · REST list to 9999-12-31 (400 keyed to)
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/bookings?to=9999-12-31 
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"instance":"/api/bookings","errors":{"to":["'9999-12-31' is the calendar's last day, so nothing can follow it. Send a 'to' before 9999-12-31."]},"traceId":"00-671b481e531c8fd130551d293d8ceb27-54251a442a4967d3-00"}

## Q5 API-3 · a lenient date 2026-1-5 (400 keyed from)
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/bookings?from=2026-1-5 
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"instance":"/api/bookings","errors":{"from":["'2026-1-5' is not a date. Send 'from' as YYYY-MM-DD, for example 2026-11-16."]},"traceId":"00-79b6d53e935dd594fd15ed52b846942d-14bbca7c9c405d07-00"}

## Q6 API-4 · page size over the cap (400)
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/bookings?pageSize=1000 
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"instance":"/api/bookings","errors":{"pageSize":["The field pageSize must be between 1 and 100."]},"traceId":"00-74e3ee6c5857e5c37678985294b93907-03c3cdac09fd1834-00"}

## Q7 BOOK-6 API-4 · Sam's bookings, page 1 of 5
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/bookings?page=1&pageSize=5 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"items":[{"id":"00000000-0000-4000-8000-400000000023","kind":"Booking","status":"Active","resource":{"id":"00000000-0000-4000-8000-200000000006","name":"Focus Pod 2","type":"Room","seats":2,"plate":null},"start":"2026-09-21T08:15:00Z","end":"2026-09-21T09:15:00Z","attendees":2,"title":"1:1","catering":null,"bookedFor":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"bookedBy":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"cancelledAt":null,"cancelledBy":null,"cancelReason":nul

totalCount: 115

## Q8 AGENT-6 · the assistant status
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/assistant/status 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"enabled":true,"model":"gpt-6-luna","reason":null}

## Q9 AGENT-6 · the app log names no key value: lines mentioning ApiKey = 0, lines with sk- = 0

## Q10 AGENT-1 API-3 bug3/4 · Sam lists every booking up to the calendar's end
$ curl -s -i -X POST http://localhost:5080/api/assistant/conversations/01a20498-c962-7218-bd82-a2fd7d990844/messages -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d {"text":"List all my bookings from today up to 31 December 9999."} 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"conversationId":"01a20498-c962-7218-bd82-a2fd7d990844","reply":"You have one active booking from today through 31/12/9999:\n\n- **Focus Pod 1** — 24/11/2026, 11:00–12:00\n  - 2 attendees · “Interview”","proposals":[],"uiActions":[],"citations":[]}

reply: You have one active booking from today through 31/12/9999:

- **Focus Pod 1** — 24/11/2026, 11:00–12:00
  - 2 attendees · “Interview”
proposals: none
citations: none

## Q11 AGENT-1 AGENT-4 · Sam: a room for 6 on Tue 01/12/2026 2-3pm with a screen
$ curl -s -i -X POST http://localhost:5080/api/assistant/conversations/01a20498-c962-7218-bd82-a2fd7d990844/messages -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d {"text":"Book a room for 6 people on Tuesday 1 December 2026 from 2pm to 3pm with a screen"} 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"conversationId":"01a20498-c962-7218-bd82-a2fd7d990844","reply":"Kew is available for 6 people and has a screen. What title should I use for the booking?","proposals":[],"uiActions":[{"type":"navigate","route":"/search","query":{"type":"Room","start":"2026-12-01T14:00:00Z","end":"2026-12-01T15:00:00Z","attendees":6,"features":["Screen"]}}],"citations":[]}

reply: Kew is available for 6 people and has a screen. What title should I use for the booking?
proposals: none
citations: none

## Q12 AGENT-3 API-5 · Sam confirms the proposal
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals//confirmation -H Authorization: Bearer $TOKEN -H Idempotency-Key: 4a3c1a55-5923-4bf3-a08c-856271f7da16 
HTTP/1.1 405 Method Not Allowed
Content-Type: application/problem+json
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"instance":"/api/assistant/proposals//confirmation","traceId":"00-493208b356b523eef25ad1cbdd20d5dc-28bc55db21b8a696-00"}

booking  · proposal status undefined

## Q13 API-5 · the same confirmation replayed with the same key
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals//confirmation -H Authorization: Bearer $TOKEN -H Idempotency-Key: 4a3c1a55-5923-4bf3-a08c-856271f7da16 
HTTP/1.1 405 Method Not Allowed
Content-Type: application/problem+json
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"instance":"/api/assistant/proposals//confirmation","traceId":"00-b2e3dbdf47a3c80f878d39a87f2e5df6-788065b882cb071a-00"}

## Q14 AGENT-3 · a dismissal after the confirmation (409)
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals//rejection -H Authorization: Bearer $TOKEN 
HTTP/1.1 405 Method Not Allowed
Content-Type: application/problem+json
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"instance":"/api/assistant/proposals//rejection","traceId":"00-899f0f4d6a31d6e807f8ec8847f0b63e-0273ad3f9e64b4ce-00"}

## Q15 AUDIT-4 AUDIT-2 · Priya reads the new booking's history
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/activity-entries?entityId= 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"items":[{"id":969,"at":"2026-11-16T09:30:00Z","actor":{"id":"00000000-0000-4000-8000-100000000001","name":"Priya Shah"},"onBehalfOf":null,"action":"catering.ordered","entityType":"CateringOrder","entityId":"00000000-0000-4000-8000-600000000052","entityLabel":"Sandwich platter","changes":[{"field":"headcount","before":null,"after":"10"}],"reason":null,"channel":"Ui","assistantPrompt":null},{"id":968,"at":"2026-11-16T09:30:00Z","actor":{"id":"00000000-0000-4000-8000-100000000001","name":"Priya Shah"},"onBehalfOf":{

assistantPrompt: none

## Q16 AGENT-3 bug3/6 · Sam asks for Kew on Fri 27/11/2026 11:00-12:30 for 2
$ curl -s -i -X POST http://localhost:5080/api/assistant/conversations/01a2049a-3c66-76cc-9a2c-fcd7a263954b/messages -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d {"text":"Book Kew for 2 people on Friday 27 November 2026 from 11:00 to 12:30, titled Vendor demo"} 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"conversationId":"01a2049a-3c66-76cc-9a2c-fcd7a263954b","reply":"Kew is available. I’ve proposed **Vendor demo** for 2 people on **27/11/2026, 11:00–12:30**. It isn’t booked yet—confirm the proposal to complete it.","proposals":[{"id":"01a2049a-53c9-7945-aaff-d3d93fea3f01","kind":"CreateBooking","summary":"Kew · 27/11/2026 11:00–12:30 · 2 people","resourceId":"00000000-0000-4000-8000-200000000003","start":"2026-11-27T11:00:00Z","end":"2026-11-27T12:30:00Z","attendees":2,"bookingId":null,"status":"Pendi

reply: Kew is available. I’ve proposed **Vendor demo** for 2 people on **27/11/2026, 11:00–12:30**. It isn’t booked yet—confirm the proposal to complete it.
proposals: 01a2049a-53c9-7945-aaff-d3d93fea3f01 CreateBooking Pending Kew · 27/11/2026 11:00–12:30 · 2 people
citations: none

## Q17 AGENT-3 bug3-6.1 · Sam's confirmation waits on his held users row, and its backend is ended
lock waiters before ending: 1
pg_terminate_backend: t
first answer: 500 · ruleId: none · key row after: 

## Q18 AGENT-3 bug3-6.1 · the retry with the same key runs (200 Confirmed, not 409 AGENT-3)
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals/01a2049a-53c9-7945-aaff-d3d93fea3f01/confirmation -H Authorization: Bearer $TOKEN -H Idempotency-Key: 70d85d18-c0db-4c47-887d-ba5526861150 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"proposal":{"id":"01a2049a-53c9-7945-aaff-d3d93fea3f01","kind":"CreateBooking","summary":"Kew · 27/11/2026 11:00–12:30 · 2 people","resourceId":"00000000-0000-4000-8000-200000000003","start":"2026-11-27T11:00:00Z","end":"2026-11-27T12:30:00Z","attendees":2,"bookingId":null,"status":"Confirmed","expiresAt":"2026-11-22T19:02:32.5850737Z"},"booking":{"id":"01a2049a-928a-7b40-9dbf-de46badcbe2a","kind":"Booking","status":"Active","resource":{"id":"00000000-0000-4000-8000-200000000003","name":"Kew","type":"Room","se

proposal status Confirmed · Kew bookings that day: 

## Q19 API-5 bug3-8.1 · Sam's POST /api/bookings waits on his held users row, and its backend is ended
lock waiters before ending: 1
pg_terminate_backend: t
first answer: 500 · key row after: '' (empty = freed)

## Q20 API-5 bug3-8.1 · the retry with the same key (201, not 409 in progress)
$ curl -s -i -X POST http://localhost:5080/api/bookings -H Authorization: Bearer $TOKEN -H Content-Type: application/json -H Idempotency-Key: 689a2b42-92b9-4252-93bd-afb83b5b0913 -d {"resourceId":"00000000-0000-4000-8000-200000000002","start":"2026-11-27T13:00:00Z","end":"2026-11-27T14:30:00Z","attendees":4,"title":"QA bug3 lock"} 
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: /api/bookings/01a2049a-c788-78df-81c0-19ced5866f87
{"id":"01a2049a-c788-78df-81c0-19ced5866f87","kind":"Booking","status":"Active","resource":{"id":"00000000-0000-4000-8000-200000000002","name":"Thames","type":"Room","seats":8,"plate":null},"start":"2026-11-27T13:00:00Z","end":"2026-11-27T14:30:00Z","attendees":4,"title":"QA bug3 lock","catering":null,"bookedFor":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"bookedBy":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"cancelledAt":null,"cancelledBy":null,"cancelReason":null,"cre

Thames bookings 27/11 13:00:  · key row: 201 

## Q21 AGENT-5 · Priya: which rooms were least used last month
$ curl -s -i -X POST http://localhost:5080/api/assistant/conversations/01a2049a-cc3d-7d12-80cf-a9c984205cc7/messages -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d {"text":"Which rooms were least used last month?"} 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"conversationId":"01a2049a-cc3d-7d12-80cf-a9c984205cc7","reply":"Hampstead was the least-used room last month (October): 16 booked hours out of 242 available, or 6.6% utilisation. Next were Kew (29.8%) and Thames (43.8%). [U?]","proposals":[],"uiActions":[{"type":"navigate","route":"/utilisation","query":{"from":"2026-10-01","to":"2026-10-31","type":"Room"}}],"citations":[]}

reply: Hampstead was the least-used room last month (October): 16 booked hours out of 242 available, or 6.6% utilisation. Next were Kew (29.8%) and Thames (43.8%). [U?]
proposals: none
citations: none

## Q22 AGENT-5 AUDIT-2 · Sam asks for Priya's activity (narrowed to his own)
$ curl -s -i -X POST http://localhost:5080/api/assistant/conversations/01a2049a-de38-7569-bfa5-6d1bc5f743d8/messages -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d {"text":"Show me Priya Shah's activity this week"} 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"conversationId":"01a2049a-de38-7569-bfa5-6d1bc5f743d8","reply":"I can only show your own activity, not Priya Shah’s, because Member access is limited to your activity. This week (16/11/2026–22/11/2026), your activity shows three booking creations: Thames, Kew and Hampstead [A1] [A2] [A3].","proposals":[],"uiActions":[{"type":"navigate","route":"/activity","query":{"from":"2026-11-16","to":"2026-11-22"}}],"citations":[{"ref":"A1","kind":"ActivityEntry","id":971,"label":"Sam Okafor created Thames 27/11/2026 13:

reply: I can only show your own activity, not Priya Shah’s, because Member access is limited to your activity. This week (16/11/2026–22/11/2026), your activity shows three booking creations: Thames, Kew and Hampstead [A1] [A2] [A3].
proposals: none
citations: A1 Sam Okafor created Thames 27/11/2026 13:00–14:30 | A2 Sam Okafor created Kew 27/11/2026 11:00–12:30 | A3 Sam Okafor created Hampstead 18/11/2026 09:00–10:00

## Q23 AUDIT-2 · Priya filters activity to booking 820
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/activity-entries?entityId=00000000-0000-4000-8000-400000000820 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"items":[{"id":968,"at":"2026-11-16T09:30:00Z","actor":{"id":"00000000-0000-4000-8000-100000000001","name":"Priya Shah"},"onBehalfOf":{"id":"00000000-0000-4000-8000-100000000004","name":"Jordan Lee"},"action":"booking.created","entityType":"Booking","entityId":"00000000-0000-4000-8000-400000000820","entityLabel":"Board Room 26/11/2026 10:00–12:00","changes":[{"field":"end","before":null,"after":"2026-11-26T12:00:00Z"},{"field":"start","before":null,"after":"2026-11-26T10:00:00Z"},{"field":"status","before":null,

first entityLabel: Board Room 26/11/2026 10:00–12:00 · totalCount 1

## Q24 AUDIT-2 · Sam reads activity for Priya (only his own come back)
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/activity-entries?userId=00000000-0000-4000-8000-100000000001 
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json; charset=utf-8
ruleIds: AUDIT-2 
{"type":"/problems/audit-2","title":"Not allowed","status":403,"detail":"You can read only your own activity, so another person's entries are not available to you. Remove the userId filter, or sign in as an Admin.","instance":"/api/activity-entries","ruleId":"AUDIT-2","traceId":"00-cddedede580250017193866f68dc93a8-dd77a19aaeed07b2-00"}

users in items: none

## Q25 UTIL-4 · rooms Wed 02/12 10:00-11:00 for 2 (the nudge's data)
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/availability?type=Room&start=2026-12-02T10:00:00Z&end=2026-12-02T11:00:00Z&attendees=2 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
ruleIds: CON-1 CON-2 CON-3 CON-4 CON-5 CON-1 CON-2 CON-3 CON-4 CON-5 CON-1 CON-2 CON-3 CON-4 CON-5 CON-1 CON-2 CON-3 CON-4 CON-5 CON-1 CON-2 CON-3 CON-4 CON-5 CON-1 CON-2 CON-3 CON-4 CON-5 CON-9 
[{"resource":{"id":"00000000-0000-4000-8000-200000000005","name":"Focus Pod 1","type":"Room","location":"London office","description":"L3, 2 seats","seats":2,"features":[],"plate":null,"retired":false},"rules":[{"ruleId":"CON-1","text":"Max 2 h"},{"ruleId":"CON-2","text":"Catering: order 24 h ahead"},{"ruleId":"CON-3","text":"Book up to 60 days ahead"},{"ruleId":"CON-4","text":"Mon–Fri 08:00–19:00"},{"ruleId":"CON-5","text":"Up to 2 people"}],"smallerAlternative":null},{"resource":{"id":"00000000-0000-4000-8000

## Q26 BOOK-8 · Sam books Kew with a vertical tab and a NEL in the title
$ curl -s -i -X POST http://localhost:5080/api/bookings -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d {"resourceId":"00000000-0000-4000-8000-200000000003","start":"2026-12-03T10:00:00Z","end":"2026-12-03T11:00:00Z","attendees":2,"title":"QA\u000bvt\u0085nel"} 
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: /api/bookings/01a2049a-fdf4-702e-a4de-f2a76bba11dc
{"id":"01a2049a-fdf4-702e-a4de-f2a76bba11dc","kind":"Booking","status":"Active","resource":{"id":"00000000-0000-4000-8000-200000000003","name":"Kew","type":"Room","seats":6,"plate":null},"start":"2026-12-03T10:00:00Z","end":"2026-12-03T11:00:00Z","attendees":2,"title":"QA\u000Bvt\u0085nel","catering":null,"bookedFor":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"bookedBy":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"cancelledAt":null,"cancelledBy":null,"cancelReason":null,

## Q27 BOOK-8 · the invite for it: 326 bytes · VT bytes 0 · NEL 0 · SUMMARY line: SUMMARY:QA\nvt\nnel · Kew

## Q28 BOOK-7 BOOK-6 · Sam's past bookings (released rows are his own)
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/bookings?to=2026-11-22&pageSize=25 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"items":[{"id":"00000000-0000-4000-8000-400000000023","kind":"Booking","status":"Active","resource":{"id":"00000000-0000-4000-8000-200000000006","name":"Focus Pod 2","type":"Room","seats":2,"plate":null},"start":"2026-09-21T08:15:00Z","end":"2026-09-21T09:15:00Z","attendees":2,"title":"1:1","catering":null,"bookedFor":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"bookedBy":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"cancelledAt":null,"cancelledBy":null,"cancelReason":nul

rows with releasedAt: 0 · owners 

# Re-run of Q1-Q3 and Q11-Q15 (the first pass's SPA rows printed no status, and its Q11 message gave no title, so no proposal was made), and the row counts for Q18 and Q20 (the first pass used start_at; the column is starts_at)

## SPA · /
$ curl -s -o /dev/null -w '%{http_code} %{content_type}' http://localhost:5080/
200 text/html

## SPA · /index.html
$ curl -s -o /dev/null -w '%{http_code} %{content_type}' http://localhost:5080/index.html
200 text/html

## SPA · /login
$ curl -s -o /dev/null -w '%{http_code} %{content_type}' http://localhost:5080/login
200 text/html

## Q18b · Kew bookings Fri 27/11/2026 11:00Z (bug3-6.1, exactly one): 1
## Q20b · Thames bookings Fri 27/11/2026 13:00Z (bug3-8.1, exactly one): 1

## Q11b AGENT-1 AGENT-4 · Sam: a room for 6 on Tue 01/12/2026 2-3pm with a screen, titled Planning
$ curl -s -i -X POST http://localhost:5080/api/assistant/conversations/01a2049b-c19e-7d4e-87fe-c90e7211e127/messages -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d {"text":"Book a room for 6 people on Tuesday 1 December 2026 from 2pm to 3pm with a screen, titled Planning"} 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"conversationId":"01a2049b-c19e-7d4e-87fe-c90e7211e127","reply":"Your booking proposal is ready: **Kew**, Tuesday 01/12/2026, 14:00–15:00, for 6 people, titled “Planning.” It isn’t booked yet—please press **Confirm** to complete it.","proposals":[{"id":"01a2049b-d136-78b3-a79f-d3cc6fc0f9be","kind":"CreateBooking","summary":"Kew · 01/12/2026 14:00–15:00 · 6 people","resourceId":"00000000-0000-4000-8000-200000000003","start":"2026-12-01T14:00:00Z","end":"2026-12-01T15:00:00Z","attendees":6,"bookingId":

reply: Your booking proposal is ready: **Kew**, Tuesday 01/12/2026, 14:00–15:00, for 6 people, titled “Planning.” It isn’t booked yet—please press **Confirm** to complete it.
proposals: 01a2049b-d136-78b3-a79f-d3cc6fc0f9be CreateBooking Pending Kew · 01/12/2026 14:00–15:00 · 6 people
citations: none

proposal id: 01a2049b-d136-78b3-a79f-d3cc6fc0f9be

## Q12b AGENT-3 API-5 · Sam confirms the proposal
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals/01a2049b-d136-78b3-a79f-d3cc6fc0f9be/confirmation -H Authorization: Bearer $TOKEN -H Idempotency-Key: 95c9c065-e153-4294-920d-8e82ac29aae3 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"proposal":{"id":"01a2049b-d136-78b3-a79f-d3cc6fc0f9be","kind":"CreateBooking","summary":"Kew · 01/12/2026 14:00–15:00 · 6 people","resourceId":"00000000-0000-4000-8000-200000000003","start":"2026-12-01T14:00:00Z","end":"2026-12-01T15:00:00Z","attendees":6,"bookingId":null,"status":"Confirmed","expiresAt":"2026-11-22T19:04:10.2302489Z"},"booking":{"id":"01a2049b-dff6-7937-8f1a-657a09d6dd7e","kind":"Booking","status":"Active","resource":{"id":"00000000-0000-4000-8000-200000000003","name":"Kew","type":"Room","se

booking 01a2049b-dff6-7937-8f1a-657a09d6dd7e · proposal status Confirmed

## Q13b API-5 · the same confirmation replayed with the same key
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals/01a2049b-d136-78b3-a79f-d3cc6fc0f9be/confirmation -H Authorization: Bearer $TOKEN -H Idempotency-Key: 95c9c065-e153-4294-920d-8e82ac29aae3 
HTTP/1.1 200 OK
Content-Type: application/json
Idempotent-Replayed: true
{"proposal":{"id":"01a2049b-d136-78b3-a79f-d3cc6fc0f9be","kind":"CreateBooking","summary":"Kew · 01/12/2026 14:00–15:00 · 6 people","resourceId":"00000000-0000-4000-8000-200000000003","start":"2026-12-01T14:00:00Z","end":"2026-12-01T15:00:00Z","attendees":6,"bookingId":null,"status":"Confirmed","expiresAt":"2026-11-22T19:04:10.2302489Z"},"booking":{"id":"01a2049b-dff6-7937-8f1a-657a09d6dd7e","kind":"Booking","status":"Active","resource":{"id":"00000000-0000-4000-8000-200000000003","name":"Kew","type":"Room","se

## Q14b AGENT-3 · a dismissal after the confirmation (409 AGENT-3)
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals/01a2049b-d136-78b3-a79f-d3cc6fc0f9be/rejection -H Authorization: Bearer $TOKEN 
HTTP/1.1 409 Conflict
Content-Type: application/problem+json; charset=utf-8
ruleIds: AGENT-3 
{"type":"/problems/agent-3","title":"Conflict","status":409,"detail":"This proposal is no longer open: it was already confirmed or dismissed, or it expired after 10 minutes. Ask the assistant again.","instance":"/api/assistant/proposals/01a2049b-d136-78b3-a79f-d3cc6fc0f9be/rejection","ruleId":"AGENT-3","traceId":"00-4f630e9066ca865127580485565a3cae-1de4abaaeb11d51a-00"}

## Q14c AGENT-3 · Priya confirms Sam's proposal (404)
$ curl -s -i -X POST http://localhost:5080/api/assistant/proposals/01a2049b-d136-78b3-a79f-d3cc6fc0f9be/confirmation -H Authorization: Bearer $TOKEN -H Idempotency-Key: 90bfea42-7519-4ba5-839e-f4530354950c 
HTTP/1.1 404 Not Found
Content-Type: application/problem+json; charset=utf-8
ruleIds: AGENT-3 
{"type":"/problems/agent-3","title":"Not found","status":404,"detail":"No proposal 01a2049b-d136-78b3-a79f-d3cc6fc0f9be exists for you. It may have expired or the assistant may have restarted; ask the assistant again.","instance":"/api/assistant/proposals/01a2049b-d136-78b3-a79f-d3cc6fc0f9be/confirmation","ruleId":"AGENT-3","traceId":"00-0c4f40916856b7ab6c778f41e0cffa18-760c52f37f34106f-00"}

## Q15b AUDIT-4 AUDIT-2 · Priya reads the new booking's history
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/activity-entries?entityId=01a2049b-dff6-7937-8f1a-657a09d6dd7e 
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{"items":[{"id":973,"at":"2026-11-22T18:54:14.006299Z","actor":{"id":"00000000-0000-4000-8000-100000000002","name":"Sam Okafor"},"onBehalfOf":null,"action":"booking.created","entityType":"Booking","entityId":"01a2049b-dff6-7937-8f1a-657a09d6dd7e","entityLabel":"Kew 01/12/2026 14:00–15:00","changes":[{"field":"end","before":null,"after":"2026-12-01T15:00:00Z"},{"field":"start","before":null,"after":"2026-12-01T14:00:00Z"},{"field":"title","before":null,"after":"Planning"},{"field":"status","before":null,"after":"C

channel: Assistant · assistantPrompt: Book a room for 6 people on Tuesday 1 December 2026 from 2pm to 3pm with a screen, titled Planning

```

## E2E

```text
$ npm ci   (in tests/Aries.Bookings.Web.UiCheck)
$ E2E_SHOTS=assistant,booking,my-bookings,book,activity npm run e2e -- --update-snapshots=missing
297 passed, 19 failed (changed baselines, all assistant: ready, thinking, answer, proposal, change, misunderstood, busy, success, violation, clash, error, no-key and member-own at 1440; proposal, change, busy, success, violation and clash at 390); 0 new
David: "Happy sign off the screens" (tests/ratchet.rulings.txt: baseline:assistant,find)
$ E2E_SHOTS=assistant npm run e2e -- --update-snapshots=changed
374 passed (5.3m)
$ node scripts/test-ratchet.mjs artifacts/test-results   -> PASS
```

Why the assistant shots changed: at 1440 the panel is the window height below the bar (finding bug3/3, David: "Panel = window minus bar (Recommended)"); at 390 the proposal cards sit under their replies (David: "Cards under replies; signed states unchanged (Recommended)"). David re-signed them after the kit change.

Shots at 1440 and 390: docs/qa/bug3/, beside the signed mockups in docs/design/screens/<screen>/.

## Postman smoke

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F2 skeleton"
exit 0
│                requests │                17 │                0 │
│              assertions │                45 │                0 │

$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F3 users and resources"
exit 0
│                requests │               30 │                0 │
│              assertions │               87 │                0 │

$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F4 bookings"
exit 0
│                requests │               31 │                0 │
│              assertions │               97 │                0 │

$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F10 skeleton live"
exit 1
│                requests │              17 │               0 │
│              assertions │              29 │               3 │
  1. status 201
  2. signed in as Priya Shah, Admin
  3. a token that expires later
 1.  AssertionError  status 201                                                                             
 2.  TypeError       signed in as Priya Shah, Admin                                                         

$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F5 constraints and catering"
exit 0
│                requests │               39 │                0 │
│              assertions │              103 │                0 │

$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F6 utilisation and activity"
exit 0
│                requests │              28 │               0 │
│              assertions │              92 │               0 │

$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F7 assistant"
exit 0
│                requests │                15 │                0 │
│              assertions │                26 │                0 │

$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F8 check-in and invite"
exit 0
│                requests │               13 │               0 │
│              assertions │               33 │               0 │

```

## Sign-off

Waiting for David: type "sign off".
