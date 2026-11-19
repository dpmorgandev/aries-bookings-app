using System.Text.RegularExpressions;
using Aries.Bookings.Architecture.Tests.Support;

namespace Aries.Bookings.Architecture.Tests;

/// <summary>
/// Repository checks on <c>.github/workflows/ci.yml</c> against deployment C7 and C8 and e2e C4 (testing C1 puts
/// repository checks in Architecture.Tests). Untraited: they prove no rule of requirements.md (testing C2), and they
/// are not architecture C14's A1..A12 either. They read source text only, like rule coverage (testing C8).
/// </summary>
public sealed partial class CiWorkflowTests
{
    private const string WorkflowPath = ".github/workflows/ci.yml";
    private const string UiCheck = "tests/Aries.Bookings.Web.UiCheck";
    // scripts/e2e.mjs, the `npm run e2e` runner, writes each run's e2e.json, playwright-report/ and test-results/ into a
    // folder of its own under here (e2e C4: failure artefacts uploaded).
    private const string E2eRuns = "artifacts/e2e-runs";
    private const string WebFolder = "src/Aries.Bookings.Web";
    private const string PlaywrightImage = "mcr.microsoft.com/playwright:v1.65.1-noble";

    [GeneratedRegex(@"hashFiles\s*\(", RegexOptions.IgnoreCase)]
    private static partial Regex HashFilesCall();

    [GeneratedRegex(@"\$\{\{[^}]*\bsecrets\b", RegexOptions.IgnoreCase)]
    private static partial Regex SecretsExpression();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    private static YamlMapping Workflow() => WorkflowYaml.Load(Path.Combine(Solution.Root, WorkflowPath));

    private static YamlMapping Mapping(YamlNode? node, string what) =>
        Assert.IsType<YamlMapping>(node ?? throw new Xunit.Sdk.XunitException($"{WorkflowPath}: {what} is missing."));

    private static string Text(YamlNode? node) => node is YamlScalar scalar ? scalar.Value.Trim() : string.Empty;

    private static YamlMapping Jobs() => Mapping(Workflow()["jobs"], "jobs");

    private static YamlMapping Job(string name) => Mapping(Jobs()[name], $"jobs.{name}");

    private static IReadOnlyList<YamlMapping> Steps(string job) =>
        [.. Assert.IsType<YamlSequence>(Job(job)["steps"]).Items.Select(step => Assert.IsType<YamlMapping>(step))];

    private static IEnumerable<string> Scalars(YamlNode? node) => node switch
    {
        YamlScalar scalar => [scalar.Value],
        YamlSequence sequence => sequence.Items.SelectMany(Scalars),
        YamlMapping mapping => mapping.Entries.SelectMany(entry => Scalars(entry.Value)),
        _ => [],
    };

    private static string Normalised(string expression)
    {
        var text = expression.Trim();
        if (text.StartsWith("${{", StringComparison.Ordinal) && text.EndsWith("}}", StringComparison.Ordinal))
        {
            text = text[3..^2];
        }

        return Whitespace().Replace(text, " ").Trim();
    }

    /// <summary>The env a step sees: the workflow's, then the job's, then the step's own (later wins).</summary>
    private static Dictionary<string, string> EnvironmentOf(YamlMapping job, YamlMapping step)
    {
        var environment = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var level in new[] { Workflow()["env"], job["env"], step["env"] })
        {
            if (level is YamlMapping mapping)
            {
                foreach (var entry in mapping.Entries)
                {
                    environment[entry.Key] = Text(entry.Value);
                }
            }
        }

