namespace Aries.Bookings.Domain.Common;

public sealed class Result<T>
{
    public bool IsSuccess => throw new NotImplementedException();

    public T Value => throw new NotImplementedException();

    public IReadOnlyList<RuleViolation> Violations => throw new NotImplementedException();

    public static Result<T> Success(T value) => throw new NotImplementedException();

    public static Result<T> Failure(params RuleViolation[] violations) => throw new NotImplementedException();
}
