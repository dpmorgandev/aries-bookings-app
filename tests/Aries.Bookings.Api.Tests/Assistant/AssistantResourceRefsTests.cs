using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Bug 3, items 8a and 8b (AGENT-1; assistant C2 as amended by the bug3 SPEC FIX, C12). <c>find_resources</c> returns at
/// most 20 <c>{ref, id, name, type, seats, location, features}</c>, each <c>ref</c> <c>R1…</c> valid for this
/// conversation, and its <c>features</c> as the resources route gives them, so "which rooms have a screen?" can be
/// answered. <c>propose_booking</c> takes <c>resource</c>: a ref from this conversation or the resource's id, which the
/// toolbox resolves. The model once copied a wrong 36-character id and got RES-1; a short ref avoids that. An unknown
/// ref, or one from another conversation, is the tool's <c>{ok: false}</c> with RES-1 and writes nothing.
/// <c>search_availability</c>'s C2 row gives no ref, so it is not tested for one. The rooms are this class's own,
/// found by the name <c>Refwood</c> (the list is ordered by name).
/// </summary>
public sealed class AssistantResourceRefsTests(AssistantApiFactory factory) : IClassFixture<AssistantApiFactory>
{
    private const int Class = 96;

    private static readonly string[] ItemFields = ["features", "id", "location", "name", "ref", "seats", "type"];

    private static readonly SemaphoreSlim SeedGate = new(1, 1);
    private static IReadOnlyList<TestResource>? resources;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly object FindRefwood = new { name = "Refwood", type = (string?)null };

    private static object Propose(string resource, string title) => new
    {
        resource,
        startLocal = "2026-11-26T14:00",
        endLocal = "2026-11-26T15:00",
        attendees = 2,
        title,
        catering = (object?)null,
    };

    /// <summary>Three rooms (two features, one, none) and a car, inserted once by SQL.</summary>
    private async Task<IReadOnlyList<TestResource>> ResourcesAsync()
    {
        await SeedGate.WaitAsync(Ct);
        try
        {
            if (resources is not null && factory.Services is not null && await IsSeededAsync())
            {
                return resources;
            }

            TestResource[] made =
            [
                new TestResourceBuilder().WithId(BookingApi.Id(Class, 1)).WithName("Refwood Alder").WithLocation("Floor 2")
                    .WithSeats(8).WithFeatures("Screen", "VideoConference").Build(),
                new TestResourceBuilder().WithId(BookingApi.Id(Class, 2)).WithName("Refwood Birch").WithLocation("Floor 3")
                    .WithSeats(4).WithFeatures("Whiteboard").Build(),
                new TestResourceBuilder().WithId(BookingApi.Id(Class, 3)).WithName("Refwood Cedar").WithLocation("Floor 3")
                    .WithSeats(2).WithFeatures().Build(),
                new TestResourceBuilder().WithId(BookingApi.Id(Class, 4)).WithName("Refwood Van").WithLocation("Car park")
                    .AsCar("RW24 VAN", 3).Build(),
            ];
            foreach (var resource in made)
            {
                await factory.InsertResourceAsync(resource, Ct);
            }

            resources = made;
            return made;
        }
        finally
        {
            SeedGate.Release();
        }
    }

    private async Task<bool> IsSeededAsync() => await factory.CountResourcesNamedAsync("Room", "Refwood Alder", Ct) == 1;

    private static IReadOnlyList<JsonElement> Items(JsonElement output)
    {
        Assert.True(Json.Property(output, "ok").GetBoolean(), $"Expected ok: true in {output}.");
        return AssistantApi.Items(output);
    }

    /// <summary>A <c>features</c> value as a list of names, or null when the wire holds null (a car, api-contract C9).</summary>
    private static IReadOnlyList<string>? Features(JsonElement holder)
    {
        var features = Json.Property(holder, "features");
        return features.ValueKind == JsonValueKind.Null ? null : [.. features.EnumerateArray().Select(feature => feature.GetString()!)];
    }

