using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
using static Aries.Bookings.Services.Tests.Constraints.ConstraintWorld;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// Finding F5/5 (CON-6, AUDIT-1; api-contract C8.5, data-model C3, C8): <c>SetForResourceAsync</c> compares CON-6's
/// allowed roles by their contents. The same roles in another order are no change (nothing saved, nothing audited);
/// one role fewer is a change, saved once with one <c>constraint.set</c> entry whose before and after differ.
/// </summary>
public sealed class WhoMayBookChangeDetectionTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>
    /// F5-5.3: Larch's own {Admin, Member} put as {Member, Admin} saves nothing and audits nothing; then put as {Admin}
    /// saves once with one constraint.set entry, CON-6 before naming Admin and Member, after naming only Admin.
    /// </summary>
    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "CON-6")]
    [Trait("Finding", "F5/5")]
    public async Task F5_5_3_Larch_s_roles_in_another_order_are_no_change_and_one_role_fewer_is_one_constraint_set_entry()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new WhoMayBook(new HashSet<Role> { Role.Admin, Role.Member }, null)));

        var reordered = await harness.ConstraintService().SetForResourceAsync(
            ServiceHarness.Admin, LarchId, [new WhoMayBook(new HashSet<Role> { Role.Member, Role.Admin }, null)], Ct);

        Assert.True(reordered.IsSuccess);
        Assert.Equal(0, harness.UnitOfWork.SaveCount);
        Assert.Empty(harness.AuditLog.Committed);

        var narrowed = await harness.ConstraintService().SetForResourceAsync(
            ServiceHarness.Admin, LarchId, [new WhoMayBook(new HashSet<Role> { Role.Admin }, null)], Ct);

        Assert.True(narrowed.IsSuccess);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("constraint.set", entry.Action);
        Assert.Equal(LarchId, entry.ResourceId);
        var change = Assert.Single(entry.Changes, field => field.Field == "CON-6");
        Assert.NotEqual(change.Before, change.After);
        Assert.Contains("Admin", change.Before ?? string.Empty, StringComparison.Ordinal);
        Assert.Contains("Member", change.Before ?? string.Empty, StringComparison.Ordinal);
        Assert.Contains("Admin", change.After ?? string.Empty, StringComparison.Ordinal);
        Assert.DoesNotContain("Member", change.After ?? string.Empty, StringComparison.Ordinal);
    }
}
