using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>One request the adapter sent: method, path, the Authorization header and the JSON body.</summary>
public sealed record SentRequest(HttpMethod Method, string Path, string? Authorization, JsonElement Body);

/// <summary>
/// Assistant C12.4: the HTTP transport under <c>OpenAiAssistantModel</c>. It answers with queued responses (a recorded
/// Responses JSON, a 401 or 500 with OpenAI's error body, or a network failure) and records every request. With nothing
/// queued it answers the last response again, as a server would answer a retry.
/// </summary>
public sealed class StubOpenAiTransport : HttpMessageHandler
{
    private readonly ConcurrentQueue<Func<HttpResponseMessage>> queued = new();
    private readonly ConcurrentQueue<SentRequest> sent = new();
    private Func<HttpResponseMessage>? last;

    public IReadOnlyList<SentRequest> Sent => [.. sent];

    public void Reset()
    {
        queued.Clear();
        sent.Clear();
        last = null;
    }

    public void RespondJson(HttpStatusCode status, string json) => queued.Enqueue(() => new HttpResponseMessage(status)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json"),
    });

    /// <summary>The connection fails before any response (OpenAI unreachable).</summary>
    public void FailToConnect() => queued.Enqueue(() => throw new HttpRequestException("No connection could be made to the OpenAI host."));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var text = request.Content is null ? "null" : await request.Content.ReadAsStringAsync(cancellationToken);
        using (var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(text) ? "null" : text))
        {
            sent.Enqueue(new SentRequest(
                request.Method,
                request.RequestUri?.AbsolutePath ?? string.Empty,
                request.Headers.Authorization?.ToString(),
                document.RootElement.Clone()));
        }

        if (queued.TryDequeue(out var next))
        {
            last = next;
        }

        return (last ?? throw new InvalidOperationException("The stub OpenAI transport has no response queued.")).Invoke();
    }
}
