using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace Aries.Bookings.Services.Tests.Idempotency;

/// <summary>
/// API-5 (architecture C16, data-model C12): reserve, replay, reuse, in progress, takeover, expiry and per-user scope,
/// over an in-memory <c>idempotency_keys</c> table. Boundaries are arithmetic from <see cref="TestClock.Now"/>.
/// </summary>
public sealed class IdempotencyServiceTests
{
    private const string Key = "f3-0193b2c0-key-1";
    private const string Path = "/api/users";
    private const string Hash = "a1b2c3d4e5f60718293a4b5c6d7e8f90a1b2c3d4e5f60718293a4b5c6d7e8f90";
    private const string OtherHash = "ffeeddccbbaa99887766554433221100ffeeddccbbaa99887766554433221100";
    private const string FirstBody = """{"id":"0193b2c0-0000-7000-8000-000000000701","name":"Ines Okoro"}""";
    private const string FirstLocation = "/api/users/0193b2c0-0000-7000-8000-000000000701";

    private static readonly Actor Admin = new(new Guid("0193b2c0-0000-7000-8000-000000000711"), Role.Admin, Channel.Ui, null);
    private static readonly Actor OtherAdmin = new(new Guid("0193b2c0-0000-7000-8000-000000000712"), Role.Admin, Channel.Ui, null);

    private readonly FakeIdempotencyStore store = new();
    private readonly FakeTimeProvider clock = new(TestClock.Now);

    private IdempotencyService Service() => new(store, clock, new IdempotencyOptions(24));

    private static IdempotencyEntry Row(
        Guid userId, string hash, int? status, DateTimeOffset createdAt, string? body = FirstBody, string? location = FirstLocation) =>
        new(userId, Key, "POST", Path, hash, status, status is null ? null : location, status is null ? null : body,
            createdAt, createdAt.AddHours(24));

