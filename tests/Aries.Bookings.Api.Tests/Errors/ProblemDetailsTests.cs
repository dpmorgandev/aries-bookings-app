using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Errors;

/// <summary>
/// API-2 through the real pipeline (api-contract C2, C3.4; architecture C5): ToProblem and ProblemCatalog map each
/// <c>ViolationKind</c> to its status, the 422 lists every violation, the auth handler writes 401/403 as problems,
/// and unexpected errors are generic. Driven by <see cref="ProbeController"/>, as F2 has no route of its own that
/// returns these.
/// </summary>
public sealed class ProblemDetailsTests(ProbeApiFactory factory) : IClassFixture<ProbeApiFactory>
{
    private Task<HttpResponseMessage> GetAnonymousAsync(string path) =>
        factory.CreateClient().GetAsync(path, TestContext.Current.CancellationToken);

    [Fact]
    [Trait("Rule", "USER-2")]
    [Trait("Rule", "API-2")]
    public async Task Member_on_an_admin_route_is_403_naming_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SignInAs(Role.Member);

        var response = await member.Client.GetAsync("/api/test-probe/admin-only", ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Admin_on_an_admin_route_is_200()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SignInAs(Role.Admin);

        var response = await admin.Client.GetAsync("/api/test-probe/admin-only", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Admin_route_without_a_token_is_401_naming_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/admin-only");

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", ct, type: "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "API-2")]
    public async Task NotFound_violation_is_404_with_its_rule_and_message()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/violations/not-found");

        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-2", ct);
        Assert.Equal("No user 0193b2c0 exists. Check the id and try again.", Json.String(body, "detail"));
    }

    [Fact]
    [Trait("Rule", "API-2")]
    public async Task Forbidden_violation_is_403_with_its_rule()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/violations/forbidden");

        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Assert.Equal("Members can't do this. Ask an Admin.", Json.String(body, "detail"));
    }

    [Fact]
    [Trait("Rule", "API-2")]
    public async Task Conflict_violation_is_409_with_its_extensions_on_the_body_and_no_violations_list()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/violations/conflict");

        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", ct);
        Assert.Equal("Larch is booked 10:00-11:00 on Tue 24 Nov. Pick another time or another room.", Json.String(body, "detail"));
        var conflict = Json.Property(body, "conflict");
        Assert.Equal("2026-11-24T10:00:00Z", Json.String(conflict, "start"));
        Assert.Equal("2026-11-24T11:00:00Z", Json.String(conflict, "end"));
        Assert.False(Json.Has(body, "violations"), "Only a 422 carries violations[] (architecture C5.3).");
    }

    [Fact]
    [Trait("Rule", "API-2")]
    public async Task One_business_rule_violation_is_422_with_its_message_and_a_one_entry_violations_list()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/violations/one-business-rule");

        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", ct);
        Assert.Equal("5 h asked; Larch allows at most 4 h. Shorten the booking.", Json.String(body, "detail"));
        var violation = Assert.Single(Json.Array(body, "violations"));
        Assert.Equal("CON-1", Json.String(violation, "ruleId"));
        Assert.Equal("5 h asked; Larch allows at most 4 h. Shorten the booking.", Json.String(violation, "detail"));
    }

    [Fact]
    [Trait("Rule", "API-2")]
    public async Task Two_business_rule_violations_are_one_422_listing_both_in_rule_order()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/violations/two-business-rules");

        var body = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-1", ct);
        Assert.Equal("2 rules failed.", Json.String(body, "detail"));
        var violations = Json.Array(body, "violations");
        Assert.Equal(["CON-1", "CON-4"], violations.Select(violation => Json.String(violation, "ruleId")));
        Assert.Equal("Larch opens Mon-Fri 08:00-19:00; 18:00-23:00 ends outside it.", Json.String(violations[1], "detail"));
    }

    [Fact]
    [Trait("Rule", "API-2")]
    public async Task Concurrency_conflict_is_409_problems_concurrency_without_a_ruleId()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/exceptions/concurrency");

        var body = await Problem.AssertAsync(response, HttpStatusCode.Conflict, ct);
        Assert.Equal("/problems/concurrency", Json.String(body, "type"));
        Assert.False(Json.Has(body, "ruleId"), "A stale-xmin conflict names no rule (architecture C5.4).");
    }

    [Fact]
    [Trait("Rule", "API-2")]
    public async Task Unexpected_exception_is_500_with_a_generic_body_that_hides_the_exception()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/exceptions/unexpected");

        var body = await Problem.AssertAsync(response, HttpStatusCode.InternalServerError, ct);
        var text = body.GetRawText();
        Assert.DoesNotContain(ProbeController.ExceptionText, text, StringComparison.Ordinal);
        Assert.DoesNotContain(ProbeController.SecretInException, text, StringComparison.Ordinal);
        Assert.DoesNotContain(nameof(InvalidOperationException), text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unexpected_exception_is_logged_with_secrets_redacted()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAnonymousAsync("/api/test-probe/exceptions/unexpected");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var lines = factory.Logs.Lines;
        Assert.Contains(lines, line => line.Contains(ProbeController.ExceptionText, StringComparison.Ordinal)
            && line.Contains("[redacted]", StringComparison.Ordinal));
        Assert.DoesNotContain(lines, line => line.Contains(ProbeController.SecretInException, StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Rule", "API-2")]
    [Trait("Rule", "API-3")]
    public async Task Unknown_api_path_is_a_404_problem_not_the_web_app()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SignInAs(Role.Member);

        var response = await member.Client.GetAsync("/api/no-such-collection", ct);

        var body = await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
        Assert.Equal(JsonValueKind.Object, body.ValueKind);
    }
}
