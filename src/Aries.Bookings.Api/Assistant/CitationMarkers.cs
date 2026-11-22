using System.Text.RegularExpressions;
using Aries.Bookings.Api.Contracts;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// Assistant C7.2: a reply's <c>[A2]</c> or <c>[U1]</c> marker is kept only when a tool gave that ref this turn. The
/// model sometimes copies the instructions' own example, or invents a ref, so a marker with no row behind it is removed
/// (with the space before it) and never reaches the person.
/// </summary>
public static partial class CitationMarkers
{
    [GeneratedRegex(@"\s*\[[AU]\d+\]")]
    private static partial Regex Marker();

    public static string Only(string reply, IReadOnlyList<CitationResponse> citations) =>
        Marker().Replace(reply, match => citations.Any(citation => match.Value.Contains($"[{citation.Ref}]", StringComparison.Ordinal)) ? match.Value : string.Empty);
}
