using System.Reflection;
using System.Text.RegularExpressions;
using Aries.Bookings.Architecture.Tests.Support;
using NetArchTest.Rules;

namespace Aries.Bookings.Architecture.Tests;

/// <summary>
/// Architecture C14's rules A1..A12, one test each (testing C7), traited <c>Arch</c> so rule coverage ignores them.
/// Each test that inspects a set of types first asserts the set is not empty, so no rule passes vacuously.
/// </summary>
public sealed partial class LayerTests
{
    private const string PortsNamespace = "Aries.Bookings.Services.Ports";

    /// <summary>Every Api type except the global-namespace <c>Program</c> (the composition root) and its nested types.</summary>
    private const string ApiNamespacePattern = @"^Aries\.Bookings\.Api(\..+)?$";

    private static void AssertNoReferenceStartingWith(Assembly assembly, params string[] prefixes)
    {
        var offending = Solution.ReferencedAssemblyNames(assembly)
            .Where(name => prefixes.Any(prefix => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        Assert.True(offending.Count == 0, $"{assembly.GetName().Name} references {string.Join(", ", offending)}.");
    }

    /// <summary>
    /// The compiler drops references an assembly never uses, so an assembly with no code of its own passes every
    /// reference and dependency check vacuously. Assert it declares at least one type in its own namespace first.
    /// </summary>
    private static void AssertDeclaresOwnTypes(Assembly assembly)
    {
        var name = assembly.GetName().Name!;
        var own = Solution.LoadableTypes(assembly)
            .Where(type => type.Namespace is not null
                && (type.Namespace == name || type.Namespace.StartsWith(name + ".", StringComparison.Ordinal)))
            .ToList();
        Assert.True(own.Count > 0, $"{name} declares no type of its own, so its dependency checks would pass vacuously.");
    }

    private static void AssertPasses(NetArchTest.Rules.TestResult result, string rule)
    {
        var failing = result.FailingTypes?.Select(type => type.FullName) ?? [];
        Assert.True(result.IsSuccessful, $"{rule} broken by: {string.Join(", ", failing)}");
    }

    private static Type? BaseTypeNamed(Type type, string fullName)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.FullName == fullName)
            {
                return current;
            }
        }

