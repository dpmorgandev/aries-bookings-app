using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// <c>POST /api/users/{id}/deactivation</c> <c>{reason}</c> (api-contract C8.2, C5.2): Admin only; 200 <c>User</c> with
/// <c>active: false</c>; a second deactivation is 409 USER-3; nothing is deleted. AUDIT-1 records the reason.
/// </summary>
public sealed class DeactivateUserEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid UnknownId = new("0193b2c3-0000-7000-8000-000000001499");

    private async Task<TestUser> InsertAsync(int n, string name, string email, bool active = true)
    {
        var builder = new TestUserBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000014{n:d2}"))
            .WithName(name).WithEmail(email).WithFlags("driver");
        var user = (active ? builder : builder.Inactive()).Build();
        await factory.InsertUserAsync(user, TestContext.Current.CancellationToken);
        return user;
    }

    private static string DeactivationOf(Guid id) => $"/api/users/{id}/deactivation";

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Admin_deactivates_a_member_200_inactive_and_reads_it_back_with_every_field_kept()
    {
        var ct = TestContext.Current.CancellationToken;
        var ben = await InsertAsync(1, "Ben Ashworth", "ben.ashworth@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, DeactivationOf(ben.Id), new { reason = "Left the company" }, ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = ben with { IsActive = false };
        ReadBack.AssertUser(await Json.ReadAsync(response, ct), expected);
        await ReadBack.AssertUserAsync(admin.Client, expected, ct);
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("ben.ashworth@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivating_an_inactive_user_is_409_USER_3()
    {
        var ct = TestContext.Current.CancellationToken;
        var former = await InsertAsync(2, "Lucia Ferrante", "lucia.ferrante@example.org", active: false);
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, DeactivationOf(former.Id), new { reason = "Left the company" }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-3", ct);
    }

    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivating_an_unknown_user_is_404_naming_USER_3()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, DeactivationOf(UnknownId), new { reason = "Left the company" }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-3", ct);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "USER-3")]
    public async Task Deactivation_records_one_user_deactivated_entry_with_the_reason()
    {
        var ct = TestContext.Current.CancellationToken;
        var gil = await InsertAsync(3, "Gil Moreno", "gil.moreno@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, DeactivationOf(gil.Id), new { reason = "Contract ended" }, ct, fromWebApp: true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entry = await AuditRows.AssertSingleAsync(factory, gil.Id, "user.deactivated", "User", admin.User.Id, "Ui", ct);
        Assert.Equal("Contract ended", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "USER-3")]
    public async Task Refused_second_deactivation_leaves_no_new_activity_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var former = await InsertAsync(4, "Hana Kurz", "hana.kurz@example.org", active: false);
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(admin.Client, DeactivationOf(former.Id), new { reason = "Left the company" }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-3", ct);
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_deactivating_a_user_is_403_USER_2_and_the_user_stays_active()
    {
        var ct = TestContext.Current.CancellationToken;
        var jun = await InsertAsync(5, "Jun Takeda", "jun.takeda@example.org");
        var member = await factory.SharedMemberAsync();
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(member.Client, DeactivationOf(jun.Id), new { reason = "Left the company" }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        await ReadBack.AssertUserAsync(admin.Client, jun, ct);
    }
}
