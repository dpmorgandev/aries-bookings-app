using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Writes with the headers the contract names: <c>Idempotency-Key</c> (C11) and the web app's <c>X-Client: web</c> (C3.6).</summary>
public static class Http
{
    public const string IdempotencyKey = "Idempotency-Key";
    public const string Replayed = "Idempotent-Replayed";

    public static Task<HttpResponseMessage> SendJsonAsync(
        HttpClient client, HttpMethod method, string path, object body, CancellationToken ct,
        string? idempotencyKey = null, bool fromWebApp = false)
    {
        var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body) };
        if (idempotencyKey is not null)
        {
            request.Headers.Add(IdempotencyKey, idempotencyKey);
        }

        if (fromWebApp)
        {
            request.Headers.Add("X-Client", "web");
        }

        return client.SendAsync(request, ct);
    }

    /// <summary>
    /// Sends <paramref name="rawBody"/> exactly as written (an empty string, the text <c>null</c>, <c>[]</c>, blanks) with
    /// <c>Content-Type: application/json</c> and no charset, for bodies a serialised object can't make (F3/14).
    /// </summary>
    public static Task<HttpResponseMessage> SendRawJsonAsync(
        HttpClient client, HttpMethod method, string path, string rawBody, CancellationToken ct, string? idempotencyKey = null)
    {
        var content = new StringContent(rawBody, Encoding.UTF8);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        var request = new HttpRequestMessage(method, path) { Content = content };
        if (idempotencyKey is not null)
        {
            request.Headers.Add(IdempotencyKey, idempotencyKey);
        }

        return client.SendAsync(request, ct);
    }

    public static Task<HttpResponseMessage> PostAsync(
        HttpClient client, string path, object body, CancellationToken ct, string? idempotencyKey = null, bool fromWebApp = false) =>
        SendJsonAsync(client, HttpMethod.Post, path, body, ct, idempotencyKey, fromWebApp);

    public static Task<HttpResponseMessage> PutAsync(HttpClient client, string path, object body, CancellationToken ct) =>
        SendJsonAsync(client, HttpMethod.Put, path, body, ct);

    /// <summary>The <c>Location</c> header's path, whether the API writes it absolute or relative.</summary>
    public static string? LocationPath(HttpResponseMessage response) =>
        response.Headers.Location is not { } location ? null
        : location.IsAbsoluteUri ? location.AbsolutePath
        : location.OriginalString;

    public static bool IsReplay(HttpResponseMessage response) =>
        response.Headers.TryGetValues(Replayed, out var values) && values.Contains("true", StringComparer.OrdinalIgnoreCase);
}
