using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Services;

public sealed record Actor(Guid UserId, Role Role, Channel Channel, Guid? AssistantMessageId);
