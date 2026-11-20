# bug2 · retry of g4 after finding 5 (environment) · evidence

FAIL-1 routes kind `environment` to one retry of the gate, then a stop for David. This is that retry; it failed, so
the node stops here. Raw run copied first to `artifacts/bug2-evidence/6-raw/` (uncommitted, with traces); committed
copy in `findings/6-evidence/` is text only, redacted, searched for both names (none left).

```text
g4 · npm run e2e -- --ignore-snapshots in tests/Aries.Bookings.Web.UiCheck (node@24; /feature g4) ( 183 passed (3.2m) ) · exit 1 · HEAD 63e0bc7
```

| Test | Status | Start (UTC) | Duration | Worker |
|---|---|---|---|---|
| RES-5 · an admin blocks Board Room … (`journeys/admin-block.spec.ts:26`) | timedOut | 00:42:41.531 | 30069 ms | 4 |
| RES-2 · saving Pool Car 1 unchanged … (`journeys/admin-resource-save.spec.ts:10`) | timedOut | 00:42:41.529 | 30065 ms | 5 |

## What is new against finding 5

1. **The same two tests, on the same workers, again.** Both runs at 00:20 and 00:42 failed exactly RES-5 admin-block
   and RES-2 admin-resource-save, the first two journeys, on new workers 4 and 5, starting together. Runs at
   e58c4e5 (23:29-23:32) and 5adf411 (about 00:00) passed 185/185 with the same code. Something that is random on the
   host would not choose the same pair twice. This weakens finding 5's `environment` reading.
2. **Kestrel warned about the heartbeat** (`findings/6-evidence/api.stdout.log`), about two minutes before the
   failure:

   ```text
   warn: Microsoft.AspNetCore.Server.Kestrel[22]
         As of "11/20/2026 00:40:42 +00:00", the heartbeat has been running for "00:00:03.0682461" which is longer than "00:00:01". This could be caused by thread pool starvation.
   ```

   The previous run's API log had no such line. It doesn't cover the failure window, but it puts thread-pool or
   host-CPU starvation in the API process back on the table.

The trace text for this run can be unpacked from `artifacts/bug2-evidence/6-raw/**/trace.zip` the same way as for 4.
