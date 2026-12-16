using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;

using Microsoft.Data.SqlClient;

using Testcontainers.MsSql;

namespace MealMath.IntegrationTests;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private const string SqlServerAlias = "sql";

    private readonly INetwork network;
    private readonly MsSqlContainer sqlServer;

    public SqlServerFixture()
    {
        network = new NetworkBuilder().Build();
        sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithNetwork(network)
            .WithNetworkAliases(SqlServerAlias)
            .Build();
    }

    public INetwork Network => network;

    public IFutureDockerImage ApiImage { get; private set; } = null!;

    public string ConnectionString => sqlServer.GetConnectionString();

    public string NetworkConnectionString(string database) =>
        new SqlConnectionStringBuilder(sqlServer.GetConnectionString())
        {
            DataSource = $"{SqlServerAlias},{MsSqlBuilder.MsSqlPort}",
            InitialCatalog = database,
        }.ConnectionString;

    public async ValueTask InitializeAsync()
    {
        await network.CreateAsync();
        var startSqlServer = sqlServer.StartAsync();
        ApiImage = await SharedApiImage.GetAsync();
        await startSqlServer;
    }

    public async ValueTask DisposeAsync()
    {
        await sqlServer.DisposeAsync();
        await network.DisposeAsync();
    }
}
