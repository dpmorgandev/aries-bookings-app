using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// F3/10 (api-contract C2.8, C8.3): a duplicate room name on <c>POST /api/resources</c> and
/// <c>PUT /api/resources/{id}</c> is 409 RES-1 with exactly the signed admin-resources violation words (variant
/// resource-409), the name trimmed, and nothing is written. Runs on the demo seed (data-model C10): the rooms Thames
/// and Hampstead (seeded resource 4).
/// </summary>
public sealed class DuplicateNameProblemTests(SeededApiFactory factory) : IClassFixture<SeededApiFactory>
{
    private static readonly TestResource Hampstead = new(
        new Guid("00000000-0000-4000-8000-200000000004"), "Room", "Hampstead", "London office", "L3, 4 seats", 4, ["Screen"], null, false, null);

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Creating_a_room_named_like_a_seeded_room_is_409_RES_1_with_the_signed_title_and_detail_and_writes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SeededAdminAsync();
        var auditBefore = await AuditRows.CountAsync(factory, ct);
        var body = new
        {
            name = "Thames",
            type = "Room",
            location = "London office",
            description = "L2",
            seats = 8,
            features = new[] { "Screen" },
            plate = (string?)null,
        };

        var response = await Http.PostAsync(admin.Client, "/api/resources", body, ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-1", ct);
        Problem.AssertWords(problem, "Name already used", "A resource called Thames already exists. Choose another name.");
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Room", "Thames", ct));
        Assert.Equal(auditBefore, await AuditRows.CountAsync(factory, ct));
    }

    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Renaming_a_room_to_a_seeded_rooms_name_with_spaces_around_it_is_409_RES_1_naming_it_trimmed_and_changes_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SeededAdminAsync();
        var auditBefore = await AuditRows.CountAsync(factory, ct);
        var body = new
        {
            name = " Thames ",
            location = "London office",
            description = "L3, 4 seats",
            seats = 4,
            features = new[] { "Screen" },
            plate = (string?)null,
        };

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{Hampstead.Id}", body, ct);

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.Conflict, "RES-1", ct);
        Problem.AssertWords(problem, "Name already used", "A resource called Thames already exists. Choose another name.");
        await ReadBack.AssertResourceAsync(admin.Client, Hampstead, ct);
        Assert.Equal(1, await factory.CountResourcesNamedAsync("Room", "Thames", ct));
        Assert.Equal(auditBefore, await AuditRows.CountAsync(factory, ct));
    }
}
