using System.Globalization;
using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/6 over HTTP (AUDIT-1; data-model C8 as changed 2026-11-21, architecture Time): a type default added by a
/// <c>PUT</c> gets a row id Services makes with <c>Guid.CreateVersion7(now)</c>, and the row and its
/// <c>constraint.set</c> entry share that id and that one now. The clock advances 1 ms on every read during the
/// <c>PUT</c>, so a second read in the use case shows. Its own class and database: it adds a Room type default.
/// </summary>
public sealed class TypeDefaultAddedAuditEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>A version-7 uuid's timestamp: its first 48 bits, Unix milliseconds (RFC 9562).</summary>
    private static long UnixMillisecondsOf(Guid id) => long.Parse(id.ToString("N")[..12], NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    /// <summary>
    /// F5-6.2: a 15 min Room buffer added beside Room's unchanged CON-1, CON-3 and CON-4 makes row Y and one
    /// constraint.set entry with entity_id Y, resource_id null and resource_type_code Room; Y's updated_at is the
    /// entry's occurred_at exactly, and Y is a version-7 uuid of that instant to the millisecond.
    /// </summary>
    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/6")]
    public async Task F5_6_2_A_new_Room_buffer_default_and_its_entry_share_one_row_id_and_one_now()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        Assert.Null(await ConstraintRows.IdForTypeAsync(factory, "Room", "Buffer", Ct));
        var lastEntry = await ActivityRows.LastIdAsync(factory, Ct);
        var sent = new WireConstraintSet(MaxDurationMinutes: 240, HorizonDays: 60, AvailabilityWindow: ConstraintApi.OfficeHours(), BufferMinutes: 15);

        HttpResponseMessage response;
        factory.Clock.AutoAdvanceAmount = TimeSpan.FromMilliseconds(1);
        try
        {
            response = await Http.PutAsync(admin.Client, ConstraintApi.TypePath("Room"), sent.Body(), Ct);
        }
        finally
        {
            factory.Clock.AutoAdvanceAmount = TimeSpan.Zero;
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.TypePath("Room"), sent, Ct);
        var y = await ConstraintRows.IdForTypeAsync(factory, "Room", "Buffer", Ct);
        Assert.NotNull(y);
        var entry = Assert.Single(
            await ActivityRows.ConstraintEntriesAfterAsync(factory, lastEntry, Ct), candidate => candidate.Action == "constraint.set");
        Assert.Equal("Constraint", entry.EntityType);
        Assert.Equal(y.Value, entry.EntityId);
        Assert.Null(entry.ResourceId);
        Assert.Equal("Room", await ActivityRows.ResourceTypeCodeAsync(factory, entry.Id, Ct));
        Assert.Equal(entry.OccurredAt, await ConstraintRows.UpdatedAtAsync(factory, y.Value, Ct));
        Assert.Equal(7, y.Value.Version);
        Assert.Equal(entry.OccurredAt.ToUnixTimeMilliseconds(), UnixMillisecondsOf(y.Value));
    }
}
