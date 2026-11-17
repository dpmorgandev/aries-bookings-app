#:package YamlDotNet@18.1.0
#:property PublishAot=false
#:property UseAppHost=false
// The trail tool (traceability C5): plan-check (planning C14), check-commits (traceability C2),
// matrix (C6) and time (C7). Run from anywhere in the repo: dotnet run tools/trace/trace.cs -- <cmd>
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using YamlDotNet.Serialization;
using Map = System.Collections.Generic.Dictionary<object, object>;

var root = Directory.GetCurrentDirectory();
var (_, top) = Git("rev-parse", "--show-toplevel");
if (top.Trim() != "") root = top.Trim();
string P(string rel) => Path.Combine(root, rel);
var london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
string[] steps = ["start", "red", "green", "refactor", "qa", "signoff", "plan", "work", "merge"];
var ruleIdRx = new Regex(@"^[A-Z][A-Z0-9]*-\d+$");
const string DagPath = "docs/plans/build.dag.yaml", ReqPath = "requirements.md";

var cmd = args.Length > 0 ? args[0] : "";
return cmd switch
{
    "plan-check" => PlanCheck(),
    "check-commits" => CheckCommits(),
    "matrix" => Matrix(),
    "time" => Time(),
    _ => Usage(),
};

int Usage() { Console.WriteLine("usage: dotnet run tools/trace/trace.cs -- plan-check|check-commits|matrix|time"); return 2; }

