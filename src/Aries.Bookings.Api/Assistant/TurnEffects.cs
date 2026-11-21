using Aries.Bookings.Api.Contracts;

namespace Aries.Bookings.Api.Assistant;

/// <summary>
/// What the tools of one message produced for the person (assistant C3.3): proposals, UI actions and citations,
/// collected in the order the tools ran. <c>NextRef</c> numbers citations across the whole message, so two searches in
/// one turn never both have an <c>[A1]</c>.
/// </summary>
public sealed class TurnEffects
{
    private readonly Dictionary<string, int> refs = [];

    public List<ProposalResponse> Proposals { get; } = [];

    public List<UiActionResponse> UiActions { get; } = [];

    public List<CitationResponse> Citations { get; } = [];

    /// <summary>The next ref with this prefix: <c>A1</c>, <c>A2</c>… for activity entries, <c>U1</c>… for utilisation rows.</summary>
    public string NextRef(string prefix)
    {
        refs[prefix] = refs.GetValueOrDefault(prefix) + 1;
        return $"{prefix}{refs[prefix]}";
    }
}
