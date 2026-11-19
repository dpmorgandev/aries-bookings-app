using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>
/// The one save (architecture C7) as a transaction: repositories and the audit log stage their writes here, and
/// only <see cref="SaveChangesAsync"/> commits them, all together. A failing save commits nothing, as a rolled-back
/// Postgres transaction would.
/// </summary>
public sealed class FakeUnitOfWork : IUnitOfWork
{
    private readonly List<Action> staged = [];

    public int SaveCount { get; private set; }

    /// <summary>Writes staged since the last save and not yet committed: a refused use case stages none.</summary>
    public int StagedCount => staged.Count;

    /// <summary>When set, the next save throws this (a 23505 as <see cref="PersistenceConflictException"/>) and commits nothing.</summary>
    public Exception? FailSaveWith { get; set; }

    public void Stage(Action commit) => staged.Add(commit);

    public Task BeginAsync(CancellationToken ct) => Task.CompletedTask;

    public Task SaveChangesAsync(CancellationToken ct)
    {
        SaveCount++;
        if (FailSaveWith is { } failure)
        {
            staged.Clear();
            throw failure;
        }

        foreach (var commit in staged)
        {
            commit();
        }

        staged.Clear();
        return Task.CompletedTask;
    }
}