// ---------- plan-check: every check in planning C14 ----------
int PlanCheck()
{
    if (MissingCore() is string miss) { Console.WriteLine(miss); return 1; }
    var probs = new List<string>(); var notes = new List<string>();
    var dag = LoadDag(); var nodes = Nodes(dag); var rules = Rules();
    var ruleIds = rules.Select(r => r.Id).ToHashSet();
    var byId = new Dictionary<string, Map>();
    foreach (var n in nodes) if (!byId.TryAdd(S(n, "id"), n)) probs.Add($"node {S(n, "id")} is duplicated");
    if (!new[] { "draft", "approved", "active", "done" }.Contains(S(dag, "status"))) probs.Add($"plan status '{S(dag, "status")}' is not draft|approved|active|done");
    foreach (var n in nodes)
    {
        var id = S(n, "id");
        if (!new[] { "pending", "in_progress", "done", "cut" }.Contains(S(n, "status"))) probs.Add($"{id}: status '{S(n, "status")}' is not pending|in_progress|done|cut");
        foreach (var d in L(n, "depends_on").Where(d => !byId.ContainsKey(d))) probs.Add($"{id}: depends_on {d} doesn't resolve");
        foreach (var k in new[] { "rules", "cuttable", "touches", "fixes" })
            foreach (var r in L(n, k).Where(r => !ruleIds.Contains(r))) probs.Add($"{id}: {k} {r} isn't in requirements.md");
        if (L(n, "acceptance").Count == 0) probs.Add($"{id}: has no acceptance");
        if (L(n, "gates").Count > 0 && S(n, "kind") != "design") probs.Add($"{id}: gates set on a node that isn't kind: design");
        if (S(n, "status") == "done" && (!n.TryGetValue("signed_off", out var so) || so == null)) probs.Add($"{id}: done but has no signed_off");
    }
    // cycles
    var state = new Dictionary<string, int>();
    bool Cyclic(string id) { state[id] = 1; foreach (var d in L(byId[id], "depends_on").Where(byId.ContainsKey)) { var s = state.GetValueOrDefault(d); if (s == 1 || (s == 0 && Cyclic(d))) return true; } state[id] = 2; return false; }
    foreach (var id in byId.Keys) if (state.GetValueOrDefault(id) == 0 && Cyclic(id)) { probs.Add($"dependency cycle through {id}"); break; }
    // rule placement
    var owners = new Dictionary<string, List<string>>();
    foreach (var n in nodes) foreach (var r in L(n, "rules").Concat(L(n, "cuttable"))) owners.TryAdd(r, []);
    foreach (var n in nodes) foreach (var r in L(n, "rules").Concat(L(n, "cuttable"))) owners[r].Add(S(n, "id"));
    var cuttable = nodes.SelectMany(n => L(n, "cuttable")).ToHashSet();
    foreach (var (id, pri) in rules)
    {
        var o = owners.GetValueOrDefault(id) ?? [];
        if (o.Count == 0) probs.Add($"rule {id} is in no node's rules or cuttable");
        if (o.Count > 1) probs.Add($"rule {id} is in more than one place: {string.Join(", ", o)}");
        if (pri == "COULD" && !cuttable.Contains(id)) probs.Add($"rule {id} is COULD but not in any cuttable");
    }
    var cutOrder = L(dag, "cut_order").ToHashSet();
    foreach (var r in cuttable.Except(cutOrder)) probs.Add($"cuttable {r} is not in cut_order");
    foreach (var r in cutOrder.Except(cuttable)) probs.Add($"cut_order {r} is not in any cuttable");
    // in-progress nodes
    var running = nodes.Where(n => S(n, "status") == "in_progress").ToList();
    if (running.Count > 2) probs.Add($"{running.Count} nodes are in_progress (at most 2)");
    if (running.Count >= 2 && !running.All(n => S(n, "parallel_safe") == "true")) probs.Add("two in_progress nodes aren't both parallel_safe");
    if (running.Count(n => S(n, "migrations") == "true") >= 2) probs.Add("two in_progress nodes both have migrations: true");
    // screens and regions, once the manifest exists
    if (File.Exists(P("docs/design/screens.json")))
    {
        var regions = new Dictionary<string, HashSet<string>>();
        using (var js = JsonDocument.Parse(File.ReadAllText(P("docs/design/screens.json"))))
            foreach (var sc in js.RootElement.GetProperty("screens").EnumerateArray())
                regions[sc.GetProperty("id").GetString()!] = sc.TryGetProperty("regions", out var rg) ? rg.EnumerateArray().Select(x => x.GetProperty("id").GetString()!).ToHashSet() : [];
        var acDone = byId.TryGetValue("AC", out var ac) && S(ac, "status") == "done";
        foreach (var n in nodes)
        {
            var id = S(n, "id"); var scr = L(n, "screens");
            foreach (var s in scr.Where(s => !regions.ContainsKey(s))) probs.Add($"{id}: screen {s} isn't in docs/design/screens.json");
            var mine = scr.Where(regions.ContainsKey).SelectMany(s => regions[s]).ToHashSet();
            foreach (var r in L(n, "regions_in_scope").Where(r => !mine.Contains(r))) probs.Add($"{id}: region {r} isn't a region of its screens");
            if (acDone && scr.Count > 0 && L(n, "regions_in_scope").Count == 0) probs.Add($"{id}: has screens but no regions_in_scope, and AC is done");
        }
    }
    else notes.Add("docs/design/screens.json not found: screens and regions_in_scope not checked");
    // F9 last
    if (!byId.ContainsKey("F9")) probs.Add("F9 is missing");
    else
    {
        var before = new HashSet<string>(); var stack = new Stack<string>(L(byId["F9"], "depends_on"));
        while (stack.Count > 0) { var d = stack.Pop(); if (byId.ContainsKey(d) && before.Add(d)) foreach (var x in L(byId[d], "depends_on")) stack.Push(x); }
        foreach (var n in nodes.Where(n => S(n, "id") != "F9" && S(n, "kind") != "bug" && !before.Contains(S(n, "id"))))
            probs.Add($"F9 isn't last in dependency order: {S(n, "id")} is not before it");
    }
    Console.WriteLine(notes.Count > 0 ? string.Join("; ", notes) : "all inputs found");
    foreach (var p in probs) Console.WriteLine("plan-check: " + p);
    Console.WriteLine(probs.Count == 0 ? $"plan-check: OK ({nodes.Count} nodes, {rules.Count} rules)" : $"plan-check: {probs.Count} problem(s)");
    return probs.Count == 0 ? 0 : 1;
}

