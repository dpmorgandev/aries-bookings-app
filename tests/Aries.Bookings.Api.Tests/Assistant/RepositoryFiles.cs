namespace Aries.Bookings.Api.Tests.Assistant;

/// <summary>
/// Committed test files read from the repository (the approved tool schema, C12.3; the recorded Responses JSON, C12.4),
/// so the test project needs no copy-to-output item.
/// </summary>
public static class RepositoryFiles
{
    public const string ApprovedTools = "tests/Aries.Bookings.Api.Tests/Assistant/assistant-tools.approved.json";
    public const string RecordedFunctionCall = "tests/Aries.Bookings.Api.Tests/Assistant/Recorded/responses-function-call.json";
    public const string RecordedText = "tests/Aries.Bookings.Api.Tests/Assistant/Recorded/responses-text.json";
    public const string RecordedUnauthorized = "tests/Aries.Bookings.Api.Tests/Assistant/Recorded/responses-401.json";

    public static string Root { get; } = FindRoot();

    public static string Read(string relativePath) => File.ReadAllText(Path.Combine(Root, relativePath));

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Aries.Bookings.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Aries.Bookings.sln not found above the test output.");
    }
}
