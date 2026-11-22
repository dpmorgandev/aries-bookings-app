# Aries bookings

## What it is

Book meeting rooms (with catering) and pool cars under the rules each one has; see how they are used; and ask an
in-app assistant to do it for you. A .NET 10 API over Postgres, and an Angular app.

The brief asked for: admins add users and resources (rooms, cars, catering); users book; double bookings are
prevented; constraints apply to resources and bookings; utilisation and usage history can be seen. All of that is
built (USER-1, RES-1, RES-2, BOOK-1 to BOOK-6, CON-1 to CON-5, UTIL-1, UTIL-2). Double booking is refused twice
over: in the domain, and by a Postgres exclusion constraint, so two simultaneous requests can't both win.

## Live app and demo sign-in

**Live:** <https://aries-bookings.onrender.com> (Render's free tier sleeps when idle, so the first load can take a
while; see Deployment). API reference: [/docs](https://aries-bookings.onrender.com/docs), and the OpenAPI document
at [/openapi/v1.json](https://aries-bookings.onrender.com/openapi/v1.json).

Sign in from the demo picker on the sign-in page: one click, no password. The two demo accounts:

| Account | Role | Seeded email | What to try |
|---|---|---|---|
| Priya Shah | Admin | priya.shah@example.com | Users, resources and their rules, maintenance blocks, utilisation, the activity history, and the assistant's admin questions ("Which rooms were least used last month?") |
| Sam Okafor | Member | sam.okafor@example.com | Find and book a room or car, change or cancel it, check in, download the calendar invite, and book by asking the assistant ("Book a room for 6 tomorrow 2–3pm with a screen") |

The email-and-password form below the picker takes the seeded emails with a shared demo password. That password
is a Render secret (`Seed__DemoPassword`), stored hashed and never in source, so it is sent with the invite rather
than written here; the picker needs none.

The demo data is seeded on start. The OpenAI key is **not** in this repo: the live app holds it as a Render secret.
Run locally without one (`OpenAI:ApiKey` unset) and the assistant panel says it is unavailable while the rest of
the app works (AGENT-6).

## The film

**[Watch the product demo film](https://github.com/dpmorgandev/aries-bookings-app/releases/download/film/aries-bookings-film.mp4)**
(6 min 16 s, 1080p, MP4 on the repo's [film release](https://github.com/dpmorgandev/aries-bookings-app/releases/tag/film)).
Each flow is a scripted capture of the running app on the demo seed, and the assistant chapter uses the real model.

| Time | Chapter |
|---|---|
| 0:00 | 1 Sign in |
| 0:11 | 2 Find and book |
| 0:33 | 3 Double booking |
| 1:01 | 4 Rules before booking |
| 1:25 | 5 My bookings (desktop, then phone) |
| 1:53 | 6 Book a car |
| 2:15 | 7 Admin: users, rules, approval, book for, block, cancel, right-size |
| 3:52 | 8 Utilisation |
| 4:13 | 9 The same, by asking the assistant |

Captions are burned in, and an [SRT file](https://github.com/dpmorgandev/aries-bookings-app/releases/download/film/aries-bookings-film.srt)
is attached beside the MP4. The MP4 also carries these chapters as markers. The voice is generated (ElevenLabs).

## Run it locally

Needs the .NET 10 SDK, Node 24, and Docker.

```sh
cp .env.example .env            # then set the values it lists; add OpenAI__ApiKey=… only if you want the assistant
docker compose up --build       # app on http://localhost:8080, Postgres alongside, demo data seeded
```

Or run the parts directly: set `Auth:SigningKey`, `Seed:DemoPassword` and (optionally) `OpenAI:ApiKey` with
`dotnet user-secrets` for `src/Aries.Bookings.Api`, start Postgres, then `dotnet run --project src/Aries.Bookings.Api`
and, in `src/Aries.Bookings.Web`, `npm start`.

Tests:

```sh
dotnet build Aries.Bookings.sln -warnaserror
dotnet test --project tests/Aries.Bookings.Domain.Tests       # also Services.Tests and Architecture.Tests
dotnet test --project tests/Aries.Bookings.Api.Tests          # real Postgres; needs Docker
cd src/Aries.Bookings.Web && npm test
cd tests/Aries.Bookings.Web.UiCheck && npm run e2e            # Playwright parity, accessibility and journeys
```

## How it's built

- **Layers.** `Aries.Bookings.Domain` (the rules, no I/O) → `Services` (use cases, ports) → `Persistence` (EF Core,
  Postgres) → `Api` (controllers, errors as Problem Details). The Angular app in `src/Aries.Bookings.Web` uses only
  the API. Architecture tests fail the build if a layer reaches the wrong way.
- **Rules.** [requirements.md](requirements.md) holds 60 rules, each with an ID (BOOK-1, CON-4, A11Y-1). A refused
  request answers with the IDs of every rule it broke, and the app shows them beside the field at fault.
- **Tests.** Every rule has a test tagged with its ID: 302 domain, 279 services, 43 architecture, 802 API
  integration tests against a real Postgres, 649 web unit tests, and 374 Playwright parity, accessibility and journey
  tests. A ratchet stops any rule's test count from falling. CI runs them on every push to `main`.
- **Layout.** `src/` the code · `tests/` the test projects, `Aries.Bookings.Web.UiCheck` (Playwright) and
  `postman/` · `docs/` specs, contracts, the plan, the design work, the trace and QA tables.

## Features beyond the brief, and why each is there

| Feature | Rule | Benefit |
|---|---|---|
| Find a resource by need and time | RES-3 | The user's question is "what can I have at 2pm", not "is room 3 free". |
| Catering as an add-on to a room booking | RES-4 | Matches how offices order food, and adds a second kind of rule beyond "no overlaps". |
| Maintenance blocks | RES-5 | Nobody books a room being refitted or a car in for service. |
| Deactivate users, never delete | USER-3 | Utilisation history stays true. |
| Who may book (for example, cars need a driver) | CON-6 | Compliance without manual checks. |
| Buffers between bookings | CON-7 | A car's turnaround time is counted in the overlap check. |
| A quota per user per resource type, guarded in the database | CON-8 | Stops hoarding, even under simultaneous requests. |
| Bookings that need approval | CON-9 | Scarce resources (the Board Room) are held while an admin decides. |
| The rules shown before you submit | CON-10 | The user avoids the error instead of being told about it. |
| Preview a constraint change | CON-11 | Policy changes are safe, and constraints visibly apply to existing bookings, not only new ones. |
| Check-in and auto-release | BOOK-7 | Ghost bookings are the main reason rooms look full and sit empty. |
| Calendar invite (.ics) | BOOK-8 | The booking lands in the user's own calendar. |
| Alternatives on a clash | BOOK-9 | A refusal becomes a booking. |
| Book on behalf of someone | BOOK-10 | Matches how PAs and office managers work. |
| Utilisation insight: most and least used, peak hours | UTIL-3 | The real decision is "do we need more rooms or fewer cars". |
| Seat utilisation and a right-size nudge | UTIL-4 | Finds rooms that are "always booked, half empty", and frees big rooms for big meetings. |
| The booking assistant: search, propose, book on your confirmation | AGENT-1 to AGENT-6 | Booking by asking, with no extra powers: the assistant calls the same services as the signed-in user, under the same rules, and writes nothing until the user confirms. |
| Change and cancel by text | AGENT-7 | The assistant covers the whole lifecycle, not only new bookings. |
| An activity history of every change | AUDIT-1, AUDIT-2 | The company can answer "who cancelled the board-room booking and why" without asking around. |
| Ask the assistant about the history | AUDIT-3 | Oversight without learning a filter screen; the answer is backed by the real entries, cited. |
| Assistant changes record what was asked | AUDIT-4 | An admin can see why the agent did something, which keeps trust in AI-made changes. |
| No duplicate writes on retry | API-5 | A double click or a dropped connection never books twice. |
| UK dates and times, accessible to WCAG 2.2 AA | UX-1, A11Y-1 | Everyone reads the same 24-hour London times, and the app works by keyboard and screen reader. |

Every rule, its tests, its commits and who signed it off are in
[docs/trace/requirements-matrix.md](docs/trace/requirements-matrix.md).

## How AI was used

The code, tests, specs and designs were written by Claude (Anthropic), working in this repo under a small harness
that ships with it in `.claude/`. David directed the work and made every decision; nothing merged without his words.

- **One input.** [requirements.md](requirements.md) holds every rule with an ID. Decided specs in `docs/specs/` turn
  rules into contracts, and `docs/contracts/` holds just those contract sections, which is all the agents read.
- **A plan David approved.** [docs/plans/build.dag.yaml](docs/plans/build.dag.yaml) lists each feature node, its
  rules, acceptance criteria and budget.
- **Ten single-purpose agents.** For each node: a tester writes failing tests first (red), a builder makes them pass
  (green) and refactors, then a reviewer and a security agent judge the diff blind, in fresh contexts. An investigator
  finds the root cause of any failure before a fix is attempted. Designers, a creative director and researchers made
  the design system and every screen, which David signed.
- **Checks the agents can't skip.** The main session runs every gate itself (build, unit, Postgres integration, web,
  Playwright parity, accessibility and journey tests, and a test ratchet that never lets a rule's test count fall),
  then a QA run against the real app. Hooks block secrets, private paths and scope creep at commit time.
- **David closes each node.** He reads a QA table and types "sign off"; nothing else merges a node.

The trail for every node, including every prompt sent to an agent, every gate result, every finding and both
review verdicts, is in `docs/trace/<node>/`, with the QA tables in [docs/qa/](docs/qa/).

## How the time was spent

From [docs/trace/time.md](docs/trace/time.md), generated from commit times (commit time is not effort):

- Calendar span: 17/11/2026 to 22/11/2026, about 124 hours. Active build time about 71 hours; design about 8 hours;
  specs and harness under half an hour each.
- 17 nodes, from the specs and the harness through the design system, nine feature nodes and three bug nodes.
  Most feature nodes ran over their budget; the overruns were review findings fixed inside the node rather than left
  for later.

## Deployment

- **Where.** One Docker image (the API serving the built Angular app) on Render's free web tier, in Frankfurt, from
  the `live` branch ([render.yaml](render.yaml)). Postgres is Neon's free tier. Secrets (`ConnectionStrings__*`,
  `OpenAI__ApiKey`, `Seed__DemoPassword`) are Render environment values; the signing key is generated by Render.
- **Releases.** CI must be green on `main`. Then `main` is pushed to `live` with a `live-<node>` tag, and Render
  deploys it. Migrations run at start-up, on the direct (unpooled) Neon connection.
- **Measured on 22/11/2026.** Image size 301 MB by `docker image ls`, 1 MB over its 300 MB budget. Cold start: the
  first request to `/health` after the instance had slept took 18.6 s to first byte; warm, the sign-in page answers
  in under a second. Memory on Render's metrics was not recorded (budget 350 MB of the 512 MB instance).
- **Cold starts.** The free tier sleeps after 15 minutes idle. A 5-minute uptime monitor on `/health` is meant to
  keep it awake during the review; if it has slept anyway, the first page can take up to a minute.

## Next steps

- **Infrastructure as code:** Terraform for the Render service and the Neon project.
- **Real company sign-in** (SSO) in place of the demo picker, and real calendar and email integration (OUT-2).
- **A least-privilege runtime database role**, separate from the role that runs migrations.
- **Multiple offices and time zones** (OUT-1); **recurring bookings** (OUT-3); **a waitlist and a drag-to-book day
  timeline** (OUT-5). Payments, cost centres and billing were out of scope (OUT-4).
- **Cuts:** nothing in the plan was cut. HAND-5 (a separate motion intro) was absorbed into the film by David's
  ruling.
- **Known gaps:** the minor (P2) review findings that arrived after the last bundle of fixes are listed, dated, in
  the Backlog section of [docs/plans/build.plan.md](docs/plans/build.plan.md). Among them: a NUL character in a
  booking title answers 500 instead of 400; booking at the calendar's very last instant can overflow when an
  alternative or a buffer is computed; and two simultaneous retries of a request abandoned for over two minutes
  can both take over its idempotency key (bounded by the database's overlap constraint). None was judged blocking.