// ---------- check-commits: traceability C2 on trailers-start..HEAD ----------
int CheckCommits()
{
    if (MissingCore() is string miss) { Console.WriteLine(miss); return 1; }
    if (!TagExists()) { Console.WriteLine("tag trailers-start not found: no commits checked (F0 makes it after installing the hook)"); return 1; }
    var nodeIds = Nodes(LoadDag()).Select(n => S(n, "id")).ToHashSet();
    var ruleIds = Rules().Select(r => r.Id).ToHashSet();
    var commits = Commits("trailers-start..HEAD");
    Console.WriteLine($"checking {commits.Count} commit(s) in trailers-start..HEAD");
    var probs = new List<string>();
    foreach (var c in commits)
    {
        var who = $"{c.Sha[..7]} {c.Subject}";
        if (c.Node.Length != 1) probs.Add($"{who}: needs exactly one Node, found {c.Node.Length}");
        else if (!(nodeIds.Contains(c.Node[0]) || (Regex.IsMatch(c.Node[0], @"^inv\d+$") && File.Exists(P($"docs/plans/{c.Node[0]}.md")))))
            probs.Add($"{who}: Node '{c.Node[0]}' is not in the DAG (nor an inv<n> with docs/plans/<n>.md)");
        if (c.Step.Length != 1) probs.Add($"{who}: needs exactly one Step, found {c.Step.Length}");
        else if (!steps.Contains(c.Step[0])) probs.Add($"{who}: Step '{c.Step[0]}' is not one of {string.Join("|", steps)}");
        foreach (var r in c.Rule.Where(r => !ruleIds.Contains(r))) probs.Add($"{who}: Rule '{r}' is not in a requirements.md table");
        if (c.Step.Length == 1 && c.Step[0] is "red" or "green" && c.Rule.Length == 0) probs.Add($"{who}: Step '{c.Step[0]}' needs at least one Rule");
        foreach (var f in c.Finding)
        {
            var m = Regex.Match(f, @"^([A-Za-z0-9]+)/(\d+)$");
            if (!m.Success) probs.Add($"{who}: Finding '{f}' is not <node>/<n>");
            else if (!File.Exists(P($"docs/trace/{m.Groups[1].Value}/findings/{m.Groups[2].Value}.json"))) probs.Add($"{who}: Finding '{f}' has no docs/trace/{m.Groups[1].Value}/findings/{m.Groups[2].Value}.json");
        }
    }
    foreach (var p in probs) Console.WriteLine("check-commits: " + p);
    Console.WriteLine(probs.Count == 0 ? "check-commits: OK" : $"check-commits: {probs.Count} problem(s)");
    return probs.Count == 0 ? 0 : 1;
}

