using System.Text;
using Microsoft.AspNetCore.Hosting;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// F3-1.1 / F3-1.2 (web-architecture C10): the host's web root is a temporary folder holding a built-app stand-in:
/// <c>index.html</c> with <c>&lt;app-root&gt;</c>, a hashed-name bundle and a hashed-name stylesheet. The folder is made
/// by the factory, holds no secret, and is deleted with it.
/// </summary>
public sealed class WebRootApiFactory : ApiFactory
{
    public const string IndexHtml = "<!doctype html><html><head><title>Aries test shell</title></head><body><app-root></app-root></body></html>";
    public const string BundleFile = "main-TEST1234.js";
    public const string BundleText = "console.log('bundle')";
    public const string StylesFile = "styles-TEST1234.css";
    public const string StylesText = "body{}";

    private readonly DirectoryInfo webRoot;

    public WebRootApiFactory(PostgresFixture postgres)
        : base(postgres)
    {
        webRoot = Directory.CreateTempSubdirectory("aries-webroot-");
        File.WriteAllBytes(Path.Combine(webRoot.FullName, "index.html"), Encoding.UTF8.GetBytes(IndexHtml));
        File.WriteAllBytes(Path.Combine(webRoot.FullName, BundleFile), Encoding.UTF8.GetBytes(BundleText));
        File.WriteAllBytes(Path.Combine(webRoot.FullName, StylesFile), Encoding.UTF8.GetBytes(StylesText));
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseWebRoot(webRoot.FullName);
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        if (webRoot.Exists)
        {
            webRoot.Delete(recursive: true);
        }
    }
}
