namespace Aries.Bookings.Api.Contracts;

/// <summary>One field of an entry's <c>changes</c> (api-contract C8.8): on a create, <c>Before</c> is null.</summary>
public sealed record ActivityChangeResponse(string Field, string? Before, string? After);

/// <summary>
/// AUDIT-2's <c>ActivityEntry</c> (api-contract C8.8): <c>Actor</c> is null for the System, <c>OnBehalfOf</c> for an entry
/// not made for someone else, <c>AssistantPrompt</c> for one not made through the assistant.
/// </summary>
public sealed record ActivityEntryResponse(
    long Id,
    DateTimeOffset At,
    PersonResponse? Actor,
    PersonResponse? OnBehalfOf,
    string Action,
    string EntityType,
    Guid EntityId,
    string? EntityLabel,
    IReadOnlyList<ActivityChangeResponse> Changes,
    string? Reason,
    string Channel,
    string? AssistantPrompt);
