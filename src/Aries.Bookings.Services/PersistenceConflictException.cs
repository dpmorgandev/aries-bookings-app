namespace Aries.Bookings.Services;

public sealed class PersistenceConflictException : Exception
{
    public PersistenceConflictException(ConflictReason reason, Exception? innerException = null)
    {
        throw new NotImplementedException();
    }

    public ConflictReason Reason => throw new NotImplementedException();
}
