using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// Bug 3, item 9 (UX-1, API-3; api-contract C1.4, C2.6): <c>from</c> and <c>to</c> on <c>GET /api/bookings</c> are
/// <c>YYYY-MM-DD</c> London dates, exactly, as F6's activity and utilisation dates are. The framework's lenient
/// <c>DateOnly</c> binding read <c>05/11/2026</c> as 11 May; any other spelling is a 400 keyed by the parameter's
/// wire name, with no <c>ruleId</c>.
/// </summary>
public sealed class BookingsQueryDateFormatTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [Trait("Rule", "UX-1")]
    [Trait("Rule", "API-3")]
    [InlineData("from", "05/11/2026")]
    [InlineData("from", "2026-5-11")]
    [InlineData("from", "11 May 2026")]
    [InlineData("to", "05/11/2026")]
    [InlineData("to", "2026-5-11")]
    [InlineData("to", "11 May 2026")]
    public async Task A_date_not_written_YYYY_MM_DD_is_400_naming_it(string name, string date)
    {
        await factory.AssertTableExistsAsync("bookings", Ct);
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync($"/api/bookings?{name}={Uri.EscapeDataString(date)}", Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, name);
    }
}
