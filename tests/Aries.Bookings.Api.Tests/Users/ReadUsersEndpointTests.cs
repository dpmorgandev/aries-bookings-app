using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// <c>GET /api/users?search=&amp;role=&amp;active=&amp;page=&amp;pageSize=</c> and <c>GET /api/users/{id}</c> (api-contract
/// C8.2): Admin only. Deactivated users stay listed and readable (USER-3). Reads write no audit entry (AUDIT-1).
/// Each test inserts its own rows and asserts only on them.
/// </summary>
public sealed class ReadUsersEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid UnknownId = new("0193b2c3-0000-7000-8000-000000001299");

    private async Task<TestUser> InsertAsync(int n, string name, string email, Role role = Role.Member, bool active = true, params string[] flags)
    {
        var builder = new TestUserBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000012{n:d2}"))
            .WithName(name).WithEmail(email).WithRole(role).WithFlags(flags);
        var user = (active ? builder : builder.Inactive()).Build();
        await factory.InsertUserAsync(user, TestContext.Current.CancellationToken);
        return user;
    }

    private static async Task<(JsonElement Page, IReadOnlyList<JsonElement> Items)> ListAsync(HttpClient client, string query, CancellationToken ct)
    {
        var response = await client.GetAsync("/api/users" + query, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await Json.ReadAsync(response, ct);
        return (page, Json.Array(page, "items"));
    }

    private static bool Lists(IReadOnlyList<JsonElement> items, Guid id) =>
        items.Any(item => Json.Property(item, "id").GetGuid() == id);

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_lists_users_as_a_first_page_of_25_with_each_users_fields()
    {
        var ct = TestContext.Current.CancellationToken;
        var quinn = await InsertAsync(1, "Quinn Harlow", "quinn.harlow@example.org", Role.Member, true, "driver");
        var admin = await factory.SharedAdminAsync();

        var (page, items) = await ListAsync(admin.Client, string.Empty, ct);

        Assert.Equal(1, Json.Property(page, "page").GetInt32());
        Assert.Equal(25, Json.Property(page, "pageSize").GetInt32());
        Assert.Equal(items.Count, Json.Property(page, "totalCount").GetInt32());
        ReadBack.AssertUser(Assert.Single(items, item => Json.Property(item, "id").GetGuid() == quinn.Id), quinn);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Search_finds_a_user_by_part_of_the_name_in_any_case()
    {
        var ct = TestContext.Current.CancellationToken;
        var tamsin = await InsertAsync(2, "Tamsin Okafor-Reyes", "tamsin.reyes@example.org");
        var other = await InsertAsync(3, "Victor Lamb", "victor.lamb@example.org");
        var admin = await factory.SharedAdminAsync();

        var (_, items) = await ListAsync(admin.Client, "?search=OKAFOR-REY", ct);

        Assert.True(Lists(items, tamsin.Id));
        Assert.False(Lists(items, other.Id));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Role_filter_lists_only_users_with_that_role()
    {
        var ct = TestContext.Current.CancellationToken;
        var adminRow = await InsertAsync(4, "Wren Castell", "wren.castell@example.org", Role.Admin);
        var memberRow = await InsertAsync(5, "Yusuf Arden", "yusuf.arden@example.org", Role.Member);
        var admin = await factory.SharedAdminAsync();

        var (_, items) = await ListAsync(admin.Client, "?role=Admin&pageSize=100", ct);

        Assert.True(Lists(items, adminRow.Id));
        Assert.False(Lists(items, memberRow.Id));
        Assert.All(items, item => Assert.Equal("Admin", Json.String(item, "role")));
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Active_false_lists_deactivated_users_marked_inactive_because_their_history_stays()
    {
        var ct = TestContext.Current.CancellationToken;
        var former = await InsertAsync(6, "Lucia Ferrante", "lucia.ferrante@example.org", Role.Member, active: false);
        var current = await InsertAsync(7, "Zara Pell", "zara.pell@example.org");
        var admin = await factory.SharedAdminAsync();

        var (_, items) = await ListAsync(admin.Client, "?active=false&pageSize=100", ct);

        ReadBack.AssertUser(Assert.Single(items, item => Json.Property(item, "id").GetGuid() == former.Id), former);
        Assert.False(Lists(items, current.Id));
        Assert.All(items, item => Assert.False(Json.Property(item, "active").GetBoolean()));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_gets_a_user_by_id()
    {
        var ct = TestContext.Current.CancellationToken;
        var nell = await InsertAsync(8, "Nell Garrow", "nell.garrow@example.org", Role.Member, true, "driver");
        var admin = await factory.SharedAdminAsync();

        await ReadBack.AssertUserAsync(admin.Client, nell, ct);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Admin_gets_a_deactivated_user_with_active_false()
    {
        var ct = TestContext.Current.CancellationToken;
        var former = await InsertAsync(9, "Idris Vane", "idris.vane@example.org", Role.Member, active: false);
        var admin = await factory.SharedAdminAsync();

        await ReadBack.AssertUserAsync(admin.Client, former, ct);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Unknown_user_id_is_404_naming_USER_1()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await admin.Client.GetAsync($"/api/users/{UnknownId}", ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-1", ct);
        Assert.Contains(UnknownId.ToString(), Json.String(problem, "detail"), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_listing_users_is_403_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/users", ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_reading_a_user_is_403_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync($"/api/users/{member.User.Id}", ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Reading_users_writes_no_activity_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var rhea = await InsertAsync(10, "Rhea Sutton", "rhea.sutton@example.org");
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        await ListAsync(admin.Client, string.Empty, ct);
        await ReadBack.AssertUserAsync(admin.Client, rhea, ct);

        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }
}
