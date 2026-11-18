namespace Aries.Bookings.Services;

public enum ConflictReason
{
    Overlap,
    DuplicateEmail,
    DuplicateName,
    Concurrency,
}
