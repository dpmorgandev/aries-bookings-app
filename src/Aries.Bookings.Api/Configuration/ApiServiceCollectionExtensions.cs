using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Aries.Bookings.Api.Errors;
using Aries.Bookings.Api.Filters;
using Aries.Bookings.Api.Serialization;
using Aries.Bookings.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace Aries.Bookings.Api.Configuration;

public static class ApiServiceCollectionExtensions
{
    private const int SignInPermitsPerMinute = 10;
    private const int DefaultIdempotencyHours = 24;
    private const long MaxRequestBodyBytes = 64 * 1024;

    /// <summary>Sections <c>Demo</c> (C9) and <c>Seed</c> (C10); a missing demo password with seeding on stops the app at boot.</summary>
    public static IServiceCollection AddDemoAndSeedOptions(this IServiceCollection services)
    {
        services.AddOptions<DemoOptions>().BindConfiguration("Demo");
        services.AddOptions<SeedOptions>().BindConfiguration("Seed").ValidateDataAnnotations().ValidateOnStart();
        return services;
    }

    /// <summary><c>Idempotency:Hours</c> (architecture C10, default 24): how long a stored response is replayed; below 1 stops the app at boot.</summary>
    public static IServiceCollection AddIdempotency(this IServiceCollection services)
    {
        services.AddScoped<IIdempotencyService, IdempotencyService>();
        services.AddSingleton(provider =>
        {
            var hours = provider.GetRequiredService<IConfiguration>().GetValue("Idempotency:Hours", DefaultIdempotencyHours);
            return hours >= 1
                ? new IdempotencyOptions(hours)
                : throw new InvalidOperationException($"Idempotency:Hours must be 1 or more, not {hours}.");
        });
        return services;
    }

    /// <summary>API-3 and api-contract C1: strict JSON (no unknown fields, no integer enums, RFC 3339 instants) and strict query strings.</summary>
    public static IServiceCollection AddStrictControllers(this IServiceCollection services)
    {
        services.AddControllers(options => options.Filters.Add<StrictQueryFilter>())
            .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = ValidationProblems.Response)
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
                options.JsonSerializerOptions.Converters.Add(new UtcDateTimeOffsetConverter());
            });
        services.Configure<KestrelServerOptions>(options => options.Limits.MaxRequestBodySize = MaxRequestBodyBytes);
        return services;
    }

    /// <summary>API-2: every 4xx and 5xx is a problem with <c>traceId</c> and <c>instance</c>; the one global exception handler.</summary>
    public static IServiceCollection AddProblemHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
            options.CustomizeProblemDetails = context => ProblemCatalog.Stamp(context.HttpContext, context.ProblemDetails));
        services.AddExceptionHandler<UnexpectedExceptionHandler>();

        // The handler logs the redacted exception itself; the middleware's own log line would carry the raw one.
        services.Configure<ExceptionHandlerOptions>(options => options.SuppressDiagnosticsCallback = _ => true);
        return services;
    }

    /// <summary>
    /// Api-contract C3.8: sign-in routes allow 10 a minute per client IP, then 429 with <c>Retry-After</c>. The E2e run
    /// signs in from one address in every test, so there (only) the limit is lifted.
    /// </summary>
    public static IServiceCollection AddSignInRateLimit(this IServiceCollection services, int permitsPerMinute = SignInPermitsPerMinute) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RateLimitPolicies.SignIn, http => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "unknown-client",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                }));
            options.OnRejected = WriteRateLimitedAsync;
        });

    private static async ValueTask WriteRateLimitedAsync(OnRejectedContext context, CancellationToken ct)
    {
        var seconds = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter)
            ? (int)Math.Ceiling(retryAfter.TotalSeconds)
            : 60;
        context.HttpContext.Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);

        var problem = ProblemCatalog.RateLimited($"Too many sign-in attempts. Wait {seconds} seconds and try again.");
        await context.HttpContext.TryWriteProblemAsync(problem);
    }
}
