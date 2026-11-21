namespace Aries.Bookings.Services;

/// <summary>Assistant C9: the messages sent since a moment, by the caller and by everyone (the caller's included).</summary>
public sealed record AssistantUsage(int ByUser, int ByEveryone);
