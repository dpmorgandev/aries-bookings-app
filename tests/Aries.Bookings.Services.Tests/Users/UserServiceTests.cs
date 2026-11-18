using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Fakes;

namespace Aries.Bookings.Services.Tests.Users;

public sealed class UserServiceTests
{
    private static readonly Guid MemberId = new("0193b2c0-0000-7000-8000-000000000121");
    private static readonly Guid OtherMemberId = new("0193b2c0-0000-7000-8000-000000000122");

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Current_user_is_the_actors_own_user()
    {
        var member = new UserBuilder().WithId(MemberId).WithName("Ines Okoro").WithEmail("ines.okoro@example.org").Build();
        var other = new UserBuilder().WithId(OtherMemberId).WithName("Theo Marsh").WithEmail("theo.marsh@example.org").Build();
        var service = new UserService(new FakeUserRepository(member, other));
        var actor = new Actor(MemberId, Role.Member, Channel.Api, null);

        var result = await service.GetCurrentUserAsync(actor, TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(MemberId, result.Value.Id);
        Assert.Equal("Ines Okoro", result.Value.Name);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Current_user_whose_row_is_missing_is_not_found_with_USER_2()
    {
        var other = new UserBuilder().WithId(OtherMemberId).Build();
        var service = new UserService(new FakeUserRepository(other));
        var actor = new Actor(MemberId, Role.Member, Channel.Api, null);

        var result = await service.GetCurrentUserAsync(actor, TestContext.Current.CancellationToken);

        Assert.False(result.IsSuccess);
        var violation = Assert.Single(result.Violations);
        Assert.Equal(ViolationKind.NotFound, violation.Kind);
        Assert.Equal("USER-2", violation.RuleId);
    }
}
