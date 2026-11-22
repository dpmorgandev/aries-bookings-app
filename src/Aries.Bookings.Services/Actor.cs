using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

public sealed record Actor(Guid UserId, Role Role, Channel Channel, Guid? AssistantMessageId)
{
    /// <summary>BOOK-7's release job (api-contract C8.6.1): channel <c>System</c>, and no user behind its audit entries.</summary>
    public static Actor System { get; } = new(Guid.Empty, Role.Member, Channel.System, null);

    /// <summary>True only for <see cref="System"/> itself, not any actor that claims the System channel: its audit entries name no user.</summary>
    public bool IsSystem => this == System;
}
