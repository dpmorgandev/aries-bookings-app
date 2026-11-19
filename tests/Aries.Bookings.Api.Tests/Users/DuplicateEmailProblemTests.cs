using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Users;

/// <summary>
/// F3/10 (api-contract C2.8, C8.2): a duplicate email on <c>POST /api/users</c> and <c>PUT /api/users/{id}</c> is 409
/// USER-1 with exactly the signed admin-users violation words (variant user-409), and nothing is written. Runs on the
/// demo seed (data-model C10): Maya Chen holds maya.chen@example.com; Ben Carter is seeded user 7.
/// </summary>
public sealed class DuplicateEmailProblemTests(SeededApiFactory factory) : IClassFixture<SeededApiFactory>
{
    private const string MayaEmail = "maya.chen@example.com";

    private static readonly TestUser BenCarter = new TestUserBuilder()
        .WithId(new Guid("00000000-0000-4000-8000-100000000007"))
        .WithName("Ben Carter")
        .WithEmail("ben.carter@example.com")
        .Build();

    private async Task<long> CountUsersAsync(CancellationToken ct)
    {
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM users", connection);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Creating_a_user_with_a_seeded_users_email_is_409_USER_1_with_the_signed_title_and_detail_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SeededAdminAsync();
        var usersBefore = await CountUsersAsync(ct);
        var auditBefore = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(
            admin.Client, "/api/users", new { name = "Grace Owusu", email = MayaEmail, role = "Member", isDriver = false }, ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Problem.AssertWords(problem, "Email already used", "maya.chen@example.com is already used by another user. Enter a different email.");
        Assert.Equal(usersBefore, await CountUsersAsync(ct));
        Assert.Equal(1, await factory.CountUsersWithEmailAsync(MayaEmail, ct));
        Assert.Equal(auditBefore, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Changing_a_users_email_to_a_seeded_users_email_is_409_USER_1_with_the_signed_title_and_detail_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SeededAdminAsync();
        var auditBefore = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PutAsync(
            admin.Client, $"/api/users/{BenCarter.Id}", new { name = "Ben Carter", email = MayaEmail, role = "Member", isDriver = false }, ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "USER-1", ct);
        Problem.AssertWords(problem, "Email already used", "maya.chen@example.com is already used by another user. Enter a different email.");
        await ReadBack.AssertUserAsync(admin.Client, BenCarter, ct);
        Assert.Equal(1, await factory.CountUsersWithEmailAsync(MayaEmail, ct));
        Assert.Equal(auditBefore, await AuditRows.CountAsync(factory, ct));
    }
}
