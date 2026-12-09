using MealMath.Infrastructure.Persistence;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace MealMath.Infrastructure.Tests;

// The migrations the meal-math-migrate job applies before each rollout
// (ADR-0001), against SQL Server in Docker. One fresh database per test.
public class DatabaseMigrationTests(SqlServerFixture fixture) : IClassFixture<SqlServerFixture>
{
    private const string CreateIdentityUsers = """
        CREATE USER [id-meal-math-api] WITHOUT LOGIN;
        CREATE USER [id-meal-math-jobs] WITHOUT LOGIN;
        """;

    // Platform creates these users but grants them no role (PA-281).
    [Theory]
    [InlineData("id-meal-math-api")]
    [InlineData("id-meal-math-jobs")]
    public async Task Migrate_grants_the_identity_read_and_write_only(string user)
    {
        var connectionString = await CreateDatabaseAsync($"grants_{user.Replace('-', '_')}", CreateIdentityUsers);

        await MigrateAsync(connectionString);

        Assert.Equal(1, await ScalarAsync(connectionString, $"SELECT IS_ROLEMEMBER(N'db_datareader', N'{user}')"));
        Assert.Equal(1, await ScalarAsync(connectionString, $"SELECT IS_ROLEMEMBER(N'db_datawriter', N'{user}')"));
        Assert.Equal(0, await ScalarAsync(connectionString, $"SELECT IS_ROLEMEMBER(N'db_owner', N'{user}')"));
    }

    // Local and test databases have no identity users.
    [Fact]
    public async Task Migrate_applies_without_the_identities()
    {
        var connectionString = await CreateDatabaseAsync("without_identities");

        await MigrateAsync(connectionString);

        Assert.True(await AppliedMigrationsAsync(connectionString) > 0);
    }

    // CI runs the job before every rollout, mostly with nothing new to apply.
    [Fact]
    public async Task Migrate_twice_succeeds()
    {
        var connectionString = await CreateDatabaseAsync("twice", CreateIdentityUsers);

        await MigrateAsync(connectionString);
        var applied = await AppliedMigrationsAsync(connectionString);
        await MigrateAsync(connectionString);

        Assert.Equal(applied, await AppliedMigrationsAsync(connectionString));
    }

    // An unhandled exception exits the job non-zero, which fails the
    // execution and stops the rollout.
    [Fact]
    public async Task Migrate_throws_when_it_cannot_connect()
    {
        var connectionString = new SqlConnectionStringBuilder(await CreateDatabaseAsync("wrong_password"))
        {
            Password = "not-the-password",
        }.ConnectionString;

        await Assert.ThrowsAnyAsync<Exception>(() => MigrateAsync(connectionString));
    }

    private static async Task MigrateAsync(string connectionString)
    {
        await using var services = new ServiceCollection().AddPersistence(connectionString).BuildServiceProvider();

        await DatabaseMigrator.MigrateAsync(services, TestContext.Current.CancellationToken);
    }

    private async Task<string> CreateDatabaseAsync(string name, string? setup = null)
    {
        await ExecuteAsync(fixture.ConnectionString, $"CREATE DATABASE [{name}];");

        var connectionString = new SqlConnectionStringBuilder(fixture.ConnectionString) { InitialCatalog = name }.ConnectionString;
        if (setup is not null)
        {
            await ExecuteAsync(connectionString, setup);
        }

        return connectionString;
    }

    private static Task<int> AppliedMigrationsAsync(string connectionString) =>
        ScalarAsync(connectionString, "SELECT COUNT(*) FROM [mealmath].[__EFMigrationsHistory]");

    private static async Task<int> ScalarAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand(sql, connection);

        return Convert.ToInt32(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }

    private static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }
}
