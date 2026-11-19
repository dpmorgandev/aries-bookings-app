using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Bookings;

/// <summary>
/// BOOK-1 in the database only (testing C6, data-model C4): rows inserted by SQL, no API. <c>ex_bookings_no_overlap</c>
/// refuses two active rows on one resource whose <c>[starts_at, occupied_until)</c> ranges overlap with 23P01; touching
/// rows, cancelled rows and other resources are fine; a <c>Block</c> row is covered; a pending row holds its slot;
/// <c>ck_bookings_interval</c> refuses an end not after the start; an update is checked against the other rows only.
/// </summary>
public sealed class BookingDatabaseConstraintTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 49;
    private const string Overlap = "ex_bookings_no_overlap";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset At(int hour, int minute = 0) => new(2026, 11, 25, hour, minute, 0, TimeSpan.Zero);

    private async Task<(TestResource Room, TestUser Owner)> RoomAsync(int n, string name)
    {
        await factory.AssertTableExistsAsync("bookings", Ct);
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), name, 6, null, Ct);
        var owner = await BookingApi.InsertMemberAsync(factory, Ct);
        return (room, owner);
    }

    private static TestBookingBuilder Row(int n, Guid roomId, Guid ownerId, DateTimeOffset start, DateTimeOffset end) =>
        new TestBookingBuilder().WithId(Id(n)).OnResource(roomId).For(ownerId).From(start, end);

    private static void AssertOverlapRefused(PostgresException? refused)
    {
        Assert.NotNull(refused);
        Assert.Equal(BookingRows.ExclusionViolation, refused.SqlState);
        Assert.Equal(Overlap, refused.ConstraintName);
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task Overlapping_active_rows_inserted_by_sql_raise_23P01()
    {
        var (room, owner) = await RoomAsync(1, "Abele");
        await BookingRows.InsertAsync(factory, Row(1, room.Id, owner.Id, At(10), At(11)).Build(), Ct);

        var refused = await BookingRows.TryInsertAsync(factory, Row(2, room.Id, owner.Id, At(10, 30), At(11, 30)).Build(), Ct);

        AssertOverlapRefused(refused);
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, room.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task The_same_slot_twice_raises_23P01()
    {
        var (room, owner) = await RoomAsync(3, "Boxelder");
        await BookingRows.InsertAsync(factory, Row(3, room.Id, owner.Id, At(10), At(11)).Build(), Ct);

        AssertOverlapRefused(await BookingRows.TryInsertAsync(factory, Row(4, room.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_row_inside_another_raises_23P01()
    {
        var (room, owner) = await RoomAsync(5, "Catalpa");
        await BookingRows.InsertAsync(factory, Row(5, room.Id, owner.Id, At(9), At(13)).Build(), Ct);

        AssertOverlapRefused(await BookingRows.TryInsertAsync(factory, Row(6, room.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task Touching_rows_10_to_11_and_11_to_12_both_insert()
    {
        var (room, owner) = await RoomAsync(7, "Dove");
        await BookingRows.InsertAsync(factory, Row(7, room.Id, owner.Id, At(10), At(11)).Build(), Ct);

        Assert.Null(await BookingRows.TryInsertAsync(factory, Row(8, room.Id, owner.Id, At(11), At(12)).Build(), Ct));
        Assert.Null(await BookingRows.TryInsertAsync(factory, Row(9, room.Id, owner.Id, At(9), At(10)).Build(), Ct));
        Assert.Equal(3, await BookingRows.CountActiveAsync(factory, room.Id, At(0), At(23), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "BOOK-4")]
    public async Task A_cancelled_row_does_not_conflict()
    {
        var (room, owner) = await RoomAsync(10, "Empress");
        await BookingRows.InsertAsync(
            factory, Row(10, room.Id, owner.Id, At(10), At(11)).Cancelled(owner.Id, TestClock.Now.AddHours(-1), "Plans changed").Build(), Ct);

        Assert.Null(await BookingRows.TryInsertAsync(factory, Row(11, room.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task Rejected_and_released_rows_do_not_conflict()
    {
        var (room, owner) = await RoomAsync(12, "Feijoa");
        await BookingRows.InsertAsync(factory, Row(12, room.Id, owner.Id, At(10), At(11)).WithStatus("Rejected").Build(), Ct);
        await BookingRows.InsertAsync(factory, Row(13, room.Id, owner.Id, At(10), At(11)).WithStatus("Released").Build(), Ct);

        Assert.Null(await BookingRows.TryInsertAsync(factory, Row(14, room.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_pending_row_holds_its_slot()
    {
        var (room, owner) = await RoomAsync(15, "Guava");
        await BookingRows.InsertAsync(factory, Row(15, room.Id, owner.Id, At(10), At(11)).WithStatus("Pending").Build(), Ct);

        AssertOverlapRefused(await BookingRows.TryInsertAsync(factory, Row(16, room.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "RES-5")]
    public async Task A_block_row_conflicts_with_a_booking_row()
    {
        var (room, owner) = await RoomAsync(17, "Hickory");
        var admin = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(factory, Row(17, room.Id, owner.Id, At(8), At(18)).AsBlock(admin.Id, "Refit: new carpet").Build(), Ct);

        AssertOverlapRefused(await BookingRows.TryInsertAsync(factory, Row(18, room.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    [Trait("Rule", "RES-5")]
    public async Task A_block_row_over_an_active_booking_raises_23P01()
    {
        var (room, owner) = await RoomAsync(19, "Jarrah");
        var admin = await BookingApi.InsertMemberAsync(factory, Ct);
        await BookingRows.InsertAsync(factory, Row(19, room.Id, owner.Id, At(10), At(11)).Build(), Ct);

        AssertOverlapRefused(
            await BookingRows.TryInsertAsync(factory, Row(20, room.Id, owner.Id, At(8), At(18)).AsBlock(admin.Id, "Refit: new carpet").Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task The_same_slot_on_another_resource_inserts()
    {
        var (room, owner) = await RoomAsync(21, "Karri");
        var other = await BookingApi.InsertRoomAsync(factory, Id(22), "Kauri", 6, null, Ct);
        await BookingRows.InsertAsync(factory, Row(21, room.Id, owner.Id, At(10), At(11)).Build(), Ct);

        Assert.Null(await BookingRows.TryInsertAsync(factory, Row(22, other.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-1")]
    public async Task A_trailing_buffer_holds_the_slot_after_the_end()
    {
        var (room, owner) = await RoomAsync(23, "Larch Hill");
        await BookingRows.InsertAsync(factory, Row(23, room.Id, owner.Id, At(10), At(11)).WithBuffer(15).Build(), Ct);

        AssertOverlapRefused(await BookingRows.TryInsertAsync(factory, Row(24, room.Id, owner.Id, At(11), At(12)).Build(), Ct));
        Assert.Null(await BookingRows.TryInsertAsync(factory, Row(25, room.Id, owner.Id, At(11, 15), At(12)).Build(), Ct));
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task An_end_equal_to_the_start_raises_23514_on_ck_bookings_interval()
    {
        var (room, owner) = await RoomAsync(26, "Mallee");

        var refused = await BookingRows.TryInsertAsync(factory, Row(26, room.Id, owner.Id, At(10), At(10)).Build(), Ct);

        Assert.NotNull(refused);
        Assert.Equal(BookingRows.CheckViolation, refused.SqlState);
        Assert.Equal("ck_bookings_interval", refused.ConstraintName);
    }

    [Fact]
    [Trait("Rule", "BOOK-2")]
    public async Task An_end_before_the_start_raises_23514_on_ck_bookings_interval()
    {
        var (room, owner) = await RoomAsync(27, "Nikau");

        var refused = await BookingRows.TryInsertAsync(factory, Row(27, room.Id, owner.Id, At(11), At(10)).Build(), Ct);

        Assert.NotNull(refused);
        Assert.Equal(BookingRows.CheckViolation, refused.SqlState);
        Assert.Equal("ck_bookings_interval", refused.ConstraintName);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task An_update_overlapping_its_own_old_range_is_checked_against_the_other_rows_only()
    {
        var (room, owner) = await RoomAsync(28, "Ombu");
        await BookingRows.InsertAsync(factory, Row(28, room.Id, owner.Id, At(10), At(11)).Build(), Ct);

        var refused = await BookingRows.TryExecuteAsync(
            factory,
            "UPDATE bookings SET starts_at = starts_at + interval '30 minutes', ends_at = ends_at + interval '30 minutes', occupied_until = occupied_until + interval '30 minutes' WHERE id = @id",
            Id(28),
            Ct);

        Assert.Null(refused);
    }

    [Fact]
    [Trait("Rule", "BOOK-5")]
    [Trait("Rule", "BOOK-1")]
    public async Task An_update_onto_another_active_row_raises_23P01()
    {
        var (room, owner) = await RoomAsync(29, "Pohutukawa");
        await BookingRows.InsertAsync(factory, Row(29, room.Id, owner.Id, At(10), At(11)).Build(), Ct);
        await BookingRows.InsertAsync(factory, Row(30, room.Id, owner.Id, At(14), At(15)).Build(), Ct);

        var refused = await BookingRows.TryExecuteAsync(
            factory,
            "UPDATE bookings SET starts_at = starts_at + interval '4 hours', ends_at = ends_at + interval '4 hours', occupied_until = occupied_until + interval '4 hours' WHERE id = @id",
            Id(29),
            Ct);

        AssertOverlapRefused(refused);
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Rule", "BOOK-1")]
    public async Task Cancelling_a_row_frees_its_slot()
    {
        var (room, owner) = await RoomAsync(31, "Quandong");
        await BookingRows.InsertAsync(factory, Row(31, room.Id, owner.Id, At(10), At(11)).Build(), Ct);
        Assert.Null(await BookingRows.TryExecuteAsync(factory, "UPDATE bookings SET status = 'Cancelled' WHERE id = @id", Id(31), Ct));

        Assert.Null(await BookingRows.TryInsertAsync(factory, Row(32, room.Id, owner.Id, At(10), At(11)).Build(), Ct));
    }
}
