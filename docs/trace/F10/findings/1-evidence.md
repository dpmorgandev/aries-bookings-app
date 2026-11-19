# F10 finding 1 · evidence

source: orchestrator (read while gating green at 7da68b6; no gate covers it)

Acceptance line: "Given ci.yml on main, When pushed, Then every job in the CI run on main ends green."

1. `.github/workflows/ci.yml`, job `e2e` (HEAD 7da68b6): its steps are checkout · setup-dotnet · `npm ci` with
   `working-directory: tests/Aries.Bookings.Web.UiCheck` · `npm run e2e` in the same folder · upload on failure.
   No step installs packages in `src/Aries.Bookings.Web`.
2. `tests/Aries.Bookings.Web.UiCheck/scripts/e2e.mjs:97-98`: unless `E2E_SKIP_BUILD=1`, `main()` first runs
   `must('npm', ['run', 'build'], { cwd: web })`, the Angular build in `src/Aries.Bookings.Web`.
3. `src/Aries.Bookings.Web/package.json` `build` runs `ng build`. Without `node_modules` there, `ng` is not found.
   The same failure was seen locally at 02:05:41Z in this worktree before `npm ci` was run in the web folder
   (`docs/trace/F10/gates.log`, g1 `npm run lint` exit 1: "'ng' is not recognized as an internal or external command").
4. `CiWorkflowTests` (16/16 on 7da68b6) checks the e2e job's steps (`E2e_job_sets_up_dotnet_then_runs_npm_ci_and_npm_run_e2e_in_UiCheck`)
   but not that the web app's packages are installed before `npm run e2e`.

Expected on the first push to main after merge: job `e2e` fails at `npm run build` inside e2e.mjs; the acceptance
line fails.
