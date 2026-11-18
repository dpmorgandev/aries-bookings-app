using System.Reflection;

namespace Aries.Bookings.Architecture.Tests.Support;

/// <summary>The four src assemblies and the repository root (for source-text checks).</summary>
public static class Solution
{
    public static Assembly Domain { get; } = Assembly.Load("Aries.Bookings.Domain");

    public static Assembly Services { get; } = Assembly.Load("Aries.Bookings.Services");

    public static Assembly Persistence { get; } = Assembly.Load("Aries.Bookings.Persistence");

    public static Assembly Api { get; } = Assembly.Load("Aries.Bookings.Api");

    public static IReadOnlyList<Assembly> All { get; } = [Domain, Services, Persistence, Api];

    public static string Root { get; } = FindRoot();

    public static IEnumerable<Type> LoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.Where(type => type is not null)!;
        }
    }

    public static IReadOnlyList<string> ReferencedAssemblyNames(Assembly assembly) =>
        [.. assembly.GetReferencedAssemblies().Select(reference => reference.Name ?? string.Empty)];

    /// <summary>C# files under <c>src/</c> or <c>tests/</c>, without bin, obj and node_modules.</summary>
    public static IEnumerable<string> SourceFiles(string folder, string pattern) =>
        Directory.EnumerateFiles(Path.Combine(Root, folder), pattern, SearchOption.AllDirectories)
            .Where(path => !IsBuildOutput(path));

    public static string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');

    private static bool IsBuildOutput(string path)
    {
        var parts = Relative(path).Split('/');
        return parts.Any(part => part is "bin" or "obj" or "node_modules" or "dist" or ".angular");
    }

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
