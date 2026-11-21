using Aries.Bookings.Domain.Constraints;

namespace Aries.Bookings.Services.Ports;

/// <summary>
/// One <c>constraints</c> row of a scope: its <c>constraints.id</c> beside its typed value (data-model C3, C8). The
/// domain constraint carries no id; Services chooses each kind's id and the Constraint audit entry names it.
/// </summary>
public sealed record ConstraintRow(Guid Id, Constraint Constraint);
