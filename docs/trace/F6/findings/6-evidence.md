# F6 finding 6 (and 7, 8) · evidence

Source: blind review round 1 at head_sha 9559eb4 (packet `docs/trace/F6/packet-1.md`, prompts 19 and 20). Both
verdicts FAIL:

- `docs/trace/F6/verdicts/1-security.json`: P1 **S1**; P2 S2, S3, S4.
- `docs/trace/F6/verdicts/1-reviewer.json`: P1 **R1**, **R2**; P2 R3 to R10.

P2s never fail a node; they go to `docs/plans/build.plan.md` Backlog. The three P1s are this event's findings, one
investigator each, in this order:

| k | Verdict item | Verbatim `what` |
|---|---|---|
| 6 | security S1 (API4:2023), `src/Aries.Bookings.Web/src/app/core/time/london-time.ts:113` | formatIfInstant formats any instant-shaped text. A Member title like 9999-99-99T99:99Z is an invalid Date, so Intl formatToParts throws a RangeError while the activity page renders. |
| 7 | reviewer R1 (UTIL-4), `src/Aries.Bookings.Domain/Utilisation/UtilisationCalculator.cs:51` | Nudge withheld at exactly half the seats (>= 0.5 gives null): 2 in Hampstead (4), 3 in Kew (6), 4 in Thames (8), 6 in Board Room (12) get no smallerAlternative. No test pins the edge. |
| 8 | reviewer R2 (AUDIT-2), `src/Aries.Bookings.Web/src/app/features/resources/admin-resource/admin-resource.html:234` | Retire banner's 'See every change to {name}' links /activity?resourceId=…; activity.ts:40 reads only entityId, so it opens everyone's unfiltered activity. No test covers it. |

Each item's `why` is in its verdict file. g1-g6 passed at 9fcf6d8 (gates.log 12:48-12:55); the review diff's
patch-id is d374d0ca7ae6da280897837831ac367d76646368.

No QA row. No words from David.