// ---------- matrix: docs/trace/requirements-matrix.md (C6) ----------
int Matrix()
{
    if (MissingCore() is string miss) { Console.WriteLine(miss); return 1; }
    var notes = new List<string>();
    var nodes = Nodes(LoadDag());
    // tests from the latest reports
    var tests = new Dictionary<string, (int Pass, int Total)>();
    void Count(string id, bool pass) { var t = tests.GetValueOrDefault(id); tests[id] = (t.Pass + (pass ? 1 : 0), t.Total + 1); }
    var reports = Directory.Exists(P("artifacts/test-results")) ? Directory.GetFiles(P("artifacts/test-results"), "*.xml") : [];
    if (reports.Length == 0) notes.Add("no test reports found: tests columns are blank");
    foreach (var f in reports)
    {
        var x = XDocument.Load(f);
        foreach (var t in x.Descendants().Where(e => e.Name.LocalName == "test"))
            foreach (var tr in t.Descendants().Where(e => e.Name.LocalName == "trait" && (string?)e.Attribute("name") == "Rule"))
                Count((string)tr.Attribute("value")!, (string?)t.Attribute("result") == "Pass");
        foreach (var tc in x.Descendants().Where(e => e.Name.LocalName == "testcase"))
            if (Regex.Match((string?)tc.Attribute("name") ?? "", @"^([A-Z][A-Z0-9]*-\d+) · ") is { Success: true } m)
                Count(m.Groups[1].Value, !tc.Elements().Any(e => e.Name.LocalName is "failure" or "error" or "skipped"));
    }
    var pending = ReadList("tests/rule-coverage.pending.txt", notes).Select(l => l.Trim()).ToHashSet();
    var exempt = ReadList("tests/rule-coverage.exempt.txt", notes).Select(l => l.Split(" · ", 2)).ToDictionary(p => p[0].Trim(), p => p.Length > 1 ? p[1].Trim() : "");
    // commits
    var commits = new List<Commit>();
    if (TagExists()) commits = Commits("trailers-start..HEAD"); else notes.Add("tag trailers-start not found: commits columns are blank");
    // QA tables
    var qa = new Dictionary<(string Node, string Rule), string>();
    var qaFiles = Directory.Exists(P("docs/qa")) ? Directory.GetFiles(P("docs/qa"), "*.md") : [];
    if (qaFiles.Length == 0) notes.Add("no QA tables found in docs/qa: QA column is blank");
    foreach (var f in qaFiles)
        foreach (var cells in File.ReadLines(f).Where(l => l.StartsWith('|')).Select(l => l.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray()))
            if (cells.Length >= 3 && ruleIdRx.IsMatch(cells[0]) && cells[^1] is "pass" or "fail")
            {
                var key = (Path.GetFileNameWithoutExtension(f), cells[0]);
                if (qa.GetValueOrDefault(key) != "fail") qa[key] = cells[^1];
            }
    var findings = Findings(notes);
    var sb = new StringBuilder();
    sb.AppendLine("# Requirements matrix");
    sb.AppendLine("Generated by tools/trace/trace.cs from requirements.md, build.dag.yaml, artifacts/test-results, git and docs/qa");
    sb.AppendLine($"at {Iso(DateTimeOffset.UtcNow)} (HEAD {Head()}). Do not edit.");
    if (notes.Count > 0) sb.AppendLine().AppendLine("Missing inputs: " + string.Join("; ", notes) + ".");
    sb.AppendLine().AppendLine("| Rule | Pri | Node | Tests (pass/total) | Commits | QA | Findings | Signed off |").AppendLine("|---|---|---|---|---|---|---|---|");
    foreach (var (id, pri) in Rules())
    {
        var owner = nodes.FirstOrDefault(n => L(n, "rules").Contains(id) || L(n, "cuttable").Contains(id));
        var on = owner == null ? "—" : S(owner, "id");
        var testCell = pending.Contains(id) ? "not built yet" : exempt.TryGetValue(id, out var why) ? $"exempt: {why.Replace("|", "\\|")}"
            : tests.TryGetValue(id, out var t) ? $"{t.Pass}/{t.Total}" : "—";
        var mine = commits.Where(c => c.Rule.Contains(id)).ToList();
        var red = mine.FirstOrDefault(c => c.Step.Contains("red")); var green = mine.FirstOrDefault(c => c.Step.Contains("green"));
        var story = string.Join(" → ", new[] { red == null ? null : $"red {red.Sha[..7]}", green == null ? null : $"green {green.Sha[..7]}" }.Where(s => s != null));
        var commitCell = mine.Count == 0 ? "—" : story == "" ? $"{mine.Count}" : $"{mine.Count} ({story})";
        var qaCell = qa.TryGetValue((on, id), out var res) ? $"[{res}](../qa/{on}.md)" : "—";
        var fs = findings.Where(f => f.Rules.Contains(id)).Select(f => f.Id).ToList();
        var fCell = fs.Count == 0 ? "—" : $"{fs.Count} ({string.Join(", ", fs)})";
        var cut = nodes.SelectMany(n => Maps(n, "cut")).FirstOrDefault(c => S(c, "rule") == id);
        var signed = owner == null ? null : SignedOn(owner);
        var sCell = cut != null ? $"cut {Day(S(cut, "on"))}" : signed is DateTimeOffset d ? $"David {Day(Iso(d))}" : "—";
        sb.AppendLine($"| {id} | {pri} | {on} | {testCell} | {commitCell} | {qaCell} | {fCell} | {sCell} |");
    }
    File.WriteAllText(P("docs/trace/requirements-matrix.md"), sb.ToString().Replace("\r\n", "\n"));
    Console.WriteLine(notes.Count > 0 ? string.Join("; ", notes) : "all inputs found");
    Console.WriteLine("wrote docs/trace/requirements-matrix.md");
    return 0;
}

