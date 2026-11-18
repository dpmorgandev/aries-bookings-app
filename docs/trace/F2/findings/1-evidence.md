# F2 finding 1 · evidence

Step: red-api · gate: "each new test … every one fails (no `Pass` in its report)" (/feature 2a) · HEAD 44b4585
with the api-tester's red work uncommitted on top. Same step failed mechanically twice, so behavioural (FAIL-1).

## Round 1 (prompt docs/trace/F2/prompts/01-api-tester.md)

`dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml …` · exit 2 · 16 tests, 6 fail,
10 pass: A1, A2, A3, A4, A5, A6, A8, A10, A12, RuleCoverageTests.Every_tested_rule_id_exists_in_requirements.
Domain 9/9, Services 16/16, Api 69/69 fail.

## Round 2 (prompt docs/trace/F2/prompts/02-api-tester.md, B1 with the raw output)

Same command · exit 2 · 16 tests, 11 fail, 5 pass:

```text
PASS LayerTests.A1_Domain_depends_on_no_framework_or_other_Aries_assembly
PASS LayerTests.A2_Services_depends_on_no_EF_Core_AspNetCore_Npgsql_OpenAI_Persistence_or_Api
PASS LayerTests.A8_Domain_entities_have_no_public_setters_and_no_hidden_parameterless_constructor
PASS LayerTests.A12_Every_IService_method_that_is_not_a_read_or_sign_in_takes_Actor_first
PASS RuleCoverageTests.Every_tested_rule_id_exists_in_requirements
```

The api-tester's notes on the five (round 2 reply, verbatim in part):
- A1, A2, A8: "The only way to make A1 fail is to give Domain an outward dependency, which breaks the architecture
  it guards" (testing C7).
- A12: "honestly vacuous in F2: every I*Service method is Get*, List* or SignIn* … The only F2 candidate is
  IIdempotencyService, which architecture C16 and C17 place in F2, but docs/plans/build.plan.md puts API-5 on F3."
- Every_tested_rule_id_exists_in_requirements: "testing C8 item 5 calls it a 'typo guard, any priority' … It can
  only fail on a misspelled Rule trait."
- Contract conflict: "architecture C14 says each architecture test carries [Trait(\"Rule\", \"ARCH-n\")], but
  testing C7 says [Trait(\"Arch\", \"A1\")] (not Rule)."

## Contract lines

- docs/contracts/testing.md C2: "A new rule-traited test that **passes at red** is a finding: it proves nothing."
  The five passing tests carry `Trait("Arch", …)` or no trait, not `Rule`.
- /feature 2a gate: every new test fails, with no `Pass` in its report; no exception for guards.

## Also open, not this finding

- REQUEST 1 (tests/rule-coverage.pending.txt and exempt.txt missing) is with David.
- `dotnet test` exits 35 on this SDK (MTP handshake mismatch); gates run the test apps with `dotnet run`; the
  skill's `--report-xunit` flag does not exist in xunit.v3 4.0.3 (`--report-xunit-xml` does).
