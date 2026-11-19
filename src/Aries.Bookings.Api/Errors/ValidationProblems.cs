using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;

namespace Aries.Bookings.Api.Errors;

/// <summary>
/// The one place a ModelState becomes a 400 <see cref="ValidationProblemDetails"/> (api-contract C2.6, API-3): body
/// fields are keyed by JSON path (<c>$.reason</c>), query and header errors keep their wire names, and no <c>ruleId</c>.
/// </summary>
internal static class ValidationProblems
{
    private const string JsonPathRoot = "$";

    /// <summary>The <c>[ApiController]</c> invalid-model-state response.</summary>
    public static IActionResult Response(ActionContext context)
    {
        var jsonOptions = context.HttpContext.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value;
        var naming = jsonOptions.JsonSerializerOptions.PropertyNamingPolicy;
        var problem = Create(context, context.ModelState);
        problem.Errors = MapKeys(problem.Errors, BodyParameterNames(context), NonBodyParameterNames(context), naming);
        return Wrap(problem);
    }

    /// <summary>A 400 whose keys are already wire names (an unknown query parameter, a bad header).</summary>
    public static IActionResult ForWireKeys(ActionContext context, ModelStateDictionary modelState) =>
        Wrap(Create(context, modelState));

    private static ValidationProblemDetails Create(ActionContext context, ModelStateDictionary modelState)
    {
        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateValidationProblemDetails(context.HttpContext, modelState);
        ProblemCatalog.Stamp(context.HttpContext, problem);
        return problem;
    }

    private static BadRequestObjectResult Wrap(ValidationProblemDetails problem) => new(problem);

    private static Dictionary<string, string[]> MapKeys(
        IDictionary<string, string[]> errors,
        HashSet<string> bodyParameters,
        HashSet<string> otherParameters,
        JsonNamingPolicy? naming)
    {
        var hasBody = bodyParameters.Count > 0;
        var bodyRefused = errors.Keys.Any(key => key.StartsWith(JsonPathRoot, StringComparison.Ordinal))
            || (hasBody && errors.ContainsKey(string.Empty));
        var mapped = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var (key, messages) in errors)
        {
            if (bodyRefused && bodyParameters.Contains(key))
            {
                continue;
            }

            var wireKey = key.Length == 0 && hasBody ? JsonPathRoot
                : IsBodyMember(key, bodyParameters, otherParameters) ? ToJsonPath(key, naming)
                : key;
            mapped[wireKey] = mapped.TryGetValue(wireKey, out var existing) ? [.. existing, .. messages] : messages;
        }

        return mapped;
    }

    private static bool IsBodyMember(string key, HashSet<string> bodyParameters, HashSet<string> otherParameters) =>
        bodyParameters.Count > 0
        && !key.StartsWith(JsonPathRoot, StringComparison.Ordinal)
        && !bodyParameters.Contains(key)
        && !otherParameters.Contains(Root(key));

    private static string Root(string key)
    {
        var end = key.IndexOfAny(['.', '[']);
        return end < 0 ? key : key[..end];
    }

    /// <summary><c>Features[0].Name</c> becomes <c>$.features[0].name</c>.</summary>
    private static string ToJsonPath(string key, JsonNamingPolicy? naming) =>
        string.Concat(
            key.Split('.', StringSplitOptions.RemoveEmptyEntries)
                .Select(segment => "." + ConvertSegment(segment, naming))
                .Prepend(JsonPathRoot));

    private static string ConvertSegment(string segment, JsonNamingPolicy? naming)
    {
        var indexStart = segment.IndexOf('[', StringComparison.Ordinal);
        var name = indexStart < 0 ? segment : segment[..indexStart];
        var indexes = indexStart < 0 ? string.Empty : segment[indexStart..];
        return (naming?.ConvertName(name) ?? name) + indexes;
    }

    private static HashSet<string> BodyParameterNames(ActionContext context) =>
        context.ActionDescriptor.Parameters
            .Where(parameter => parameter.BindingInfo?.BindingSource == BindingSource.Body)
            .Select(parameter => parameter.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static HashSet<string> NonBodyParameterNames(ActionContext context) =>
        context.ActionDescriptor.Parameters
            .Where(parameter => parameter.BindingInfo?.BindingSource != BindingSource.Body)
            .SelectMany(parameter => new[] { parameter.Name, parameter.BindingInfo?.BinderModelName ?? parameter.Name })
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
}
