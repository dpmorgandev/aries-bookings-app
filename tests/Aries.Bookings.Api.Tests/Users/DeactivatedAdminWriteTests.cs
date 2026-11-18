using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// USER-3 (api-contract C3.5, architecture C8): an admin's token from before their deactivation still reads, but every
/// F3 write use case reloads the actor and refuses with 403 USER-3, writing nothing and no audit entry.
/// </summary>
public sealed class DeactivatedAdminWriteTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>Signs a fresh Admin in, then the shared Admin deactivates them; their token is still valid.</summary>
    private async Task<SignedInUser> DeactivatedAdminAsync(CancellationToken ct)
    {
        var admin = await factory.SharedAdminAsync();
        var target = await factory.SignInAs(Role.Admin);
        var response = await Http.PostAsync(admin.Client, $"/api/users/{target.User.Id}/deactivation", new { reason = "Left the company" }, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return target;
    }

    private async Task<TestUser> InsertUserAsync(int n, string name, string email)
    {
        var user = new TestUserBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000015{n:d2}")).WithName(name).WithEmail(email).Build();
        await factory.InsertUserAsync(user, TestContext.Current.CancellationToken);
        return user;
    }

    private async Task<TestResource> InsertRoomAsync(int n, string name)
    {
        var room = new TestResourceBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000025{n:d2}")).WithName(name).Build();
        await factory.InsertResourceAsync(room, TestContext.Current.CancellationToken);
        return room;
    }

    private async Task AssertRefusedWithUser3Async(HttpResponseMessage response, long auditBefore, CancellationToken ct)
    {
        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-3", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.DeactivatedActor);
        Assert.Equal(auditBefore, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admins_token_still_reads_their_own_user_showing_active_false()
    {
        var ct = TestContext.Current.CancellationToken;
        var former = await DeactivatedAdminAsync(ct);

        await ReadBack.AssertUserAsync(former.Client, former.User with { IsActive = false }, ct);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_creating_a_user_is_403_USER_3_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var former = await DeactivatedAdminAsync(ct);
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(former.Client, "/api/users", new { name = "Iris Fell", email = "iris.fell@example.org", role = "Member", isDriver = false }, ct);

        await AssertRefusedWithUser3Async(response, before, ct);
        Assert.Equal(0, await factory.CountUsersWithEmailAsync("iris.fell@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_updating_a_user_is_403_USER_3_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var kit = await InsertUserAsync(1, "Kit Marlow", "kit.marlow@example.org");
        var former = await DeactivatedAdminAsync(ct);
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PutAsync(former.Client, $"/api/users/{kit.Id}", new { name = "Kit Marlowe", email = "kit.marlow@example.org", role = "Member", isDriver = false }, ct);

        await AssertRefusedWithUser3Async(response, before, ct);
        await ReadBack.AssertUserAsync((await factory.SharedAdminAsync()).Client, kit, ct);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_deactivating_a_user_is_403_USER_3_and_the_user_stays_active()
    {
        var ct = TestContext.Current.CancellationToken;
        var lev = await InsertUserAsync(2, "Lev Arkin", "lev.arkin@example.org");
        var former = await DeactivatedAdminAsync(ct);
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(former.Client, $"/api/users/{lev.Id}/deactivation", new { reason = "Tidying up" }, ct);

        await AssertRefusedWithUser3Async(response, before, ct);
        await ReadBack.AssertUserAsync((await factory.SharedAdminAsync()).Client, lev, ct);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_creating_a_resource_is_403_USER_3_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var former = await DeactivatedAdminAsync(ct);
        var before = await AuditRows.CountAsync(factory, ct);
        var body = new
        {
            name = "Sequoia",
            type = "Room",
            location = "Test floor 5",
            description = "Long table room",
            seats = 10,
            features = new[] { "Screen" },
            plate = (string?)null,
        };

        var response = await Http.PostAsync(former.Client, "/api/resources", body, ct);

        await AssertRefusedWithUser3Async(response, before, ct);
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Room", "Sequoia", ct));
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_editing_a_resource_is_403_USER_3_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertRoomAsync(1, "Hawthorn");
        var former = await DeactivatedAdminAsync(ct);
        var before = await AuditRows.CountAsync(factory, ct);
        var body = new
        {
            name = "Hawthorn",
            location = "Test floor 9",
            description = room.Description,
            seats = room.Seats,
            features = room.Features,
            plate = (string?)null,
        };

        var response = await Http.PutAsync(former.Client, $"/api/resources/{room.Id}", body, ct);

        await AssertRefusedWithUser3Async(response, before, ct);
        await ReadBack.AssertResourceAsync((await factory.SharedAdminAsync()).Client, room, ct);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivated_admin_retiring_a_resource_is_403_USER_3_and_it_stays_active()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertRoomAsync(2, "Alder");
        var former = await DeactivatedAdminAsync(ct);
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(former.Client, $"/api/resources/{room.Id}/retirement", new { reason = "Floor closing" }, ct);

        await AssertRefusedWithUser3Async(response, before, ct);
        await ReadBack.AssertResourceAsync((await factory.SharedAdminAsync()).Client, room, ct);
    }
}
