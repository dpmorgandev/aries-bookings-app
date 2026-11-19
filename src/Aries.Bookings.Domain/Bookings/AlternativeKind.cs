namespace Aries.Bookings.Domain.Bookings;

/// <summary>BOOK-9 (api-contract C2.5): another time on the same resource, or another resource at the same time.</summary>
public enum AlternativeKind
{
    SameResourceOtherTime,
    OtherResourceSameTime,
}
