using Aries.Bookings.Domain.Audit;

namespace Aries.Bookings.Services;

/// <summary>
/// One AUDIT-2 row with what api-contract C8.8's <c>ActivityEntry</c> shows beside the entry: its id (the order), who
/// acted (null for System), on whose behalf, the entity's label, and the assistant prompt behind it (AUDIT-4).
/// </summary>
public sealed record ActivityEntryView(
    long Id,
    AuditEntry Entry,
    UserSummary? Actor,
    UserSummary? OnBehalfOf,
    string? EntityLabel,
    string? AssistantPrompt);
