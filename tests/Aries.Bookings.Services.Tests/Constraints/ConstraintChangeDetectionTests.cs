using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Services.Tests.Support;
using static Aries.Bookings.Services.Tests.Bookings.BookingWorld;
using static Aries.Bookings.Services.Tests.Constraints.ConstraintWorld;

namespace Aries.Bookings.Services.Tests.Constraints;

/// <summary>
/// Finding F5/3 (CON-1, CON-2, AUDIT-1; api-contract C8.5, data-model C3, C8): <c>SetForResourceAsync</c> and
/// <c>SetForTypeAsync</c> decide what changed by the stored typed values, never by CON-10's words. 100 and 102 min
/// both read "Max 1.7 h"; 1440 and 1441 min both read "24 h". Each is still a change: saved once, one
/// <c>constraint.set</c> entry, its before and after the stored values, so the two can never be equal.
/// </summary>
public sealed class ConstraintChangeDetectionTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>F5-3.1: Larch's own CON-1 from 100 to 102 min is committed, saved once and audited once with 100 → 102.</summary>
    [Fact]
    [Trait("Rule", "CON-1")]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Finding", "F5/3")]
    public async Task F5_3_1_Larch_s_own_limit_from_100_to_102_min_is_saved_once_with_one_constraint_set_entry_100_to_102()
    {
        var harness = Harness();
        harness.Constraints.ForResource(LarchId, Set(new MaxDuration(100)));

        var result = await harness.ConstraintService().SetForResourceAsync(ServiceHarness.Admin, LarchId, [new MaxDuration(102)], Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(102, result.Value.Find<MaxDuration>()?.Minutes);
        Assert.Equal(102, harness.Constraints.CommittedForResource(LarchId)?.Find<MaxDuration>()?.Minutes);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("constraint.set", entry.Action);
        Assert.Equal("Constraint", entry.EntityType);
        Assert.Equal(LarchId, entry.ResourceId);
        var change = Assert.Single(entry.Changes, field => field.Field == "CON-1");
        Assert.NotEqual(change.Before, change.After);
        Assert.Contains("100", change.Before ?? string.Empty, StringComparison.Ordinal);
        Assert.Contains("102", change.After ?? string.Empty, StringComparison.Ordinal);
    }

    /// <summary>F5-3.4: the Catering CON-2 default from 1440 to 1441 min is committed, saved once and audited once with 1440 → 1441.</summary>
    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "CON-2")]
    [Trait("Finding", "F5/3")]
    public async Task F5_3_4_The_Catering_notice_from_1440_to_1441_min_is_saved_once_with_one_constraint_set_entry_1440_to_1441()
    {
        var harness = Harness();

        var result = await harness.ConstraintService().SetForTypeAsync(ServiceHarness.Admin, "Catering", [new MinNotice(1441)], Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(1441, harness.Constraints.CommittedForType("Catering")?.Find<MinNotice>()?.Minutes);
        Assert.Equal(1, harness.UnitOfWork.SaveCount);
        var entry = Assert.Single(harness.AuditLog.Committed);
        Assert.Equal("constraint.set", entry.Action);
        var change = Assert.Single(entry.Changes, field => field.Field == "CON-2");
        Assert.NotEqual(change.Before, change.After);
        Assert.Contains("1440", change.Before ?? string.Empty, StringComparison.Ordinal);
        Assert.Contains("1441", change.After ?? string.Empty, StringComparison.Ordinal);
    }
}
