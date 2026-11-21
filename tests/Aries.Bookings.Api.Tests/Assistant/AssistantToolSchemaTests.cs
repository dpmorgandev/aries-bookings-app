using System.Text.Json.Nodes;
using Aries.Bookings.Api.Assistant;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C12.3 and C2: the tool definitions the model is actually sent (read from the <see cref="ModelRequest"/>
/// the scripted model recorded) equal the committed <c>assistant-tools.approved.json</c> for an admin: every schema
/// strict, <c>additionalProperties: false</c>, every property required, optional ones nullable. A Member is sent only
/// the tools marked M, each exactly as the admin gets it. Instructions are re-sent on every call (C4).
/// </summary>
public sealed class AssistantToolSchemaTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static JsonArray Approved() => JsonNode.Parse(RepositoryFiles.Read(RepositoryFiles.ApprovedTools))!.AsArray();

    /// <summary>A definition as the approved file writes it: <c>{name, description, strict, parameters}</c>.</summary>
    private static JsonObject AsApproved(ToolDefinition tool) => new()
    {
        ["name"] = tool.Name,
        ["description"] = tool.Description,
        ["strict"] = tool.Strict,
        ["parameters"] = JsonNode.Parse(tool.ParametersJson),
    };

    private async Task<IReadOnlyList<ToolDefinition>> ToolsSentToAsync(SignedInUser user)
    {
        factory.Model.Script();
        await AssistantApi.AskAsync(user.Client, "What can you do?", Ct);
        return Assert.Single(factory.Model.Requests).Tools;
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    [Trait("Rule", "AGENT-5")]
    public async Task The_tools_sent_for_an_admin_equal_the_approved_schema_file()
    {
        var admin = await factory.SharedAdminAsync();

        var tools = await ToolsSentToAsync(admin);

        var sent = new JsonArray([.. tools.Select(tool => (JsonNode)AsApproved(tool))]);
        Assert.True(JsonNode.DeepEquals(Approved(), sent),
            $"The tool definitions differ from {RepositoryFiles.ApprovedTools}. Sent:\n{sent.ToJsonString(new() { WriteIndented = true })}");
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    public async Task A_member_is_sent_only_the_M_tools_each_exactly_as_approved()
    {
        var member = await factory.SharedMemberAsync();

        var tools = await ToolsSentToAsync(member);

        Assert.Equal(AssistantApi.MemberTools, tools.Select(tool => tool.Name));
        var approved = Approved().ToDictionary(tool => tool!["name"]!.GetValue<string>(), tool => tool!);
        Assert.All(tools, tool => Assert.True(JsonNode.DeepEquals(approved[tool.Name], AsApproved(tool)), $"{tool.Name} differs from the approved file."));
    }

    [Fact]
    [Trait("Rule", "AGENT-2")]
    public async Task Every_tool_sent_is_strict_closed_and_requires_every_property()
    {
        var admin = await factory.SharedAdminAsync();

        var tools = await ToolsSentToAsync(admin);

        Assert.Equal(10, tools.Count);
        Assert.All(tools, tool =>
        {
            Assert.True(tool.Strict, $"{tool.Name} is not strict.");
            AssertClosed(tool.Name, JsonNode.Parse(tool.ParametersJson)!.AsObject());
        });
    }

    /// <summary>An object schema: <c>additionalProperties: false</c> and every property in <c>required</c>, nested objects too.</summary>
    private static void AssertClosed(string where, JsonObject schema)
    {
        Assert.False(schema["additionalProperties"]!.GetValue<bool>(), $"{where}: additionalProperties must be false.");
        var properties = schema["properties"]!.AsObject().Select(property => property.Key).Order(StringComparer.Ordinal);
        var required = schema["required"]!.AsArray().Select(name => name!.GetValue<string>()).Order(StringComparer.Ordinal);
        Assert.Equal(properties, required);
        foreach (var (name, property) in schema["properties"]!.AsObject())
        {
            if (property!["properties"] is not null)
            {
                AssertClosed($"{where}.{name}", property.AsObject());
            }
        }
    }
}
