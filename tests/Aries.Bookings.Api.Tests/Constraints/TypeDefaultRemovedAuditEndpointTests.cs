using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/6 over HTTP (AUDIT-1; data-model C6 and C8 as changed 2026-11-21): a type default a <c>PUT</c> removes
/// is deleted, and its <c>constraint.removed</c> entry keeps the row's id and scope. Its own class and database: it
/// removes a Room type default.
/// </summary>
public sealed class TypeDefaultRemovedAuditEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>
    /// F5-6.3: Room's horizon left null beside its unchanged CON-1 and CON-4 deletes row Z and writes one
    /// constraint.removed entry with entity_id Z, resource_id null and resource_type_code Room, CON-3 after null; no
    /// constraint.set entry.
    /// </summary>
    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/6")]
    public async Task F5_6_3_Removing_the_Room_horizon_default_writes_one_entry_naming_the_deleted_row_and_the_Room_type()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var z = await ConstraintRows.IdForTypeAsync(factory, "Room", "Horizon", Ct);
        Assert.NotNull(z);
        var lastEntry = await ActivityRows.LastIdAsync(factory, Ct);
        var sent = new WireConstraintSet(MaxDurationMinutes: 240, AvailabilityWindow: ConstraintApi.OfficeHours());

        var response = await Http.PutAsync(admin.Client, ConstraintApi.TypePath("Room"), sent.Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await ConstraintApi.AssertSetAsync(admin.Client, ConstraintApi.TypePath("Room"), sent, Ct);
        Assert.Null(await ConstraintRows.IdForTypeAsync(factory, "Room", "Horizon", Ct));
        var entries = await ActivityRows.ConstraintEntriesAfterAsync(factory, lastEntry, Ct);
        var removed = Assert.Single(entries, candidate => candidate.Action == "constraint.removed");
        Assert.Equal("Constraint", removed.EntityType);
        Assert.Equal(z.Value, removed.EntityId);
        Assert.Null(removed.ResourceId);
        Assert.Equal("Room", await ActivityRows.ResourceTypeCodeAsync(factory, removed.Id, Ct));
        Assert.Null(removed.After("CON-3"));
        Assert.DoesNotContain(entries, candidate => candidate.Action == "constraint.set");
    }
}
