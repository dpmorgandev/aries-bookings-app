namespace Aries.Bookings.Domain.Constraints;

/// <summary>
/// CON-4's answer for one asked slot against a window: <paramref name="Outside"/> is the domain's own check failing, and
/// <paramref name="Opens"/> and <paramref name="Closes"/> are the window's London hours on the start's day, both null
/// when that day is closed.
/// </summary>
public sealed record WindowVerdict(bool Outside, TimeOnly? Opens, TimeOnly? Closes);
