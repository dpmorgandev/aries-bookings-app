using System.Globalization;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Domain.Common;
using Aries.Bookings.Domain.Constraints;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Mappers;

/// <summary>Constraint sets, CON-10's rule words and CON-11's previews: domain ↔ contract (api-contract C8.5, data-model C3).</summary>
internal static class ConstraintContractMapper
{
    private const int IsoSunday = 7;

    public static ConstraintSetBody ToResponse(ConstraintSet set) => new(
        set.Find<MaxDuration>()?.Minutes,
        set.Find<MinNotice>()?.Minutes,
        set.Find<Horizon>()?.Days,
        set.Find<AvailabilityWindow>() is { } window ? ToBody(window) : null,
        set.Find<WhoMayBook>() is { } who ? ToBody(who) : null,
        set.Find<BookingBuffer>()?.Minutes,
        set.Find<Quota>()?.Count,
        set.NeedsApproval);

    /// <summary>The constraints a body names, one per field that is set; the domain refuses any invalid value (CON-1..9's 422).</summary>
    public static IReadOnlyList<Constraint> ToConstraints(ConstraintSetBody body)
    {
        Constraint?[] named =
        [
            body.MaxDurationMinutes is { } maxDuration ? new MaxDuration(maxDuration) : null,
            body.MinNoticeMinutes is { } minNotice ? new MinNotice(minNotice) : null,
            body.HorizonDays is { } horizon ? new Horizon(horizon) : null,
            body.AvailabilityWindow is { } window ? ToDomain(window) : null,
            body.WhoMayBook is { } who ? ToDomain(who) : null,
            body.BufferMinutes is { } buffer ? new BookingBuffer(buffer) : null,
            body.Quota is { } quota ? new Quota(quota) : null,
            body.RequiresApproval ? new RequiresApproval() : null,
        ];
        return [.. named.OfType<Constraint>()];
    }

    public static IReadOnlyList<RuleTextResponse> ToResponse(IReadOnlyList<RuleText> rules) =>
        [.. rules.Select(rule => new RuleTextResponse(rule.RuleId, rule.Text))];

    /// <summary>The type's rules with a slot: only the CON-4 item carries the verdict (api-contract C8.5).</summary>
    public static IReadOnlyList<RuleTextResponse> ToResponse(TypeRules typeRules) =>
        [.. typeRules.Rules.Select(rule => typeRules.Window is { } verdict && rule.RuleId == RuleIds.Con4
            ? new WindowRuleTextResponse(rule.RuleId, rule.Text, verdict.Outside, Hours(verdict.Opens), Hours(verdict.Closes))
            : new RuleTextResponse(rule.RuleId, rule.Text))];

    public static ConstraintPreviewResponse ToResponse(IReadOnlyList<BrokenBooking> broken) =>
        new([.. broken.Select(item => new BrokenBookingResponse(
            BookingContractMapper.ToResponse(item.Booking),
            [.. item.Violations.Select(violation => new ViolationResponse(violation.RuleId, violation.Message))]))]);

    private static AvailabilityWindowBody ToBody(AvailabilityWindow window) => new(
        [.. window.Days.Select(day => day == DayOfWeek.Sunday ? IsoSunday : (int)day).Order()],
        window.Opens.ToString(TimeOfDay.Format, CultureInfo.InvariantCulture),
        window.Closes.ToString(TimeOfDay.Format, CultureInfo.InvariantCulture));

    private static WhoMayBookBody ToBody(WhoMayBook who) => new(
        who.AllowedRoles is { } roles ? [.. roles.Order().Select(role => Enum.Parse<UserRole>(role.ToString()))] : null,
        who.RequiredFlag);

    private static AvailabilityWindow ToDomain(AvailabilityWindowBody window) => new(
        window.Days.Select(day => day == IsoSunday ? DayOfWeek.Sunday : (DayOfWeek)day).ToHashSet(),
        ParseTime(window.Opens),
        ParseTime(window.Closes));

    private static WhoMayBook ToDomain(WhoMayBookBody who) => new(
        who.AllowedRoles?.Select(role => Enum.Parse<Role>(role.ToString())).ToHashSet(),
        who.RequiredFlag);

    private static string? Hours(TimeOnly? time) => time?.ToString(TimeOfDay.Format, CultureInfo.InvariantCulture);

    private static TimeOnly ParseTime(string text) => TimeOnly.ParseExact(text, TimeOfDay.Format, CultureInfo.InvariantCulture);
}
