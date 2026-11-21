using System.Text.Json;
using System.Text.RegularExpressions;
using Aries.Bookings.Architecture.Tests.Support;
using NetArchTest.Rules;

namespace Aries.Bookings.Architecture.Tests;

/// <summary>
/// The assistant's shape guards (assistant C1, C8; architecture C2, C10, C14 A6), beside A1..A12 and traited
/// <c>Arch</c> the same way, so rule coverage ignores them. Each first asserts that what it guards exists, so none
/// passes vacuously: only <c>Api/Assistant/OpenAiAssistantModel.cs</c> uses the OpenAI SDK (and disables OPENAI001 at
/// its top citing R5), only the Api project references the package, the key is read only in <c>Api/Assistant/</c>
/// (Program.cs names it once more, for the SecretRedactor), no settings file holds a key, and the assistant reaches
/// data through <c>I*Service</c>, never a port.
/// </summary>
public sealed partial class AssistantArchitectureTests
{
    private const string AssistantFolder = "src/Aries.Bookings.Api/Assistant/";
    private const string AdapterFile = "src/Aries.Bookings.Api/Assistant/OpenAiAssistantModel.cs";
    private const string ProgramFile = "src/Aries.Bookings.Api/Program.cs";
    private const string ApiProject = "src/Aries.Bookings.Api/Aries.Bookings.Api.csproj";
    private const string AssistantNamespace = "Aries.Bookings.Api.Assistant";

    /// <summary>A using of the SDK's namespaces, or a qualified name in them.</summary>
    [GeneratedRegex(@"^\s*(global\s+)?using\s+(static\s+)?OpenAI(\.[A-Za-z.]+)?\s*;|\bOpenAI\.(Responses|Chat|Models|Embeddings)\b|\bnew\s+OpenAIClient\b")]
    private static partial Regex SdkUse();

    /// <summary>The key's configuration name in any form: <c>OpenAI:ApiKey</c>, <c>OpenAI__ApiKey</c>, or the <c>OpenAI</c> section bound.</summary>
    [GeneratedRegex(@"OpenAI(:|__)ApiKey|GetSection\(\s*""OpenAI""\s*\)|BindConfiguration\(\s*""OpenAI""\s*\)")]
    private static partial Regex KeyRead();

    [GeneratedRegex(@"<PackageReference\s+Include=""OpenAI""")]
    private static partial Regex OpenAiPackageReference();

    private static IReadOnlyList<(string Path, int Line, string Text)> CodeLines(Regex pattern) =>
    [
        .. Solution.SourceFiles("src", "*.cs")
            .SelectMany(path => File.ReadLines(path).Select((text, index) => (Path: Solution.Relative(path), Line: index + 1, Text: text)))
            .Where(line => !line.Text.TrimStart().StartsWith("//", StringComparison.Ordinal) && pattern.IsMatch(line.Text)),
    ];

    [Fact]
    [Trait("Arch", "Assistant-C1")]
    public void Only_OpenAiAssistantModel_uses_the_OpenAI_SDK()
    {
        var uses = CodeLines(SdkUse());

        Assert.True(uses.Any(use => use.Path == AdapterFile), $"{AdapterFile} does not use the OpenAI SDK, so this guard would pass vacuously.");
        var elsewhere = uses.Where(use => use.Path != AdapterFile).Select(use => $"{use.Path}:{use.Line}").ToList();
        Assert.True(elsewhere.Count == 0, $"Only {AdapterFile} may use the OpenAI SDK (assistant C1); also used at {string.Join(", ", elsewhere)}.");
    }

