using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// <c>PUT /api/users/{id}</c> <c>{name, email, role, isDriver}</c> (api-contract C8.2): Admin only; 200 <c>User</c>; 409
/// USER-1 for another user's email; 404 unknown id. One <c>user.updated</c> AUDIT-1 entry per change, none when refused.
/// An admin's own change from Admin to Member is 422 USER-1; any other self-edit, and demoting another admin, is 200
/// (F3/9, C8.2). Runs on the demo seed for the seeded admin Priya Shah; refusal words per C2.8.
/// </summary>
public sealed class UpdateUserEndpointTests(SeededApiFactory factory) : IClassFixture<SeededApiFactory>
{
    private static readonly Guid UnknownId = new("0193b2c3-0000-7000-8000-000000001399");

    private static object Body(string name, string email, string role = "Member", bool isDriver = false) =>
        new { name, email, role, isDriver };

    /// <summary>The admin adds Grace Owusu as an active Admin through <c>POST /api/users</c> (the F3/9 given).</summary>
    private static async Task<TestUser> AddGraceOwusuAsAdminAsync(SignedInUser admin, CancellationToken ct)
    {
        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Grace Owusu", "grace.owusu@example.com", "Admin"), ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, ct), "id").GetGuid();
        return new TestUserBuilder().WithId(id).WithName("Grace Owusu").WithEmail("grace.owusu@example.com").WithRole(Role.Admin).Build();
    }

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
        Problem.AssertWords(problem, SignedWords.EmailAlreadyUsedTitle, SignedWords.EmailAlreadyUsed("Petra.Lind@example.org"));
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

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Problem.AssertWords(problem, SignedWords.EmailAlreadyUsedTitle, SignedWords.EmailAlreadyUsed("elsa.stone@example.org"));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_updating_a_user_is_403_USER_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await Http.PutAsync(member.Client, $"/api/users/{member.User.Id}", Body("Promoted Me", member.User.Email, "Admin"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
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

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_changing_their_own_role_to_Member_is_422_USER_1_naming_them_and_they_stay_Admin_with_no_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var priya = await factory.SeededAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PutAsync(priya.Client, $"/api/users/{priya.User.Id}", Body("Priya Shah", "priya.shah@example.com", "Member"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "USER-1", ct);
        Assert.Equal(["USER-1"], Problem.ViolationRuleIds(problem));
        Problem.AssertWords(problem, SignedWords.RuleNotMet, SignedWords.OwnDemotion("Priya Shah"));
        Assert.Equal([SignedWords.OwnDemotion("Priya Shah")], Problem.ViolationDetails(problem));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
        Assert.DoesNotContain(
            await AuditRows.ForEntityAsync(factory, priya.User.Id, ct), row => row.Action == "user.updated" && row.Records("role"));

        // Read back by hand, not with ReadBack.AssertUserAsync: the driver-flag test in this class may already have set
        // Priya's isDriver (the order of tests in a class is not fixed), so only that one field is left out.
        var read = await priya.Client.GetAsync($"/api/users/{priya.User.Id}", ct);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        var user = await Json.ReadAsync(read, ct);
        Assert.Equal(priya.User.Id, Json.Property(user, "id").GetGuid());
        Assert.Equal("Priya Shah", Json.String(user, "name"));
        Assert.Equal("priya.shah@example.com", Json.String(user, "email"));
        Assert.Equal("Admin", Json.String(user, "role"));
        Assert.True(Json.Property(user, "active").GetBoolean());
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_setting_their_own_driver_flag_and_keeping_Admin_is_200_with_one_entry_for_isDriver()
    {
        var ct = TestContext.Current.CancellationToken;
        var priya = await factory.SeededAdminAsync();
        var entriesBefore = await AuditRows.ForEntityAsync(factory, priya.User.Id, ct);

        var response = await Http.PutAsync(priya.Client, $"/api/users/{priya.User.Id}", Body("Priya Shah", "priya.shah@example.com", "Admin", isDriver: true), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = factory.PriyaShah with { Flags = [User.DemoFlag, "driver"] };
        ReadBack.AssertUser(await Json.ReadAsync(response, ct), expected);
        await ReadBack.AssertUserAsync(priya.Client, expected, ct);
        var added = (await AuditRows.ForEntityAsync(factory, priya.User.Id, ct)).Where(row => entriesBefore.All(old => old.Id != row.Id));
        var entry = Assert.Single(added);
        Assert.Equal("user.updated", entry.Action);
        Assert.Equal(priya.User.Id, entry.ActorUserId);
        Assert.Equal("Api", entry.Channel);
        Assert.Equal(factory.Clock.GetUtcNow(), entry.OccurredAt);
        Assert.Equal("false", entry.Before("isDriver"));
        Assert.Equal("true", entry.After("isDriver"));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_changing_another_admins_role_to_Member_is_200_with_one_entry_for_role()
    {
        var ct = TestContext.Current.CancellationToken;
        var priya = await factory.SeededAdminAsync();
        var grace = await AddGraceOwusuAsAdminAsync(priya, ct);

        var response = await Http.PutAsync(priya.Client, $"/api/users/{grace.Id}", Body("Grace Owusu", "grace.owusu@example.com", "Member"), ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = grace with { Role = Role.Member };
        ReadBack.AssertUser(await Json.ReadAsync(response, ct), expected);
        await ReadBack.AssertUserAsync(priya.Client, expected, ct);
        var entry = await AuditRows.AssertSingleAsync(factory, grace.Id, "user.updated", "User", priya.User.Id, "Api", ct);
        Assert.Equal("Admin", entry.Before("role"));
        Assert.Equal("Member", entry.After("role"));
    }
}
