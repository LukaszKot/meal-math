using Testcontainers.MsSql;

namespace MealMath.Infrastructure.Tests;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public string ConnectionString => sqlServer.GetConnectionString();

    public async ValueTask InitializeAsync() => await sqlServer.StartAsync();

    public async ValueTask DisposeAsync() => await sqlServer.DisposeAsync();
}