    [Fact]
    [Trait("Arch", "Assistant-C1")]
    public void OpenAiAssistantModel_disables_OPENAI001_at_its_top_with_a_comment_citing_R5()
    {
        var path = Path.Combine(Solution.Root, AdapterFile);
        Assert.True(File.Exists(path), $"{AdapterFile} is missing.");
        var top = File.ReadLines(path).TakeWhile(line => !line.TrimStart().StartsWith("namespace", StringComparison.Ordinal)).ToList();

        Assert.Contains(top, line => line.Trim() == "#pragma warning disable OPENAI001"
            || line.Trim().StartsWith("#pragma warning disable OPENAI001 ", StringComparison.Ordinal));
        Assert.Contains(top, line => line.TrimStart().StartsWith("//", StringComparison.Ordinal) && line.Contains("R5", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Arch", "Assistant-C1")]
    public void Only_the_Api_project_references_the_OpenAI_package_and_assembly()
    {
        var projects = Directory.EnumerateFiles(Path.Combine(Solution.Root, "src"), "*.csproj", SearchOption.AllDirectories)
            .Select(path => (Path: Solution.Relative(path), Text: File.ReadAllText(path)))
            .ToList();

        Assert.Contains(projects, project => project.Path == ApiProject && OpenAiPackageReference().IsMatch(project.Text));
        var others = projects.Where(project => project.Path != ApiProject && OpenAiPackageReference().IsMatch(project.Text)).Select(project => project.Path).ToList();
        Assert.True(others.Count == 0, $"Only the Api references OpenAI (assistant C1.2); also: {string.Join(", ", others)}.");
        foreach (var assembly in new[] { Solution.Domain, Solution.Services, Solution.Persistence })
        {
            Assert.DoesNotContain("OpenAI", Solution.ReferencedAssemblyNames(assembly));
        }
    }

    [Fact]
    [Trait("Arch", "Assistant-C8")]
    public void The_OpenAI_key_is_read_only_in_Api_Assistant()
    {
        var reads = CodeLines(KeyRead());

        Assert.True(reads.Any(read => read.Path.StartsWith(AssistantFolder, StringComparison.Ordinal)),
            $"Nothing under {AssistantFolder} reads the OpenAI key, so this guard would pass vacuously.");

        // Architecture C10: SecretRedactor replaces every configured secret, so Program.cs names the key once more, in the
        // redactor's list of secrets (the line that also names Auth:SigningKey). Any other read is outside Api/Assistant/.
        var outside = reads
            .Where(read => !read.Path.StartsWith(AssistantFolder, StringComparison.Ordinal))
            .Where(read => !(read.Path == ProgramFile && read.Text.Contains("\"Auth:SigningKey\"", StringComparison.Ordinal)))
            .Select(read => $"{read.Path}:{read.Line}")
            .ToList();
        Assert.True(outside.Count == 0, $"The OpenAI key is read only in {AssistantFolder} (architecture C10); also read at {string.Join(", ", outside)}.");
    }

    [Fact]
    [Trait("Arch", "Assistant-C8")]
    public void No_settings_file_holds_an_OpenAI_key()
    {
        var files = Directory.EnumerateFiles(Path.Combine(Solution.Root, "src", "Aries.Bookings.Api"), "appsettings*.json").ToList();
        Assert.NotEmpty(files);

        foreach (var file in files)
        {
            using var document = JsonDocument.Parse(File.ReadAllText(file));
            if (document.RootElement.TryGetProperty("OpenAI", out var section) && section.TryGetProperty("ApiKey", out var key))
            {
                Assert.True(key.ValueKind == JsonValueKind.Null || key.GetString() is "",
                    $"{Solution.Relative(file)} holds an OpenAI:ApiKey; the key lives in user-secrets and Render only (assistant C8.1).");
            }
        }
    }

    [Fact]
    [Trait("Arch", "Assistant-C1")]
    public void The_assistant_reaches_data_through_IService_and_never_a_port()
    {
        var services = Solution.LoadableTypes(Solution.Services)
            .Where(type => type.IsInterface && type.IsPublic && type.Namespace == "Aries.Bookings.Services"
                && type.Name.StartsWith('I') && type.Name.EndsWith("Service", StringComparison.Ordinal))
            .Select(type => type.FullName!)
            .ToArray();
        Assert.NotEmpty(services);

        var callers = Types.InAssembly(Solution.Api).That().ResideInNamespace(AssistantNamespace).And().HaveDependencyOnAny(services).GetTypes();
        Assert.True(callers.Any(), $"No type in {AssistantNamespace} calls an I*Service, so the port check below would inspect nothing that reaches data.");

        var result = Types.InAssembly(Solution.Api).That().ResideInNamespace(AssistantNamespace)
            .ShouldNot().HaveDependencyOnAny("Aries.Bookings.Services.Ports", "Aries.Bookings.Persistence", "Microsoft.EntityFrameworkCore")
            .GetResult();
        Assert.True(result.IsSuccessful, $"The assistant reaches data only through I*Service (AGENT-2, A6): {string.Join(", ", result.FailingTypes?.Select(type => type.FullName) ?? [])}");
    }
}
