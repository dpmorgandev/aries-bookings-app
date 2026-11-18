using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// <c>PUT /api/users/{id}</c> <c>{name, email, role, isDriver}</c> (api-contract C8.2): Admin only; 200 <c>User</c>; 409
/// USER-1 for another user's email; 404 unknown id. One <c>user.updated</c> AUDIT-1 entry per change, none when refused.
/// </summary>
public sealed class UpdateUserEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid UnknownId = new("0193b2c3-0000-7000-8000-000000001399");

    private static object Body(string name, string email, string role = "Member", bool isDriver = false) =>
        new { name, email, role, isDriver };

    private async Task<TestUser> InsertAsync(int n, string name, string email)
    {
        var user = new TestUserBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000013{n:d2}"))
            .WithName(name).WithEmail(email).Build();
        await factory.InsertUserAsync(user, TestContext.Current.CancellationToken);
        return user;
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_replaces_name_email_role_and_driver_flag_200_and_reads_it_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var ines = await InsertAsync(1, "Ines Okoro", "ines.okoro@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/users/{ines.Id}", Body("Ines Okoro-Hale", "Ines.Hale@Example.org", "Admin", isDriver: true), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = ines with { Name = "Ines Okoro-Hale", Email = "ines.hale@example.org", Role = Role.Admin, Flags = ["driver"] };
        ReadBack.AssertUser(await Json.ReadAsync(response, ct), expected);
        await ReadBack.AssertUserAsync(admin.Client, expected, ct);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Keeping_the_users_own_email_in_another_case_is_200()
    {
        var ct = TestContext.Current.CancellationToken;
        var tobias = await InsertAsync(2, "Tobias Reed", "tobias.reed@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/users/{tobias.Id}", Body("Tobias Reed", "TOBIAS.REED@example.org", isDriver: true), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await ReadBack.AssertUserAsync(admin.Client, tobias with { Flags = ["driver"] }, ct);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Email_of_another_user_is_409_USER_1_naming_the_email_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var ana = await InsertAsync(3, "Ana Morrow", "ana.morrow@example.org");
        await InsertAsync(4, "Petra Lind", "petra.lind@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/users/{ana.Id}", Body("Ana Morrow", "Petra.Lind@example.org"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Assert.Contains("petra.lind@example.org", Json.String(problem, "detail"), StringComparison.OrdinalIgnoreCase);
        await ReadBack.AssertUserAsync(admin.Client, ana, ct);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Unknown_user_id_is_404_naming_USER_1()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/users/{UnknownId}", Body("Nobody Here", "nobody.here@example.org"), ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "USER-1", ct);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Update_records_one_user_updated_entry_with_the_name_before_and_after()
    {
        var ct = TestContext.Current.CancellationToken;
        var cora = await InsertAsync(5, "Cora Blyth", "cora.blyth@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(admin.Client, $"/api/users/{cora.Id}", Body("Cora Blyth-Owen", "cora.blyth@example.org"), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entry = await AuditRows.AssertSingleAsync(factory, cora.Id, "user.updated", "User", admin.User.Id, "Api", ct);
        Assert.Equal("Cora Blyth", entry.Before("name"));
        Assert.Equal("Cora Blyth-Owen", entry.After("name"));
        Assert.False(entry.Records("email"), "An unchanged field is not recorded as a change.");
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "USER-1")]
    public async Task Refused_update_leaves_no_activity_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var dev = await InsertAsync(6, "Dev Anand", "dev.anand@example.org");
        await InsertAsync(7, "Elsa Stone", "elsa.stone@example.org");
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PutAsync(admin.Client, $"/api/users/{dev.Id}", Body("Dev Anand", "elsa.stone@example.org"), ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_updating_a_user_is_403_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await Http.PutAsync(member.Client, $"/api/users/{member.User.Id}", Body("Promoted Me", member.User.Email, "Admin"), ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Update_with_an_unknown_field_is_400_naming_it()
    {
        var ct = TestContext.Current.CancellationToken;
        var fern = await InsertAsync(8, "Fern Achebe", "fern.achebe@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PutAsync(
            admin.Client, $"/api/users/{fern.Id}", new { name = "Fern Achebe", email = "fern.achebe@example.org", role = "Member", isDriver = false, active = false }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "active"), $"Expected an error naming active: {errors}");
    }
}