    private Task<IdempotencyReservation> ReserveAsync(Actor actor, string hash) =>
        Service().ReserveAsync(actor, Key, "POST", Path, hash, TestContext.Current.CancellationToken);

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task First_use_of_a_key_is_Reserved_and_stores_an_in_progress_row_kept_24_h()
    {
        var reservation = await ReserveAsync(Admin, Hash);

        Assert.IsType<IdempotencyReservation.Reserved>(reservation);
        var row = store.Row(Admin.UserId, Key);
        Assert.NotNull(row);
        Assert.Null(row.StatusCode);
        Assert.Equal("POST", row.Method);
        Assert.Equal(Path, row.Route);
        Assert.Equal(Hash, row.RequestHash);
        Assert.Equal(TestClock.Now, row.CreatedAt);
        Assert.Equal(TestClock.Now.AddHours(24), row.ExpiresAt);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Complete_stores_the_first_responses_status_location_and_body()
    {
        store.Seed(Row(Admin.UserId, Hash, null, TestClock.Now));

        await Service().CompleteAsync(Admin, Key, 201, FirstLocation, FirstBody, TestContext.Current.CancellationToken);

        var row = store.Row(Admin.UserId, Key);
        Assert.NotNull(row);
        Assert.Equal(201, row.StatusCode);
        Assert.Equal(FirstLocation, row.Location);
        Assert.Equal(FirstBody, row.ResponseBody);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_and_request_after_a_2xx_is_a_Replay_of_the_stored_response()
    {
        store.Seed(Row(Admin.UserId, Hash, 201, TestClock.Now));
        clock.Advance(TimeSpan.FromMinutes(5));

        var reservation = await ReserveAsync(Admin, Hash);

        var replay = Assert.IsType<IdempotencyReservation.Replay>(reservation);
        Assert.Equal(201, replay.StatusCode);
        Assert.Equal(FirstLocation, replay.Location);
        Assert.Equal(FirstBody, replay.ResponseBody);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_with_another_request_after_a_2xx_is_KeyReused_and_keeps_the_stored_row()
    {
        store.Seed(Row(Admin.UserId, Hash, 201, TestClock.Now));

        var reservation = await ReserveAsync(Admin, OtherHash);

        Assert.IsType<IdempotencyReservation.KeyReused>(reservation);
        Assert.Equal(Hash, store.Row(Admin.UserId, Key)?.RequestHash);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_key_with_another_request_while_the_first_runs_is_KeyReused()
    {
        store.Seed(Row(Admin.UserId, Hash, null, TestClock.Now));
        clock.Advance(TimeSpan.FromSeconds(30));

        var reservation = await ReserveAsync(Admin, OtherHash);

        Assert.IsType<IdempotencyReservation.KeyReused>(reservation);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_request_while_the_first_has_run_for_1_min_59_s_is_InProgress()
    {
        store.Seed(Row(Admin.UserId, Hash, null, TestClock.Now));
        clock.Advance(TimeSpan.FromSeconds(119));

        var reservation = await ReserveAsync(Admin, Hash);

        Assert.IsType<IdempotencyReservation.InProgress>(reservation);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Same_request_after_the_first_was_abandoned_2_min_1_s_ago_takes_the_key_over()
    {
        store.Seed(Row(Admin.UserId, Hash, null, TestClock.Now));
        clock.Advance(TimeSpan.FromSeconds(121));

        var reservation = await ReserveAsync(Admin, Hash);

        Assert.IsType<IdempotencyReservation.Reserved>(reservation);
        var row = store.Row(Admin.UserId, Key);
        Assert.NotNull(row);
        Assert.Null(row.StatusCode);
        Assert.Equal(TestClock.Now.AddSeconds(121), row.CreatedAt);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Replay_23_h_59_min_after_the_first_still_returns_the_stored_response()
    {
        store.Seed(Row(Admin.UserId, Hash, 201, TestClock.Now));
        clock.Advance(TimeSpan.FromHours(24) - TimeSpan.FromMinutes(1));

        var reservation = await ReserveAsync(Admin, Hash);

        Assert.IsType<IdempotencyReservation.Replay>(reservation);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Exactly_24_h_after_the_first_the_key_is_forgotten_and_the_request_is_new()
    {
        store.Seed(Row(Admin.UserId, Hash, 201, TestClock.Now));
        clock.Advance(TimeSpan.FromHours(24));

        var reservation = await ReserveAsync(Admin, Hash);

        Assert.IsType<IdempotencyReservation.Reserved>(reservation);
        var row = store.Row(Admin.UserId, Key);
        Assert.NotNull(row);
        Assert.Null(row.StatusCode);
        Assert.Equal(TestClock.Now.AddHours(48), row.ExpiresAt);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Expired_key_with_another_request_is_new_not_KeyReused()
    {
        store.Seed(Row(Admin.UserId, Hash, 201, TestClock.Now));
        clock.Advance(TimeSpan.FromHours(24) + TimeSpan.FromMinutes(1));

        var reservation = await ReserveAsync(Admin, OtherHash);

        Assert.IsType<IdempotencyReservation.Reserved>(reservation);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task The_same_key_from_another_user_is_Reserved_independently()
    {
        store.Seed(Row(Admin.UserId, Hash, 201, TestClock.Now));

        var reservation = await ReserveAsync(OtherAdmin, OtherHash);

        Assert.IsType<IdempotencyReservation.Reserved>(reservation);
        Assert.Equal(Hash, store.Row(Admin.UserId, Key)?.RequestHash);
        Assert.Equal(OtherHash, store.Row(OtherAdmin.UserId, Key)?.RequestHash);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task Release_after_a_refusal_deletes_the_row_so_the_same_key_is_checked_afresh()
    {
        store.Seed(Row(Admin.UserId, Hash, null, TestClock.Now));

        await Service().ReleaseAsync(Admin, Key, TestContext.Current.CancellationToken);
        var reservation = await ReserveAsync(Admin, OtherHash);

        Assert.IsType<IdempotencyReservation.Reserved>(reservation);
        Assert.Equal(OtherHash, store.Row(Admin.UserId, Key)?.RequestHash);
    }

    [Fact]
    [Trait("Rule", "API-5")]
    public async Task A_concurrent_insert_of_the_same_key_is_InProgress()
    {
        store.CompetingInsert = Row(Admin.UserId, Hash, null, TestClock.Now);

        var reservation = await ReserveAsync(Admin, Hash);

        Assert.IsType<IdempotencyReservation.InProgress>(reservation);
    }
}
