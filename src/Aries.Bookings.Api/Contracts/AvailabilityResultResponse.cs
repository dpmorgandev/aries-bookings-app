namespace Aries.Bookings.Api.Contracts;

/// <summary>
/// One RES-3 result (api-contract C8.4): a resource free and allowed for the slot. <c>Rules</c> is CON-10's words and
/// <c>SmallerAlternative</c> (UTIL-4) fills in with its own node.
/// </summary>
public sealed record AvailabilityResultResponse(
    ResourceResponse Resource, IReadOnlyList<RuleTextResponse> Rules, ResourceSummaryResponse? SmallerAlternative);
