using Aries.Bookings.Api.Errors;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Aries.Bookings.Api.Auth;

/// <summary>Writes the JWT handler's 401 and 403 as problem details naming USER-2 (api-contract C3.4).</summary>
internal sealed class BearerProblemEvents : JwtBearerEvents
{
    public BearerProblemEvents()
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();
            context.Response.Headers.WWWAuthenticate = JwtBearerDefaults.AuthenticationScheme;
            await context.HttpContext.TryWriteProblemAsync(
                ProblemCatalog.Unauthenticated("Sign in to continue; your session may have expired."));
        };
        OnForbidden = async context => await context.HttpContext.TryWriteProblemAsync(ProblemCatalog.RoleNotAllowed());
    }
}
