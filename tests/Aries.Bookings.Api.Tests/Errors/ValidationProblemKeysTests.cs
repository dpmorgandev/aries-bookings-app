using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Errors;

/// <summary>
/// Finding F3/13 (api-contract C2.6, C8.2): a 400 shape error's <c>errors{}</c> is keyed by JSON path for a body
/// field (<c>$.reason</c>, never the C# member <c>Reason</c>), a refused body reports only the formatter's
/// <c>$.&lt;field&gt;</c> (no stray <c>request</c>), and a query error keeps its wire name (<c>pageSize</c>). Each test
/// asserts the complete key set, exactly and case-sensitively. Runs on the demo seed (data-model C10).
/// </summary>
public sealed class ValidationProblemKeysTests(SeededApiFactory factory) : IClassFixture<SeededApiFactory>
{
    /// <summary>The seed's third room (data-model C10, DemoSeed's resource 3): active at start.</summary>
    private static readonly Guid SeededRoomId = new("00000000-0000-4000-8000-200000000003");

    private static string DeactivationOf(Guid id) => $"/api/users/{id}/deactivation";

    private static string RetirementOf(Guid id) => $"/api/resources/{id}/retirement";

    private async Task<TestUser> InsertMemberAsync(int n, string name, string email)
    {
        var user = new TestUserBuilder().WithId(new Guid($"0193b2c3-0000-7000-8000-0000000131{n:d2}"))
            .WithName(name).WithEmail(email).Build();
        await factory.InsertUserAsync(user, TestContext.Current.CancellationToken);
        return user;
    }

    private async Task<TestResource> InsertRichmondAsync()
    {
        var room = new TestResourceBuilder().WithId(new Guid("0193b2c3-0000-7000-8000-000000013201"))
            .WithName("Richmond").WithLocation("Test floor 2").WithDescription("L2, 10 seats").WithSeats(10)
            .WithFeatures("Screen", "Whiteboard").Build();
        await factory.InsertResourceAsync(room, TestContext.Current.CancellationToken);
        return room;
    }

    private async Task<long> CountResourcesAsync(CancellationToken ct)
    {
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand("SELECT count(*) FROM resources", connection);
        return (long)(await command.ExecuteScalarAsync(ct))!;
    }

    private static async Task<string> ReadRawAsync(HttpClient client, string path, CancellationToken ct)
    {
        var response = await client.GetAsync(path, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await Json.ReadAsync(response, ct)).GetRawText();
    }

    /// <summary>F3-13.5: no key is a C# member name (upper-case first letter) or the body parameter's name.</summary>
    private static void AssertNoMemberOrParameterKey(System.Text.Json.JsonElement errors)
    {
        Assert.False(Problem.NamesField(errors, "request"), $"A refused body reports no 'request' key: {errors}");
        Assert.DoesNotContain(Problem.Keys(errors), key => key.Length > 0 && char.IsUpper(key[0]));
    }

    private static object RoomBodyWithoutName() => new
    {
        type = "Room",
        location = "Test floor 4",
        description = "No name given",
        seats = 4,
        features = new[] { "Screen" },
        plate = (string?)null,
    };

