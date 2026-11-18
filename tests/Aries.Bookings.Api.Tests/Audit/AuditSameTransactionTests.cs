using System.Diagnostics;
using System.Net;
using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Audit;

/// <summary>
/// AUDIT-1 "in the same transaction" (testing C6, architecture C7): a write that fails on the constraint leaves no
/// entry. Deterministic, as testing C6's BOOK-1 race: the test holds an uncommitted row with the same unique key, so
/// the API's own check can't see it and its insert waits on the index. Once the API is seen waiting in
/// <c>pg_stat_activity</c>, the test commits; the unique index then refuses the API's save (23505 → 409), and its
/// audit entry, staged in the same save, must be gone with it.
/// </summary>
public sealed class AuditSameTransactionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly TimeSpan LockWaitLimit = TimeSpan.FromSeconds(10);

    /// <summary>Polls until a session on this database waits on a lock (the API reached its insert), at most 10 s.</summary>
    private async Task AssertApiWaitsOnALockAsync(Task<HttpResponseMessage> pending, CancellationToken ct)
    {
        await using var connection = await factory.OpenDatabaseAsync(ct);
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < LockWaitLimit)
        {
            if (pending.IsCompleted)
            {
                var early = await pending;
                Assert.Fail($"The API answered {(int)early.StatusCode} before its insert ever waited on the uncommitted row.");
            }

            await using var command = new NpgsqlCommand(
                "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'",
                connection);
            if ((long)(await command.ExecuteScalarAsync(ct))! > 0)
            {
                return;
            }

            await Task.Delay(50, ct);
        }

        Assert.Fail("The API never waited on the uncommitted row within 10 s.");
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "USER-1")]
    public async Task User_create_refused_by_the_unique_email_index_at_save_is_409_USER_1_and_leaves_no_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);
        await using var holder = await factory.OpenDatabaseAsync(ct);
        await using var transaction = await holder.BeginTransactionAsync(ct);
        await using (var insert = new NpgsqlCommand(
            """
            INSERT INTO users (id, name, email, password_hash, role, flags, is_active, created_at)
            VALUES ('0193b2c3-0000-7000-8000-000000003101', 'Quinn Hart', 'quinn.hart@example.org', 'not-a-hash', 'Member', '{}', true, @created)
            """,
            holder,
            transaction))
        {
            insert.Parameters.AddWithValue("created", TestClock.Now);
            await insert.ExecuteNonQueryAsync(ct);
        }

        var pending = Http.PostAsync(admin.Client, "/api/users", new { name = "Quinn Hart", email = "quinn.hart@example.org", role = "Member", isDriver = false }, ct);
        await AssertApiWaitsOnALockAsync(pending, ct);
        await transaction.CommitAsync(ct);
        var response = await pending;

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Problem.AssertWords(problem, SignedWords.EmailAlreadyUsedTitle, SignedWords.EmailAlreadyUsed("quinn.hart@example.org"));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("quinn.hart@example.org", ct));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "RES-1")]
    public async Task Resource_create_refused_by_the_unique_name_index_at_save_is_409_RES_1_and_leaves_no_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);
        await using var holder = await factory.OpenDatabaseAsync(ct);
        await using var transaction = await holder.BeginTransactionAsync(ct);
        await using (var insert = new NpgsqlCommand(
            """
            INSERT INTO resources (id, type_code, name, name_key, location, description, seats, features, plate, is_retired, created_at)
            VALUES ('0193b2c3-0000-7000-8000-000000003102', 'Room', 'Magnolia', 'magnolia', 'Test floor 7', 'Garden room', 6, '{}', NULL, false, @created)
            """,
            holder,
            transaction))
        {
            insert.Parameters.AddWithValue("created", TestClock.Now);
            await insert.ExecuteNonQueryAsync(ct);
        }

        var body = new
        {
            name = "Magnolia",
            type = "Room",
            location = "Test floor 7",
            description = "Garden room",
            seats = 6,
            features = Array.Empty<string>(),
            plate = (string?)null,
        };
        var pending = Http.PostAsync(admin.Client, "/api/resources", body, ct);
        await AssertApiWaitsOnALockAsync(pending, ct);
        await transaction.CommitAsync(ct);
        var response = await pending;

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-1", ct);
        Problem.AssertWords(problem, SignedWords.NameAlreadyUsedTitle, SignedWords.NameAlreadyUsed("Magnolia"));
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Room", "Magnolia", ct));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }
}
