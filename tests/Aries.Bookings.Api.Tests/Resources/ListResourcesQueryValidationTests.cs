using System.Net;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Resources;

/// <summary>
/// API-3 on <c>GET /api/resources</c>: bad enums, integer enums, unknown query parameters and an out-of-range page
/// are 400 shape errors (api-contract C2.6); <c>pageSize</c> runs 1..100 and <c>page</c> starts at 1 (C9).
/// </summary>
public sealed class ListResourcesQueryValidationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<HttpResponseMessage> GetAsMemberAsync(string query)
    {
        var member = await factory.SignInAs(Role.Member);
        return await member.Client.GetAsync("/api/resources" + query, TestContext.Current.CancellationToken);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Unknown_type_name_is_400_naming_type()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAsMemberAsync("?type=Boat");

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "type"), $"errors{{}} should name type: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Integer_type_value_is_400()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAsMemberAsync("?type=1");

        await Problem.AssertValidationAsync(response, ct);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Unknown_query_parameter_is_400_naming_it()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAsMemberAsync("?colour=red");

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "colour"), $"errors{{}} should name colour: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Page_size_101_is_400()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAsMemberAsync("?pageSize=101");

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "pageSize"), $"errors{{}} should name pageSize: {errors}");
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Page_size_100_is_allowed()
    {
        var response = await GetAsMemberAsync("?pageSize=100");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Page_size_0_is_400()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAsMemberAsync("?pageSize=0");

        await Problem.AssertValidationAsync(response, ct);
    }

    [Fact]
    [Trait("Rule", "API-3")]
    public async Task Page_0_is_400()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await GetAsMemberAsync("?page=0");

        var errors = await Problem.AssertValidationAsync(response, ct);
        Assert.True(Problem.NamesField(errors, "page"), $"errors{{}} should name page: {errors}");
    }
}
