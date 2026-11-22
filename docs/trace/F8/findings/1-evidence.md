# F8 · finding 1 · evidence

Source: gate g3, HEAD 8a626b2, 2026-11-22T01:08:13Z.

```text
dotnet run --project tests/Aries.Bookings.Api.Tests -- --report-xunit-xml --report-xunit-xml-filename Aries.Bookings.Api.Tests.xml --results-directory artifacts/test-results
total: 724 · failed: 1 · skipped: 1 · succeeded: 722 · exit 2

failed Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests.F5_2_5_A_Room_search_ending_in_year_9999_is_200_with_an_empty_array_in_under_2_s (403ms)
  Assert.Equal() Failure: Values differ
  Expected: 6
  Actual:   7
```

Also seen at green api (db0531e): the class run alone fails the same way twice
(`--filter-class Aries.Bookings.Api.Tests.Constraints.FarFutureEndEndpointTests`, 2 tests, 1 failed); the method
run alone passes (api-builder's note). F5_2_4 in the same class inserts `Test Aspen 70` into the class fixture's
database (`IClassFixture<ApiFactory>`); F5_2_5's warm-up counts `Rooms.Length` rooms (line 86). F8's diff touches
no room, search or availability code (`git diff main...HEAD --stat`). The class passed in F7's g3 (662 succeeded).

Files: `1-evidence/Api.log`, `1-evidence/Aries.Bookings.Api.Tests.xml` (paths as `<repo>`, `<home>`).
