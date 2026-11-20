# bug2 finding 2 · evidence

Source: gate g2 after green, HEAD b9916d1. The run's output was copied before any other command (harness
e2e-g4-evidence) into `docs/trace/bug2/findings/2-evidence/`: `Architecture.log`,
`Aries.Bookings.Architecture.Tests.xml`, `gates-run.txt`.

## The failed gate

```text
2026-11-19T23:17:52Z · g2 · dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml ( succeeded: 36 ) · exit 2 · HEAD b9916d1
STOP at g2 (Architecture.log)
```

From `2-evidence/Architecture.log`:

```text
failed Aries.Bookings.Architecture.Tests.CiWorkflowTests.E2e_job_uploads_the_test_results_and_html_report_on_failure (3ms)
  Assert.Contains() Failure: Item not found in collection
    at ...CiWorkflowTests.E2e_job_uploads_the_test_results_and_html_report_on_failure() in ...CiWorkflowTests.cs:345
  failed: 1
```

## What changed just before

b9916d1 `build(bug2): CI uploads artifacts/e2e-runs on an e2e failure`. The orchestrator made this change on
David's "yes" to the web-tester's REQUEST (prompt 07's reply). In `.github/workflows/ci.yml`, the e2e job's
upload-artifact `path` went from `tests/Aries.Bookings.Web.UiCheck/test-results` and `.../playwright-report` to
`artifacts/e2e-runs`. The runner change before it (9c06c32, bug2-1.1) moved where Playwright writes those folders.
The same gate at 9c06c32, before the ci.yml change, passed Architecture 37/37 (gates.log, 23:16:12).

The orchestrator did not grep the tests for the old paths before applying the request (lesson F4/3: name the earlier
test that pins what a node changes). `tests/Aries.Bookings.Architecture.Tests/CiWorkflowTests.cs` exists on main, so
roles G11 protects it from every agent role.
Copies in 2-evidence/ have the local path prefix replaced with <repo> (pre-commit privacy scan); the raw files are kept uncommitted in artifacts/bug2-evidence/2-raw/.
The machine name and OS user name (xunit's computer= and user=) were also replaced, with <machine> and <user> (finding bug2/3).
