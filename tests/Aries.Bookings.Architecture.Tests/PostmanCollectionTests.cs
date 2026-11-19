using System.Text.Json;
using System.Text.RegularExpressions;
using Aries.Bookings.Architecture.Tests.Support;

namespace Aries.Bookings.Architecture.Tests;

/// <summary>
/// Repository checks on <c>tests/postman/aries-bookings.postman_collection.json</c> against e2e C3's sign-in (testing C1
/// puts repository checks in Architecture.Tests). Untraited, like <see cref="CiWorkflowTests"/>: they prove no rule of
/// requirements.md (testing C2), and they are not architecture C14's A1..A12. They read source text only.
/// </summary>
public sealed partial class PostmanCollectionTests
{
    private const string CollectionPath = "tests/postman/aries-bookings.postman_collection.json";
    private const string ContractPath = "docs/contracts/e2e.md";
    private const string SignInHeader = "X-Sign-In-As";

    [GeneratedRegex(@"\.set\s*\(\s*['""`]role['""`]")]
    private static partial Regex SetsRole();

    private static JsonElement Collection()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(Solution.Root, CollectionPath)));
        return document.RootElement.Clone();
    }

    private static string ContractC3()
    {
        var text = File.ReadAllText(Path.Combine(Solution.Root, ContractPath)).ReplaceLineEndings("\n");
        var start = text.IndexOf("### C3.", StringComparison.Ordinal);
        Assert.True(start >= 0, $"{ContractPath} has no `### C3.` section.");
        var end = text.IndexOf("\n### ", start + 1, StringComparison.Ordinal);
        return end < 0 ? text[start..] : text[start..end];
    }

    private static IEnumerable<(string Path, JsonElement Item)> Items(JsonElement container, string path)
    {
        if (!container.TryGetProperty("item", out var items) || items.ValueKind != JsonValueKind.Array)
        {
            yield break;
        }

        foreach (var item in items.EnumerateArray())
        {
            var name = item.TryGetProperty("name", out var value) ? value.GetString() ?? string.Empty : string.Empty;
            var itemPath = path.Length == 0 ? name : $"{path} / {name}";
            yield return (itemPath, item);
            foreach (var child in Items(item, itemPath))
            {
                yield return child;
            }
        }
    }

    private static bool IsFolder(JsonElement item) =>
        item.TryGetProperty("item", out var items) && items.ValueKind == JsonValueKind.Array;

    private static IEnumerable<JsonElement> Headers(JsonElement item)
    {
        if (!item.TryGetProperty("request", out var request) || request.ValueKind != JsonValueKind.Object
            || !request.TryGetProperty("header", out var headers) || headers.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return [.. headers.EnumerateArray()];
    }

    private static string Str(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;

    private static string PreRequestScript(JsonElement item)
    {
        if (!item.TryGetProperty("event", out var events) || events.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var lines = new List<string>();
        foreach (var listener in events.EnumerateArray())
        {
            if (Str(listener, "listen") != "prerequest" || !listener.TryGetProperty("script", out var script)
                || !script.TryGetProperty("exec", out var exec))
            {
                continue;
            }

            if (exec.ValueKind == JsonValueKind.String)
            {
                lines.Add(exec.GetString() ?? string.Empty);
            }
            else if (exec.ValueKind == JsonValueKind.Array)
            {
                lines.AddRange(exec.EnumerateArray().Select(line => line.GetString() ?? string.Empty));
            }
        }

        return string.Join("\n", lines);
    }

    [Fact]
    public void Every_collection_variable_is_named_in_e2e_C3()
    {
        var collection = Collection();
        var c3 = ContractC3();
        Assert.True(collection.TryGetProperty("variable", out var variables) && variables.ValueKind == JsonValueKind.Array,
            $"{CollectionPath} has no top-level `variable` array.");

        var keys = variables.EnumerateArray().Select(variable => Str(variable, "key")).ToList();
        var unnamed = keys.Where(key => !c3.Contains($"`{key}`", StringComparison.Ordinal)).ToList();

        Assert.True(unnamed.Count == 0,
            $"{CollectionPath} has variables that e2e C3 ({ContractPath}) does not name in backticks: {string.Join(", ", unnamed)}. Name each in C3's Variables bullet, or drop it from the collection.");
    }

    [Fact]
    public void Every_X_Sign_In_As_header_is_disabled_and_names_Admin_or_Member()
    {
        var wrong = new List<string>();
        foreach (var (path, item) in Items(Collection(), string.Empty))
        {
            foreach (var header in Headers(item))
            {
                var key = Str(header, "key");
                if (!key.Equals(SignInHeader, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var disabled = header.TryGetProperty("disabled", out var flag) && flag.ValueKind == JsonValueKind.True;
                var value = Str(header, "value");
                if (key != SignInHeader || !disabled || value is not ("Admin" or "Member"))
                {
                    wrong.Add($"`{path}`: key `{key}`, disabled {disabled.ToString().ToLowerInvariant()}, value `{value}`");
                }
            }
        }

        Assert.True(wrong.Count == 0,
            $"e2e C3 wants every `{SignInHeader}` header disabled (never sent; the collection script reads it) with the value Admin or Member, spelled `{SignInHeader}` as the script matches it. Wrong in {CollectionPath}: {string.Join(" · ", wrong)}");
    }

    [Fact]
    public void No_folder_pre_request_script_sets_role()
    {
        var setters = Items(Collection(), string.Empty)
            .Where(entry => IsFolder(entry.Item) && SetsRole().IsMatch(PreRequestScript(entry.Item)))
            .Select(entry => entry.Path)
            .ToList();

        Assert.True(setters.Count == 0,
            $"e2e C3: no folder script sets `role`, because Postman runs the collection's pre-request script first and it has already picked the token. Folders in {CollectionPath} that set it: {string.Join(", ", setters)}. Pin a request with a disabled `{SignInHeader}` header instead.");
    }
}
