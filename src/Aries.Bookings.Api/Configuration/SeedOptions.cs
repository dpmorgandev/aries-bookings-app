using System.ComponentModel.DataAnnotations;

namespace Aries.Bookings.Api.Configuration;

/// <summary>Section <c>Seed</c> (architecture C10, DATA-2): seeding needs the shared demo password.</summary>
public sealed class SeedOptions : IValidatableObject
{
    public bool Enabled { get; init; }

    public string? DemoPassword { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Enabled && string.IsNullOrWhiteSpace(DemoPassword))
        {
            yield return new ValidationResult("Seed:DemoPassword must be set when Seed:Enabled is true.", [nameof(DemoPassword)]);
        }
    }
}
