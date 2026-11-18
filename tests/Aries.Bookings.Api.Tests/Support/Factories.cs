using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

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
