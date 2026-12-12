using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MealMath.Api.Tests;

public class CorsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string WebOrigin = "https://web.example.test";
    private const string LocalDevOrigin = "http://localhost:5173";

    [Fact]
    public async Task Allows_the_configured_web_origin()
    {
        var response = await PreflightAsync(
            factory.WithWebHostBuilder(b => b.UseSetting("Cors:AllowedOrigins:0", WebOrigin)), WebOrigin);

        Assert.Equal(WebOrigin, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Rejects_other_origins()
    {
        var response = await PreflightAsync(
            factory.WithWebHostBuilder(b => b.UseSetting("Cors:AllowedOrigins:0", WebOrigin)), "https://evil.example.test");

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Allows_localhost_in_development()
    {
        var response = await PreflightAsync(
            factory.WithWebHostBuilder(b => b.UseEnvironment("Development")), LocalDevOrigin);

        Assert.Equal(LocalDevOrigin, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Rejects_localhost_outside_development()
    {
        var response = await PreflightAsync(
            factory.WithWebHostBuilder(b => b.UseEnvironment("Production")), LocalDevOrigin);

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    private static async Task<HttpResponseMessage> PreflightAsync(WebApplicationFactory<Program> app, string origin)
    {
        using var client = app.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/health");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        request.Headers.Add("Access-Control-Request-Headers", "authorization");

        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
