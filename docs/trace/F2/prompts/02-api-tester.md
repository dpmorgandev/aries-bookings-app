# 02 · api-tester · F2 · red-api · round 2

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD 44b4585, your red work uncommitted on top)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |
| API-2 | MUST | Errors name the rule | RFC 9457 problem details with `ruleId`, `traceId`, `violations[]` (uInsure's `ResultExtensions.ToProblem`, carried over). 400 shape, 404 missing, 409 conflict (BOOK-1, USER-1), 422 rule, 401/403 auth. |
| API-3 | MUST | Strict input | Unknown fields and bad enums are 400, as uInsure. |
| DATA-1 | MUST | All data in a database | Postgres, hosted on Neon's free plan (ruled 2026-11-17). EF Core migrations. Why not SQLite: it *can* enforce BOOK-1 (a trigger, with its one-writer lock), but Postgres's exclusion constraint on resource + time range (`btree_gist`) is the stronger, simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which overlap and utilisation queries need; and SQLite on a free host loses its file on every restart. |

## Acceptance

As in prompt 01 (docs/trace/F2/prompts/01-api-tester.md).

## Task

The red gate failed mechanically (B1). The gate is: every new test fails on the stubs, with no `Pass` in its report.
Run by the orchestrator: `dotnet run --project tests/Aries.Bookings.Architecture.Tests -- --report-xunit-xml
--report-xunit-xml-filename Architecture.xml --results-directory artifacts/red` (exit 2; `dotnet test` crashes on
this SDK with an MTP handshake mismatch, exit 35, so use `dotnet run`). Raw result, 16 tests, 10 pass:

```text
PASS Aries.Bookings.Architecture.Tests.RuleCoverageTests.Every_tested_rule_id_exists_in_requirements
PASS Aries.Bookings.Architecture.Tests.LayerTests.A4_No_src_assembly_references_a_test_package
PASS Aries.Bookings.Architecture.Tests.LayerTests.A2_Services_depends_on_no_EF_Core_AspNetCore_Npgsql_OpenAI_Persistence_or_Api
PASS Aries.Bookings.Architecture.Tests.LayerTests.A8_Domain_entities_have_no_public_setters_and_no_hidden_parameterless_constructor
PASS Aries.Bookings.Architecture.Tests.LayerTests.A6_No_Api_type_depends_on_a_Services_port
PASS Aries.Bookings.Architecture.Tests.LayerTests.A5_No_Api_type_except_Program_depends_on_Persistence_or_EF_Core
PASS Aries.Bookings.Architecture.Tests.LayerTests.A3_Persistence_depends_on_no_AspNetCore_or_Api
PASS Aries.Bookings.Architecture.Tests.LayerTests.A10_Domain_Restore_factories_are_called_only_from_Persistence
PASS Aries.Bookings.Architecture.Tests.LayerTests.A1_Domain_depends_on_no_framework_or_other_Aries_assembly
PASS Aries.Bookings.Architecture.Tests.LayerTests.A12_Every_IService_method_that_is_not_a_read_or_sign_in_takes_Actor_first
failed RuleIdsTests.RuleIds_Order_is_every_requirements_rule_id_in_document_order
failed RuleCoverageTests.No_pending_rule_already_has_a_test
failed RuleCoverageTests.Every_MUST_and_SHOULD_rule_has_a_test_unless_pending_or_exempt
failed LayerTests.A11_IAuditLog_declares_exactly_one_method_Add
failed LayerTests.A9_Persistence_records_and_repositories_are_internal_and_configurations_target_no_Domain_type
failed LayerTests.A7_Controllers_are_sealed_ControllerBase_named_Controller_with_no_Domain_type_in_public_signatures
```

Domain 9/9, Services 16/16 and Api 69/69 fail; nothing to change there.

For each of the 10 passing tests, either make it fail on the stubs for a reason green removes (an assertion green
will satisfy), or, if it can only fail by breaking the architecture it guards, leave it and say so in `notes`, one
line per test, citing the contract line (testing C2, C7, C8) that you rely on. Do not weaken any test to make it
fail. Your requests[] item for the coverage files is with David; do not repeat it.

## Lessons from earlier features

- none (F2 is the first /feature node).

## Reply: one JSON object as your agent file says
