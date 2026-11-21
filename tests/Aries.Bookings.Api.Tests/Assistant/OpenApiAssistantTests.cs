using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// The F7 assistant routes in the OpenAPI document (api-contract C7, C8.9, C10.2; assistant C6; lesson F3/12;
/// finding F7/2): each with every status assistant C6 gives it plus the 401 of api-contract C1-C5, the refusals as
/// <c>application/problem+json</c>, and no status the route never returns. The plain <see cref="ApiFactory"/> sets no
/// OpenAI key.
/// </summary>
public sealed class OpenApiAssistantTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string StatusPath = "/api/assistant/status";
    private const string ConversationsPath = "/api/assistant/conversations";
    private const string MessagesPath = "/api/assistant/conversations/{id}/messages";
    private const string ConfirmationPath = "/api/assistant/proposals/{id}/confirmation";
    private const string RejectionPath = "/api/assistant/proposals/{id}/rejection";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<JsonElement> DocumentAsync()
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json", Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await Json.ReadAsync(response, Ct);
    }

    private static JsonElement Responses(JsonElement document, string path, string method)
    {
        var paths = Json.Property(document, "paths");
        Assert.True(Json.Has(paths, path), $"OpenAPI has no path {path}.");
        var item = Json.Property(paths, path);
        Assert.True(Json.Has(item, method), $"OpenAPI has no {method.ToUpperInvariant()} {path}.");
        return Json.Property(Json.Property(item, method), "responses");
    }

    private static HashSet<string> Declared(JsonElement document, string path, string method) =>
        Responses(document, path, method).EnumerateObject().Select(response => response.Name).ToHashSet(StringComparer.Ordinal);

    private static void AssertStatuses(JsonElement document, string path, string method, params string[] statuses)
    {
        var declared = Declared(document, path, method);
        Assert.All(statuses, status => Assert.True(
            declared.Contains(status),
            $"{method.ToUpperInvariant()} {path} does not declare {status}; it declares {string.Join(", ", declared.Order(StringComparer.Ordinal))}."));
    }

    private static void AssertNotDeclared(JsonElement document, string path, string method, string status) =>
        Assert.False(
            Declared(document, path, method).Contains(status),
            $"{method.ToUpperInvariant()} {path} declares {status}, which assistant C6 never gives this route.");

    private static void AssertProblemContent(JsonElement document, string path, string method, string status)
    {
        var responses = Responses(document, path, method);
        Assert.True(Json.Has(responses, status), $"{method.ToUpperInvariant()} {path} does not declare {status}.");
        var response = Json.Property(responses, status);
        Assert.True(Json.Has(response, "content"), $"{method.ToUpperInvariant()} {path} {status} declares no content.");
        Assert.True(
            Json.Has(Json.Property(response, "content"), Problem.MediaType),
            $"{method.ToUpperInvariant()} {path} {status} does not declare {Problem.MediaType} content.");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "AGENT-6")]
    [Trait("Finding", "F7/2")]
    public async Task F7_2_1_OpenApi_lists_GET_assistant_status_with_200_and_401_and_no_503()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, StatusPath, "get", "200", "401");
        AssertProblemContent(document, StatusPath, "get", "401");
        AssertNotDeclared(document, StatusPath, "get", "503");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "AGENT-6")]
    [Trait("Finding", "F7/2")]
    public async Task F7_2_2_OpenApi_lists_POST_assistant_conversations_with_201_401_and_a_problem_json_503()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, ConversationsPath, "post", "201", "401", "503");
        AssertProblemContent(document, ConversationsPath, "post", "503");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "AGENT-1")]
    [Trait("Finding", "F7/2")]
    public async Task F7_2_3_OpenApi_lists_POST_conversation_messages_with_its_statuses_and_problem_json_refusals()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, MessagesPath, "post", "200", "400", "401", "404", "409", "429", "503");
        AssertProblemContent(document, MessagesPath, "post", "400");
        AssertProblemContent(document, MessagesPath, "post", "409");
        AssertProblemContent(document, MessagesPath, "post", "429");
        AssertProblemContent(document, MessagesPath, "post", "503");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "AGENT-3")]
    [Trait("Finding", "F7/2")]
    public async Task F7_2_4_OpenApi_lists_POST_proposal_confirmation_with_its_statuses_and_problem_json_409_and_422()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, ConfirmationPath, "post", "200", "400", "401", "404", "409", "422");
        AssertProblemContent(document, ConfirmationPath, "post", "409");
        AssertProblemContent(document, ConfirmationPath, "post", "422");
    }

    [Fact]
    [Trait("Rule", "API-1")]
    [Trait("Rule", "AGENT-3")]
    [Trait("Finding", "F7/2")]
    public async Task F7_2_5_OpenApi_lists_POST_proposal_rejection_with_200_401_404_and_a_problem_json_409_and_no_422()
    {
        var document = await DocumentAsync();

        AssertStatuses(document, RejectionPath, "post", "200", "401", "404", "409");
        AssertProblemContent(document, RejectionPath, "post", "409");
        AssertNotDeclared(document, RejectionPath, "post", "422");
    }
}