// ---------- time: docs/trace/time.md (C7) ----------
int Time()
{
    if (MissingCore() is string miss) { Console.WriteLine(miss); return 1; }
    var notes = new List<string>();
    var nodes = Nodes(LoadDag());
    var preTag = new HashSet<string>();
    if (TagExists()) preTag = Git("rev-list", "trailers-start").Out.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
    else notes.Add("tag trailers-start not found: every commit counts as S");
    var all = Commits("HEAD").OrderBy(c => c.At).ToList();
    string NodeOf(Commit c) => !TagExists() || preTag.Contains(c.Sha) ? "S" : c.Node.FirstOrDefault() ?? "(none)";
    var ids = nodes.Select(n => S(n, "id")).Concat(all.Select(NodeOf).Distinct()).Distinct().ToList();
    var rows = new List<(string Id, DateTimeOffset? Start, DateTimeOffset? End, TimeSpan Wall, TimeSpan Active)>();
    var sb = new StringBuilder();
    sb.AppendLine("# Time per node");
    sb.AppendLine("Generated by tools/trace/trace.cs from git commit author dates and build.dag.yaml");
    sb.AppendLine($"at {Iso(DateTimeOffset.UtcNow)} (HEAD {Head()}). Do not edit.");
    sb.AppendLine().AppendLine("Limits: commit time is not effort; \"active\" is a heuristic (gaps between a node's consecutive commits inside its start-end window, each capped at 60 min); token and money costs are not measured. Times are Europe/London.");
    if (notes.Count > 0) sb.AppendLine().AppendLine("Missing inputs: " + string.Join("; ", notes) + ".");
    sb.AppendLine().AppendLine("| Node | Start | End | Wall clock | Active | Waiting for David | Commits | Findings, attempts | Budget |").AppendLine("|---|---|---|---|---|---|---|---|---|");
    foreach (var id in ids)
    {
        var n = nodes.FirstOrDefault(x => S(x, "id") == id);
        var cs = all.Where(c => NodeOf(c) == id).ToList();
        var signed = n == null ? null : SignedOn(n);
        DateTimeOffset? start = (cs.FirstOrDefault(c => c.Step.Contains("start")) ?? cs.FirstOrDefault())?.At;
        DateTimeOffset? end = signed ?? cs.LastOrDefault()?.At;
        var wall = start != null && end != null ? end.Value - start.Value : TimeSpan.Zero;
        var active = TimeSpan.Zero;
        for (var i = 1; i < cs.Count && start != null && end != null; i++)
        {
            var from = cs[i - 1].At < start.Value ? start.Value : cs[i - 1].At;
            var to = cs[i].At > end.Value ? end.Value : cs[i].At;
            if (to <= from) continue;
            var gap = to - from;
            active += gap > TimeSpan.FromMinutes(60) ? TimeSpan.FromMinutes(60) : gap;
        }
        var lastQa = cs.LastOrDefault(c => c.Step.Contains("qa"))?.At;
        var waiting = signed != null && lastQa != null ? Dur(signed.Value - lastQa.Value) : "—";
        int By(string s) => cs.Count(c => c.Step.Contains(s));
        var other = cs.Count - By("red") - By("green") - By("refactor");
        var commitCell = cs.Count == 0 ? "0" : $"{cs.Count} (red {By("red")}, green {By("green")}, refactor {By("refactor")}, other {other})";
        var nFind = Directory.Exists(P($"docs/trace/{id}/findings")) ? Directory.GetFiles(P($"docs/trace/{id}/findings"), "*.json").Length : 0;
        var budget = n == null ? "" : S(n, "budget");
        var over = Budget(budget) is TimeSpan b && wall > b ? " over" : "";
        var endCell = end == null ? "—" : Local(end.Value) + (signed == null ? " (in progress)" : "");
        sb.AppendLine($"| {id} | {(start == null ? "—" : Local(start.Value))} | {endCell} | {(start == null ? "—" : Dur(wall))} | {(cs.Count == 0 ? "—" : Dur(active))} | {waiting} | {commitCell} | {nFind}, {(n == null ? "—" : S(n, "attempts"))} | {(budget == "" ? "—" : budget + over)} |");
        rows.Add((id, start, end, wall, active));
    }
    sb.AppendLine();
    if (all.Count > 0) sb.AppendLine($"Calendar span: {Local(all[0].At)} to {Local(all[^1].At)}, {Dur(all[^1].At - all[0].At)}.");
    var f1 = rows.FirstOrDefault(r => r.Id == "F1"); var f2 = rows.FirstOrDefault(r => r.Id == "F2");
    var overlap = f1.Start != null && f2.Start != null ? Min(f1.End!.Value, f2.End!.Value) - Max(f1.Start.Value, f2.Start.Value) : TimeSpan.Zero;
    sb.AppendLine($"F1 ∥ F2 overlap: {Dur(overlap < TimeSpan.Zero ? TimeSpan.Zero : overlap)}, counted once in the span.");
    string Group(string id) => id switch { "S" => "specs", "F0" => "harness", "F1" or "AC" => "design", "F9" => "handover", _ => "build" };
    sb.AppendLine("Totals (wall clock / active): " + string.Join(" · ", new[] { "specs", "harness", "design", "build", "handover" }.Select(g =>
        $"{g} {Dur(new TimeSpan(rows.Where(r => Group(r.Id) == g).Sum(r => r.Wall.Ticks)))} / {Dur(new TimeSpan(rows.Where(r => Group(r.Id) == g).Sum(r => r.Active.Ticks)))}")) + ".");
    File.WriteAllText(P("docs/trace/time.md"), sb.ToString().Replace("\r\n", "\n"));
    Console.WriteLine(notes.Count > 0 ? string.Join("; ", notes) : "all inputs found");
    Console.WriteLine("wrote docs/trace/time.md");
    return 0;
}

