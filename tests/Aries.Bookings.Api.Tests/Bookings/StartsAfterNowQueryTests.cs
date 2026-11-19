using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// Finding F4/10, F4-10.4 (RES-2, api-contract C2.6, C8.6): <c>startsAfterNow</c> on <c>GET /api/bookings</c> takes
/// <c>true</c> or <c>false</c>; <c>false</c> means no bound, and any other value is a 400 shape error keyed by the
/// wire name <c>startsAfterNow</c> (F3/13). The seeded app as e2e C1 runs it, read only, Priya Shah (Admin) signed in.
/// </summary>
public sealed class StartsAfterNowQueryTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    /// <summary>The seeded Board Room (seed.json), with bookings both before and after the seed clock.</summary>
    private const string BoardRoom = "00000000-0000-4000-8000-200000000001";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Rule", "RES-2")]
    [Trait("Finding", "F4/10")]
    public async Task StartsAfterNow_yes_is_400_naming_startsAfterNow_and_false_lists_what_the_query_without_it_lists()
    {
        var priya = await factory.SignedInAsAsync("Priya Shah");

        var refused = await priya.GetAsync($"/api/bookings?resourceId={BoardRoom}&startsAfterNow=yes", Ct);
        var unbounded = await priya.GetAsync($"/api/bookings?resourceId={BoardRoom}&startsAfterNow=false&pageSize=100", Ct);

        var errors = await Problem.AssertValidationAsync(refused, Ct);
        Problem.AssertKeys(errors, "startsAfterNow");
        Assert.Equal(HttpStatusCode.OK, unbounded.StatusCode);
        var withFalse = await DesignSeedApiFactory.AllPagesAsync(priya, $"/api/bookings?resourceId={BoardRoom}&startsAfterNow=false", Ct);
        var without = await DesignSeedApiFactory.AllPagesAsync(priya, $"/api/bookings?resourceId={BoardRoom}", Ct);
        Assert.NotEmpty(without);
        Assert.Equal(
            Json.Property(await Json.ReadAsync(unbounded, Ct), "totalCount").GetInt32(),
            without.Count);
        Assert.Equal(BookingReadBack.Ids(without).Order(), BookingReadBack.Ids(withFalse).Order());
    }
}
