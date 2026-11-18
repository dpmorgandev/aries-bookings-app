namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Testing C2: a Tuesday in GMT, so UTC equals London time. Every boundary is arithmetic from it.</summary>
public static class TestClock
{
    public static readonly DateTimeOffset Now = new(2026, 11, 24, 9, 0, 0, TimeSpan.Zero);
}
