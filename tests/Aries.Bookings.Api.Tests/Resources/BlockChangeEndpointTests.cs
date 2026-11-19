using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// Finding F4/8 (RES-5, BOOK-4; api-contract C2.8, C4, C8.3, C8.6): a block is lifted with
/// <c>POST /api/bookings/{id}/cancellation</c> and is never changed. <c>PUT /api/bookings/{id}</c> on a block, active or
/// not, is 409 RES-5 <c>Conflict</c> with the pinned words, checked after 404 and 403 ownership, with no
/// <c>alternatives</c>, nothing written and no audit entry. The seeded app (Priya Shah, Admin; Jordan Lee, Member) with
/// the clock at Mon 23/11/2026 10:00 London; each test adds its own room, since RES-1 keeps names unique.
/// </summary>
public sealed class BlockChangeEndpointTests(DesignSeedApiFactory factory) : IClassFixture<DesignSeedApiFactory>
{
    private const int Class = 56;
    private const string PriyaShah = "Priya Shah";
    private const string JordanLee = "Jordan Lee";
    private const string Refit = "Refit: new carpet";
    private const string BlockStart = "2026-11-26T09:00:00Z";
    private const string BlockEnd = "2026-11-26T13:00:00Z";

    /// <summary>The criterion's PUT body: Thu 26/11/2026 10:00–12:00, 4 attendees, title 'Moved'.</summary>
    private static readonly object MovedBody = BookingApi.ChangeBody("2026-11-26T10:00:00Z", "2026-11-26T12:00:00Z", 4, "Moved");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static Person Seeded(string name)
    {
        var user = DesignSeed.User(name);
        return new Person(user.Id, user.Name);
    }

    /// <summary>A room of the test's own, and Priya's block on it Thu 26/11/2026 09:00–13:00 London (GMT), made through the API.</summary>
    private async Task<(TestResource Room, Guid BlockId)> BlockedRoomAsync(int n, string name)
    {
        var room = await BookingApi.InsertRoomAsync(factory, Id(n), name, 6, null, Ct);
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var blocked = await Http.PostAsync(priya, $"/api/resources/{room.Id}/blocks", BookingApi.BlockBody(BlockStart, BlockEnd, Refit), Ct);
        Assert.Equal(HttpStatusCode.Created, blocked.StatusCode);
        var blockId = Json.Property(Json.Property(await Json.ReadAsync(blocked, Ct), "block"), "id").GetGuid();
        return (room, blockId);
    }

    /// <summary>The block as made: kind Block, its slot, for nobody, no attendees or title, by Priya at the seed clock.</summary>
    private static ExpectedBooking AsMade(Guid blockId, TestResource room, string status = "Active", string? cancelledAt = null,
        Person? cancelledBy = null, string? cancelReason = null) =>
        new(blockId, "Block", status, room, BlockStart, BlockEnd, null, null, null, Seeded(PriyaShah), cancelledAt, cancelledBy,
            cancelReason, "2026-11-23T10:00:00Z");

    private async Task AssertUnchangedAsync(ExpectedBooking expected)
    {
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var response = await priya.GetAsync($"/api/bookings/{expected.Id}", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await Json.ReadAsync(response, Ct);
        BookingReadBack.AssertBooking(stored, expected);
        Assert.Null(Json.String(stored, "title"));
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Finding", "F4/8")]
    public async Task An_Admin_changing_an_active_block_is_409_RES_5_in_the_pinned_words_and_nothing_is_written()
    {
        var (larch, blockId) = await BlockedRoomAsync(1, "Larch");
        var priya = await factory.SignedInAsAsync(PriyaShah);

        var response = await Http.PutAsync(priya, $"/api/bookings/{blockId}", MovedBody, Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-5", Ct);
        Problem.AssertWords(problem, SignedWords.Conflict, SignedWords.BlockNeverChanged("Larch"));
        Assert.False(Json.Has(problem, "alternatives"), "The block refusal carries no alternatives (api-contract C8.3).");
        await AssertUnchangedAsync(AsMade(blockId, larch));
        var entry = Assert.Single(await AuditRows.ForEntityAsync(factory, blockId, Ct));
        Assert.Equal("block.created", entry.Action);
        Assert.Equal(Seeded(PriyaShah).Id, entry.ActorUserId);
    }

    [Fact]
    [Trait("Rule", "RES-5")]
    [Trait("Finding", "F4/8")]
    public async Task An_Admin_changing_a_lifted_block_is_409_RES_5_not_BOOK_5s_cancelled_words_and_nothing_is_written()
    {
        var (rowan, blockId) = await BlockedRoomAsync(2, "Rowan");
        var priya = await factory.SignedInAsAsync(PriyaShah);
        var lifted = await Http.PostAsync(priya, $"/api/bookings/{blockId}/cancellation", new { reason = "Refit postponed" }, Ct);
        Assert.Equal(HttpStatusCode.OK, lifted.StatusCode);
        Assert.Equal("Cancelled", Json.String(await Json.ReadAsync(lifted, Ct), "status"));
        var entriesBefore = await AuditRows.ForEntityAsync(factory, blockId, Ct);

        var response = await Http.PutAsync(priya, $"/api/bookings/{blockId}", MovedBody, Ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-5", Ct);
        Problem.AssertWords(problem, SignedWords.Conflict, SignedWords.BlockNeverChanged("Rowan"));
        Assert.False(Json.Has(problem, "alternatives"), "The block refusal carries no alternatives (api-contract C8.3).");
        await AssertUnchangedAsync(AsMade(blockId, rowan, "Cancelled", "2026-11-23T10:00:00Z", Seeded(PriyaShah), "Refit postponed"));
        var entriesAfter = await AuditRows.ForEntityAsync(factory, blockId, Ct);
        Assert.Equal(["block.created", "block.cancelled"], entriesAfter.Select(entry => entry.Action));
        Assert.Equal(entriesBefore.Select(entry => entry.Id), entriesAfter.Select(entry => entry.Id));
    }

    [Fact]
    [Trait("Rule", "BOOK-4")]
    [Trait("Finding", "F4/8")]
    public async Task A_Member_changing_or_reading_a_block_is_403_BOOK_4_before_the_block_refusal_and_nothing_is_written()
    {
        var (birch, blockId) = await BlockedRoomAsync(3, "Birch");
        var jordan = await factory.SignedInAsAsync(JordanLee);

        var change = await Http.PutAsync(jordan, $"/api/bookings/{blockId}", MovedBody, Ct);
        var read = await jordan.GetAsync($"/api/bookings/{blockId}", Ct);

        var changeProblem = await Problem.AssertRuleAsync(change, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Problem.AssertWords(changeProblem, SignedWords.NotAllowed, SignedWords.NotYourBooking("change"));
        var readProblem = await Problem.AssertRuleAsync(read, HttpStatusCode.Forbidden, "BOOK-4", Ct);
        Problem.AssertWords(readProblem, SignedWords.NotAllowed, SignedWords.NotYourBooking("view"));
        await AssertUnchangedAsync(AsMade(blockId, birch));
        Assert.Equal(["block.created"], (await AuditRows.ForEntityAsync(factory, blockId, Ct)).Select(entry => entry.Action));
    }
}
