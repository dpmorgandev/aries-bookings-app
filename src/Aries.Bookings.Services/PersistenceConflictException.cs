namespace Aries.Bookings.Services;

/// <summary>A database constraint refused a save (Postgres 23P01 or 23505, or a stale xmin); architecture C5.</summary>
public sealed class PersistenceConflictException : Exception
{
    public PersistenceConflictException(ConflictReason reason, Exception? innerException = null)
        : base($"The save conflicted with existing data: {reason}.", innerException)
    {
        Reason = reason;
    }

    public ConflictReason Reason { get; }
}
