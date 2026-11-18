namespace Aries.Bookings.Domain.Common;

public enum ViolationKind
{
    NotFound,
    Forbidden,
    Conflict,
    BusinessRule,
}
