using System.Text.Json;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// F2-3.1 (API-1; web-architecture C9): <c>ng serve</c>'s proxy and the API's launch profile agree on one origin,
/// <c>http://localhost:5080</c>, so <c>/api</c> calls in local development reach the API. Both files are read from
/// the directory that holds <c>Aries.Bookings.sln</c>.
/// </summary>
public sealed class LocalDevPortTests
{
    private const string ApiOrigin = "http://localhost:5080";

    private static string SolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Aries.Bookings.sln")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return directory.FullName;
    }

    private static JsonElement ReadJson(params string[] relativePath)
    {
        var path = Path.Combine([SolutionRoot(), .. relativePath]);
        Assert.True(File.Exists(path), $"Expected {string.Join('/', relativePath)} under the solution root.");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.Clone();
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public void Every_dev_proxy_target_is_http_localhost_5080_and_api_is_proxied()
    {
        var proxy = ReadJson("src", "Aries.Bookings.Web", "proxy.conf.json");

        var entries = proxy.EnumerateObject().ToList();

        Assert.Contains(entries, entry => entry.Name == "/api");
        Assert.All(entries, entry => Assert.Equal(ApiOrigin, entry.Value.GetProperty("target").GetString()));
    }

    [Fact]
    [Trait("Rule", "API-1")]
    public void Every_API_launch_profile_http_url_is_http_localhost_5080()
    {
        var settings = ReadJson("src", "Aries.Bookings.Api", "Properties", "launchSettings.json");

        var profiles = settings.GetProperty("profiles").EnumerateObject().ToList();

        Assert.NotEmpty(profiles);
        Assert.All(profiles, profile =>
        {
            var urls = profile.Value.GetProperty("applicationUrl").GetString()!
                .Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var http = Assert.Single(urls, url => url.StartsWith("http://", StringComparison.Ordinal));
            Assert.Equal(ApiOrigin, http);
        });
    }
}
