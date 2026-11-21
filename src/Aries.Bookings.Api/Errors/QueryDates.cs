using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Aries.Bookings.Api.Errors;

/// <summary>
/// A London date in a query (api-contract C1.4): exactly <c>YYYY-MM-DD</c>. The framework's own <c>DateOnly</c> binding
/// reads <c>05/11/2026</c> as 11 May, so these dates are bound as text and read here (API-3).
/// </summary>
internal static class QueryDates
{
    private const string Format = "yyyy-MM-dd";

    /// <summary>The date named <paramref name="name"/>, or null with a 400 error added to <paramref name="modelState"/> when it is missing (and required) or malformed.</summary>
    public static DateOnly? Read(ModelStateDictionary modelState, string name, string? text, bool isRequired)
    {
        if (text is null)
        {
            if (isRequired)
            {
                modelState.AddModelError(name, $"'{name}' is required. Send it as YYYY-MM-DD, for example 2026-11-16.");
            }

            return null;
        }

        if (DateOnly.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        modelState.AddModelError(name, $"'{text}' is not a date. Send '{name}' as YYYY-MM-DD, for example 2026-11-16.");
        return null;
    }
}
