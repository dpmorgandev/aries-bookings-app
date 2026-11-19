---
spec: deployment
status: decided
written: 2026-11-17
depends-on: [architecture, data-model, web-architecture, testing, assistant, harness, branching, e2e]
rules: [DATA-1, DATA-2, AGENT-6, USER-2, HAND-1, HAND-2, HAND-3, HAND-4, HAND-5]
---

# deployment.spec.md

## Dependencies

- ASSUMES (architecture): `src/Aries.Bookings.Api` hosts the Angular build from `wwwroot` (static files plus a
  fallback to `index.html` for client routes) and maps `GET /health` outside the `/api` prefix and outside auth.
- ASSUMES (architecture): configuration keys `ConnectionStrings:Bookings` (app traffic),
  `ConnectionStrings:Migrations` (migrations only), `Auth:SigningKey` (token signing, USER-2). Env-var form uses `__`.
- ASSUMES (assistant): the OpenAI key is read from `OpenAI:ApiKey`; when it is empty the panel says so and the app
  still runs (AGENT-6).
- ASSUMES (data-model): Postgres 17; the first migration runs `CREATE EXTENSION IF NOT EXISTS btree_gist`; seed data
  (DATA-2) runs through EF `UseAsyncSeeding` and is idempotent.
- ASSUMES (web-architecture): Angular lives in `src/Aries.Bookings.Web`, `npm run build` writes to
  `dist/aries-bookings-web/browser`, `npm test -- --watch=false` runs headless, and the Node major is pinned in
  `.nvmrc`. If web-architecture picks another path or Node major, the Dockerfile and CI copy it.
- ASSUMES (testing): `dotnet test Aries.Bookings.sln` runs all four test projects; the Api tests start their own
  Postgres with Testcontainers, so CI needs Docker and no secrets. Testing owns the e2e command (Playwright parity
  specs and journeys) that CI runs on `main`.
- ASSUMES (branching): `live` only moves by fast-forward to a checked `main` commit, released by branching C8
  (`git push origin main:live`); feature branches are never pushed.
- ASSUMES (harness): `.githooks/pre-commit --all` runs the privacy and secrets scan (harness C12) over every tracked
  file instead of the staged diff.
- ASSUMES (data-model): every seeded account's password is `Seed:DemoPassword`, hashed at seed time (data-model C10).
- ASSUMES (assistant): the per-user rate limit and the daily cap on assistant calls are assistant's settings; this
  spec only names them in C14a.

## Research

Hosting is ruled (requirements §4, DATA-1). Facts below were fetched on 2026-11-17. Official pages only.

**Render**
- Blueprint spec (render.com/docs/blueprint-spec): `type: web`, `runtime: docker`, `plan: free` (0.1 CPU, 512 MB),
  `branch`, `autoDeployTrigger: commit | checksPass | off`, `healthCheckPath`, `dockerfilePath`, `dockerContext`,
  `region` (oregon, ohio, virginia, frankfurt, singapore). `preDeployCommand` is for paid services only.
  `sync: false` prompts for a value **only at first Blueprint creation**; later Blueprint syncs ignore it, so a secret
  added later is typed into the dashboard by hand. `generateValue: true` makes a random base64 256-bit value.
