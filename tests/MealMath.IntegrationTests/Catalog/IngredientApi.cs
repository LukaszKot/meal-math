using System.Net;
using System.Net.Http.Json;

namespace MealMath.IntegrationTests.Catalog;

public static class IngredientApi
{
    public const string Endpoint = "/api/v1/ingredients";

    public static readonly IngredientRequest Egg = new("Egg", "g", 143m, 12.6m, 0.7m, 9.5m, 50m);

    public static readonly IngredientRequest Milk = new("Milk", "ml", 64m, 3.3m, 4.8m, 3.6m, null);

    public static async Task<IngredientResponse> CreateAsync(ApiFixture fixture, Guid userId, IngredientRequest request)
    {
        using var client = await fixture.CreateClientAsync(userId);

        return await CreateAsync(client, request);
    }

    public static async Task<IngredientResponse> CreateAsync(HttpClient client, IngredientRequest request)
    {
        using var response = await client.PostAsJsonAsync(Endpoint, request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<CreatedResponse>(TestContext.Current.CancellationToken);

        return await GetAsync(client, created!.Id);
    }

    public static async Task<List<IngredientResponse>> ListAsync(HttpClient client, string? search = null) =>
        (await client.GetFromJsonAsync<List<IngredientResponse>>(
            search is null ? Endpoint : $"{Endpoint}?search={Uri.EscapeDataString(search)}",
            TestContext.Current.CancellationToken))!;

    public static async Task<IngredientResponse> GetAsync(HttpClient client, Guid id) =>
        (await client.GetFromJsonAsync<IngredientResponse>($"{Endpoint}/{id}", TestContext.Current.CancellationToken))!;
}

public sealed record CreatedResponse(Guid Id);

public sealed record IngredientRequest(
    string Name,
    string BaseUnit,
    decimal Kcal,
    decimal Protein,
    decimal Carbs,
    decimal Fat,
    decimal? UnitsPerPiece);

public sealed record IngredientResponse(
    Guid Id,
    string Name,
    string BaseUnit,
    decimal Kcal,
    decimal Protein,
    decimal Carbs,
    decimal Fat,
    decimal? UnitsPerPiece,
    DateTimeOffset? ArchivedAt);
