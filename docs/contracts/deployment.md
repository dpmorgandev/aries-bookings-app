<!-- Copied verbatim from docs/specs/deployment.spec.md (status: decided) by scripts/extract-contracts.mjs. Do not edit. -->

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
