namespace Aries.Bookings.Api.Contracts;

/// <summary>The wire form of a local time of day: <c>HH:mm</c>, 24-hour.</summary>
public static class TimeOfDay
{
    public const string Pattern = @"^([01]\d|2[0-3]):[0-5]\d$";

    public const string Format = "HH:mm";
}
