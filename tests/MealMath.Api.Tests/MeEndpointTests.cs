using System.Net;
using System.Net.Http.Json;

namespace MealMath.Api.Tests;

public class MeEndpointTests(IssuerFixture fixture) : IClassFixture<IssuerFixture>
{
    [Fact]
    public async Task Without_a_token_returns_401()
    {
        using var client = fixture.CreateClient();

        var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task With_a_token_for_another_audience_returns_401()
    {
        var response = await GetMeAsync(await fixture.TokenForAnotherAudienceAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Without_the_access_as_user_scope_returns_403()
    {
        var response = await GetMeAsync(await fixture.TokenWithoutScopeAsync());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Returns_the_signed_in_user()
    {
        var response = await GetMeAsync(await fixture.ValidTokenAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var me = await response.Content.ReadFromJsonAsync<Me>(TestContext.Current.CancellationToken);
        Assert.Equal(new Me(IssuerFixture.UserId, IssuerFixture.UserName, IssuerFixture.UserEmail), me);
    }

    private async Task<HttpResponseMessage> GetMeAsync(string accessToken)
    {
        using var client = fixture.CreateClient(accessToken);

        return await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);
    }

    private sealed record Me(string Id, string? Name, string? Email);
}
