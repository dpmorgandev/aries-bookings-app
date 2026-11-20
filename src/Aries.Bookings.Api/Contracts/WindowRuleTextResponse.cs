namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// The CON-4 item of <c>GET /api/resource-types/{type}/rules?start=&amp;end=</c> (api-contract C8.5): whether the asked slot is
/// <paramref name="Outside"/> the type's window, and its London <paramref name="Opens"/> and <paramref name="Closes"/>
/// (<c>HH:mm</c>) on the start's day, both null when that day is closed.
/// </summary>
public sealed record WindowRuleTextResponse(string RuleId, string Text, bool Outside, string? Opens, string? Closes)
    : RuleTextResponse(RuleId, Text);
