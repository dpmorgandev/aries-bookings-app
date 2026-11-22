# Postman

By-hand exploration of the API and the QA smoke check (e2e C3).

## In Postman

1. Import the three files here: `aries-bookings.postman_collection.json`, `local.postman_environment.json` and
   `live.postman_environment.json`.
2. Pick an environment (top right). `local` points at `http://localhost:5080`; `live` at the Render app.
3. Set `role` in the environment to `Member` or `Admin`.
4. Open a folder (one per node, `F2 skeleton` first) and run it.

You never type a password. One pre-request script, on the collection, does every sign-in through the demo picker
(`GET /api/demo-accounts`, then `POST /api/demo-sessions`). It keeps one token per role and signs in again only
when that role's token is missing or expires within a minute, because the API allows 10 sign-ins a minute per client
(429 after that):

- A request that inherits the collection's auth runs as `{{role}}`.
- A request that must run as one role whatever `{{role}}` is carries a **disabled** header `X-Sign-In-As: Admin`
  (or `Member`). Postman never sends a disabled header; the script reads it and adds that role's token.
- Anonymous requests (auth "No Auth", no `X-Sign-In-As`) sign in nothing.
- The demo sign-in requests themselves keep the session they make, so the next request as that role reuses it.

A refused sign-in is never stored as a token. On a 429 the script waits for `Retry-After` and tries once more; if that
is refused too, the later requests go without a token until `Retry-After` has passed, instead of each signing in
again. Demo sign-ins per run: `F2 skeleton` 2, `F3 users and resources` 2, `F4 bookings` 2,
`F5 constraints and catering` 2, `F6 utilisation and activity` 2, `F7 assistant` 2,
`F8 check-in and invite` 2, `F10 skeleton live` 2, the whole collection 4. No password or key is stored in these files.

## From the command line (QA)

```sh
npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json \
  -e tests/postman/local.postman_environment.json \
  --env-var baseUrl=http://localhost:<port> --folder "F2 skeleton"
```

The app must run with the demo seed on (`Seed:Enabled=true`) and the picker on (`Demo:PickerEnabled=true`). QA
never runs the collection against `live`; that environment is for exploring by hand.

`F3 users and resources` runs in order (later requests use the user and room the first ones create) and runs as
Admin or Member through `X-Sign-In-As`, one sign-in each. It writes: each run adds a user and a room named with the
run's timestamp, then deactivates and retires them, so it can run again against the same database. Its last two
requests try the demo Admin's own change to Member and own deactivation (F3/9); both must be 422 and change nothing.
Against an API built before F3/9's fix they would demote and deactivate the demo Admin, so run the folder only against
a build that has it.

`F4 bookings` runs in order and runs as Admin or Member through `X-Sign-In-As`, one sign-in each. It writes: each run
adds a room named with the run's timestamp and books it three weeks ahead on a weekday (UTC times with `Z`), meets
BOOK-1's 409 and its alternatives, books an offered time, moves and cancels a booking, blocks the room (RES-5, the
clash cancelled with the block's reason, the same Idempotency-Key replayed), lifts the block, and ends by cancelling
its last booking and retiring the room, so it can run again against the same database.

`F5 constraints and catering` runs in order and runs as Admin or Member through `X-Sign-In-As`, one sign-in each. It
needs the demo seed's type defaults (rooms 4 h, Mon-Fri 08:00-19:00). It writes: each run adds a room and a menu item
named with the run's timestamp, reads the room's rules (CON-10), previews a limit that saves nothing (CON-11), reads
the Room type's rules and previews a tighter Room default that saves nothing either (CON-10, CON-11), sets
the room's own limit and meets one 422 listing CON-1 and CON-4 (BOOK-3), CON-4 and CON-5 alone, books lunch with
catering and cancels it (RES-4, the order cancelled with it), makes the room need approval and approves a Pending
booking (CON-9), then clears the room's own constraints, cancels every booking, retires the item and retires the room,
so it can run again against the same database. Its times are UTC with `Z` and sit inside (or outside) 08:00-19:00
London in winter and summer time alike.

`F6 utilisation and activity` runs as Admin or Member through `X-Sign-In-As`, one sign-in each, and changes nothing,
so it can run again. Its first request works out the period, the 4 full weeks before this one (London dates), and
stores the demo Admin's and Member's ids. It reads utilisation and the rooms' insights as the Admin (UTIL-1, UTIL-3),
meets the 400s for a range over 366 London dates, `to` before `from` and an unknown type, and the Member's 403; searches
rooms for 2 three weeks ahead and checks any smaller free room offered (UTIL-4); reads the activity history newest
first and paged, a Member's own only, and a Member's 403 for the Admin's (AUDIT-2, API-4); and lists the period's
bookings with who cancelled them (UTIL-2). The demo seed's past bookings give the period non-zero utilisation (DATA-2)
when the seed ran this week; the worked figures are pinned by the API tests, which fix the clock. Its last three
requests read what the seed writes beside the bookings (DATA-2, F6/1): seed booking 820's Sandwich platter order for 10,
Lucy Evans's `user.deactivated` entry, and the System releases of seed bookings 770 and 771. They read by fixed seed
ids, so they hold whatever the run's date; the seed's whole history (969 entries) is pinned by the API tests.

`F7 assistant` runs in order as Admin or Member through `X-Sign-In-As`, one sign-in each, with an OpenAI key or
without one. Its first request reads `GET /api/assistant/status` and every later check follows it. Without a key
(`reason: NoKey`), starting a conversation and sending a message are 503 AGENT-6 `/problems/assistant-unavailable`,
and `GET /api/resources` still answers 200. With a key, it starts a conversation as the Member and asks what is free
(AGENT-1), then starts one as the Admin and asks which rooms were least used last week (AGENT-5). Those two real
OpenAI messages count against the daily caps. Either way it meets the 400 for an empty message, the 404s for
confirming and rejecting an unknown proposal (the confirmation sends `Idempotency-Key: {{$guid}}`), the 400 for a
malformed key (API-5), and the status's 401 without a token (USER-2). It confirms no proposal, so it writes no booking
and can run again. The tools, confirm-before-write, the caps and the expiries are pinned by the API tests against a
scripted model, not here.

`F8 check-in and invite` runs as Admin or Member through `X-Sign-In-As`, one sign-in each, and writes nothing, so it can
run again and in any order. It uses seeded rows only, by fixed seed ids: the Admin's check-in on seed booking 820 (Board
Room, booked by Priya Shah for Jordan Lee, days after the seed's start) is 422 BOOK-7 too early, and still 422 BOOK-7 on
older data where 820 has started and been released; the Member's is 403 BOOK-4; an unknown id is 404 (BOOK-7). It reads
seed booking 770 as `Cancelled` with `releasedAt` and no cancellation fields. It downloads 820's calendar invite as the
Admin (200 `text/calendar`, the `aries-booking-<id>.ics` attachment, CRLF lines, its `UID` and `SUMMARY`), meets the
Member's 403 BOOK-4 and the 404s for the seeded Kew block and an unknown id (BOOK-8). The check-in window, the release
job and every field of the invite are pinned by the API tests, which fix the clock.

`F10 skeleton live` is for the `live` environment, by hand: `/health` answers `{"status":"ok"}` without the database
(UptimeRobot pings it every 5 minutes, so Neon stays idle), the live link serves the web app with no OpenAI key in its
scripts, and the demo picker signs in as Priya Shah (Admin) and as Sam Okafor (Member), each landing signed in and
listing the 9 seeded resources. It changes nothing. The first request after Render has slept can take about a minute.
