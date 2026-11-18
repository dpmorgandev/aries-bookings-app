using System.Text;
using Aries.Bookings.Api.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Aries.Bookings.Api.Auth;

public static class AuthServiceCollectionExtensions
{
    private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(1);

    /// <summary>USER-2: JWT bearer on the injected clock, every route needs a token unless it says otherwise (architecture C9).</summary>
    public static IServiceCollection AddAuth(this IServiceCollection services)
    {
        services.AddOptions<AuthOptions>().BindConfiguration("Auth").ValidateDataAnnotations().ValidateOnStart();
        services.AddOptions<DemoOptions>().BindConfiguration("Demo");
        services.AddOptions<SeedOptions>().BindConfiguration("Seed").ValidateDataAnnotations().ValidateOnStart();
        services.AddSingleton<TokenIssuer>();
        services.AddHttpContextAccessor();
        services.AddScoped<HttpActorAccessor>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.Events = new BearerProblemEvents();
        });
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<AuthOptions>, TimeProvider>(ConfigureValidation);
        services.AddAuthorizationBuilder().SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        return services;
    }

    private static void ConfigureValidation(JwtBearerOptions options, IOptions<AuthOptions> auth, TimeProvider clock) =>
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = AuthOptions.Issuer,
            ValidAudience = AuthOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.Value.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = ClockSkew,
            NameClaimType = "name",
            RoleClaimType = "role",
            LifetimeValidator = (notBefore, expires, _, _) => IsWithinLifetime(clock.GetUtcNow(), notBefore, expires),
        };

    /// <summary>The token lifetime is checked on the injected <see cref="TimeProvider"/>, so tests can move the clock.</summary>
    private static bool IsWithinLifetime(DateTimeOffset now, DateTime? notBefore, DateTime? expires) =>
        expires is not null
        && now - ClockSkew <= AsUtc(expires.Value)
        && (notBefore is null || now + ClockSkew >= AsUtc(notBefore.Value));

    private static DateTimeOffset AsUtc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
