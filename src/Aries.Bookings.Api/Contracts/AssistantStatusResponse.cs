namespace Aries.Bookings.Api.Contracts;

/// <summary><c>GET /api/assistant/status</c> (assistant C6, C8): only whether the assistant is on, its model and why not; never the key.</summary>
public sealed record AssistantStatusResponse(bool Enabled, string Model, string? Reason);
