namespace Aries.Bookings.Api.Contracts;

/// <summary>Go to <c>Route</c> with these query parameters (<c>/search</c>, <c>/activity</c>, <c>/utilisation</c>).</summary>
public sealed record NavigateActionResponse(string Route, IReadOnlyDictionary<string, object?> Query) : UiActionResponse;
