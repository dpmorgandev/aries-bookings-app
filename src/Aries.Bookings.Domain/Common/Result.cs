namespace Aries.Bookings.Domain.Common;

public sealed class Result<T>
{
    private readonly T? value;

    private Result(T? value, IReadOnlyList<RuleViolation> violations)
    {
        this.value = value;
        Violations = violations;
    }

    public bool IsSuccess => Violations.Count == 0;

    public T Value => IsSuccess
        ? value!
        : throw new InvalidOperationException("A failed result has no value; read Violations instead.");

    public IReadOnlyList<RuleViolation> Violations { get; }

    public static Result<T> Success(T value) => new(value, []);

    public static Result<T> Failure(params RuleViolation[] violations)
    {
        if (violations.Length == 0)
        {
            throw new ArgumentException("A failure needs at least one violation.", nameof(violations));
        }

        return new Result<T>(default, [.. violations.OrderBy(violation => RuleIds.PositionOf(violation.RuleId))]);
    }
}
