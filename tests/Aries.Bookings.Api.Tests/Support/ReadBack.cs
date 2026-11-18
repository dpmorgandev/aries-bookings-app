using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>Testing C2's shared read-back helpers: one per resource.</summary>
public static class ReadBack
{
    /// <summary>The api-contract C9 <c>User</c> shape: {id, name, email, role, isDriver, active}.</summary>
    public static void AssertUser(JsonElement user, TestUser expected)
    {
        Assert.Equal(expected.Id, Json.Property(user, "id").GetGuid());
        Assert.Equal(expected.Name, Json.String(user, "name"));
        Assert.Equal(expected.Email, Json.String(user, "email"));
        Assert.Equal(expected.Role.ToString(), Json.String(user, "role"));
        Assert.Equal(expected.IsDriver, Json.Property(user, "isDriver").GetBoolean());
        Assert.Equal(expected.IsActive, Json.Property(user, "active").GetBoolean());
    }

    /// <summary>Reads <c>GET /api/me</c> with the client's token and compares it to the expected user.</summary>
    public static async Task AssertMeAsync(HttpClient client, TestUser expected, CancellationToken ct)
    {
        var response = await client.GetAsync("/api/me", ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertUser(await Json.ReadAsync(response, ct), expected);
    }

    /// <summary>The api-contract C9 <c>Resource</c> shape: features rooms only, plate cars only, else null.</summary>
    public static void AssertResource(JsonElement resource, TestResource expected)
    {
        Assert.Equal(expected.Id, Json.Property(resource, "id").GetGuid());
        Assert.Equal(expected.Name, Json.String(resource, "name"));
        Assert.Equal(expected.Type, Json.String(resource, "type"));
        Assert.Equal(expected.Location, Json.String(resource, "location"));
        Assert.Equal(expected.Description, Json.String(resource, "description"));
        Assert.Equal(expected.Seats, Json.Property(resource, "seats").GetInt32());
        Assert.Equal(expected.Plate, Json.String(resource, "plate"));
        Assert.Equal(expected.IsRetired, Json.Property(resource, "retired").GetBoolean());
        var features = Json.Property(resource, "features");
        if (expected.Type == "Room")
        {
            Assert.Equal(
                expected.Features.Order(StringComparer.Ordinal),
                features.EnumerateArray().Select(feature => feature.GetString()!).Order(StringComparer.Ordinal));
        }
        else
        {
            Assert.Equal(JsonValueKind.Null, features.ValueKind);
        }
    }

    /// <summary>Reads <c>GET /api/users/{id}</c> (Admin) and compares it to the expected user (testing C2's full read-back).</summary>
    public static async Task AssertUserAsync(HttpClient admin, TestUser expected, CancellationToken ct)
    {
        var response = await admin.GetAsync($"/api/users/{expected.Id}", ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertUser(await Json.ReadAsync(response, ct), expected);
    }

    /// <summary>Reads <c>GET /api/resources/{id}</c> and compares it to the expected resource (testing C2's full read-back).</summary>
    public static async Task AssertResourceAsync(HttpClient client, TestResource expected, CancellationToken ct)
    {
        var response = await client.GetAsync($"/api/resources/{expected.Id}", ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertResource(await Json.ReadAsync(response, ct), expected);
    }

    /// <summary>Finds the resource by id on one <c>GET /api/resources</c> page and compares it.</summary>
    public static void AssertListed(IReadOnlyList<JsonElement> items, TestResource expected)
    {
        var item = Assert.Single(items, candidate => Json.Property(candidate, "id").GetGuid() == expected.Id);
        AssertResource(item, expected);
    }
}
