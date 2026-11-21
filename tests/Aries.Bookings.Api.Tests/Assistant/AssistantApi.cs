using System.Net;
using System.Text.Json;
using Aries.Bookings.Api.Tests.Support;
using Npgsql;

namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Assistant C6's <c>Proposal</c> on the wire: <c>{id, kind, summary, resourceId, start, end, attendees, bookingId,
/// status, expiresAt}</c>. <see cref="Fields"/> is every property it carries.
/// </summary>
public sealed record WireProposal(
    Guid Id,
    string? Kind,
    string? Summary,
    Guid? ResourceId,
    string? Start,
    string? End,
    int? Attendees,
    Guid? BookingId,
    string? Status,
    string? ExpiresAt,
    IReadOnlyList<string> Fields)
{
    public static WireProposal From(JsonElement proposal) => new(
        Json.Property(proposal, "id").GetGuid(),
        Json.String(proposal, "kind"),
        Json.String(proposal, "summary"),
        AssistantApi.GuidOrNull(proposal, "resourceId"),
        Json.String(proposal, "start"),
        Json.String(proposal, "end"),
        Json.Property(proposal, "attendees") is { ValueKind: JsonValueKind.Number } attendees ? attendees.GetInt32() : null,
        AssistantApi.GuidOrNull(proposal, "bookingId"),
        Json.String(proposal, "status"),
        Json.String(proposal, "expiresAt"),
        AssistantApi.Fields(proposal));
}

/// <summary>
/// Assistant C6's <c>Citation</c>: <c>{ref, kind: ActivityEntry | UtilisationRow, id, label}</c>. <see cref="IdText"/>
/// is the id as text: an activity entry's id is its number (api-contract C8.8), a utilisation row's its resource id.
/// </summary>
public sealed record WireCitation(string? Ref, string? Kind, string IdText, string? Label, IReadOnlyList<string> Fields)
{
    public static WireCitation From(JsonElement citation) => new(
        Json.String(citation, "ref"),
        Json.String(citation, "kind"),
        AssistantApi.IdText(Json.Property(citation, "id")),
        Json.String(citation, "label"),
        AssistantApi.Fields(citation));
}

/// <summary>Assistant C6's <c>AssistantTurn</c>: <c>{conversationId, reply, proposals, uiActions, citations}</c>.</summary>
public sealed record WireTurn(
    Guid ConversationId,
    string? Reply,
    IReadOnlyList<WireProposal> Proposals,
    IReadOnlyList<JsonElement> UiActions,
    IReadOnlyList<WireCitation> Citations,
    IReadOnlyList<string> Fields)
{
    public static WireTurn From(JsonElement turn) => new(
        Json.Property(turn, "conversationId").GetGuid(),
        Json.String(turn, "reply"),
        [.. Json.Array(turn, "proposals").Select(WireProposal.From)],
        Json.Array(turn, "uiActions"),
        [.. Json.Array(turn, "citations").Select(WireCitation.From)],
        AssistantApi.Fields(turn));

    /// <summary>The UI actions of one <c>type</c> (assistant C7), in order.</summary>
    public IReadOnlyList<JsonElement> Actions(string type) =>
        [.. UiActions.Where(action => Json.String(action, "type") == type)];
}

/// <summary>Testing C2's shared helpers for assistant C6's routes.</summary>
public static class AssistantApi
{
    public const string StatusPath = "/api/assistant/status";
    public const string ConversationsPath = "/api/assistant/conversations";
    public const string UnavailableType = "/problems/assistant-unavailable";
    public const string DailyCapType = "/problems/assistant-daily-cap";
    public const string TurnLimitType = "/problems/assistant-turn-limit";
    public const string RateLimitedType = "/problems/rate-limited";

    /// <summary>Assistant C8.3: the detail of a 503 when OpenAI fails.</summary>
    public const string OpenAiUnreachableDetail = "The assistant couldn't reach OpenAI just now; the rest of the app works.";

    /// <summary>Assistant C9: the reply when a message used its 6 model calls.</summary>
    public const string RoundsUsedReply = "I couldn't finish that — try a narrower request.";

    /// <summary>Assistant C5.4: the 409 AGENT-3 words for a proposal that is no longer open.</summary>
    public const string NoLongerOpen = "This proposal is no longer open";

    public static readonly string[] TurnFields = ["citations", "conversationId", "proposals", "reply", "uiActions"];

