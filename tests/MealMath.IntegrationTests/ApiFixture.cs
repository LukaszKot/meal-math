using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;

using MealMath.Catalog.Infrastructure.Persistence;
using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;
using MealMath.Tenancy.Domain.ValueObjects;
using MealMath.Tenancy.Infrastructure.Persistence;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using Testcontainers.MsSql;

namespace MealMath.IntegrationTests;

public sealed class ApiFixture : IAsyncLifetime
{
    public const string Audience = "api://meal-math-test";
    public const string UserId = "00000000-0000-0000-0000-0000000000a1";
    public const string UserName = "Ada Lovelace";
    public const string UserEmail = "ada@example.test";

    private const string IssuerAlias = "issuer";
    private const int IssuerPort = 8080;
    private const int ApiPort = 8080;
    private const string SqlServerAlias = "sql";
    private const string Database = "mealmath";

    private readonly INetwork network;
    private readonly IContainer issuer;
    private readonly MsSqlContainer sqlServer;
    private IContainer? api;

    public ApiFixture()
    {
        network = new NetworkBuilder().Build();
        issuer = new ContainerBuilder("ghcr.io/navikt/mock-oauth2-server:8.0.1")
            .WithNetwork(network)
            .WithNetworkAliases(IssuerAlias)
            .WithPortBinding(IssuerPort, true)
            .WithEnvironment("JSON_CONFIG", IssuerConfig())
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request
                .ForPort(IssuerPort)
                .ForPath("/default/.well-known/openid-configuration")))
            .Build();
        sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithNetwork(network)
            .WithNetworkAliases(SqlServerAlias)
            .Build();
    }

    public string ConnectionString =>
        new SqlConnectionStringBuilder(sqlServer.GetConnectionString()) { InitialCatalog = Database }.ConnectionString;

    public HttpClient CreateClient() =>
        new() { BaseAddress = new Uri($"http://{api!.Hostname}:{api.GetMappedPublicPort(ApiPort)}") };

    public HttpClient CreateClient(string accessToken)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        return client;
    }

    public async Task<HttpClient> CreateClientAsync(Guid userId) =>
        CreateClient(await ValidTokenAsync(userId.ToString()));

    public TenancyDbContext CreateDbContext(TenantId? tenantId = null) =>
        new(
            new DbContextOptionsBuilder<TenancyDbContext>().UseSqlServer(ConnectionString).Options,
            new TenantContext { TenantId = tenantId });

    public CatalogDbContext CreateCatalogDbContext(TenantId? tenantId = null) =>
        new(
            new DbContextOptionsBuilder<CatalogDbContext>().UseSqlServer(ConnectionString).Options,
            new TenantContext { TenantId = tenantId });

    public async Task<TenantId> SignInAsync(Guid userId)
    {
        using var client = await CreateClientAsync(userId);
        using var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();

        return await TenantIdOfAsync(userId);
    }

    public async Task<TenantId> TenantIdOfAsync(Guid userId)
    {
        await using var db = CreateDbContext();

        return await db.UserProfiles.IgnoreQueryFilters()
            .Where(user => user.Id == new UserProfileId(userId))
            .Select(user => user.TenantId)
            .SingleAsync(TestContext.Current.CancellationToken);
    }

    public Task<string> ValidTokenAsync(string userId = UserId) => TokenAsync(TokenKind.Valid, userId);

    public Task<string> TokenWithoutScopeAsync() => TokenAsync(TokenKind.WithoutScope, UserId);

    public Task<string> TokenForAnotherAudienceAsync() => TokenAsync(TokenKind.AnotherAudience, UserId);

    public async ValueTask InitializeAsync()
    {
        await network.CreateAsync();
        var startIssuer = issuer.StartAsync();
        var startSqlServer = sqlServer.StartAsync();
        var apiImage = await SharedApiImage.GetAsync();
        await startIssuer;
        await startSqlServer;

        var networkConnectionString = new SqlConnectionStringBuilder(sqlServer.GetConnectionString())
        {
            DataSource = $"{SqlServerAlias},{MsSqlBuilder.MsSqlPort}",
            InitialCatalog = Database,
        }.ConnectionString;
        var migrateExitCode = await MigrateJob.RunAsync(apiImage, network, networkConnectionString);
        if (migrateExitCode != 0)
        {
            throw new InvalidOperationException($"The migrate job exited with {migrateExitCode}.");
        }

        api = new ContainerBuilder(apiImage)
            .WithNetwork(network)
            .WithPortBinding(ApiPort, true)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("Authentication__Authority", $"http://{IssuerAlias}:{IssuerPort}/default")
            .WithEnvironment("Authentication__Audience", Audience)
            .WithEnvironment("Authentication__RequireHttpsMetadata", "false")
            .WithEnvironment("ConnectionStrings__MealMath", networkConnectionString)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request
                .ForPort(ApiPort)
                .ForPath("/health")))
            .Build();
        await api.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (api is not null)
        {
            await api.DisposeAsync();
        }

        await issuer.DisposeAsync();
        await sqlServer.DisposeAsync();
        await network.DisposeAsync();
    }

    private async Task<string> TokenAsync(string kind, string userId)
    {
        using var http = new HttpClient();
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"http://{issuer.Hostname}:{issuer.GetMappedPublicPort(IssuerPort)}/default/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = userId,
                ["client_secret"] = "test-secret",
                ["scope"] = kind,
            }),
        };
        request.Headers.Host = $"{IssuerAlias}:{IssuerPort}";

        using var response = await http.SendAsync(request, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(TestContext.Current.CancellationToken);

        return token!.AccessToken;
    }

    private static string IssuerConfig()
    {
        static object Mapping(string kind, string audience, string? scope)
        {
            var claims = new Dictionary<string, object>
            {
                ["sub"] = "${clientId}",
                ["oid"] = "${clientId}",
                ["name"] = UserName,
                ["email"] = UserEmail,
                ["aud"] = new[] { audience },
            };
            if (scope is not null)
            {
                claims["scp"] = scope;
            }

            return new { requestParam = "scope", match = kind, claims };
        }

        return JsonSerializer.Serialize(new
        {
            interactiveLogin = false,
            tokenCallbacks = new[]
            {
                new
                {
                    issuerId = "default",
                    tokenExpiry = 3600,
                    requestMappings = new[]
                    {
                        Mapping(TokenKind.Valid, Audience, "access_as_user"),
                        Mapping(TokenKind.WithoutScope, Audience, null),
                        Mapping(TokenKind.AnotherAudience, "api://another-app", "access_as_user"),
                    },
                },
            },
        });
    }

    private static class TokenKind
    {
        public const string Valid = "valid";
        public const string WithoutScope = "without-scope";
        public const string AnotherAudience = "another-audience";
    }

    private sealed record TokenResponse([property: JsonPropertyName("access_token")] string AccessToken);
}
