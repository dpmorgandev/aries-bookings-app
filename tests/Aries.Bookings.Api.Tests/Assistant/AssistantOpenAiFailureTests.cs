using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// AGENT-6 (assistant C8.1, C8.3; architecture C10; C12.2): when OpenAI fails (a 401 whose text echoes the key, a 500,
/// or no connection at all) a message is 503 <c>/problems/assistant-unavailable</c> with C8.3's words; the failure is
/// logged at Warning with its status code only, and no captured log line and no response holds the key or a piece of
/// it. The real adapter runs over <see cref="StubOpenAiTransport"/>, so this is the path a live failure takes.
/// </summary>
public sealed class AssistantOpenAiFailureTests(OpenAiTransportApiFactory factory) : IClassFixture<OpenAiTransportApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>OpenAI's 401 body, echoing the whole key (worse than the real one, which masks the middle).</summary>
    private string UnauthorizedBody() => RepositoryFiles.Read(RepositoryFiles.RecordedUnauthorized).Replace("{key}", factory.ApiKey, StringComparison.Ordinal);

    /// <summary>The key, and the parts of it a partial echo would show.</summary>
    private IReadOnlyList<string> KeyTexts() => [factory.ApiKey, factory.ApiKey[..16], factory.ApiKey[^12..]];

    private async Task<HttpResponseMessage> AskAsync(string text)
    {
        var member = await factory.SharedMemberAsync();
        var conversationId = await AssistantApi.StartAsync(member.Client, Ct);
        return await AssistantApi.SendAsync(member.Client, conversationId, text, Ct);
    }

    private async Task AssertUnavailableWithoutTheKeyAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Ct);
        var problem = await Problem.AssertAsync(response, HttpStatusCode.ServiceUnavailable, Ct);
        Assert.Equal(AssistantApi.UnavailableType, Json.String(problem, "type"));
        Assert.Equal(AssistantApi.OpenAiUnreachableDetail, Json.String(problem, "detail"));
        foreach (var piece in KeyTexts())
        {
            Assert.DoesNotContain(piece, text, StringComparison.Ordinal);
            Assert.DoesNotContain(factory.Logs.Lines, line => line.Contains(piece, StringComparison.Ordinal));
        }
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task An_OpenAI_401_echoing_the_key_is_503_and_logged_at_Warning_with_401_and_never_the_key()
    {
        factory.Transport.Reset();
        factory.Transport.RespondJson(HttpStatusCode.Unauthorized, UnauthorizedBody());

        var response = await AskAsync("Book a room for 4 tomorrow at 10");

        await AssertUnavailableWithoutTheKeyAsync(response);
        Assert.NotEmpty(factory.Transport.Sent);
        Assert.Contains(factory.Logs.Lines, line => line.StartsWith("Warning", StringComparison.Ordinal) && line.Contains("401", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task An_OpenAI_500_is_503_and_no_log_line_holds_the_key()
    {
        factory.Transport.Reset();
        factory.Transport.RespondJson(HttpStatusCode.InternalServerError,
            """{"error":{"message":"The server had an error processing your request (key """ + factory.ApiKey
            + """).","type":"server_error","param":null,"code":null}}""");

        var response = await AskAsync("Which rooms are free on Friday?");

        await AssertUnavailableWithoutTheKeyAsync(response);
        Assert.Contains(factory.Logs.Lines, line => line.StartsWith("Warning", StringComparison.Ordinal) && line.Contains("500", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Rule", "AGENT-6")]
    public async Task OpenAI_unreachable_is_503_and_the_rest_of_the_app_still_answers()
    {
        factory.Transport.Reset();
        factory.Transport.FailToConnect();

        var response = await AskAsync("Anything free at noon?");

        await AssertUnavailableWithoutTheKeyAsync(response);
        var member = await factory.SharedMemberAsync();
        Assert.Equal(HttpStatusCode.OK, (await member.Client.GetAsync("/api/resources", Ct)).StatusCode);
    }
}
