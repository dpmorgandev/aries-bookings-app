using System.Net;
using System.Net.Http.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Demo;

/// <summary>Api-contract C3.7: with <c>Demo:PickerEnabled=false</c> the two demo routes return 404.</summary>
public sealed class DemoPickerOffTests(DemoPickerOffApiFactory factory) : IClassFixture<DemoPickerOffApiFactory>
{
    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_accounts_are_404_when_the_picker_is_off()
    {
        var ct = TestContext.Current.CancellationToken;
        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000621"))
            .WithEmail("theo.marsh@example.org").WithFlags("demo").Build();
        await factory.InsertUserAsync(demoMember, ct);

        var response = await factory.CreateClient().GetAsync("/api/demo-accounts", ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Demo_sign_in_is_404_when_the_picker_is_off_even_for_a_demo_user()
    {
        var ct = TestContext.Current.CancellationToken;
        var demoMember = new TestUserBuilder().WithId(new Guid("0193b2c0-0000-7000-8000-000000000622"))
            .WithEmail("odile.frey@example.org").WithFlags("demo").Build();
        await factory.InsertUserAsync(demoMember, ct);

        var response = await factory.CreateClient().PostAsJsonAsync("/api/demo-sessions", new { userId = demoMember.Id }, ct);

        await Problem.AssertAsync(response, HttpStatusCode.NotFound, ct);
    }
}