        return environment;
    }

    /// <summary>An Npgsql connection string as key/value pairs, keys case-insensitive.</summary>
    private static Dictionary<string, string> ConnectionParts(string connection) =>
        connection.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => part.Split('=', 2))
            .ToDictionary(pair => pair[0].Trim(), pair => pair.Length > 1 ? pair[1].Trim() : string.Empty, StringComparer.OrdinalIgnoreCase);

    private static string WorkingDirectory(YamlMapping job, YamlMapping step)
    {
        var own = Text(step["working-directory"]);
        if (own.Length > 0)
        {
            return own;
        }

        return job["defaults"] is YamlMapping defaults && defaults["run"] is YamlMapping run ? Text(run["working-directory"]) : string.Empty;
    }

    private static (YamlMapping Job, YamlMapping Step) E2eRunStep()
    {
        var job = Job("e2e");
        var steps = Steps("e2e").Where(step => Text(step["run"]) == "npm run e2e" && WorkingDirectory(job, step) == UiCheck).ToList();
        Assert.True(steps.Count == 1, $"jobs.e2e has {steps.Count} steps running `npm run e2e` in {UiCheck}; e2e C4 wants exactly one.");
        return (job, steps[0]);
    }

    private static Dictionary<string, string> E2eDatabase()
    {
        var (job, step) = E2eRunStep();
        var environment = EnvironmentOf(job, step);
        Assert.True(
            environment.TryGetValue("E2E_DATABASE", out var connection) && connection.Length > 0,
            "The `npm run e2e` step gets no E2E_DATABASE, so scripts/e2e.mjs falls back to `docker run`, and the Playwright container has no Docker (e2e C4).");
        return ConnectionParts(connection);
    }

    /// <summary>The first step at or after <paramref name="from"/> that matches; one step may run several commands.</summary>
    private static int IndexOfStep(IReadOnlyList<YamlMapping> steps, Func<YamlMapping, bool> match, int from)
    {
        for (var index = Math.Max(from, 0); index < steps.Count; index++)
        {
            if (match(steps[index]))
            {
                return index;
            }
        }

        return -1;
    }

    // contract: the item that owns the job's steps, named in the failure message. Deployment C8 owns api and web;
    // C8 hands the e2e job's steps to e2e C4.
    private static void AssertStepsInOrder(string job, string contract, IReadOnlyList<(string What, Func<YamlMapping, bool> Match)> expected)
    {
        var steps = Steps(job);
        var at = -1;
        var missing = new List<string>();
        foreach (var (what, match) in expected)
        {
            var found = IndexOfStep(steps, match, at);
            if (found < 0)
            {
                missing.Add(what);
            }
            else
            {
                at = found;
            }
        }

        Assert.True(missing.Count == 0, $"jobs.{job} lacks, in {contract}'s order: {string.Join(" · ", missing)}");
    }

    private static Func<YamlMapping, bool> Uses(string action) =>
        step => Text(step["uses"]).StartsWith(action + "@", StringComparison.Ordinal);

    private static Func<YamlMapping, bool> Runs(string command) =>
        step => Text(step["run"]).Split('\n').Select(line => Whitespace().Replace(line, " ").Trim()).Contains(command);

    private static Func<YamlMapping, bool> With(string action, string key, string value) =>
        step => Uses(action)(step) && step["with"] is YamlMapping with && Text(with[key]) == value;

    [Fact]
    public void Ci_runs_only_on_pushes_to_main_and_by_hand()
    {
        var on = Mapping(Workflow()["on"], "on");

        Assert.Equal(["push", "workflow_dispatch"], on.Keys.Order(StringComparer.Ordinal));
        var push = Mapping(on["push"], "on.push");
        Assert.Equal(["branches"], push.Keys);
        var branches = Assert.IsType<YamlSequence>(push["branches"]).Items.Select(Text).ToList();
        // Deployment C7: main only; its fallback, if C20 #9 fails, adds live and nothing else.
        Assert.True(
            branches.SequenceEqual(["main"]) || branches.SequenceEqual(["main", "live"]),
            $"on.push.branches is [{string.Join(", ", branches)}]; deployment C7 allows [main], or [main, live] as the C20 #9 fallback.");
    }

    [Fact]
    public void Ci_cancels_a_superseded_run_of_the_same_ref()
    {
        var concurrency = Mapping(Workflow()["concurrency"], "concurrency");

        Assert.Equal("ci-${{ github.ref }}", Text(concurrency["group"]));
        Assert.Equal("true", Text(concurrency["cancel-in-progress"]));
    }

    [Fact]
    public void Ci_has_exactly_the_api_web_and_e2e_jobs()
    {
        Assert.Equal(["api", "e2e", "web"], Jobs().Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Every_job_runs_on_ubuntu_latest()
    {
        var others = Jobs().Entries
            .Where(job => Text(Mapping(job.Value, $"jobs.{job.Key}")["runs-on"]) != "ubuntu-latest")
            .Select(job => job.Key)
            .ToList();

        Assert.True(others.Count == 0, $"Jobs not on ubuntu-latest (deployment C7, testing C12): {string.Join(", ", others)}");
    }

    [Fact]
    public void Ci_uses_no_secrets()
    {
        var text = File.ReadAllText(Path.Combine(Solution.Root, WorkflowPath));

        Assert.False(SecretsExpression().IsMatch(text), $"{WorkflowPath} reads a secret; deployment C7 and C14 say CI has none.");
    }

    [Fact]
    public void No_job_level_expression_uses_hashFiles()
    {
        // GitHub rejects hashFiles outside steps ("a workflow file issue"), so no job of the run starts at all.
        var offenders = Jobs().Entries
            .SelectMany(job => Mapping(job.Value, $"jobs.{job.Key}").Entries
                .Where(entry => entry.Key != "steps")
                .Where(entry => Scalars(entry.Value).Any(value => HashFilesCall().IsMatch(value)))
                .Select(entry => $"jobs.{job.Key}.{entry.Key}"))
            .ToList();

        Assert.True(offenders.Count == 0, $"hashFiles is only allowed inside steps; found at job level in: {string.Join(", ", offenders)}");
    }

    [Fact]
    public void E2e_job_runs_only_on_pushes_to_main()
    {
        var condition = Normalised(Text(Job("e2e")["if"]));

        Assert.DoesNotContain("||", condition, StringComparison.Ordinal);
        var terms = condition.Split("&&", StringSplitOptions.TrimEntries).Select(term => term.Replace(" == ", "==", StringComparison.Ordinal)).ToList();
        Assert.True(
            terms.Contains("github.event_name=='push'") && terms.Contains("github.ref=='refs/heads/main'"),
            $"jobs.e2e.if is `{condition}`; e2e C4 wants it on pushes to main only: github.event_name == 'push' && github.ref == 'refs/heads/main' (not a workflow_dispatch run, not another branch).");
    }

    [Fact]
    public void E2e_job_runs_in_the_pinned_Playwright_container()
    {
        var container = Job("e2e")["container"];
        var image = container is YamlMapping mapping ? Text(mapping["image"]) : Text(container);

        Assert.Equal(PlaywrightImage, image);
    }

    [Fact]
    public void E2e_job_has_one_postgres_17_service()
    {
        var services = Mapping(Job("e2e")["services"], "jobs.e2e.services");

        var service = Assert.Single(services.Entries);
        Assert.Equal("postgres:17", Text(Mapping(service.Value, $"jobs.e2e.services.{service.Key}")["image"]));
    }

    [Fact]
    public void E2e_database_points_at_the_postgres_service_as_its_user()
    {
        var parts = E2eDatabase();
        var service = Assert.Single(Mapping(Job("e2e")["services"], "jobs.e2e.services").Entries);
        var serviceEnv = Mapping(service.Value, $"jobs.e2e.services.{service.Key}")["env"] as YamlMapping;

        // In a container job a service is reached by its label on the job's network, on its own port.
        Assert.Equal(service.Key, parts.GetValueOrDefault("Host"));
        Assert.Equal(Text(serviceEnv?["POSTGRES_USER"]), parts.GetValueOrDefault("Username"));
        Assert.True(!parts.TryGetValue("Port", out var port) || port == "5432", $"E2E_DATABASE port is {port}; the service listens on 5432.");
    }

    [Fact]
    public void E2e_database_names_no_database()
    {
        var parts = E2eDatabase();

        // scripts/e2e.mjs appends Database=e2e_<timestamp> itself, a fresh database for each run (e2e C1).
        Assert.False(parts.ContainsKey("Database"), "E2E_DATABASE carries Database=; scripts/e2e.mjs adds its own.");
    }

    [Fact]
    public void E2e_database_carries_no_password()
    {
        var parts = E2eDatabase();

        // The throwaway service trusts its private network, so nothing secret is stored (deployment C7, C14).
        Assert.False(parts.ContainsKey("Password"), "E2E_DATABASE carries a password; CI has no secrets and the service uses trust auth.");
    }

    [Fact]
    public void E2e_job_sets_up_dotnet_then_runs_npm_ci_and_npm_run_e2e_in_UiCheck()
    {
        var job = Job("e2e");

        AssertStepsInOrder("e2e", "e2e C4",
        [
            ("checkout", Uses("actions/checkout")),
            ("setup-dotnet with global-json-file: global.json", With("actions/setup-dotnet", "global-json-file", "global.json")),
            ($"npm ci in {UiCheck}", step => Runs("npm ci")(step) && WorkingDirectory(job, step) == UiCheck),
            ($"npm run e2e in {UiCheck}", step => Runs("npm run e2e")(step) && WorkingDirectory(job, step) == UiCheck),
        ]);
    }

    [Fact]
    public void E2e_job_installs_the_web_folder_packages_after_checkout_and_before_npm_run_e2e()
    {
        var job = Job("e2e");
        var steps = Steps("e2e");
        var checkout = IndexOfStep(steps, Uses("actions/checkout"), 0);
        var e2eRun = IndexOfStep(steps, step => Runs("npm run e2e")(step) && WorkingDirectory(job, step) == UiCheck, 0);
        Assert.True(checkout >= 0, "jobs.e2e has no actions/checkout step.");
        Assert.True(e2eRun >= 0, $"jobs.e2e has no step running `npm run e2e` in {UiCheck}.");

        var webInstall = IndexOfStep(steps, step => Runs("npm ci")(step) && WorkingDirectory(job, step) == WebFolder, checkout + 1);

        // scripts/e2e.mjs runs `npm run build` (ng build) in the web folder first (e2e C1), so its packages must be in.
        Assert.True(
            webInstall >= 0 && webInstall < e2eRun,
            $"jobs.e2e is missing the web-folder install: no `npm ci` with working-directory {WebFolder} after checkout and before `npm run e2e` in {UiCheck}. That run builds the web app first (e2e C1, C4), so `ng` is not found.");
    }

    [Fact]
    public void E2e_job_sets_up_node_from_nvmrc_before_the_web_folder_install_and_npm_run_e2e()
    {
        var job = Job("e2e");
        var steps = Steps("e2e");
        var checkout = IndexOfStep(steps, Uses("actions/checkout"), 0);
        var e2eRun = IndexOfStep(steps, step => Runs("npm run e2e")(step) && WorkingDirectory(job, step) == UiCheck, 0);
        var webInstall = IndexOfStep(steps, step => Runs("npm ci")(step) && WorkingDirectory(job, step) == WebFolder, 0);
        var setupNode = IndexOfStep(steps, With("actions/setup-node", "node-version-file", ".nvmrc"), 0);
        Assert.True(checkout >= 0, "jobs.e2e has no actions/checkout step.");
        Assert.True(e2eRun >= 0, $"jobs.e2e has no step running `npm run e2e` in {UiCheck}.");

        Assert.True(
            setupNode >= 0,
            "jobs.e2e has no actions/setup-node step with node-version-file: .nvmrc, so the web build runs on the container's Node, not .nvmrc's (e2e C4).");
        Assert.True(setupNode > checkout, "jobs.e2e sets up Node before checkout, so .nvmrc is not there to read.");
        Assert.True(setupNode < e2eRun, $"jobs.e2e sets up Node from .nvmrc after `npm run e2e` in {UiCheck}; e2e C4 wants it before.");
        Assert.True(
            webInstall < 0 || setupNode < webInstall,
            $"jobs.e2e sets up Node from .nvmrc after `npm ci` in {WebFolder}; e2e C4 wants it before.");
    }

    [Fact]
    public void E2e_job_uploads_the_test_results_and_html_report_on_failure()
    {
        var upload = Steps("e2e").Where(Uses("actions/upload-artifact")).ToList();

        var step = Assert.Single(upload);
        Assert.Equal("failure()", Normalised(Text(step["if"])));
        var paths = Text(Mapping(step["with"], "upload-artifact with")["path"]).Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        Assert.True(
            paths.Select(path => path.TrimEnd('/')).Contains(E2eRuns, StringComparer.Ordinal),
            $"jobs.e2e's upload-artifact path is [{string.Join(", ", paths)}]; it must include {E2eRuns}, where scripts/e2e.mjs (`npm run e2e`) writes each run's test-results/ and HTML report (playwright-report/) (e2e C4: failure artefacts uploaded).");
    }

    [Fact]
    public void Api_job_runs_the_C8_steps_in_order()
    {
        var testStep = (Func<YamlMapping, bool>)(step =>
        {
            var run = Text(step["run"]);
            return run.Contains("-c Release", StringComparison.Ordinal) && run.Contains("--no-build", StringComparison.Ordinal)
                && new[] { "Domain", "Services", "Architecture", "Api" }.All(project => run.Contains(project, StringComparison.Ordinal))
                && run.Contains(".Tests", StringComparison.Ordinal);
        });

        AssertStepsInOrder("api", "deployment C8",
        [
            ("checkout", Uses("actions/checkout")),
            ("the secrets scan `sh .githooks/pre-commit --all`", Runs("sh .githooks/pre-commit --all")),
            ("setup-dotnet with global-json-file: global.json", With("actions/setup-dotnet", "global-json-file", "global.json")),
            ("dotnet restore", Runs("dotnet restore")),
            ("dotnet build -c Release --no-restore -warnaserror", Runs("dotnet build -c Release --no-restore -warnaserror")),
            ("dotnet tool restore", Runs("dotnet tool restore")),
            ("dotnet ef migrations has-pending-model-changes", Runs("dotnet ef migrations has-pending-model-changes --project src/Aries.Bookings.Persistence --startup-project src/Aries.Bookings.Api")),
            ("the four test projects, -c Release --no-build", testStep),
        ]);
    }

    [Fact]
    public void Web_job_runs_the_C8_steps_in_the_web_folder()
    {
        var job = Job("web");
        Func<YamlMapping, bool> InWeb(string command) => step => Runs(command)(step) && WorkingDirectory(job, step) == WebFolder;

        AssertStepsInOrder("web", "deployment C8",
        [
            ("checkout", Uses("actions/checkout")),
            ("setup-node with node-version-file: .nvmrc and cache: npm", step =>
                With("actions/setup-node", "node-version-file", ".nvmrc")(step) && With("actions/setup-node", "cache", "npm")(step)),
            ("npm ci", InWeb("npm ci")),
            ("npm run lint", InWeb("npm run lint")),
            ("npm test -- --watch=false", InWeb("npm test -- --watch=false")),
            ("npm run build", InWeb("npm run build")),
        ]);
    }
}