        return null;
    }

    private static IEnumerable<Type> TypesIn(Type type)
    {
        if (type.IsByRef || type.IsArray || type.IsPointer)
        {
            foreach (var inner in TypesIn(type.GetElementType()!))
            {
                yield return inner;
            }

            yield break;
        }

        yield return type;
        if (type.IsGenericType)
        {
            foreach (var argument in type.GetGenericArguments().SelectMany(TypesIn))
            {
                yield return argument;
            }
        }
    }

    [Fact]
    [Trait("Arch", "A1")]
    public void A1_Domain_depends_on_no_framework_or_other_Aries_assembly()
    {
        AssertDeclaresOwnTypes(Solution.Domain);
        AssertNoReferenceStartingWith(Solution.Domain, "Microsoft.", "Npgsql", "Aries.");
        AssertPasses(
            Types.InAssembly(Solution.Domain).Should().NotHaveDependencyOnAny("System.TimeProvider").GetResult(),
            "A1 (System.TimeProvider)");
    }

    [Fact]
    [Trait("Arch", "A2")]
    public void A2_Services_depends_on_no_EF_Core_AspNetCore_Npgsql_OpenAI_Persistence_or_Api()
    {
        AssertDeclaresOwnTypes(Solution.Services);
        AssertNoReferenceStartingWith(
            Solution.Services,
            "Microsoft.EntityFrameworkCore",
            "Microsoft.AspNetCore",
            "Npgsql",
            "OpenAI",
            "Aries.Bookings.Persistence",
            "Aries.Bookings.Api");
        AssertPasses(
            Types.InAssembly(Solution.Services).Should().NotHaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Npgsql", "OpenAI",
                "Aries.Bookings.Persistence", "Aries.Bookings.Api").GetResult(),
            "A2");
    }

    [Fact]
    [Trait("Arch", "A3")]
    public void A3_Persistence_depends_on_no_AspNetCore_or_Api()
    {
        AssertDeclaresOwnTypes(Solution.Persistence);
        AssertNoReferenceStartingWith(Solution.Persistence, "Microsoft.AspNetCore", "Aries.Bookings.Api");
        AssertPasses(
            Types.InAssembly(Solution.Persistence).Should().NotHaveDependencyOnAny("Microsoft.AspNetCore", "Aries.Bookings.Api").GetResult(),
            "A3");
    }

    [Fact]
    [Trait("Arch", "A4")]
    public void A4_No_src_assembly_references_a_test_package()
    {
        foreach (var assembly in Solution.All)
        {
            AssertDeclaresOwnTypes(assembly);
            AssertNoReferenceStartingWith(
                assembly,
                "xunit",
                "Microsoft.Extensions.TimeProvider.Testing",
                "Microsoft.AspNetCore.Mvc.Testing",
                "Testcontainers");
        }
    }

    [Fact]
    [Trait("Arch", "A5")]
    public void A5_No_Api_type_except_Program_depends_on_Persistence_or_EF_Core()
    {
        var apiTypes = Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern);
        Assert.NotEmpty(apiTypes.GetTypes());

        // Architecture C2 and C11: Program, the composition root, wires Persistence in. If the Api never references
        // Persistence, no type can depend on it and the rule below passes vacuously.
        Assert.True(
            Solution.ReferencedAssemblyNames(Solution.Api).Contains("Aries.Bookings.Persistence"),
            "The Api does not reference Aries.Bookings.Persistence, so A5 has nothing to guard: Program must wire Persistence in.");

        AssertPasses(
            Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern)
                .ShouldNot().HaveDependencyOnAny("Aries.Bookings.Persistence", "Microsoft.EntityFrameworkCore").GetResult(),
            "A5");
    }

    /// <summary>
    /// Architecture C1 places <c>AspNetPasswordHasher</c> (an <c>IPasswordHasher</c> adapter) in the Api, so a type that
    /// implements a port is the adapter itself and is exempt; every other Api type reaches data only through I*Service.
    /// </summary>
    [Fact]
    [Trait("Arch", "A6")]
    public void A6_No_Api_type_depends_on_a_Services_port()
    {
        var ports = Solution.LoadableTypes(Solution.Services)
            .Where(type => type.IsInterface && type.Namespace == PortsNamespace)
            .ToList();
        Assert.NotEmpty(ports);

        // The positive half of A6: the Api reaches data through I*Service. With no Api type calling one, the
        // negative check below inspects nothing that reaches data and passes vacuously.
        var services = Solution.LoadableTypes(Solution.Services)
            .Where(type => type.IsInterface && type.IsPublic && type.Namespace == "Aries.Bookings.Services"
                && type.Name.StartsWith('I') && type.Name.EndsWith("Service", StringComparison.Ordinal))
            .Select(type => type.FullName!)
            .ToArray();
        Assert.NotEmpty(services);
        var callers = Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern)
            .And().HaveDependencyOnAny(services).GetTypes();
        Assert.True(callers.Any(), $"No Api type depends on an I*Service ({string.Join(", ", services)}).");

        var predicate = Types.InAssembly(Solution.Api).That().ResideInNamespaceMatching(ApiNamespacePattern);
        foreach (var port in ports)
        {
            predicate = predicate.And().DoNotImplementInterface(port);
        }

        AssertPasses(predicate.ShouldNot().HaveDependencyOnAny(PortsNamespace).GetResult(), "A6");
    }

    [Fact]
    [Trait("Arch", "A7")]
    public void A7_Controllers_are_sealed_ControllerBase_named_Controller_with_no_Domain_type_in_public_signatures()
    {
        var controllers = Solution.LoadableTypes(Solution.Api)
            .Where(type => type.IsClass && BaseTypeNamed(type, "Microsoft.AspNetCore.Mvc.ControllerBase") is not null)
            .ToList();
        Assert.NotEmpty(controllers);

        var offences = new List<string>();
        foreach (var controller in controllers)
        {
            if (!controller.IsSealed)
            {
                offences.Add($"{controller.Name} is not sealed");
            }

            if (!controller.Name.EndsWith("Controller", StringComparison.Ordinal))
            {
                offences.Add($"{controller.Name} does not end in Controller");
            }

            var methods = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
            foreach (var method in methods)
            {
                var signature = method.GetParameters().Select(parameter => parameter.ParameterType).Append(method.ReturnType);
                var domainTypes = signature.SelectMany(TypesIn).Where(type => type.Assembly == Solution.Domain).Distinct();
                offences.AddRange(domainTypes.Select(type => $"{controller.Name}.{method.Name} uses Domain type {type.Name}"));
            }
        }

        Assert.True(offences.Count == 0, string.Join("; ", offences));
    }

    [Fact]
    [Trait("Arch", "A8")]
    public void A8_Domain_entities_have_no_public_setters_and_no_hidden_parameterless_constructor()
    {
        var entities = Solution.LoadableTypes(Solution.Domain)
            .Where(type => type.IsClass && type.GetMethod("Restore", BindingFlags.Public | BindingFlags.Static) is not null)
            .ToList();
        Assert.NotEmpty(entities);

        var offences = new List<string>();
        foreach (var entity in entities)
        {
            var publicSetters = entity.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.SetMethod?.IsPublic == true)
                .Select(property => $"{entity.Name}.{property.Name} has a public setter");
            offences.AddRange(publicSetters);

            var hiddenParameterless = entity.GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
                .Any(constructor => constructor.GetParameters().Length == 0);
            if (hiddenParameterless)
            {
                offences.Add($"{entity.Name} has a non-public parameterless constructor");
            }
        }

        Assert.True(offences.Count == 0, string.Join("; ", offences));
    }

    [Fact]
    [Trait("Arch", "A9")]
    public void A9_Persistence_records_and_repositories_are_internal_and_configurations_target_no_Domain_type()
    {
        var recordsAndRepositories = Solution.LoadableTypes(Solution.Persistence)
            .Where(type => type.Namespace is "Aries.Bookings.Persistence.Records" or "Aries.Bookings.Persistence.Repositories")
            .Where(type => !type.IsNested)
            .ToList();
        Assert.NotEmpty(recordsAndRepositories);

        var publicTypes = recordsAndRepositories.Where(type => type.IsPublic).Select(type => type.FullName).ToList();
        Assert.True(publicTypes.Count == 0, $"Public: {string.Join(", ", publicTypes)}");

        var domainTargets = Solution.LoadableTypes(Solution.Persistence)
            .SelectMany(type => type.GetInterfaces()
                .Where(contract => contract.IsGenericType
                    && contract.GetGenericTypeDefinition().FullName == "Microsoft.EntityFrameworkCore.IEntityTypeConfiguration`1"
                    && contract.GetGenericArguments()[0].Assembly == Solution.Domain)
                .Select(_ => type.FullName))
            .ToList();
        Assert.True(domainTargets.Count == 0, $"Configurations of Domain types: {string.Join(", ", domainTargets)}");
    }

    [GeneratedRegex(@"\bRestore\s*\(")]
    private static partial Regex RestoreCall();

    [GeneratedRegex(@"\bstatic\b[^=;]*\bRestore\s*\(")]
    private static partial Regex RestoreDeclaration();

    [Fact]
    [Trait("Arch", "A10")]
    public void A10_Domain_Restore_factories_are_called_only_from_Persistence()
    {
        var files = Solution.SourceFiles("src", "*.cs").ToList();
        var declarations = files
            .Where(path => Solution.Relative(path).StartsWith("src/Aries.Bookings.Domain/", StringComparison.Ordinal))
            .Count(path => File.ReadLines(path).Any(line => RestoreDeclaration().IsMatch(line)));
        Assert.True(declarations > 0, "No Domain Restore(...) factory found.");

        // Architecture C15: Persistence turns records into domain objects by hand, through Restore(...). With no call
        // there, "called only from Persistence" holds vacuously.
        var persistenceCalls = files
            .Where(path => Solution.Relative(path).StartsWith("src/Aries.Bookings.Persistence/", StringComparison.Ordinal))
            .Sum(path => File.ReadLines(path).Count(line =>
                !line.TrimStart().StartsWith("//", StringComparison.Ordinal)
                && !RestoreDeclaration().IsMatch(line)
                && RestoreCall().IsMatch(line)));
        Assert.True(persistenceCalls > 0, "Persistence calls no Domain Restore(...) factory.");

        var offences = new List<string>();
        foreach (var path in files.Where(path => !Solution.Relative(path).StartsWith("src/Aries.Bookings.Persistence/", StringComparison.Ordinal)))
        {
            var number = 0;
            foreach (var line in File.ReadLines(path))
            {
                number++;
                var code = line.TrimStart();
                if (code.StartsWith("//", StringComparison.Ordinal) || RestoreDeclaration().IsMatch(line))
                {
                    continue;
                }

                if (RestoreCall().IsMatch(line))
                {
                    offences.Add($"{Solution.Relative(path)}:{number}");
                }
            }
        }

        Assert.True(offences.Count == 0, $"Restore(...) called outside Persistence at {string.Join(", ", offences)}");
    }

    [Fact]
    [Trait("Arch", "A11")]
    public void A11_IAuditLog_declares_exactly_one_method_Add()
    {
        var auditLog = Solution.Services.GetType(PortsNamespace + ".IAuditLog");
        Assert.NotNull(auditLog);

        var methods = auditLog.GetMethods().Select(method => method.Name).ToList();

        Assert.Equal(["Add"], methods);
    }

    [Fact]
    [Trait("Arch", "A12")]
    public void A12_Every_IService_method_that_is_not_a_read_or_sign_in_takes_Actor_first()
    {
        var actor = Solution.Services.GetType("Aries.Bookings.Services.Actor");
        Assert.NotNull(actor);
        var services = Solution.LoadableTypes(Solution.Services)
            .Where(type => type.IsInterface && type.IsPublic && type.Name.StartsWith('I') && type.Name.EndsWith("Service", StringComparison.Ordinal))
            .ToList();
        Assert.NotEmpty(services);
        string[] exempt = ["Get", "List", "Find", "Search", "Preview", "SignIn"];

        var offences = services
            .SelectMany(service => service.GetMethods().Select(method => (service, method)))
            .Where(pair => !exempt.Any(prefix => pair.method.Name.StartsWith(prefix, StringComparison.Ordinal)))
            .Where(pair => pair.method.GetParameters().FirstOrDefault()?.ParameterType != actor)
            .Select(pair => $"{pair.service.Name}.{pair.method.Name}")
            .ToList();

        Assert.True(offences.Count == 0, $"No Actor first: {string.Join(", ", offences)}");
    }
}
