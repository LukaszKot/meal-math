using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MealMath.Api.Tests;

public sealed class IssuerFixture : IAsyncLifetime
{
    public const string Audience = "api://meal-math-test";
    public const string UserId = "00000000-0000-0000-0000-0000000000a1";
    public const string UserName = "Ada Lovelace";
    public const string UserEmail = "ada@example.test";

    private const int IssuerPort = 8080;

    private readonly IContainer issuer = new ContainerBuilder("ghcr.io/navikt/mock-oauth2-server:8.0.1")
        .WithPortBinding(IssuerPort, true)
        .WithEnvironment("JSON_CONFIG", IssuerConfig())
        .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request
            .ForPort(IssuerPort)
            .ForPath("/default/.well-known/openid-configuration")))
        .Build();

    private WebApplicationFactory<Program>? factory;

    private string IssuerUrl => $"http://{issuer.Hostname}:{issuer.GetMappedPublicPort(IssuerPort)}/default";

    public HttpClient CreateClient() => factory!.CreateClient();

    public HttpClient CreateClient(string accessToken)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        return client;
    }

    public Task<string> ValidTokenAsync() => TokenAsync(TokenKind.Valid);

    public Task<string> TokenWithoutScopeAsync() => TokenAsync(TokenKind.WithoutScope);

    public Task<string> TokenForAnotherAudienceAsync() => TokenAsync(TokenKind.AnotherAudience);

    public async ValueTask InitializeAsync()
    {
        await issuer.StartAsync();
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseSetting("Authentication:Authority", IssuerUrl)
            .UseSetting("Authentication:Audience", Audience)
            .UseSetting("Authentication:RequireHttpsMetadata", "false"));
    }

    public async ValueTask DisposeAsync()
    {
        if (factory is not null)
        {
            await factory.DisposeAsync();
        }

        await issuer.DisposeAsync();
    }

    private async Task<string> TokenAsync(string kind)
    {
        using var http = new HttpClient();
        using var response = await http.PostAsync(
            $"{IssuerUrl}/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = UserId,
                ["client_secret"] = "test-secret",
                ["scope"] = kind,
            }),
            TestContext.Current.CancellationToken);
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
