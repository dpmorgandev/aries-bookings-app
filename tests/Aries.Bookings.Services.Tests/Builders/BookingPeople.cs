using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services.Tests.Builders;

/// <summary>The two Members the booking use cases act for: the booker (<see cref="Member"/>) and someone else.</summary>
public static class BookingPeople
{
    public static readonly Guid MemberId = new("0193b2c0-0000-7000-8000-000000000511");
    public static readonly Guid OtherMemberId = new("0193b2c0-0000-7000-8000-000000000512");

    /// <summary>The booker, calling the API directly (AUDIT-1's channel <c>Api</c>).</summary>
    public static Actor Member { get; } = new(MemberId, Role.Member, Channel.Api, null);

    public static Actor OtherMember { get; } = new(OtherMemberId, Role.Member, Channel.Api, null);

    public static User[] Users() =>
    [
        new UserBuilder().WithId(MemberId).WithName("Rowan Pike").WithEmail("rowan.pike@example.org").Build(),
        new UserBuilder().WithId(OtherMemberId).WithName("Iris Moss").WithEmail("iris.moss@example.org").Build(),
    ];
}
