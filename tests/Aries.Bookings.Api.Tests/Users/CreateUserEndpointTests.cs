using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// <c>POST /api/users</c> (api-contract C8.2): Admin only; 201 <c>User</c> with <c>Location</c>; 409 USER-1 for an email
/// already used in any case. Each write leaves exactly one AUDIT-1 entry, a refused one none.
/// </summary>
public sealed class CreateUserEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static object Body(string name, string email, string role = "Member", bool isDriver = false) =>
        new { name, email, role, isDriver };

    private async Task<TestUser> InsertExistingAsync(int n, string name, string email, CancellationToken ct)
    {
        var user = new TestUserBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000011{n:d2}"))
            .WithName(name).WithEmail(email).Build();
        await factory.InsertUserAsync(user, ct);
        return user;
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_creates_a_driver_member_201_with_Location_and_reads_it_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Ines Okoro", "ines.okoro@example.org", isDriver: true), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        var id = Json.Property(body, "id").GetGuid();
        var expected = new TestUserBuilder().WithId(id).WithName("Ines Okoro").WithEmail("ines.okoro@example.org").WithFlags("driver").Build();
        ReadBack.AssertUser(body, expected);
        Assert.Equal($"/api/users/{id}", Http.LocationPath(response));
        await ReadBack.AssertUserAsync(admin.Client, expected, ct);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Admin_creates_an_admin_who_is_not_a_driver_and_reads_it_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Otto Brenner", "otto.brenner@example.org", "Admin"), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, ct), "id").GetGuid();
        var expected = new TestUserBuilder().WithId(id).WithName("Otto Brenner").WithEmail("otto.brenner@example.org").WithRole(Role.Admin).Build();
        await ReadBack.AssertUserAsync(admin.Client, expected, ct);
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Created_users_email_is_stored_trimmed_and_lower_cased()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Jonas Weber", "  Jonas.Weber@Example.ORG ", "Member"), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("jonas.weber@example.org", Json.String(await Json.ReadAsync(response, ct), "email"));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("jonas.weber@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Email_already_used_in_another_case_is_409_USER_1_naming_the_email()
    {
        var ct = TestContext.Current.CancellationToken;
        await InsertExistingAsync(1, "Petra Lind", "petra.lind@example.org", ct);
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Petra Lindqvist", "Petra.Lind@Example.org"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Assert.Contains("petra.lind@example.org", Json.String(problem, "detail"), StringComparison.OrdinalIgnoreCase);
        Problem.AssertWords(problem, SignedWords.EmailAlreadyUsedTitle, SignedWords.EmailAlreadyUsed("Petra.Lind@Example.org"));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync("petra.lind@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Create_records_one_user_created_entry_with_who_when_what_and_channel_Api()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Mira Sandoval", "mira.sandoval@example.org", isDriver: true), ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, ct), "id").GetGuid();
        var entry = await AuditRows.AssertSingleAsync(factory, id, "user.created", "User", admin.User.Id, "Api", ct);
        Assert.Null(entry.Before("name"));
        Assert.Equal("Mira Sandoval", entry.After("name"));
        Assert.Equal("mira.sandoval@example.org", entry.After("email"));
        Assert.Null(entry.Reason);
        Assert.Null(entry.ResourceId);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Create_from_the_web_app_records_channel_Ui()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Kai Lindgren", "kai.lindgren@example.org"), ct, fromWebApp: true);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = Json.Property(await Json.ReadAsync(response, ct), "id").GetGuid();
        await AuditRows.AssertSingleAsync(factory, id, "user.created", "User", admin.User.Id, "Ui", ct);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "USER-1")]
    public async Task Refused_create_leaves_no_activity_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        await InsertExistingAsync(2, "Sofia Brandt", "sofia.brandt@example.org", ct);
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Sofia Brandt", "SOFIA.BRANDT@example.org"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Problem.AssertWords(problem, SignedWords.EmailAlreadyUsedTitle, SignedWords.EmailAlreadyUsed("SOFIA.BRANDT@example.org"));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_creating_a_user_is_403_USER_2_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await Http.PostAsync(member.Client, "/api/users", Body("Lena Vogt", "lena.vogt@example.org"), ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
        Assert.Equal(0, await factory.CountUsersWithEmailAsync("lena.vogt@example.org", ct));
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Create_without_an_email_is_400_naming_email()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", new { name = "No Email", role = "Member", isDriver = false }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "email"), $"Expected an error naming email: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Create_with_an_unknown_role_is_400_naming_role()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", Body("Ada Quill", "ada.quill@example.org", "Owner"), ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "role"), $"Expected an error naming role: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Create_with_a_password_field_is_400_because_the_contract_takes_none()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new { name = "Ada Quill", email = "ada.quill@example.org", role = "Member", isDriver = false, password = TestSecrets.NewPassword() };

        var response = await Http.PostAsync(admin.Client, "/api/users", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "password"), $"Expected an error naming password: {errors}");
        Assert.Equal(0, await factory.CountUsersWithEmailAsync("ada.quill@example.org", ct));
    }
}
