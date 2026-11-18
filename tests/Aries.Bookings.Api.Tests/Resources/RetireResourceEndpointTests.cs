using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// <c>POST /api/resources/{id}/retirement</c> <c>{reason}</c> (api-contract C8.3, C5.2): Admin only; 200
/// <c>{resource, affectedBookings}</c>; a second retirement is 409 RES-2; nothing is deleted. The reason is required
/// for retirements (AUDIT-1) and lands on the <c>resource.retired</c> entry.
/// </summary>
public sealed class RetireResourceEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid UnknownId = new("0193b2c3-0000-7000-8000-000000002399");

    private static string RetirementOf(Guid id) => $"/api/resources/{id}/retirement";

    private async Task<TestResource> InsertAsync(int n, string name, DateTimeOffset? retiredAt = null)
    {
        var builder = new TestResourceBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000023{n:d2}")).WithName(name);
        var resource = (retiredAt is { } at ? builder.Retired(at) : builder).Build();
        await factory.InsertResourceAsync(resource, TestContext.Current.CancellationToken);
        return resource;
    }

    private static bool Lists(IReadOnlyList<JsonElement> items, Guid id) =>
        items.Any(item => Json.Property(item, "id").GetGuid() == id);

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Admin_retires_a_room_200_with_the_retired_resource_and_its_affected_bookings_and_reads_it_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(1, "Larch");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, RetirementOf(room.Id), new { reason = "Floor closing" }, ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Json.ReadAsync(response, ct);
        var expected = room with { IsRetired = true, RetiredAt = TestClock.Now };
        ReadBack.AssertResource(Json.Property(body, "resource"), expected);
        Assert.Empty(Json.Array(body, "affectedBookings"));
        await ReadBack.AssertResourceAsync(admin.Client, expected, ct);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retired_room_leaves_the_members_list_and_stays_in_the_admins_list_with_retired()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(2, "Rowan");
        var admin = await factory.SharedAdminAsync();
        var member = await factory.SharedMemberAsync();

        var response = await Http.PostAsync(admin.Client, RetirementOf(room.Id), new { reason = "Floor closing" }, ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var memberList = await member.Client.GetAsync("/api/resources?pageSize=100", ct);
        Assert.Equal(HttpStatusCode.OK, memberList.StatusCode);
        Assert.False(Lists(Json.Array(await Json.ReadAsync(memberList, ct), "items"), room.Id));
        var adminList = await admin.Client.GetAsync("/api/resources?includeRetired=true&pageSize=100", ct);
        Assert.Equal(HttpStatusCode.OK, adminList.StatusCode);
        ReadBack.AssertListed(Json.Array(await Json.ReadAsync(adminList, ct), "items"), room with { IsRetired = true, RetiredAt = TestClock.Now });
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retiring_a_retired_resource_is_409_RES_2_naming_it()
    {
        var ct = TestContext.Current.CancellationToken;
        var retired = await InsertAsync(3, "Old Annexe", TestClock.Now.AddDays(-10));
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, RetirementOf(retired.Id), new { reason = "Floor closing" }, ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-2", ct);
        Assert.Contains("Old Annexe", Json.String(problem, "detail"), StringComparison.Ordinal);
        Problem.AssertWords(problem, SignedWords.Conflict, SignedWords.AlreadyRetired("Old Annexe"));
        await ReadBack.AssertResourceAsync(admin.Client, retired, ct);
    }

    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retiring_an_unknown_resource_is_404_naming_RES_2()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, RetirementOf(UnknownId), new { reason = "Floor closing" }, ct);

        await Problem.AssertRuleAsync(response, HttpStatusCode.NotFound, "RES-2", ct);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Retirement_without_a_reason_is_400_naming_reason_because_retirements_need_one()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(4, "Birch");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, RetirementOf(room.Id), new { }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "reason"), $"Expected an error naming reason: {errors}");
        await ReadBack.AssertResourceAsync(admin.Client, room, ct);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    public async Task Retirement_with_a_blank_reason_is_400_naming_reason()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(5, "Cedar");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, RetirementOf(room.Id), new { reason = "   " }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "reason"), $"Expected an error naming reason: {errors}");
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_records_one_resource_retired_entry_with_the_reason_and_the_resource()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(6, "Hornbeam");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, RetirementOf(room.Id), new { reason = "Refit cancelled, room let go" }, ct, fromWebApp: true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entry = await AuditRows.AssertSingleAsync(factory, room.Id, "resource.retired", "Resource", admin.User.Id, "Ui", ct);
        Assert.Equal(room.Id, entry.ResourceId);
        Assert.Equal("Refit cancelled, room let go", entry.Reason);
    }

    [Fact]
    [Trait("Rule", "AUDIT-1")]
    [Trait("Rule", "RES-2")]
    public async Task Refused_second_retirement_leaves_no_new_activity_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var retired = await InsertAsync(7, "Disused Loft", TestClock.Now.AddDays(-3));
        var admin = await factory.SharedAdminAsync();
        var before = await AuditRows.CountAsync(factory, ct);

        var response = await Http.PostAsync(admin.Client, RetirementOf(retired.Id), new { reason = "Floor closing" }, ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-2", ct);
        Problem.AssertWords(problem, SignedWords.Conflict, SignedWords.AlreadyRetired("Disused Loft"));
        Assert.Equal(before, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_retiring_a_resource_is_403_USER_2_and_it_stays_active()
    {
        var ct = TestContext.Current.CancellationToken;
        var room = await InsertAsync(8, "Rowan Annexe");
        var member = await factory.SharedMemberAsync();

        var response = await Http.PostAsync(member.Client, RetirementOf(room.Id), new { reason = "Floor closing" }, ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Forbidden, "USER-2", ct);
        Problem.AssertWords(problem, SignedWords.NotAllowed, SignedWords.WrongRole);
        await ReadBack.AssertResourceAsync(member.Client, room, ct);
    }
}
