using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Background;
using Aries.Bookings.Api.Configuration;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Persistence;
using Aries.Bookings.Services;
using Aries.Bookings.Services.Ports;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddSingleton(TestOnlySettings.ClockFor(builder));
services.AddSingleton<IPasswordHasher, AspNetPasswordHasher>();
services.AddSingleton(provider => new SecretRedactor(
    new[] { "Auth:SigningKey", "OpenAI:ApiKey", "Seed:DemoPassword", "ConnectionStrings:Bookings", "ConnectionStrings:Migrations" }
        .Select(key => provider.GetRequiredService<IConfiguration>()[key])));

services.AddPersistence();
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<IDemoAccountService, DemoAccountService>();
services.AddScoped<IUserService, UserService>();
services.AddScoped<IResourceService, ResourceService>();
services.AddScoped<IBookingService, BookingService>();
services.AddScoped<IConstraintService, ConstraintService>();
services.AddScoped<ICateringService, CateringService>();
services.AddScoped<IUtilisationService, UtilisationService>();
services.AddScoped<IActivityService, ActivityService>();
services.AddScoped<IAssistantMessagesService, AssistantMessagesService>();
services.AddAssistant();
services.AddHostedService<BookingReleaseService>();

services.AddDemoAndSeedOptions();
services.AddAuth();
services.AddStrictControllers();
services.AddProblemHandling();
services.AddIdempotency();
if (builder.Environment.IsEnvironment(TestOnlySettings.E2eEnvironment))
{
    services.AddSignInRateLimit(TestOnlySettings.E2eSignInPermitsPerMinute);
}
else
{
    services.AddSignInRateLimit();
}

services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
services.Configure<ForwardedHeadersOptions>(options =>
{
    // Render's proxy sets X-Forwarded-For; without it every client shares the proxy's address and one rate limit.
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// Architecture C10: a daily cap below 1 stops the app at boot, not at the first message. The key itself is optional (AGENT-6).
_ = app.Services.GetRequiredService<AssistantOptions>();

// Architecture C11: migrate (and seed) before the app listens, so /health can't pass on a half-migrated database.
var seed = app.Services.GetRequiredService<IOptions<SeedOptions>>().Value;
await app.Services.MigrateDatabaseAsync(seed.Enabled ? seed.DemoPassword : null, CancellationToken.None);

app.UseForwardedHeaders();
app.Use(async (http, next) =>
{
    if (http.Request.Path.StartsWithSegments("/api"))
    {
        http.Response.OnStarting(() =>
        {
            http.Response.Headers.CacheControl = "no-store";
            return Task.CompletedTask;
        });
    }

    await next();
});
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapOpenApi().AllowAnonymous();
app.MapScalarApiReference("/docs").AllowAnonymous();
app.MapGet("/health", () => Results.Json(new { status = "ok" })).AllowAnonymous().ExcludeFromDescription();
app.MapHealthChecks("/health/ready").AllowAnonymous();
app.MapFallbackToFile("{*path:nonfile:regex(^(?!api(/|$)).*$)}", "index.html").AllowAnonymous();

app.Run();

public partial class Program;
