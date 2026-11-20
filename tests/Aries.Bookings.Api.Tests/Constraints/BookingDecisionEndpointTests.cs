using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// CON-9 <c>POST /api/bookings/{id}/approval</c> and <c>/rejection</c> <c>{reason}</c> (api-contract C8.6, Admin): 200
/// <c>Booking</c>, a pending booking becoming <c>Active</c> or (rejected, stored <c>Rejected</c>) <c>Cancelled</c>,
/// one <c>booking.approved</c> or <c>booking.rejected</c> entry (AUDIT-1); a booking that is not pending is a CON-9
/// conflict with nothing written; 400 a rejection without a reason; 401; 403 for a Member; 404.
/// </summary>
public sealed class BookingDecisionEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 66;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Tomorrow(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    /// <summary>A Member's booking on a room of its own that needs approval, inserted by SQL in <paramref name="status"/>.</summary>
    private async Task<(TestResource Room, TestBooking Booking, TestUser Member)> OnApprovalRoomAsync(int n, string name, string status = "Pending")
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), name, 6, null, Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "RequiresApproval", new ConstraintRows.Values(), Ct);
        var member = await BookingApi.InsertMemberAsync(factory, Ct);
        var booking = new TestBookingBuilder().WithId(Id(n + 50)).OnResource(room.Id).From(Tomorrow(10), Tomorrow(11)).For(member.Id).WithStatus(status).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        return (room, booking, member);
    }

    private static ExpectedBooking Expected(TestResource room, TestBooking booking, TestUser member, string status) =>
        BookingReadBack.Active(booking.Id, room, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z", 4, "Design review", Person.Of(member))
            with { Status = status, CreatedAt = "2026-11-23T09:00:00Z" };

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_approves_a_pending_booking_200_Active_read_back_with_one_booking_approved_entry()
    {
        var admin = await factory.SharedAdminAsync();
        var (room, booking, member) = await OnApprovalRoomAsync(1, "Kauri");

        var response = await Http.PostAsync(admin.Client, $"/api/bookings/{booking.Id}/approval", new { reason = (string?)null }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = Expected(room, booking, member, "Active");
        BookingReadBack.AssertBooking(await Json.ReadAsync(response, Ct), expected);
        await BookingReadBack.AssertBookingAsync(admin.Client, expected, Ct);
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        await AuditRows.AssertSingleAsync(factory, booking.Id, "booking.approved", "Booking", admin.User.Id, "Api", Ct);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "AUDIT-1")]
    public async Task An_admin_rejects_a_pending_booking_with_a_reason_200_which_frees_the_slot_and_records_the_reason()
    {
        var admin = await factory.SharedAdminAsync();
        var (room, booking, _) = await OnApprovalRoomAsync(2, "Lacebark");

        var response = await Http.PostAsync(
            admin.Client, $"/api/bookings/{booking.Id}/rejection", new { reason = "Held for the auditors that morning" }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Cancelled", Json.String(await Json.ReadAsync(response, Ct), "status"));
        Assert.Equal("Rejected", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        Assert.Equal(0, await BookingRows.CountActiveAsync(factory, room.Id, Tomorrow(10), Tomorrow(11), Ct));
        var entry = await AuditRows.AssertSingleAsync(factory, booking.Id, "booking.rejected", "Booking", admin.User.Id, "Api", Ct);
        Assert.Equal("Held for the auditors that morning", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Approving_a_confirmed_booking_is_a_CON_9_conflict_and_writes_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        var (_, booking, _) = await OnApprovalRoomAsync(3, "Mamaku", "Confirmed");
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, $"/api/bookings/{booking.Id}/approval", new { reason = (string?)null }, Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "CON-9", Ct);
        Problem.AssertWords(problem, SignedWords.Conflict, SignedWords.NotPending("active"));
        Assert.Equal("Confirmed", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "AUDIT-1")]
    public async Task Rejecting_a_cancelled_booking_is_409_CON_9_with_its_signed_words_and_writes_nothing()
    {
        var admin = await factory.SharedAdminAsync();
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var room = await BookingApi.InsertRoomAsync(factory, Id(7), "Rata", 6, null, Ct);
        await ConstraintRows.InsertResourceAsync(factory, room.Id, "RequiresApproval", new ConstraintRows.Values(), Ct);
        var member = await BookingApi.InsertMemberAsync(factory, Ct);
        var booking = new TestBookingBuilder().WithId(Id(57)).OnResource(room.Id).From(Tomorrow(10), Tomorrow(11)).For(member.Id)
            .Cancelled(member.Id, TestClock.Now.AddHours(-1), null).Build();
        await BookingRows.InsertAsync(factory, booking, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);

        var response = await Http.PostAsync(admin.Client, $"/api/bookings/{booking.Id}/rejection", new { reason = "Held for the auditors" }, Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "CON-9", Ct);
        Problem.AssertWords(problem, SignedWords.Conflict, SignedWords.NotPending("cancelled"));
        Assert.False(Json.Has(problem, "violations"), "A 409 has one violation and no violations[] (api-contract C2.4).");
        Assert.Equal("Cancelled", await BookingRows.StatusAsync(factory, booking.Id, Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "API-3")]
    public async Task A_rejection_without_a_reason_is_400_keyed_by_its_path()
    {
        var admin = await factory.SharedAdminAsync();
        var (_, booking, _) = await OnApprovalRoomAsync(4, "Nikau");

        var response = await Http.PostAsync(admin.Client, $"/api/bookings/{booking.Id}/rejection", new { reason = " " }, Ct);

        var errors = await Problem.AssertValidationAsync(response, Ct);
        Problem.AssertKeys(errors, "$.reason");
        Assert.Equal("Pending", await BookingRows.StatusAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "USER-2")]
    public async Task A_Member_approving_or_rejecting_is_403_USER_2()
    {
        var member = await factory.SharedMemberAsync();
        var (_, booking, _) = await OnApprovalRoomAsync(5, "Ongaonga");

        var approval = await Http.PostAsync(member.Client, $"/api/bookings/{booking.Id}/approval", new { reason = (string?)null }, Ct);
        var rejection = await Http.PostAsync(member.Client, $"/api/bookings/{booking.Id}/rejection", new { reason = "No" }, Ct);

        await Problem.AssertRuleAsync(approval, HttpStatusCode.Forbidden, "USER-2", Ct);
        await Problem.AssertRuleAsync(rejection, HttpStatusCode.Forbidden, "USER-2", Ct);
        Assert.Equal("Pending", await BookingRows.StatusAsync(factory, booking.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    [Trait("Rule", "USER-2")]
    public async Task Without_a_token_an_approval_is_401()
    {
        var (_, booking, _) = await OnApprovalRoomAsync(6, "Pohutukawa");

        var response = await Http.PostAsync(factory.CreateClient(), $"/api/bookings/{booking.Id}/approval", new { reason = (string?)null }, Ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Unauthorized, "USER-2", Ct, "/problems/unauthenticated");
    }

    [Fact]
    [Trait("Rule", "CON-9")]
    public async Task Approving_an_unknown_booking_is_404()
    {
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, $"/api/bookings/{Id(99)}/approval", new { reason = (string?)null }, Ct);

        await ConstraintApi.AssertNotFoundAsync(response, Ct);
    }
}
