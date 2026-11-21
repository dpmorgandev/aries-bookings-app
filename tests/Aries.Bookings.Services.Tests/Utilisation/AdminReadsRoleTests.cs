using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Bookings;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Constraints;
using Aries.Bookings.Services.Tests.Support;

namespace Aries.Bookings.Services.Tests.Utilisation;

/// <summary>
/// Assistant C2.2 (AGENT-2): the admin reads the assistant's admin tools call (utilisation, insights, the user list)
/// refuse a Member in the use case itself, with <c>USER-2</c> and <c>Forbidden</c>, and read nothing. The REST routes
/// refuse a Member at <c>[Authorize(Roles = "Admin")]</c>; the assistant calls the use case directly, so a hijacked
/// model that calls an admin tool for a Member must meet the same refusal here.
/// </summary>
public sealed class AdminReadsRoleTests
{
    private static readonly Actor MemberByAssistant =
        new(BookingPeople.MemberId, Role.Member, Channel.Assistant, new Guid("0193b2c0-0000-7000-8000-000000000891"));

    private static readonly UtilisationQuery LastWeek = new(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 22), "Room", null);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ServiceHarness World()
    {
        var harness = ServiceHarness.ForBookings(BookingWorld.All());
        harness.Constraints.ForType("Room", ConstraintWorld.RoomDefaults());
        return harness;
    }

    private static UtilisationService Utilisation(ServiceHarness harness) => new(harness.Resources, harness.Constraints, harness.Bookings);

    private static void AssertForbiddenUser2<T>(Result<T> result)
    {
        Assert.False(result.IsSuccess, "A Member must be refused an admin read.");
        var violation = Assert.Single(result.Violations);
        Assert.Equal("USER-2", violation.RuleId);
        Assert.Equal(ViolationKind.Forbidden, violation.Kind);
        Assert.False(string.IsNullOrWhiteSpace(violation.Message));
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "USER-2")]
    [Trait("Rule", "AGENT-5")]
    public async Task A_member_asking_for_utilisation_is_Forbidden_USER_2_and_no_booking_row_is_read()
    {
        var harness = World();

        var result = await Utilisation(harness).GetAsync(MemberByAssistant, LastWeek, Ct);

        AssertForbiddenUser2(result);
        Assert.Empty(harness.Bookings.ConfirmedLoads);
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "USER-2")]
    [Trait("Rule", "AGENT-5")]
    public async Task A_member_asking_for_utilisation_insights_is_Forbidden_USER_2_and_no_booking_row_is_read()
    {
        var harness = World();

        var result = await Utilisation(harness).GetInsightsAsync(MemberByAssistant, LastWeek, Ct);

        AssertForbiddenUser2(result);
        Assert.Empty(harness.Bookings.ConfirmedLoads);
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "USER-2")]
    public async Task A_member_listing_users_is_Forbidden_USER_2_and_the_store_is_not_asked()
    {
        var harness = World();

        var result = await harness.UserService().ListAsync(MemberByAssistant, new UserQuery("Iris", null, null, 1, 10), Ct);

        AssertForbiddenUser2(result);
        Assert.Null(harness.Users.LastQuery);
    }
}