- Free instances (render.com/docs/free): spin down after 15 min with no inbound traffic, spin up takes about a
  minute; 750 free instance hours per workspace per calendar month (one service awake all month is 744 h in a 31-day
  month, so this service must be the workspace's only awake free service); no shell, no persistent disk, ephemeral
  filesystem; rollbacks only to the two most recent previous deploys.
- Deploys (render.com/docs/deploys): with "After CI Checks Pass", Render deploys only if all checks pass, and does
  **not** deploy when "zero checks are detected for the new commit". On a failed deploy, "your service continues
  running its most recent successful deploy (if any), with zero downtime". Start command timeout 15 min.
- Health checks (render.com/docs/health-checks): pass = 2xx/3xx within 5 s. Traffic moves to a new deploy only once
  it passes; if it doesn't within 15 min, Render cancels the deploy and keeps the old one serving.
- Web services (render.com/docs/web-services): bind `0.0.0.0`; `PORT` defaults to `10000`.
- Docker (render.com/docs/docker): multi-stage builds supported; service env vars are passed as build args too, so
  the Dockerfile never declares an `ARG` for a secret.
- Rollbacks (render.com/docs/rollbacks): a rollback redeploys an old build artifact; a dashboard rollback **turns
  auto-deploy off** for the service.
- Hobby workspace: 500 build pipeline minutes/month (render.com/docs/build-pipeline); 5 GB outbound bandwidth/month
  (render.com/docs/outbound-bandwidth). With no payment method, overage stops builds or spins services down until
  next month.

**Neon**
- Free plan (neon.com/pricing, neon.com/docs/introduction/plans): 100 CU-hours per project per month,
  1 GB storage per project, 10 branches, 5 GB egress, scale to zero after 5 min (always on, can't be turned off),
  6 h restore window, 1 manual snapshot. Running out of CU-hours suspends compute until next month. 100 CU-hours runs
  a 0.25 CU compute for 400 h, about half a month, so the database **cannot** be kept awake; only the web service is.
- Resume from scale to zero takes "a few hundred milliseconds" (neon.com/docs/introduction/scale-to-zero).
- `btree_gist` is supported on PG14–PG18; 1.7 on PG17 (neon.com/docs/extensions/pg-extensions).
- Pooled vs direct (neon.com/docs/connect/connection-pooling): pooled hosts carry `-pooler`, run PgBouncer in
  transaction mode; session-level advisory locks, `SET`, `LISTEN` are not supported there; protocol-level prepared
  statements are. **Schema migrations use a direct connection.**
- Npgsql form (neon.com/docs/guides/dotnet-npgsql): `Host=…;Database=…;Username=…;Password=…;SSL Mode=VerifyFull;
  Channel Binding=Require`. Regions include `aws-eu-central-1` (Frankfurt) and `aws-eu-west-2` (London, Postgres
  only) (neon.com/docs/introduction/regions). Render has no London region, so both sides go to Frankfurt.

**EF Core** (learn.microsoft.com/ef/core/managing-schemas/migrations/applying): runtime `MigrateAsync()` is
acceptable "for applications that prefer simple deployment"; EF 9+ takes a database-wide lock while migrating;
`Migrate` throws if the model has pending changes, and `dotnet ef migrations has-pending-model-changes` catches that
in CI. Microsoft prefers a bundle or script for production; we can't, because `preDeployCommand` is paid-only.

**GitHub Actions**
- Private repos on GitHub Free get **$12 of included compute a month**, stated as money, not minutes
  (docs.github.com/en/billing/concepts/product-billing/github-actions). Linux 2-core is $0.006/min, so about
  2,000 minutes. Each job is **rounded up to a whole minute** (docs.github.com/en/billing/reference/actions-runner-pricing).
  With no payment method, usage is blocked at the limit.
- `ubuntu-latest` (private) is 2 cores, 8 GB RAM (docs.github.com/en/actions/reference/runners/github-hosted-runners).
  The Ubuntu 24.04 image ships Docker 28.0.4, Compose 2.38.2, .NET SDK 10.0.x and Node 22/24
  (github.com/actions/runner-images, Ubuntu2404-Readme). Testcontainers for .NET says GitHub-hosted runners need no
  extra Docker setup (dotnet.testcontainers.org/cicd).
- `schedule` runs at most every 5 min, only on the default branch, and "can be delayed" or "dropped" under load
  (docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows).

**Pinger.** UptimeRobot Free (uptimerobot.com/pricing): 50 monitors, 5-minute interval, HTTP monitors, "personal
and commercial projects", no card.

**Images.** `mcr.microsoft.com/dotnet/aspnet` 10.0 is at 10.0.15 with `-noble-chiseled` and `-noble-chiseled-extra`
tags (github.com/dotnet/dotnet-docker, README.aspnet.md). Chiseled images have no shell and run as non-root; plain
chiseled images lack ICU and tzdata, `-extra` adds both (documentation/image-variants.md). We need tzdata for
Europe/London. The official images listen on 8080 by default.

**Could not confirm (F2 proves each on the live service):**
1. That Render's free plan honours `healthCheckPath` and keeps the old deploy on a failed check. The docs say so for
   all web services and name no free-plan exception; no page says it explicitly for free.
2. Zero-downtime deploys on free (docs: "all service types", no free caveat).
3. Image sizes. No official page gives a number for the chiseled-extra image.
4. Whether an idle open Npgsql connection keeps a Neon compute awake (the scale-to-zero page doesn't define
   "inactive"). We shorten Npgsql's idle lifetime to be safe, and F2 watches the Neon console.
5. How Npgsql implements EF 9's migration lock. Using the direct connection avoids the pooler question either way.
6. The figure on render.com/pricing (the page rendered without numbers); the docs pages above were used instead.

uInsure's deployment spec was a pipeline written as evidence and never run, with migrations as a separate step.
Here the deploy is real and live from F2, and migrations run at start because the paid pre-deploy step is not
available. Shape kept: health check as the gate, no secrets in YAML, one-time setup written for a human.

**Changes, David, 2026-11-17 ("apply"):** Render deploys `live`, not `main`, released at F2, F4, F6, F7, F9 (R-I);
CI only on `main`, with `live` as the fallback, since Render reads "a new commit's CI checks"
(render.com/docs/deploys, fetched 2026-11-17) and a released `live` commit is a checked `main` commit, which F2
proves; the OpenAI key in `dotnet user-secrets` locally, a CI secrets scan, `Seed:DemoPassword` as a Render secret,
README logins (R-H); the video is a live screen recording, and the motion intro (HAND-5) a COULD made outside the
repo (R-J). Later the same day (Q19): Claude writes the script and ElevenLabs voices it; (Q11) the live app serves
`/openapi/v1.json` and a Scalar page at `/docs`.

## Options

1. **Migrations:** (A, rec.) `MigrateAsync()` at start over the direct connection, before the app listens.
   (B) EF bundle run by the container entrypoint before the app: a second artefact for the same effect.
2. **Runtime image:** (A, rec.) `aspnet:10.0-noble-chiseled-extra`: small, no shell, non-root, has tzdata.
   (B) `aspnet:10.0` (full Ubuntu): bigger, but has a shell for debugging, which Render free can't open anyway.
3. **Keep-warm:** (A, rec.) UptimeRobot Free on `/health` every 5 min. (B) GitHub Actions cron: every 5 min is
   8,928 runs a month, each billed as at least a minute, about 4.5× the ~2,000-minute allowance, and GitHub may
   delay or drop scheduled runs. Rejected.
4. **CI image build:** (A, rec.) no Docker build in CI. Render builds the image; a failed build keeps the old deploy
   live, and `docker compose up --build` proves the Dockerfile locally. (B) a third CI job that builds the image:
   about 3 more billed minutes per push. First thing to add if a Dockerfile break ever reaches main.

## Recommendation

1A, 2A, 3A, 4A. One Render web service and one Neon project, both in Frankfurt; CI on every push to `main`; Render
deploys branch `live`, which David releases at key stages, and only green commits; migrations at start, and a failed start leaves the previous deploy serving.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

## Contract

### Files (all at repo root unless stated; all exist from the first commit that F2 pushes)

C1. `Dockerfile`, `.dockerignore`, `render.yaml`, `.github/workflows/ci.yml`, `docker-compose.yml`, `global.json`
(pins the .NET 10 SDK). No `.env` file is ever committed (`.env` stays in `.gitignore`); local secrets live in
`dotnet user-secrets` (C14). `.github/workflows/ci.yml` is in the **very first commit pushed to `main`**: with
`checksPass`, a commit with no checks never deploys.

### Dockerfile

C2. Three stages, in this order:

```dockerfile
# 1. Angular build
FROM node:24-bookworm-slim AS web          # Node major from .nvmrc (web-architecture)
WORKDIR /web
COPY src/Aries.Bookings.Web/package*.json ./
RUN npm ci
COPY src/Aries.Bookings.Web/ ./
RUN npm run build

# 2. .NET publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /src
COPY global.json Aries.Bookings.sln Directory.*.props ./
COPY src/ src/
RUN dotnet publish src/Aries.Bookings.Api -c Release -o /app -p:PublishReadyToRun=true -r linux-x64 --self-contained false
COPY --from=web /web/dist/aries-bookings-web/browser /app/wwwroot

# 3. Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra
WORKDIR /app
COPY --from=api /app ./
ENV ASPNETCORE_HTTP_PORTS=10000 \
    DOTNET_gcServer=0 \
    TZ=Etc/UTC
EXPOSE 10000
ENTRYPOINT ["dotnet", "Aries.Bookings.Api.dll"]
```

C3. Why each line, for the interview: ReadyToRun cuts JIT at start on a 0.1 CPU box; workstation GC
(`DOTNET_gcServer=0`) keeps the heap small on one core; port 10000 is Render's default `PORT`, so nothing needs
setting there; the container clock is UTC and the rules convert to Europe/London in code (tzdata from `-extra`).
No `ARG` for any secret. The image runs as the chiseled image's non-root user.

C4. `.dockerignore` excludes `**/bin`, `**/obj`, `**/node_modules`, `**/dist`, `tests/`, `docs/`, `.git`, `.claude/`,
`.env`.

C5. Budgets, measured in F2 and written into the README: image size (`docker image ls`) under 300 MB; memory after
start plus 50 requests under 350 MB on Render's metrics (headroom under 512 MB); Render cold start (first request
after 20 min idle to first byte) recorded as measured, whatever it is.

### render.yaml (in full)

C6.

```yaml
services:
  - type: web
    name: aries-bookings
    runtime: docker
    plan: free
    region: frankfurt
    branch: live
    autoDeployTrigger: checksPass
    dockerfilePath: ./Dockerfile
    dockerContext: .
    healthCheckPath: /health
    envVars:
      - key: ASPNETCORE_ENVIRONMENT
        value: Production
      - key: ConnectionStrings__Bookings
        sync: false
      - key: ConnectionStrings__Migrations
        sync: false
      - key: OpenAI__ApiKey
        sync: false
      - key: Seed__DemoPassword
        sync: false
      - key: Auth__SigningKey
        generateValue: true
```

No `preDeployCommand` (paid only), no `numInstances` (free is one instance), no database block (Neon is outside
Render). `branch: live`: Render deploys only what David releases (branching C8), never every merge. A change to this
file reaches Render when it is released to `live`, and Render then syncs the Blueprint; a new `sync: false` key
added later must also be typed into the dashboard (Research, Render).

### CI (`.github/workflows/ci.yml`)

C7. Triggers: `push` to `main`, and `workflow_dispatch`. Nothing else: feature branches are merged locally and never
pushed, so they cost no minutes, and the local gates cover them. `live` gets no run of its own: a release pushes a
`main` commit CI has already checked, and Render reads that commit's checks (proved in C20 #9). **Fallback** if #9
fails: `on.push.branches: [main, live]`, about 8 more minutes per release, about 40 for all five. `concurrency: { group: ci-${{ github.ref }}, cancel-in-progress: true }`. `runs-on:
ubuntu-latest`. No secrets.

C8. Two jobs, run in parallel; Render waits for both:

| Job | Steps |
|---|---|
| `api` | checkout · the secrets scan `sh .githooks/pre-commit --all` (any hit fails the job; harness C12) · `actions/setup-dotnet` with `global-json-file: global.json` · `dotnet restore` · `dotnet build -c Release --no-restore -warnaserror` · `dotnet tool restore` then `dotnet ef migrations has-pending-model-changes --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api` · `dotnet test -c Release --no-build` (all four test projects; Testcontainers pulls `postgres:17`) · the rule-coverage check (testing owns its command) |
| `web` | checkout · `actions/setup-node` with `node-version-file: .nvmrc`, `cache: npm` · `npm ci` · `npm run lint` · `npm test -- --watch=false` · `npm run build` (all with `working-directory: src/Aries.Bookings.Web`) |
| `e2e` | its own job in the Playwright container with a `postgres:17` service, on pushes to `main` only; e2e C4 owns its steps and command |

C9. Minutes budget: a push costs about 8 billed minutes (each job rounded up). The ~2,000-minute allowance covers
about 250 pushes to `main`; at B7's per-feature commit rate that is enough. If the Actions usage page shows 75% used,
David is told and pushes are batched.

### Migrations and start-up

C10. `Program.cs` order: build the app → create a scope → a `BookingsDbContext` built with
`ConnectionStrings:Migrations` (direct) → `await db.Database.MigrateAsync()` (this also runs the idempotent seed) →
dispose → `app.Run()`. App traffic uses `ConnectionStrings:Bookings` (pooled). The app does not listen until
migrations finish, so `/health` can't pass on a half-migrated database.

C11. If a migration fails: the exception is logged, the process exits non-zero, `/health` never answers, Render
cancels the deploy within 15 min and the previous deploy keeps serving (Research, Render; proven in F2, C20).
Postgres DDL is transactional and EF applies each migration in its own transaction, so the database stays at the
last good migration (stated from general knowledge, not a fetched page; F2's failed-deploy proof checks
`__EFMigrationsHistory`).

C12. Because the old code keeps running on the new schema when a later step fails, every migration is **additive**
(new tables, new nullable columns, new constraints that today's data passes). A drop or rename is two deploys: stop
using it, then drop it. The reviewer checks this on any feature that adds a migration.

### Health

C13. `GET /health` returns `200` with `{"status":"ok"}`. It touches no database, no OpenAI, no auth. It exists to
prove the process is up and to keep the instance warm without spending Neon CU-hours.

### Secrets

C14. Where each lives. Nothing secret is in git, in `render.yaml`, in the image, or in CI.

| Secret | Production | Local | CI |
|---|---|---|---|
| `ConnectionStrings__Bookings` (Neon pooled, `-pooler` host) | Render env, `sync: false` | `docker-compose.yml` points at the local Postgres (not secret) | none (Testcontainers) |
| `ConnectionStrings__Migrations` (Neon direct, no `-pooler`) | Render env, `sync: false` | same local string | none |
| `OpenAI__ApiKey` | Render env, `sync: false` | `dotnet user-secrets set OpenAI:ApiKey <key> --project src/Aries.Bookings.Api`, optional; under `docker compose`, the shell variable `OpenAI__ApiKey`, empty by default | none; assistant tests use a fake (assistant spec) |
| `Seed__DemoPassword` | Render env, `sync: false` | `appsettings.Development.json` dev-only value | test host sets its own |
| `Auth__SigningKey` | Render `generateValue` | `appsettings.Development.json` dev-only value | test host sets its own |

C14a. The OpenAI key is never sent to the browser and never logged: logging redacts any `OpenAI:ApiKey` value and
any `Authorization` header. The assistant's per-user rate limit and daily caps (`Assistant__DailyCapPerUser`,
`Assistant__DailyCapGlobal`, architecture C10; assistant C9) put a ceiling on Aries' spend. Two scans catch a leaked secret: the
pre-commit hook on each commit and the CI step (C8) on every push. The API project's `UserSecretsId` is added to its
csproj by the orchestrator in F2 (csproj files are protected).

C15. Both Neon strings use Npgsql form with `SSL Mode=VerifyFull;Channel Binding=Require`. The pooled string adds
`Maximum Pool Size=10;Connection Idle Lifetime=60` so idle connections close a minute after use and Neon can scale
to zero.

### Keep-warm

C16. One UptimeRobot Free HTTP monitor on `https://<service>.onrender.com/health`, 5-minute interval, alert email
to David. It keeps Render awake (15 min idle limit) and never wakes Neon. It runs from F2 to the end of the review;
pausing it afterwards saves instance hours.

### Neon

C17. One project `aries-bookings`, region `aws-eu-central-1` (Frankfurt, beside Render's Frankfurt), Postgres 17,
default branch `main`, database `neondb` (Neon's default; David, 2026-11-19), the default owner role. No dev branch on Neon: local and CI use their own
Postgres. One manual snapshot before F9 (the free plan's one).

### Local run

C18. `docker compose up --build` is the one command. It starts `db` (`postgres:17`, volume `pgdata`, port
5432, user/password `aries`/`aries`) and `app` (built from the `Dockerfile`, port `8080:10000`, both connection
strings pointing at `db`, `OpenAI__ApiKey: ${OpenAI__ApiKey:-}` so the key comes from the shell or is empty). The app migrates and seeds on start, then
serves on `http://localhost:8080`. For day-to-day work: `docker compose up db`, `dotnet run --project
src/Aries.Bookings.Api`, and `npm start` in the web folder (proxy to the API; web-architecture owns the proxy file).

### Rollback

C19. Code: Render dashboard → the service → Rollback to one of the two previous deploys. This turns auto-deploy
off; after the fix lands on `main` and is released to `live`, David turns it back on (Settings → Auto-Deploy → After CI Checks Pass). Data:
migrations are forward-only (C12), so a rollback never needs a down-migration; a bad migration is fixed forward
with a new one. Last resort for lost data: Neon's 6-hour restore window, or the manual snapshot.

### What F2 must prove (each is a row in F2's QA table)

C20.
| # | Proof | How |
|---|---|---|
| 1 | `btree_gist` works on Neon | `/health` up after the first migration; `SELECT extname FROM pg_extension` in Neon's SQL editor shows it |
| 2 | Migrations ran at start | Render log shows EF applying migrations; `__EFMigrationsHistory` has the rows; seeded resources list in the UI |
| 3 | RAM fits | Render metrics after 50 requests under C5's budget |
| 4 | Cold start measured | pause the pinger, wait 20 min, time `curl -w '%{time_starttransfer}'` on `/health` and on the sign-in page; record both |
| 5 | A red check blocks a deploy | push a commit with one failing test; Render shows no deploy for it; revert |
| 6 | A failed start keeps the old deploy | set `ConnectionStrings__Migrations` to a wrong password in the dashboard (saving triggers a deploy); the deploy fails, the live URL still answers; restore the value |
| 7 | Neon sleeps while Render is warm | with the pinger on and no users for 10 min, the Neon console shows the compute idle |
| 8 | Image size | `docker image ls` locally, under C5's budget |
| 9 | `checksPass` accepts a `live` commit whose checks ran on `main` | the first release (`git push origin main:live`) of a commit whose CI ran green on `main`: Render deploys it with no CI run on `live`. If Render shows no deploy ("zero checks"), apply C7's fallback, release again and say so in the QA row |
| 10 | No secret in the repo or the bundle | the CI secrets scan passes; `grep -r "sk-" dist/` on the built web app finds nothing |

### One-time setup (David, about 20 minutes, done at the start of F2)

C21.
1. Neon: sign in → New project `aries-bookings`, Postgres 17, AWS Frankfurt → Connect → copy the pooled string and,
   with "Connection pooling" off, the direct string. Convert both to Npgsql form (C15).
2. Render: check the workspace has no other free service awake all month (750 h is shared) → New → Blueprint →
   connect GitHub `dpmorgandev/aries-bookings-app` → branch `live` (made first by `git push origin main:live`,
   branching C11) → paste the two connection strings, the OpenAI key and the demo password at the prompt → Deploy
   Blueprint.
3. UptimeRobot: create the free account → New monitor → HTTP(s) → `/health` URL → 5 min.
4. Tell Claude the `onrender.com` URL; it goes into the README.

### Handover

C22. HAND-1: the README has these sections, in order: What it is · Live app and demo sign-in (with the API
reference at `/docs` and the OpenAPI document at `/openapi/v1.json`, api-contract C7) · Run it locally (C18)
· How it's built (layers, rules, tests) · Features beyond the brief, each with its benefit (HAND-4) · How AI was used
· How the time was spent (B7's per-feature times) · Deployment (this spec in short, C5's measured numbers, the
cold-start note) · Next steps (Terraform for Render and Neon, real company sign-in, a least-privilege runtime
database role, OUT-1..5). No path or name from David's other projects appears anywhere in the repo.

C23. HAND-2: the live link and two logins sit in the README's second section: an Admin (Priya Shah) and a Member
(Sam Okafor), with their seeded emails (data-model C10) and the shared demo password; the "sign in as" picker on
the login page signs in with one click. The password is the value of `Seed__DemoPassword` on Render: hashed in the
database, never in source or seed code. The README also says the OpenAI key is not included: the assistant needs
`OpenAI:ApiKey` set (user-secrets locally), and without it the panel says so (AGENT-6).

C24. HAND-3: a walkthrough video of about 5 minutes, linked from the README: a **live screen recording of the real
app** on the live URL. Claude writes the script (`docs/handover/video-script.md`); ElevenLabs voices it through
David's subscription. Generating the audio spends credits, so Claude shows David the script and the estimate and
generates only after his yes (Q19). Outline: 1. the problem and the product
decisions (30 s) · 2. a member books a room through search (RES-3) · 3. a double booking refused, with alternatives
(BOOK-1, BOOK-9) · 4. constraints shown before submit and a 422 with every violation (CON-10, BOOK-3) · 5. admin
utilisation and the right-size nudge (UTIL-1, UTIL-4) · 6. the assistant books by text and confirms first (AGENT-1,
AGENT-3), then an admin asks who cancelled what (AUDIT-3) · 7. the repo: layers, a rule test, CI and the deploy (30 s).

C24a. HAND-5 (COULD, cut first): a 30–45 s motion-graphic intro, made **outside this repo** with David's own
tooling, only if the 23 Nov buffer survives. Nothing of that tooling, its files or its name enters the repo; only
the finished video carries the intro. If cut, the video starts at outline item 1.

C25. HAND-4: the README's benefit lines are taken from requirements' *Benefit* notes; the time section is honest
about the 1–3 hour brief against the days spent. David invites `nicholas-greenwood`, `mohammad-chaudry` and
`thaiaries` as collaborators when F9 is signed off. Claude never sends the invites.

## Open questions

Decided by David, 2026-11-17 (Q17): Render and Neon both in Frankfurt.
Decided by David, 2026-11-17 (Q18): the UptimeRobot monitor stays on until the reviewers reply, then is paused.
Decided by David, 2026-11-17 (Q19): ElevenLabs voices a script Claude writes (C24); spend-gated, David's yes before
generating.
