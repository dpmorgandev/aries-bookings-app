using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Errors;

/// <summary>
/// Bug 3, item 5 (API-3, API-4; api-contract C2.6, C2.7, C9): a list query out of range is a 400 shape error naming
/// the parameter, never a 500. <c>page</c> starts at 1, but a huge one made the repositories' <c>(page - 1) *
/// pageSize</c> offset overflow into a negative <c>OFFSET</c>; <c>to=9999-12-31</c> on the bookings list asked for the
/// day after the calendar's last. Each answers <c>ValidationProblemDetails</c> with <c>errors{}</c> keyed by the wire
/// name and no <c>ruleId</c>.
/// </summary>
public sealed class OutOfRangeQueryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary><c>int.MaxValue</c> with the largest page size: (2147483647 − 1) × 100 wraps to −200 in 32 bits.</summary>
    private const string HugePage = "?page=2147483647&pageSize=100";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task AssertNamesOnlyAsync(HttpResponseMessage response, string key)
    {
        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, key);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "API-4")]
    public async Task A_huge_page_on_the_users_list_is_400_naming_page_not_500()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync("/api/users" + HugePage, Ct);

        await AssertNamesOnlyAsync(response, "page");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "API-4")]
    public async Task A_huge_page_on_the_resources_list_is_400_naming_page_not_500()
    {
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/resources" + HugePage, Ct);

        await AssertNamesOnlyAsync(response, "page");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "API-4")]
    public async Task A_huge_page_on_the_bookings_list_is_400_naming_page_not_500()
    {
        await factory.AssertTableExistsAsync("bookings", Ct);
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/bookings" + HugePage, Ct);

        await AssertNamesOnlyAsync(response, "page");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "API-4")]
    public async Task A_huge_page_on_the_activity_list_is_400_naming_page_not_500()
    {
        await factory.AssertTableExistsAsync("audit_entries", Ct);
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/activity-entries" + HugePage, Ct);

        await AssertNamesOnlyAsync(response, "page");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    [Trait("Rule", "API-4")]
    public async Task To_the_calendars_last_day_on_the_bookings_list_is_400_naming_to_not_500()
    {
        await factory.AssertTableExistsAsync("bookings", Ct);
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/bookings?to=9999-12-31", Ct);

        await AssertNamesOnlyAsync(response, "to");
    }
}
