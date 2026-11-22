using System.Net;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// Bug 3, item 7 (AUDIT-4, DATA-1; data-model C8, architecture C11): <c>fk_audit_entries_assistant_message</c> came
/// with migration <c>20261121181046_AssistantMessages</c> and no backfill. The reachable state: a database migrated to
/// the migration before it (<c>20261121010846_AuditEntryResourceTypeCode</c>) and seeded there. F6's seed wrote
/// seed.json's assistant-channel <c>booking.created</c> entry with <c>assistant_message_id</c>
/// <c>00000000-0000-4000-8000-700000000001</c> when no <c>assistant_messages</c> table existed yet, so the new foreign
/// key has no row to point at. Starting the app on that database must still apply every migration (the app does not
/// listen until they succeed), and the append-only entry must survive and still read.
/// </summary>
public sealed class AssistantMessageForeignKeyMigrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string MigrationBefore = "20261121010846_AuditEntryResourceTypeCode";
    private const string AssistantMessagesMigration = "20261121181046_AssistantMessages";

    /// <summary>F6's seed: Sam Okafor (seed user 2) and the assistant-channel entry's own ids, as seed.json had them.</summary>
    private static readonly Guid SeedSam = new("00000000-0000-4000-8000-100000000002");
    private static readonly Guid SeededBooking = new("00000000-0000-4000-8000-400000000819");
    private static readonly Guid SeededResource = new("00000000-0000-4000-8000-200000000004");
    private static readonly Guid MessageNeverStored = new("00000000-0000-4000-8000-700000000001");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>The class's database at the migration before AssistantMessages, holding F6's orphaned assistant entry.</summary>
    private async Task BuildOlderDatabaseAsync()
    {
        var options = new DbContextOptionsBuilder<BookingsDbContext>()
            .UseNpgsql(factory.DatabaseConnectionString)
            .UseSnakeCaseNamingConvention()
            .Options;
        await using (var db = new BookingsDbContext(options))
        {
            await db.GetService<IMigrator>().MigrateAsync(MigrationBefore, Ct);
        }

        await using var connection = await factory.OpenDatabaseAsync(Ct);
        await using (var user = new NpgsqlCommand(
            """
            INSERT INTO users (id, name, email, password_hash, role, flags, is_active, created_at)
            VALUES (@id, 'Sam Okafor', 'sam.okafor@example.com', 'not-a-hash', 'Member', ARRAY['driver', 'demo'], true, @at)
            """,
            connection))
        {
            user.Parameters.AddWithValue("id", SeedSam);
            user.Parameters.AddWithValue("at", TestClock.Now.AddDays(-30));
            await user.ExecuteNonQueryAsync(Ct);
        }

        await using var entry = new NpgsqlCommand(
            """
            INSERT INTO audit_entries (occurred_at, actor_user_id, on_behalf_of_user_id, channel, action, entity_type,
                                       entity_id, resource_type_code, resource_id, changes, reason, assistant_message_id)
            VALUES (@at, @actor, NULL, 'Assistant', 'booking.created', 'Booking', @entity, NULL, @resource,
                    '{"status":{"before":null,"after":"Confirmed"}}'::jsonb, NULL, @message)
            """,
            connection);
        entry.Parameters.AddWithValue("at", TestClock.Now.AddDays(-1));
        entry.Parameters.AddWithValue("actor", SeedSam);
        entry.Parameters.AddWithValue("entity", SeededBooking);
        entry.Parameters.AddWithValue("resource", SeededResource);
        entry.Parameters.AddWithValue("message", MessageNeverStored);
        Assert.Equal(1, await entry.ExecuteNonQueryAsync(Ct));
    }

    private async Task<long> CountAsync(string sql, Guid? id = null)
    {
        await using var connection = await factory.OpenDatabaseAsync(Ct);
        await using var command = new NpgsqlCommand(sql, connection);
        if (id is { } value)
        {
            command.Parameters.AddWithValue("id", value);
        }

        return (long)(await command.ExecuteScalarAsync(Ct))!;
    }

    [Fact]
    [Trait("Rule", "AUDIT-4")]
    [Trait("Rule", "DATA-1")]
    public async Task An_F6_database_holding_an_assistant_entry_without_its_message_migrates_forward_and_keeps_the_entry()
    {
        await BuildOlderDatabaseAsync();

        var startUp = Record.Exception(() => factory.Services);

        Assert.True(startUp is null, $"The app did not start on the F6 database: its migrations failed. {startUp}");
        Assert.Equal(1, await CountAsync(
            $"SELECT count(*) FROM \"__EFMigrationsHistory\" WHERE \"MigrationId\" = '{AssistantMessagesMigration}'"));
        Assert.Equal(1, await CountAsync(
            "SELECT count(*) FROM pg_constraint WHERE conname = 'fk_audit_entries_assistant_message'"));
        Assert.Equal(1, await CountAsync("SELECT count(*) FROM audit_entries WHERE entity_id = @id", SeededBooking));
        var admin = await factory.SignInAs(Role.Admin);
        var response = await admin.Client.GetAsync($"/api/activity-entries?entityId={SeededBooking}", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await Json.ReadAsync(response, Ct);
        var item = Assert.Single(Json.Array(page, "items"));
        Assert.Equal("Assistant", Json.String(item, "channel"));
        Assert.Equal("booking.created", Json.String(item, "action"));
    }
}