    /// <summary>The ref the find gave the resource with this id.</summary>
    private static string RefOf(IEnumerable<JsonElement> items, Guid id) =>
        Json.String(Assert.Single(items, item => Json.Property(item, "id").GetGuid() == id), "ref")!;

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Find_resources_gives_each_item_a_ref_R1_onwards_and_exactly_the_contract_fields()
    {
        var member = await factory.SharedMemberAsync();
        var made = await ResourcesAsync();
        factory.Model.Script(Turn.Call("resp_96_1", "call_96_1", "find_resources", FindRefwood), Turn.Text("resp_96_2", "Four found."));

        await AssistantApi.AskAsync(member.Client, "What is in Refwood?", Ct);

        var items = Items(factory.Model.ToolOutputFor("call_96_1"));
        Assert.Equal(made.Select(resource => resource.Id), items.Select(item => Json.Property(item, "id").GetGuid()));
        Assert.Equal(["R1", "R2", "R3", "R4"], items.Select(item => Json.String(item, "ref")));
        Assert.All(items, item => Assert.Equal(ItemFields, AssistantApi.Fields(item)));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Find_resources_items_list_each_resources_features_as_the_resources_route_gives_them()
    {
        var member = await factory.SharedMemberAsync();
        var made = await ResourcesAsync();
        factory.Model.Script(Turn.Call("resp_96_3", "call_96_3", "find_resources", FindRefwood), Turn.Text("resp_96_4", "Alder has a screen."));

        await AssistantApi.AskAsync(member.Client, "Which Refwood rooms have a screen?", Ct);

        var items = Items(factory.Model.ToolOutputFor("call_96_3"));
        foreach (var resource in made)
        {
            var response = await member.Client.GetAsync($"/api/resources/{resource.Id}", Ct);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var rest = Features(await Json.ReadAsync(response, Ct));
            var item = Assert.Single(items, item => Json.Property(item, "id").GetGuid() == resource.Id);
            Assert.Equal(rest, Features(item));
        }

        Assert.Equal(["Screen", "VideoConference"], Features(items[0]));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Propose_booking_with_ref_R2_proposes_the_resource_the_find_called_R2()
    {
        var member = await factory.SharedMemberAsync();
        await ResourcesAsync();
        factory.Model.Script(
            Turn.Call("resp_96_5", "call_96_5", "find_resources", FindRefwood),
            Turn.Call("resp_96_6", "call_96_6", "propose_booking", Propose("R2", "Sketching session")),
            Turn.Text("resp_96_7", "Press Confirm to book it."));

        var turn = await AssistantApi.AskAsync(member.Client, "Book the second Refwood room Thursday 14:00 for 2", Ct);

        var r2 = Assert.Single(Items(factory.Model.ToolOutputFor("call_96_5")), item => Json.String(item, "ref") == "R2");
        Assert.True(Json.Property(factory.Model.ToolOutputFor("call_96_6"), "ok").GetBoolean());
        var proposal = Assert.Single(turn.Proposals);
        Assert.Equal(Json.Property(r2, "id").GetGuid(), proposal.ResourceId);
        Assert.Equal(BookingApi.Id(Class, 2), proposal.ResourceId);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_ref_from_an_earlier_message_of_the_same_conversation_still_resolves()
    {
        var member = await factory.SharedMemberAsync();
        var made = await ResourcesAsync();
        var conversation = await AssistantApi.StartAsync(member.Client, Ct);
        factory.Model.Script(Turn.Call("resp_96_8", "call_96_8", "find_resources", FindRefwood), Turn.Text("resp_96_9", "Four found."));
        await AssistantApi.TurnAsync(member.Client, conversation, "What is in Refwood?", Ct);
        var cedarRef = RefOf(Items(factory.Model.ToolOutputFor("call_96_8")), made[2].Id);
        factory.Model.Script(
            Turn.Call("resp_96_10", "call_96_10", "propose_booking", Propose(cedarRef, "One to one")),
            Turn.Text("resp_96_11", "Press Confirm to book it."));

        var turn = await AssistantApi.TurnAsync(member.Client, conversation, "Book Cedar Thursday 14:00 for 2", Ct);

        Assert.Equal(made[2].Id, Assert.Single(turn.Proposals).ResourceId);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task Propose_booking_with_the_resources_id_as_resource_still_proposes_it()
    {
        var member = await factory.SharedMemberAsync();
        var made = await ResourcesAsync();
        factory.Model.Script(
            Turn.Call("resp_96_12", "call_96_12", "propose_booking", Propose(made[0].Id.ToString(), "Client call")),
            Turn.Text("resp_96_13", "Press Confirm to book it."));

        var turn = await AssistantApi.AskAsync(member.Client, "Book Refwood Alder Thursday 14:00 for 2", Ct);

        Assert.True(Json.Property(factory.Model.ToolOutputFor("call_96_12"), "ok").GetBoolean());
        Assert.Equal(made[0].Id, Assert.Single(turn.Proposals).ResourceId);
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task An_unknown_ref_is_ok_false_RES_1_naming_it_and_proposes_and_writes_nothing()
    {
        var member = await factory.SharedMemberAsync();
        await ResourcesAsync();
        var before = await AssistantRows.WrittenCountsAsync(factory, Ct);
        factory.Model.Script(
            Turn.Call("resp_96_14", "call_96_14", "find_resources", FindRefwood),
            Turn.Call("resp_96_15", "call_96_15", "propose_booking", Propose("R9", "Planning")),
            Turn.Text("resp_96_16", "I couldn't find that one."));

        var turn = await AssistantApi.AskAsync(member.Client, "Book the ninth Refwood room Thursday 14:00 for 2", Ct);

        var (ruleId, detail) = Assert.Single(AssistantApi.Violations(factory.Model.ToolOutputFor("call_96_15")));
        Assert.Equal("RES-1", ruleId);
        Assert.Contains("R9", detail, StringComparison.Ordinal);
        Assert.Empty(turn.Proposals);
        Assert.Equal(before, await AssistantRows.WrittenCountsAsync(factory, Ct));
    }

    [Fact]
    [Trait("Rule", "AGENT-1")]
    public async Task A_ref_from_another_conversation_does_not_resolve_and_is_ok_false_RES_1()
    {
        var member = await factory.SharedMemberAsync();
        await ResourcesAsync();
        factory.Model.Script(Turn.Call("resp_96_17", "call_96_17", "find_resources", FindRefwood), Turn.Text("resp_96_18", "Four found."));
        await AssistantApi.AskAsync(member.Client, "What is in Refwood?", Ct);
        var before = await AssistantRows.WrittenCountsAsync(factory, Ct);
        factory.Model.Script(
            Turn.Call("resp_96_19", "call_96_19", "propose_booking", Propose("R1", "Retro")),
            Turn.Text("resp_96_20", "I couldn't find that one."));

        var turn = await AssistantApi.AskAsync(member.Client, "Book R1 Thursday 14:00 for 2", Ct);

        var (ruleId, detail) = Assert.Single(AssistantApi.Violations(factory.Model.ToolOutputFor("call_96_19")));
        Assert.Equal("RES-1", ruleId);
        Assert.Contains("R1", detail, StringComparison.Ordinal);
        Assert.Empty(turn.Proposals);
        Assert.Equal(before, await AssistantRows.WrittenCountsAsync(factory, Ct));
    }
}