    // F3-13.1
    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivation_with_an_empty_body_is_400_keyed_exactly_dollar_reason_and_Grace_stays_active_with_no_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var grace = await InsertMemberAsync(1, "Grace Mbeki", "grace.mbeki@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, DeactivationOf(grace.Id), new { }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.reason");
        await ReadBack.AssertUserAsync(admin.Client, grace, ct);
        Assert.Empty(await AuditRows.ForEntityAsync(factory, grace.Id, ct));
    }

    // F3-13.2
    [Fact]
    [Trait("Rule", "USER-3")]
    public async Task Deactivation_with_a_blank_reason_is_400_keyed_exactly_dollar_reason_and_Grace_stays_active_with_no_entry()
    {
        var ct = TestContext.Current.CancellationToken;
        var grace = await InsertMemberAsync(2, "Grace Lindqvist", "grace.lindqvist@example.org");
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, DeactivationOf(grace.Id), new { reason = "   " }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.reason");
        await ReadBack.AssertUserAsync(admin.Client, grace, ct);
        Assert.Empty(await AuditRows.ForEntityAsync(factory, grace.Id, ct));
    }

    // F3-13.3 (empty body)
    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_of_the_seeded_room_with_an_empty_body_is_400_keyed_exactly_dollar_reason_and_it_stays_active()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var before = await ReadRawAsync(admin.Client, $"/api/resources/{SeededRoomId}", ct);

        var response = await Http.PostAsync(admin.Client, RetirementOf(SeededRoomId), new { }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.reason");
        Assert.Equal(before, await ReadRawAsync(admin.Client, $"/api/resources/{SeededRoomId}", ct));
        Assert.Contains("\"retired\":false", before, StringComparison.Ordinal);
    }

    // F3-13.3 (blank reason)
    [Fact]
    [Trait("Rule", "RES-2")]
    public async Task Retirement_of_the_seeded_room_with_a_blank_reason_is_400_keyed_exactly_dollar_reason_and_it_stays_active()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var before = await ReadRawAsync(admin.Client, $"/api/resources/{SeededRoomId}", ct);

        var response = await Http.PostAsync(admin.Client, RetirementOf(SeededRoomId), new { reason = "  " }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.reason");
        Assert.Equal(before, await ReadRawAsync(admin.Client, $"/api/resources/{SeededRoomId}", ct));
        Assert.Contains("\"retired\":false", before, StringComparison.Ordinal);
    }

    // F3-13.4
    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Create_user_with_an_unknown_active_field_is_400_keyed_exactly_dollar_active_with_no_request_key_and_no_user()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new { name = "X Y", email = "x.y@example.com", role = "Member", isDriver = false, active = false };

        var response = await Http.PostAsync(admin.Client, "/api/users", body, ct, idempotencyKey: "f3-13-4-unknown-active-field");

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.active");
        Assert.Equal(0, await factory.CountUsersWithEmailAsync("x.y@example.com", ct));
    }

    // F3-13.5 (no email)
    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Create_user_without_an_email_is_400_keyed_exactly_dollar_email()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();

        var response = await Http.PostAsync(admin.Client, "/api/users", new { name = "Iris Moreau", role = "Member", isDriver = false }, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        AssertNoMemberOrParameterKey(errors);
        Problem.AssertKeys(errors, "$.email");
    }

    // F3-13.5 (role Owner)
    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Create_user_with_role_Owner_is_400_keyed_exactly_dollar_role()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new { name = "Iris Moreau", email = "iris.moreau@example.org", role = "Owner", isDriver = false };

        var response = await Http.PostAsync(admin.Client, "/api/users", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        AssertNoMemberOrParameterKey(errors);
        Problem.AssertKeys(errors, "$.role");
        Assert.Equal(0, await factory.CountUsersWithEmailAsync("iris.moreau@example.org", ct));
    }

    // F3-13.5 (blank name on PUT)
    [Fact]
    [Trait("Rule", "USER-1")]
    public async Task Update_Fern_with_a_blank_name_is_400_keyed_exactly_dollar_name_and_Fern_is_unchanged()
    {
        var ct = TestContext.Current.CancellationToken;
        var fern = await InsertMemberAsync(3, "Fern Oyelaran", "fern.oyelaran@example.org");
        var admin = await factory.SharedAdminAsync();
        var body = new { name = "   ", email = fern.Email, role = "Member", isDriver = false };

        var response = await Http.PutAsync(admin.Client, $"/api/users/{fern.Id}", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        AssertNoMemberOrParameterKey(errors);
        Problem.AssertKeys(errors, "$.name");
        await ReadBack.AssertUserAsync(admin.Client, fern, ct);
    }

    // F3-13.6 (type on PUT)
    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Edit_Richmond_with_a_type_field_is_400_keyed_exactly_dollar_type_and_Richmond_is_unchanged()
    {
        var ct = TestContext.Current.CancellationToken;
        var richmond = await InsertRichmondAsync();
        var admin = await factory.SharedAdminAsync();
        var body = new
        {
            name = "Richmond",
            location = "Test floor 5",
            description = "Moved upstairs",
            seats = 12,
            features = new[] { "Screen" },
            plate = (string?)null,
            type = "Room",
        };

        var response = await Http.PutAsync(admin.Client, $"/api/resources/{richmond.Id}", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.type");
        await ReadBack.AssertResourceAsync(admin.Client, richmond, ct);
        Assert.Empty(await AuditRows.ForEntityAsync(factory, richmond.Id, ct));
    }

    // F3-13.6 (no name on POST)
    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Create_room_without_a_name_is_400_keyed_exactly_dollar_name_and_creates_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var before = await CountResourcesAsync(ct);

        var response = await Http.PostAsync(admin.Client, "/api/resources", RoomBodyWithoutName(), ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.name");
        Assert.Equal(before, await CountResourcesAsync(ct));
    }

    // F3-13.7 (type Catering)
    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Create_with_type_Catering_is_400_keyed_exactly_dollar_type_with_no_request_key()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new
        {
            name = "Tea trolley",
            type = "Catering",
            location = "Test kitchen",
            description = "Trolley by the lifts",
            seats = (int?)null,
            features = Array.Empty<string>(),
            plate = (string?)null,
        };

        var response = await Http.PostAsync(admin.Client, "/api/resources", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "$.type");
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Catering", "Tea trolley", ct));
    }

    // F3-13.7 (feature Projector)
    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task Create_room_with_feature_Projector_is_400_keyed_only_under_dollar_features_with_no_request_key()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await factory.SharedAdminAsync();
        var body = new
        {
            name = "Hornbeam",
            type = "Room",
            location = "Test floor 4",
            description = "Room with a projector",
            seats = 6,
            features = new[] { "Projector" },
            plate = (string?)null,
        };

        var response = await Http.PostAsync(admin.Client, "/api/resources", body, ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.False(Problem.NamesField(errors, "request"), $"A refused body reports no 'request' key: {errors}");
        Problem.AssertEveryKeyStartsWith(errors, "$.features");
        Assert.Equal(0, await factory.CountResourcesNamedAsync("Room", "Hornbeam", ct));
    }

    // F3-13.8 (pageSize=0). Guard: query keys are already wire names on HEAD, so this passes at red (testing C7).
    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task List_resources_with_pageSize_0_is_400_keyed_exactly_by_the_wire_name_pageSize()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/resources?pageSize=0", ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "pageSize");
    }

    // F3-13.8 (unknown query colour). Guard: passes at red, as above.
    [Fact]
    [Trait("Rule", "RES-1")]
    public async Task List_resources_with_an_unknown_query_colour_is_400_keyed_exactly_by_the_wire_name_colour()
    {
        var ct = TestContext.Current.CancellationToken;
        var member = await factory.SharedMemberAsync();

        var response = await member.Client.GetAsync("/api/resources?colour=red", ct);

        var errors = await Problem.AssertValidationAsync(response, ct);
        Problem.AssertKeys(errors, "colour");
    }
}
