using Aries.Bookings.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aries.Bookings.Api.Tests.Platform;

/// <summary>
/// Finding F7/1 (architecture C11, data-model C3): the SQL in the EF model, the model snapshot and every migration's
/// Designer holds no carriage return, so the model and the snapshot agree on a CRLF and an LF checkout alike, and
/// <c>dotnet ef migrations has-pending-model-changes</c> and Migrate at start-up see no change. No database is
/// needed: the context is built through <see cref="PersistenceServiceCollectionExtensions.AddPersistence"/> with the
/// Npgsql provider and a connection string that is never opened.
/// </summary>
public sealed class ModelSqlLineEndingTests : IDisposable
{
    private const string ValuesCheck = "ck_constraints_values";
    private const string ConstraintsMigration = "20261120175225_ConstraintsAndCatering";

    private readonly ServiceProvider provider;
    private readonly IServiceScope scope;
    private readonly BookingsDbContext context;

    public ModelSqlLineEndingTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Bookings"] = "Host=model-only.invalid;Database=model_only",
            })
            .Build();
        provider = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddPersistence()
            .BuildServiceProvider();
        scope = provider.CreateScope();
        context = scope.ServiceProvider.GetRequiredService<BookingsDbContext>();
    }

    public void Dispose()
    {
        scope.Dispose();
        provider.Dispose();
    }

    private IModel DesignTimeModel => context.GetService<IDesignTimeModel>().Model;

    private IMigrationsAssembly Migrations => context.GetService<IMigrationsAssembly>();

    private static IEnumerable<(string Where, string Sql)> SqlIn(IReadOnlyModel model)
    {
        foreach (var entity in model.GetEntityTypes())
        {
            foreach (var check in entity.GetCheckConstraints())
            {
                yield return ($"{entity.Name} check {check.Name ?? check.ModelName}", check.Sql);
            }

            foreach (var index in entity.GetIndexes())
            {
                if (index.GetFilter() is { } filter)
                {
                    yield return ($"{entity.Name} index {index.GetDatabaseName()} filter", filter);
                }
            }

            foreach (var property in entity.GetProperties())
            {
                if (property.GetDefaultValueSql() is { } defaultSql)
                {
                    yield return ($"{entity.Name}.{property.Name} default", defaultSql);
                }

                if (property.GetComputedColumnSql() is { } computedSql)
                {
                    yield return ($"{entity.Name}.{property.Name} computed", computedSql);
                }
            }
        }
    }

    private static string ValuesCheckSql(IReadOnlyModel model) =>
        model.GetEntityTypes()
            .Single(entity => entity.GetTableName() == "constraints")
            .GetCheckConstraints()
            .Single(check => (check.Name ?? check.ModelName) == ValuesCheck)
            .Sql;

    private static void AssertNoCarriageReturn(string model, IEnumerable<(string Where, string Sql)> sql)
    {
        var withCarriageReturn = sql.Where(item => item.Sql.Contains('\r', StringComparison.Ordinal)).Select(item => item.Where).ToList();
        Assert.True(
            withCarriageReturn.Count == 0,
            $"{model}: SQL with a carriage return (\\r), which ties the model to the checkout's line endings: {string.Join("; ", withCarriageReturn)}.");
    }

    private static string Describe(MigrationOperation operation) => operation switch
    {
        AddCheckConstraintOperation add => $"AddCheckConstraint {add.Table}.{add.Name}",
        DropCheckConstraintOperation drop => $"DropCheckConstraint {drop.Table}.{drop.Name}",
        TableOperation table => $"{operation.GetType().Name} {table.Name}",
        ColumnOperation column => $"{operation.GetType().Name} {column.Table}.{column.Name}",
        _ => operation.GetType().Name,
    };

    [Fact]
    [Trait("Rule", "AUDIT-4")]
    [Trait("Finding", "F7/1")]
    public void F7_1_1_Design_time_model_SQL_has_no_carriage_return_and_ck_constraints_values_matches_its_migration()
    {
        var model = DesignTimeModel;
        var migration = Migrations.CreateMigration(Migrations.Migrations[ConstraintsMigration], context.Database.ProviderName!);
        var migrationSql = migration.UpOperations
            .OfType<CreateTableOperation>()
            .Single(table => table.Name == "constraints")
            .CheckConstraints
            .Single(check => check.Name == ValuesCheck)
            .Sql;

        AssertNoCarriageReturn("The design-time model", SqlIn(model));
        Assert.Equal(migrationSql, ValuesCheckSql(model));
    }

    [Fact]
    [Trait("Rule", "AUDIT-4")]
    [Trait("Finding", "F7/1")]
    public void F7_1_2_Model_snapshot_and_every_migration_Designer_hold_no_carriage_return_in_their_SQL()
    {
        var snapshot = Migrations.ModelSnapshot?.Model;
        Assert.NotNull(snapshot);
        var snapshotSql = SqlIn(snapshot).ToList();
        Assert.Contains(snapshotSql, item => item.Where.EndsWith($"check {ValuesCheck}", StringComparison.Ordinal));

        var sql = snapshotSql.Select(item => ($"BookingsDbContextModelSnapshot: {item.Where}", item.Sql)).ToList();
        foreach (var (id, type) in Migrations.Migrations)
        {
            var target = Migrations.CreateMigration(type, context.Database.ProviderName!).TargetModel;
            Assert.NotNull(target);
            sql.AddRange(SqlIn(target).Select(item => ($"{id}.Designer: {item.Where}", item.Sql)));
        }

        AssertNoCarriageReturn("The model snapshot and the migration Designers", sql);
    }

    [Fact]
    [Trait("Rule", "AUDIT-4")]
    [Trait("Finding", "F7/1")]
    public void F7_1_3_Migrations_model_differ_finds_no_difference_between_the_model_and_the_snapshot()
    {
        var snapshot = Migrations.ModelSnapshot?.Model;
        Assert.NotNull(snapshot);
        if (snapshot is IMutableModel mutable)
        {
            snapshot = mutable.FinalizeModel();
        }

        snapshot = context.GetService<IModelRuntimeInitializer>().Initialize(snapshot);

        var differences = context.GetService<IMigrationsModelDiffer>()
            .GetDifferences(snapshot.GetRelationalModel(), DesignTimeModel.GetRelationalModel());

        Assert.True(
            differences.Count == 0,
            $"The model differs from BookingsDbContextModelSnapshot ({differences.Count}): {string.Join("; ", differences.Select(Describe))}.");
    }
}
