namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// An entry or row the reply used (assistant C6): <c>Ref</c> is <c>A1…</c> or <c>U1…</c>; <c>Id</c> is an activity
/// entry's number or a utilisation row's resource id.
/// </summary>
public sealed record CitationResponse(string Ref, string Kind, object Id, string Label);
