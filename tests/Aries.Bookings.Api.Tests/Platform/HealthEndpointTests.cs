using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// Api-contract C6, deployment C13: <c>/health</c> proves the process is up and touches no database, so it answers
/// with app traffic pointed at a closed port; <c>/health/ready</c> does check the database (architecture C11).
/// </summary>
public sealed class HealthEndpointTests(UnreachableAppDatabaseApiFactory factory) : IClassFixture<UnreachableAppDatabaseApiFactory>
{
    [Fact]
    public async Task Health_answers_200_ok_without_a_token_while_the_app_database_is_unreachable()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/health", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        Assert.Equal("ok", Json.String(body, "status"));
    }

    [Fact]
    public async Task Health_ready_reports_unhealthy_while_the_app_database_is_unreachable()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await factory.CreateClient().GetAsync("/health/ready", ct);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
