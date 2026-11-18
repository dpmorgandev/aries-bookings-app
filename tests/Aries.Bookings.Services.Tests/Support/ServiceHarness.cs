using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace Aries.Bookings.Services.Tests.Support;

/// <summary>
/// One use case's world: the fake repositories and audit log share one <see cref="FakeUnitOfWork"/>, so a test sees
/// exactly what one save committed. The clock is at <see cref="TestClock.Now"/>. It always holds an active admin
/// (<see cref="Admin"/>) and a deactivated one (<see cref="DeactivatedAdmin"/>).
/// </summary>
public sealed class ServiceHarness
{
    public static readonly Guid AdminId = new("0193b2c0-0000-7000-8000-000000000501");
    public static readonly Guid DeactivatedAdminId = new("0193b2c0-0000-7000-8000-000000000502");

    public ServiceHarness(User[] users, Resource[] resources)
    {
        AuditLog = new FakeAuditLog(UnitOfWork);
        User[] admins =
        [
            new UserBuilder().WithId(AdminId).WithName("Greta Vale").WithEmail("greta.vale@example.org").WithRole(Role.Admin).Build(),
            new UserBuilder().WithId(DeactivatedAdminId).WithName("Hugo Brandt").WithEmail("hugo.brandt@example.org")
                .WithRole(Role.Admin).Inactive().Build(),
        ];
        Users = new FakeUserRepository([.. admins, .. users]) { UnitOfWork = UnitOfWork };
        Resources = new FakeResourceRepository(resources) { UnitOfWork = UnitOfWork };
    }

    /// <summary>The active admin, on the web app (AUDIT-1's channel comes from the actor).</summary>
    public static Actor Admin { get; } = new(AdminId, Role.Admin, Channel.Ui, null);

    /// <summary>An admin whose token predates their deactivation (USER-3).</summary>
    public static Actor DeactivatedAdmin { get; } = new(DeactivatedAdminId, Role.Admin, Channel.Ui, null);

    public FakeUnitOfWork UnitOfWork { get; } = new();

    public FakeAuditLog AuditLog { get; }

    public FakeUserRepository Users { get; }

    public FakeResourceRepository Resources { get; }

    public FakeTimeProvider Clock { get; } = new(TestClock.Now);

    public static ServiceHarness WithUsers(params User[] users) => new(users, []);

    public static ServiceHarness WithResources(params Resource[] resources) => new([], resources);

    public UserService UserService() => new(Users, AuditLog, UnitOfWork, Clock);

    public ResourceService ResourceService() => new(Resources, Users, AuditLog, UnitOfWork, Clock);

    /// <summary>The leading 48 bits of a version 7 id are its Unix milliseconds: the id was made from <paramref name="now"/>.</summary>
    public static void AssertVersion7From(DateTimeOffset now, Guid id)
    {
        Assert.Equal(7, id.Version);
        Assert.StartsWith(Guid.CreateVersion7(now).ToString("N")[..12], id.ToString("N"), StringComparison.Ordinal);
    }
}
