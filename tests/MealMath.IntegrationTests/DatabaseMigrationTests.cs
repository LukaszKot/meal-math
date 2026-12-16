using DotNet.Testcontainers.Builders;

using Microsoft.Data.SqlClient;

namespace MealMath.IntegrationTests;

public class DatabaseMigrationTests(SqlServerFixture fixture) : IClassFixture<SqlServerFixture>
{
    private const string CreateIdentityUsers = """
        CREATE USER [id-meal-math-api] WITHOUT LOGIN;
        CREATE USER [id-meal-math-jobs] WITHOUT LOGIN;
        """;

    [Theory]
    [InlineData("id-meal-math-api")]
    [InlineData("id-meal-math-jobs")]
    public async Task Migrate_grants_the_identity_read_and_write_only(string user)
    {
        var database = $"grants_{user.Replace('-', '_')}";
        var connectionString = await CreateDatabaseAsync(database, CreateIdentityUsers);

        Assert.Equal(0, await RunMigrateAsync(fixture.NetworkConnectionString(database)));

        Assert.Equal(1, await ScalarAsync(connectionString, $"SELECT IS_ROLEMEMBER(N'db_datareader', N'{user}')"));
        Assert.Equal(1, await ScalarAsync(connectionString, $"SELECT IS_ROLEMEMBER(N'db_datawriter', N'{user}')"));
        Assert.Equal(0, await ScalarAsync(connectionString, $"SELECT IS_ROLEMEMBER(N'db_owner', N'{user}')"));
    }

    [Fact]
    public async Task Migrate_applies_without_the_identities()
    {
        var connectionString = await CreateDatabaseAsync("without_identities");

        Assert.Equal(0, await RunMigrateAsync(fixture.NetworkConnectionString("without_identities")));

        Assert.True(await AppliedMigrationsAsync(connectionString) > 0);
    }

    [Fact]
    public async Task Migrate_twice_succeeds()
    {
        var connectionString = await CreateDatabaseAsync("twice", CreateIdentityUsers);

        Assert.Equal(0, await RunMigrateAsync(fixture.NetworkConnectionString("twice")));
        var applied = await AppliedMigrationsAsync(connectionString);
        Assert.Equal(0, await RunMigrateAsync(fixture.NetworkConnectionString("twice")));

        Assert.Equal(applied, await AppliedMigrationsAsync(connectionString));
    }

    [Fact]
    public async Task Migrate_exits_non_zero_when_it_cannot_connect()
    {
        await CreateDatabaseAsync("wrong_password");
        var connectionString = new SqlConnectionStringBuilder(fixture.NetworkConnectionString("wrong_password"))
        {
            Password = "not-the-password",
        }.ConnectionString;

        Assert.NotEqual(0, await RunMigrateAsync(connectionString));
    }

    private async Task<long> RunMigrateAsync(string connectionString)
    {
        await using var migrate = new ContainerBuilder(fixture.ApiImage)
            .WithNetwork(fixture.Network)
            .WithEntrypoint("dotnet", "/app/jobs/MealMath.Jobs.dll")
            .WithCommand("migrate")
            .WithEnvironment("ConnectionStrings__MealMath", connectionString)
            .Build();

        await migrate.StartAsync(TestContext.Current.CancellationToken);

        return await migrate.GetExitCodeAsync(TestContext.Current.CancellationToken);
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
