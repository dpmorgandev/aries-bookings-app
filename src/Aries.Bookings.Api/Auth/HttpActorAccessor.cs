using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services;

namespace Aries.Bookings.Api.Auth;

/// <summary>Builds the <see cref="Actor"/> from the token's claims; the web app's <c>X-Client: web</c> header means the UI channel (architecture C8).</summary>
public sealed class HttpActorAccessor(IHttpContextAccessor accessor)
{
    private const string WebClientHeader = "X-Client";
    private const string WebClientValue = "web";

    public Actor Current
    {
        get
        {
            var http = accessor.HttpContext ?? throw new InvalidOperationException("There is no HTTP request to build an actor from.");
            var userId = Guid.Parse(http.User.FindFirst("sub")!.Value);
            var role = Enum.Parse<Role>(http.User.FindFirst("role")!.Value);
            var isWeb = http.Request.Headers[WebClientHeader] == WebClientValue;
            return new Actor(userId, role, isWeb ? Channel.Ui : Channel.Api, null);
        }
    }
}
