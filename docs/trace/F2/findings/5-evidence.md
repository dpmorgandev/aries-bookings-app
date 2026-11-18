# Evidence 5 · F2 · after merge · harness

Collected by the orchestrator after F2's merge (main 9a6e88b). Three distinct failures in harness files; none is
in the app.

## A. /qa step 3 starts the app where it cannot serve the SPA

`.claude/skills/qa/SKILL.md` step 3 says: run `dotnet artifacts/qa-app/Aries.Bookings.Api.dll` (from the repo root)
after copying the web build into `artifacts/qa-app/wwwroot/`. Run that way on 2026-11-18 (QA of F2, HEAD efeae11):

```text
$ curl -s -o /dev/null -w '%{http_code} %{content_type}' http://localhost:5080<path>
/            401 application/problem+json
/index.html  404 application/problem+json
/login       404 application/problem+json
```

ASP.NET takes the current directory as content root, so `wwwroot` resolves to the repo root's (absent) folder. The
Dockerfile runs `dotnet Aries.Bookings.Api.dll` with `WORKDIR /app`, beside `wwwroot`. Restarted from inside
`artifacts/qa-app`: `/`, `/index.html`, `/login`, `/book` → 200 text/html. Recorded in docs/qa/F2.md, "Note on the QA
run". QA passed only because the orchestrator deviated from the skill's command.

## B. The trace tool no longer builds once the app has central package management

F2 added `Directory.Packages.props` at the repo root (commit 16741fb, David-approved packages).
`tools/trace/trace.cs` pins `#:package YamlDotNet@18.1.0`. On 2026-11-18 at sign-off:

```text
$ dotnet run tools/trace/trace.cs -- plan-check
tools\trace\trace.cs.csproj : error NU1008: The following PackageReference items cannot define a value for Version:
YamlDotNet. Projects using Central Package Management must define a Version value on a PackageVersion item.
The build failed. Fix the build errors and run again.
$ ManagePackageVersionsCentrally=false dotnet run tools/trace/trace.cs -- plan-check   → same NU1008
$ dotnet run --property:ManagePackageVersionsCentrally=false tools/trace/trace.cs -- plan-check
plan-check: OK (12 nodes, 60 rules)
```

Every command in CLAUDE.md, the /feature sign-off step (`-- matrix`, `-- time`), step 0 (`-- plan-check`) and the
commit-msg hook's CI note name the plain form, which now fails on main.

## C. The stop hook's G1 scope check blames the wrong agent (two occurrences)

1. During F2's work a designer stopped and the stop hook blocked it for files outside its scope; the files were F2's
   API-side work written by another agent in the same tree, not the designer's. The designer refused to delete them,
   correctly.
2. During F2 green the api-builder stopped and the stop hook blocked it for files the orchestrator had
   written (trace and scratch work in the tree); the builder refused to delete them, correctly.

Both times the hook judged every modified path in `git status` against the stopping agent's scope, not only paths
that agent wrote. No data was lost; dispatches were made sequential to avoid it.