    public static readonly string[] ProposalFields =
        ["attendees", "bookingId", "end", "expiresAt", "id", "kind", "resourceId", "start", "status", "summary"];

    public static readonly string[] CitationFields = ["id", "kind", "label", "ref"];

    /// <summary>Assistant C2's member tools (M), in its table's order; an admin gets these and the three admin tools.</summary>
    public static readonly string[] MemberTools =
    [
        "search_availability", "find_resources", "list_my_bookings", "propose_booking", "propose_booking_change",
        "propose_cancellation", "search_activity",
    ];

    public static string MessagesPath(Guid conversationId) => $"/api/assistant/conversations/{conversationId}/messages";

    public static string ConfirmationPath(Guid proposalId) => $"/api/assistant/proposals/{proposalId}/confirmation";

    public static string RejectionPath(Guid proposalId) => $"/api/assistant/proposals/{proposalId}/rejection";

    public static IReadOnlyList<string> Fields(JsonElement element) =>
        [.. element.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal)];

    public static Guid? GuidOrNull(JsonElement element, string name) =>
        Json.Property(element, name) is { ValueKind: JsonValueKind.String } value ? value.GetGuid() : null;

    /// <summary>A JSON id as text, whether written as a number or a string.</summary>
    public static string IdText(JsonElement id) => id.ValueKind == JsonValueKind.String ? id.GetString()! : id.GetRawText();

    /// <summary><c>POST /api/assistant/conversations</c> (no body): asserts the 201 and returns the body.</summary>
    public static async Task<JsonElement> StartBodyAsync(HttpClient client, CancellationToken ct)
    {
        var response = await client.PostAsync(ConversationsPath, null, ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await Json.ReadAsync(response, ct);
    }

    /// <summary>Starts a conversation and returns its id.</summary>
    public static async Task<Guid> StartAsync(HttpClient client, CancellationToken ct) =>
        Json.Property(await StartBodyAsync(client, ct), "id").GetGuid();

    /// <summary><c>POST …/conversations/{id}/messages</c> <c>{text}</c>.</summary>
    public static Task<HttpResponseMessage> SendAsync(HttpClient client, Guid conversationId, string text, CancellationToken ct) =>
        Http.PostAsync(client, MessagesPath(conversationId), new { text }, ct);

    /// <summary>Sends a message, asserts the 200 and reads the <c>AssistantTurn</c>.</summary>
    public static async Task<WireTurn> TurnAsync(HttpClient client, Guid conversationId, string text, CancellationToken ct)
    {
        var response = await SendAsync(client, conversationId, text, ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WireTurn.From(await Json.ReadAsync(response, ct));
    }

    /// <summary>Starts a conversation and sends one message: the turn.</summary>
    public static async Task<WireTurn> AskAsync(HttpClient client, string text, CancellationToken ct) =>
        await TurnAsync(client, await StartAsync(client, ct), text, ct);

    /// <summary><c>POST /api/assistant/proposals/{id}/confirmation</c>, no body, with an <c>Idempotency-Key</c> when given.</summary>
    public static Task<HttpResponseMessage> ConfirmAsync(HttpClient client, Guid proposalId, CancellationToken ct, string? idempotencyKey = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, ConfirmationPath(proposalId));
        if (idempotencyKey is not null)
        {
            request.Headers.Add(Http.IdempotencyKey, idempotencyKey);
        }

        return client.SendAsync(request, ct);
    }

    /// <summary><c>POST /api/assistant/proposals/{id}/rejection</c>, no body.</summary>
    public static Task<HttpResponseMessage> RejectAsync(HttpClient client, Guid proposalId, CancellationToken ct) =>
        client.PostAsync(RejectionPath(proposalId), null, ct);

    /// <summary>A tool output's list: the output itself when it is an array, else its one array property that is not <c>violations</c> or <c>alternatives</c>.</summary>
    public static IReadOnlyList<JsonElement> Items(JsonElement output)
    {
        if (output.ValueKind == JsonValueKind.Array)
        {
            return [.. output.EnumerateArray()];
        }

        var lists = output.EnumerateObject()
            .Where(property => property.Value.ValueKind == JsonValueKind.Array && property.Name is not "violations" and not "alternatives")
            .ToList();
        var list = Assert.Single(lists);
        return [.. list.Value.EnumerateArray()];
    }

    /// <summary>A refused tool's <c>{ok: false, violations: [{ruleId, detail}]}</c> (assistant C2.1, C2.2).</summary>
    public static IReadOnlyList<(string? RuleId, string? Detail)> Violations(JsonElement output)
    {
        Assert.False(Json.Property(output, "ok").GetBoolean(), $"Expected ok: false in {output}.");
        return [.. Json.Array(output, "violations").Select(violation => (Json.String(violation, "ruleId"), Json.String(violation, "detail")))];
    }

    /// <summary>An instant as the API writes it (UTC, <c>Z</c>; api-contract C1.3).</summary>
    public static string Wire(DateTimeOffset instant) => instant.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>One <c>assistant_messages</c> row (data-model C6).</summary>
public sealed record AssistantMessageRow(Guid Id, Guid UserId, Guid ConversationId, string Text, DateTimeOffset CreatedAt);

/// <summary>
/// The assistant's tables and what a turn must leave alone, straight from SQL. Each entry point first asserts the table
/// exists, so a missing migration fails on an assertion, not an SQL error.
/// </summary>
public static class AssistantRows
{
    public static async Task InsertMessageAsync(ApiFactory factory, AssistantMessageRow row, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("assistant_messages", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "INSERT INTO assistant_messages (id, user_id, conversation_id, text, created_at) VALUES (@id, @user, @conversation, @text, @created)",
            connection);
        command.Parameters.AddWithValue("id", row.Id);
        command.Parameters.AddWithValue("user", row.UserId);
        command.Parameters.AddWithValue("conversation", row.ConversationId);
        command.Parameters.AddWithValue("text", row.Text);
        command.Parameters.AddWithValue("created", row.CreatedAt);
        await command.ExecuteNonQueryAsync(ct);
    }

    public static async Task<IReadOnlyList<AssistantMessageRow>> MessagesOfAsync(ApiFactory factory, Guid userId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("assistant_messages", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT id, user_id, conversation_id, text, created_at FROM assistant_messages WHERE user_id = @user ORDER BY created_at, id",
            connection);
        command.Parameters.AddWithValue("user", userId);
        var rows = new List<AssistantMessageRow>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(new AssistantMessageRow(
                reader.GetGuid(0), reader.GetGuid(1), reader.GetGuid(2), reader.GetString(3), reader.GetFieldValue<DateTimeOffset>(4)));
        }

        return rows;
    }

    /// <summary>Every <c>bookings</c> row and every <c>audit_entries</c> row: a messages turn must leave both unchanged (assistant C5.7).</summary>
    public static async Task<(long Bookings, long Entries)> WrittenCountsAsync(ApiFactory factory, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var bookings = new NpgsqlCommand("SELECT count(*) FROM bookings", connection);
        var bookingCount = (long)(await bookings.ExecuteScalarAsync(ct))!;
        await using var entries = new NpgsqlCommand("SELECT count(*) FROM audit_entries", connection);
        return (bookingCount, (long)(await entries.ExecuteScalarAsync(ct))!);
    }

    /// <summary>The <c>assistant_message_id</c> of each entry for the entity with this action (AUDIT-4, data-model C8).</summary>
    public static async Task<IReadOnlyList<Guid?>> MessageIdsOfEntriesAsync(ApiFactory factory, Guid entityId, string action, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("audit_entries", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT assistant_message_id FROM audit_entries WHERE entity_id = @id AND action = @action ORDER BY id", connection);
        command.Parameters.AddWithValue("id", entityId);
        command.Parameters.AddWithValue("action", action);
        var ids = new List<Guid?>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            ids.Add(reader.IsDBNull(0) ? null : reader.GetGuid(0));
        }

        return ids;
    }

    /// <summary>The ids of the active bookings on the resource, oldest first.</summary>
    public static async Task<IReadOnlyList<Guid>> ActiveBookingIdsAsync(ApiFactory factory, Guid resourceId, CancellationToken ct)
    {
        await factory.AssertTableExistsAsync("bookings", ct);
        await using var connection = await factory.OpenDatabaseAsync(ct);
        await using var command = new NpgsqlCommand(
            "SELECT id FROM bookings WHERE resource_id = @resource AND status IN ('Pending', 'Confirmed') ORDER BY created_at, id", connection);
        command.Parameters.AddWithValue("resource", resourceId);
        var ids = new List<Guid>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            ids.Add(reader.GetGuid(0));
        }

        return ids;
    }
}
