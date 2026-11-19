using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// BOOK-1's deterministic race (testing C6, T1a) and AUDIT-1's "same transaction": the test holds an uncommitted active
/// row for the slot, so the API's own overlap check can't see it and its insert waits on <c>ex_bookings_no_overlap</c>.
/// Once a session waits on a lock, the test commits; the constraint refuses the API's save (23P01), which is BOOK-1's
/// 409 naming 10:00–11:00, and the <c>booking.created</c> entry staged in the same save is gone with it.
/// </summary>
public sealed class BookingRaceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 50;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset At(int hour) => new(2026, 11, 25, hour, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "AUDIT-1")]
    public async Task A_create_racing_an_uncommitted_booking_for_the_slot_is_409_BOOK_1_and_leaves_one_row_and_no_entry()
    {
        await factory.AssertTableExistsAsync("bookings", Ct);
        var member = await factory.SharedMemberAsync();
        var roomA = await BookingApi.InsertRoomAsync(factory, Id(1), "Room A", 6, null, Ct);
        var rival = await BookingApi.InsertMemberAsync(factory, Ct);
        var entriesBefore = await AuditRows.CountAsync(factory, Ct);
        await using var holder = await factory.OpenDatabaseAsync(Ct);
        await using var transaction = await holder.BeginTransactionAsync(Ct);
        await BookingRows.InsertAsync(
            holder, transaction, new TestBookingBuilder().WithId(Id(2)).OnResource(roomA.Id).From(At(10), At(11)).For(rival.Id).Build(), Ct);

        var pending = Http.PostAsync(member.Client, "/api/bookings", BookingApi.CreateBody(roomA.Id, "2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), Ct);
        await LockWaits.AssertApiWaitsOnALockAsync(factory, pending, Ct);
        await transaction.CommitAsync(Ct);
        var response = await pending;

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(("2026-11-25T10:00:00Z", "2026-11-25T11:00:00Z"), BookingApi.Conflict(problem));
        _ = BookingApi.Alternatives(problem); // always present on BOOK-1's 409 (api-contract C2.5), here maybe empty
        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, roomA.Id, At(10), At(11), Ct));
        Assert.Equal(entriesBefore, await AuditRows.CountAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task A_change_racing_an_uncommitted_booking_for_the_new_slot_is_409_BOOK_1_and_the_booking_keeps_its_slot()
    {
        await factory.AssertTableExistsAsync("bookings", Ct);
        var member = await factory.SharedMemberAsync();
        var room = await BookingApi.InsertRoomAsync(factory, Id(3), "Room B", 6, null, Ct);
        var rival = await BookingApi.InsertMemberAsync(factory, Ct);
        var mine = new TestBookingBuilder().WithId(Id(4)).OnResource(room.Id).From(At(10), At(11)).For(member.User.Id).Build();
        await BookingRows.InsertAsync(factory, mine, Ct);
        await using var holder = await factory.OpenDatabaseAsync(Ct);
        await using var transaction = await holder.BeginTransactionAsync(Ct);
        await BookingRows.InsertAsync(
            holder, transaction, new TestBookingBuilder().WithId(Id(5)).OnResource(room.Id).From(At(14), At(15)).For(rival.Id).Build(), Ct);

        var pending = Http.PutAsync(member.Client, $"/api/bookings/{mine.Id}", BookingApi.ChangeBody("2026-11-25T14:00:00Z", "2026-11-25T15:00:00Z"), Ct);
        await LockWaits.AssertApiWaitsOnALockAsync(factory, pending, Ct);
        await transaction.CommitAsync(Ct);
        var response = await pending;

        await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "BOOK-1", Ct);
        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, room.Id, At(10), At(11), Ct));
        Assert.Equal(1, await BookingRows.CountActiveAsync(factory, room.Id, At(14), At(15), Ct));
    }
}
