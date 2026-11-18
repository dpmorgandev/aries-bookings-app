using System.Net;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// F2-2.1 (DATA-1; architecture C10: a missing secret stops the app at boot, not at first use). Without
/// <c>ConnectionStrings:Bookings</c> the host refuses to start, says which setting is missing, leaks no connection
/// string, and so never answers <c>/health</c> with 200.
/// </summary>
public sealed class AppConnectionStringRequiredTests(MissingAppConnectionStringApiFactory factory)
    : IClassFixture<MissingAppConnectionStringApiFactory>
{
    private static List<string> Messages(Exception error)
    {
        var messages = new List<string>();
        var pending = new Stack<Exception>([error]);
        while (pending.TryPop(out var current))
        {
            messages.Add(current.Message);
            if (current is AggregateException aggregate)
            {
                foreach (var inner in aggregate.InnerExceptions)
                {
                    pending.Push(inner);
                }
            }
            else if (current.InnerException is not null)
            {
                pending.Push(current.InnerException);
            }
        }

        return messages;
    }

    [Fact]
    [Trait("Rule", "DATA-1")]
    public void Host_without_ConnectionStrings_Bookings_refuses_to_start_naming_the_setting_and_no_connection_string()
    {
        var error = Record.Exception(() => factory.Services);

        if (error is null)
        {
            Assert.Fail("The host started without ConnectionStrings:Bookings; it must refuse at boot (architecture C10, DATA-1).");
        }

        var messages = Messages(error);
        Assert.Contains(messages, message => message.Contains("ConnectionStrings:Bookings", StringComparison.Ordinal));
        foreach (var text in factory.ConnectionStringTexts())
        {
            Assert.DoesNotContain(messages, message => message.Contains(text, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    [Trait("Rule", "DATA-1")]
    public async Task Host_without_ConnectionStrings_Bookings_never_answers_health_with_200()
    {
        var ct = TestContext.Current.CancellationToken;
        HttpClient? client = null;

        var startError = Record.Exception(() => client = factory.CreateClient());

        if (startError is not null)
        {
            return; // the host refused to start: nothing answers /health
        }

        var response = await client!.GetAsync("/health", ct);
        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }
}