// ---------- inputs ----------
string? MissingCore()
{
    var miss = new[] { ReqPath, DagPath }.Where(f => !File.Exists(P(f))).ToList();
    return miss.Count == 0 ? null : "missing input: " + string.Join(", ", miss);
}
Map LoadDag() => new DeserializerBuilder().Build().Deserialize<Map>(File.ReadAllText(P(DagPath)));
List<Map> Nodes(Map dag) => Maps(dag, "nodes");
List<(string Id, string Pri)> Rules()
{
    var rx = new Regex(@"^\| ([A-Z][A-Z0-9]*-\d+) \| (MUST|SHOULD|COULD) \|");
    return File.ReadLines(P(ReqPath)).Select(l => rx.Match(l)).Where(m => m.Success).Select(m => (m.Groups[1].Value, m.Groups[2].Value)).ToList();
}
List<string> ReadList(string rel, List<string> notes)
{
    if (!File.Exists(P(rel))) { notes.Add($"{rel} not found"); return []; }
    return File.ReadLines(P(rel)).Where(l => l.Trim() != "" && !l.TrimStart().StartsWith('#')).ToList();
}
List<(string Id, string[] Rules)> Findings(List<string> notes)
{
    var list = new List<(string, string[])>();
    if (!Directory.Exists(P("docs/trace"))) return list;
    foreach (var f in Directory.GetDirectories(P("docs/trace")).Where(d => Directory.Exists(Path.Combine(d, "findings"))).SelectMany(d => Directory.GetFiles(Path.Combine(d, "findings"), "*.json")))
        try
        {
            using var js = JsonDocument.Parse(File.ReadAllText(f));
            var r = js.RootElement;
            list.Add((r.GetProperty("id").GetString()!, r.TryGetProperty("rules", out var rs) ? rs.EnumerateArray().Select(x => x.GetString()!).ToArray() : []));
        }
        catch (Exception e) { notes.Add($"unreadable finding {Path.GetRelativePath(root, f)} ({e.GetType().Name})"); }
    return list;
}
DateTimeOffset? SignedOn(Map n)
{
    if (!n.TryGetValue("signed_off", out var v) || v == null) return null;
    var maps = v is List<object> l ? l.OfType<Map>() : v is Map m ? [m] : [];
    var ons = maps.Select(m => DateTimeOffset.TryParse(S(m, "on"), CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : (DateTimeOffset?)null).Where(d => d != null).ToList();
    return ons.Count == 0 ? null : ons.Max();
}

// ---------- git ----------
(int Code, string Out) Git(params string[] a)
{
    var psi = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8 };
    foreach (var x in a) psi.ArgumentList.Add(x);
    psi.WorkingDirectory = root;
    using var p = Process.Start(psi)!;
    var output = p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd(); p.WaitForExit();
    return (p.ExitCode, output);
}
bool TagExists() => Git("rev-parse", "-q", "--verify", "refs/tags/trailers-start").Code == 0;
string Head() => Git("rev-parse", "--short=7", "HEAD").Out.Trim();
List<Commit> Commits(string range)
{
    string T(string k) => $"%(trailers:key={k},valueonly,separator=%x1d)";
    var fmt = $"%H%x1f%aI%x1f%s%x1f{T("Node")}%x1f{T("Step")}%x1f{T("Rule")}%x1f{T("Finding")}%x1e";
    string[] Vals(string s) => s.Split('\x1d', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    return Git("log", "--reverse", "--format=" + fmt, range).Out.Split('\x1e').Select(r => r.Trim('\n', '\r')).Where(r => r != "")
        .Select(r => r.Split('\x1f')).Select(f => new Commit(f[0], DateTimeOffset.Parse(f[1], CultureInfo.InvariantCulture), f[2], Vals(f[3]), Vals(f[4]), Vals(f[5]), Vals(f[6]))).ToList();
}

// ---------- small helpers ----------
static string S(Map? m, string k) => m != null && m.TryGetValue(k, out var v) && v != null ? v.ToString() ?? "" : "";
static List<string> L(Map m, string k) => m.TryGetValue(k, out var v) && v is List<object> l ? l.Select(x => x?.ToString() ?? "").ToList() : [];
static List<Map> Maps(Map m, string k) => m.TryGetValue(k, out var v) && v is List<object> l ? l.OfType<Map>().ToList() : [];
string Local(DateTimeOffset d) => TimeZoneInfo.ConvertTime(d, london).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
string Iso(DateTimeOffset d) => TimeZoneInfo.ConvertTime(d, london).ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);
string Day(string iso) => DateTimeOffset.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? TimeZoneInfo.ConvertTime(d, london).ToString("yyyy-MM-dd") : iso;
static string Dur(TimeSpan t) => t < TimeSpan.Zero ? "—" : $"{(int)t.TotalHours}h {t.Minutes:00}m";
static TimeSpan? Budget(string b) => Regex.Match(b, @"^(?:(\d+)h)?(?:(\d+)m)?$") is { Success: true } m && b != ""
    ? TimeSpan.FromHours(m.Groups[1].Success ? int.Parse(m.Groups[1].Value) : 0) + TimeSpan.FromMinutes(m.Groups[2].Success ? int.Parse(m.Groups[2].Value) : 0) : null;
static DateTimeOffset Min(DateTimeOffset a, DateTimeOffset b) => a < b ? a : b;
static DateTimeOffset Max(DateTimeOffset a, DateTimeOffset b) => a > b ? a : b;

record Commit(string Sha, DateTimeOffset At, string Subject, string[] Node, string[] Step, string[] Rule, string[] Finding);
