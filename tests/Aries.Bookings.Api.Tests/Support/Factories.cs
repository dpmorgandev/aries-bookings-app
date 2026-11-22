using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary><c>Demo:PickerEnabled=false</c>: the two demo routes answer 404 (api-contract C3.7).</summary>
public sealed class DemoPickerOffApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    protected override bool DemoPickerEnabled => false;
}

/// <summary>
/// App traffic (<c>ConnectionStrings:Bookings</c>) points at a closed port; migrations still run on the class's
/// database, so the app starts. <c>/health</c> must answer anyway (api-contract C6).
/// </summary>
public sealed class UnreachableAppDatabaseApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    protected override string AppConnectionString => "Host=127.0.0.1;Port=1;Database=unreachable;Username=unreachable;Timeout=2";
}

/// <summary>Adds <see cref="ProbeController"/> and captures the app's log lines.</summary>
public sealed class ProbeApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    public CapturingLoggerProvider Logs { get; } = new();

    protected override void ConfigureExtraTestServices(IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(ProbeController).Assembly);
        services.AddSingleton<ILoggerProvider>(Logs);
    }
}

/// <summary>
/// A fresh database without the seed, the app's clock at seed.json's <c>now</c> (<see cref="DesignSeed.Now"/>,
/// 2026-11-23T10:00:00Z, Mon 23/11/2026 10:00 London): for a criterion that names the seed day but brings its own
/// rows (F4-4.3). <see cref="DayClock"/> is the app's <see cref="TimeProvider"/> here, not the base class's
/// <see cref="ApiFactory.Clock"/>.
/// </summary>
public sealed class SeedDayClockApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    public FakeTimeProvider DayClock { get; } = new(DesignSeed.Now);

    protected override void ConfigureExtraTestServices(IServiceCollection services)
    {
        services.RemoveAll<TimeProvider>();
        services.AddSingleton<TimeProvider>(DayClock);
    }
}

/// <summary>
/// F8/3: the app's clock at Tue 15/06/2027 08:00Z, 09:00 London in British Summer Time, so a London HH:mm in a problem's
/// words differs from the UTC one by an hour. <see cref="SummerClock"/> is the app's <see cref="TimeProvider"/> here, not
/// the base class's <see cref="ApiFactory.Clock"/>.
/// </summary>
public sealed class SummerTimeClockApiFactory(PostgresFixture postgres) : ApiFactory(postgres)
{
    public static readonly DateTimeOffset SummerNow = new(2027, 6, 15, 8, 0, 0, TimeSpan.Zero);

    public FakeTimeProvider SummerClock { get; } = new(SummerNow);

    protected override void ConfigureExtraTestServices(IServiceCollection services)
    {
        services.RemoveAll<TimeProvider>();
        services.AddSingleton<TimeProvider>(SummerClock);
    }
}
