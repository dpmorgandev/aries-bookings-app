using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Contracts;

/// <summary>Every number in the list is an ISO weekday, 1 (Monday) to 7 (Sunday): a shape error otherwise (api-contract C2.6).</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class IsoWeekdaysAttribute : ValidationAttribute
{
    private const int Monday = 1;
    private const int Sunday = 7;

    public override bool IsValid(object? value) =>
        value is not int[] days || days.All(day => day is >= Monday and <= Sunday);

    public override string FormatErrorMessage(string name) =>
        $"{name} lists weekdays as numbers from 1 (Monday) to 7 (Sunday). Use only those numbers.";
}
