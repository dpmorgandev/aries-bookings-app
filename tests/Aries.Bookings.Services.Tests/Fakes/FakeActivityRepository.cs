using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>
/// AUDIT-2's read port in memory: answers every query with the page it was given (the database filters, orders and
/// pages; Api.Tests prove that on Postgres) and records each query exactly as the use case sent it.
/// </summary>
public sealed class FakeActivityRepository(Page<ActivityEntryView> answer) : IActivityRepository
{
    public List<ActivityQuery> Queries { get; } = [];

    public Task<Page<ActivityEntryView>> ListAsync(ActivityQuery query, CancellationToken ct)
    {
        Queries.Add(query);
        return Task.FromResult(answer);
    }
}
