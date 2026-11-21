using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// Finding F5/6 over HTTP (AUDIT-1; data-model C8 as changed 2026-11-21): a Constraint entry's <c>entity_id</c> is the
/// <c>constraints.id</c> of the (scope, kind) row it changed. A type default's entry has <c>resource_id</c> null and
/// <c>resource_type_code</c> the type; a resource's own has <c>resource_id</c> the resource and
/// <c>resource_type_code</c> null. Its own class and database: it changes the Catering type default. The type defaults
/// are data-model C10's, inserted by SQL (the seed is off).
/// </summary>
public sealed class ConstraintAuditEntityEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 73;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>
    /// F5-6.1: the Catering notice from 1440 to 1441 min keeps its row X and writes one constraint.set entry with
    /// entity_id X, resource_id null and resource_type_code Catering, CON-2 1440 → 1441.
    /// </summary>
    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/6")]
    public async Task F5_6_1_The_Catering_notice_entry_names_its_constraints_row_and_the_Catering_type()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var x = await ConstraintRows.IdForTypeAsync(factory, "Catering", "MinNotice", Ct);
        Assert.NotNull(x);
        var setBefore = await ActivityRows.CountActionAsync(factory, "constraint.set", Ct);
        var lastEntry = await ActivityRows.LastIdAsync(factory, Ct);

        var response = await Http.PutAsync(admin.Client, ConstraintApi.TypePath("Catering"), new WireConstraintSet(MinNoticeMinutes: 1441).Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(x, await ConstraintRows.IdForTypeAsync(factory, "Catering", "MinNotice", Ct));
        Assert.Equal(1441, await ConstraintRows.MinutesForTypeAsync(factory, "Catering", "MinNotice", Ct));
        Assert.Equal(setBefore + 1, await ActivityRows.CountActionAsync(factory, "constraint.set", Ct));
        var entry = Assert.Single(
            await ActivityRows.ConstraintEntriesAfterAsync(factory, lastEntry, Ct), candidate => candidate.Action == "constraint.set");
        Assert.Equal("Constraint", entry.EntityType);
        Assert.Equal(x.Value, entry.EntityId);
        Assert.Null(entry.ResourceId);
        Assert.Equal("Catering", await ActivityRows.ResourceTypeCodeAsync(factory, entry.Id, Ct));
        Assert.Contains("1440", entry.Before("CON-2") ?? string.Empty, StringComparison.Ordinal);
        Assert.Contains("1441", entry.After("CON-2") ?? string.Empty, StringComparison.Ordinal);
        Assert.Equal(entry.Id, Assert.Single(await ActivityRows.ForConstraintRowAsync(factory, x.Value, Ct)).Id);
    }

    /// <summary>
    /// F5-6.4: Larch's own CON-1 from 100 to 102 min writes one constraint.set entry with entity_id W (that row's id),
    /// resource_id Larch and resource_type_code null.
    /// </summary>
    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/6")]
    public async Task F5_6_4_A_room_s_own_limit_entry_names_its_constraints_row_and_the_room_not_the_room_as_the_entity()
    {
        var admin = await factory.SharedAdminAsync();
        var larch = await BookingApi.InsertRoomAsync(factory, BookingApi.Id(Class, 1), "Test Larch 73", 6, null, Ct);
        await ConstraintRows.InsertResourceAsync(factory, larch.Id, "MaxDuration", new ConstraintRows.Values(Minutes: 100), Ct);
        var w = await ConstraintRows.IdForResourceAsync(factory, larch.Id, "MaxDuration", Ct);
        Assert.NotNull(w);
        var lastEntry = await ActivityRows.LastIdAsync(factory, Ct);

        var response = await Http.PutAsync(
            admin.Client, ConstraintApi.ResourcePath(larch.Id), new WireConstraintSet(MaxDurationMinutes: 102).Body(), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entry = Assert.Single(
            await ActivityRows.ConstraintEntriesAfterAsync(factory, lastEntry, Ct), candidate => candidate.Action == "constraint.set");
        Assert.Equal("Constraint", entry.EntityType);
        Assert.Equal(w.Value, entry.EntityId);
        Assert.Equal(larch.Id, entry.ResourceId);
        Assert.Null(await ActivityRows.ResourceTypeCodeAsync(factory, entry.Id, Ct));
    }
}
