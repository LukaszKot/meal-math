using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.AspNetCore.Mvc;

using static MealMath.IntegrationTests.Catalog.IngredientApi;

namespace MealMath.IntegrationTests.Catalog;

public class IngredientEndpointTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    public static TheoryData<IngredientRequest> InvalidRequests() =>
    [
        Egg with { Kcal = -1m },
        Egg with { Fat = -0.1m },
        Egg with { UnitsPerPiece = 0m },
        Egg with { Name = "  " },
        Egg with { Name = new string('a', 101) },
        Egg with { BaseUnit = "kg" },
    ];

    [Fact]
    public async Task Without_a_token_returns_401()
    {
        using var client = fixture.CreateClient();

        var response = await client.GetAsync(Endpoint, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Creating_returns_only_the_id_and_the_location_of_the_new_ingredient()
    {
        using var client = await NewUserAsync();

        using var response = await client.PostAsJsonAsync(Endpoint, Egg, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var id = Assert.Single(body.RootElement.EnumerateObject(), property => property.Name == "id").Value.GetGuid();
        Assert.Single(body.RootElement.EnumerateObject());
        Assert.Equal(
            new IngredientResponse(id, "Egg", "g", 143m, 12.6m, 0.7m, 9.5m, 50m, null),
            await client.GetFromJsonAsync<IngredientResponse>(response.Headers.Location, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_name_is_stored_trimmed()
    {
        using var client = await NewUserAsync();

        var created = await CreateAsync(client, Egg with { Name = "  Egg  " });

        Assert.Equal("Egg", created.Name);
    }

    [Fact]
    public async Task An_updated_ingredient_has_its_new_values()
    {
        using var client = await NewUserAsync();
        var egg = await CreateAsync(client, Egg);

        using var response = await client.PutAsJsonAsync($"{Endpoint}/{egg.Id}", Milk, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(new IngredientResponse(egg.Id, "Milk", "ml", 64m, 3.3m, 4.8m, 3.6m, null, null), await GetAsync(client, egg.Id));
    }

    [Fact]
    public async Task The_list_is_sorted_by_name_and_search_matches_part_of_a_name_ignoring_case()
    {
        using var client = await NewUserAsync();
        await CreateAsync(client, Egg with { Name = "Rice" });
        await CreateAsync(client, Egg with { Name = "Eggplant" });
        await CreateAsync(client, Egg);

        Assert.Equal(["Egg", "Eggplant", "Rice"], (await ListAsync(client)).Select(i => i.Name));
        Assert.Equal(["Egg", "Eggplant"], (await ListAsync(client, "EGG")).Select(i => i.Name));
        Assert.Equal(["Eggplant"], (await ListAsync(client, "plan")).Select(i => i.Name));
    }

    [Fact]
    public async Task Creating_a_name_that_differs_only_in_case_returns_409()
    {
        using var client = await NewUserAsync();
        await CreateAsync(client, Egg);

        using var response = await client.PostAsJsonAsync(Endpoint, Egg with { Name = "eGG" }, TestContext.Current.CancellationToken);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "already exists");
    }

    [Fact]
    public async Task Renaming_to_another_ingredients_name_returns_409()
    {
        using var client = await NewUserAsync();
        await CreateAsync(client, Egg);
        var milk = await CreateAsync(client, Milk);

        using var response = await client.PutAsJsonAsync($"{Endpoint}/{milk.Id}", Milk with { Name = "EGG" }, TestContext.Current.CancellationToken);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "already exists");
        Assert.Equal("Milk", (await GetAsync(client, milk.Id)).Name);
    }

    [Fact]
    public async Task Renaming_an_ingredient_to_its_own_name_in_another_case_is_allowed()
    {
        using var client = await NewUserAsync();
        var egg = await CreateAsync(client, Egg);

        using var response = await client.PutAsJsonAsync($"{Endpoint}/{egg.Id}", Egg with { Name = "EGG" }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("EGG", (await GetAsync(client, egg.Id)).Name);
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task Creating_with_invalid_values_returns_400(IngredientRequest request)
    {
        using var client = await NewUserAsync();

        using var response = await client.PostAsJsonAsync(Endpoint, request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await ListAsync(client));
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task Updating_with_invalid_values_returns_400(IngredientRequest request)
    {
        using var client = await NewUserAsync();
        var egg = await CreateAsync(client, Egg);

        using var response = await client.PutAsJsonAsync($"{Endpoint}/{egg.Id}", request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(egg, await GetAsync(client, egg.Id));
    }

    [Fact]
    public async Task An_unknown_ingredient_returns_404()
    {
        using var client = await NewUserAsync();
        var unknown = $"{Endpoint}/{Guid.NewGuid()}";

        using var get = await client.GetAsync(unknown, TestContext.Current.CancellationToken);
        using var put = await client.PutAsJsonAsync(unknown, Egg, TestContext.Current.CancellationToken);
        using var delete = await client.DeleteAsync(unknown, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task An_archived_ingredient_is_left_out_of_the_list_but_still_resolves()
    {
        using var client = await NewUserAsync();
        var egg = await CreateAsync(client, Egg);
        var milk = await CreateAsync(client, Milk);

        using var response = await client.DeleteAsync($"{Endpoint}/{egg.Id}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal([milk.Id], (await ListAsync(client)).Select(i => i.Id));
        var archived = await GetAsync(client, egg.Id);
        Assert.NotNull(archived.ArchivedAt);
        Assert.Equal(egg with { ArchivedAt = archived.ArchivedAt }, archived);
    }

    [Fact]
    public async Task Archiving_twice_keeps_the_first_archive_time()
    {
        using var client = await NewUserAsync();
        var egg = await CreateAsync(client, Egg);
        using var first = await client.DeleteAsync($"{Endpoint}/{egg.Id}", TestContext.Current.CancellationToken);
        var archivedAt = (await GetAsync(client, egg.Id)).ArchivedAt;

        using var second = await client.DeleteAsync($"{Endpoint}/{egg.Id}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
        Assert.Equal(archivedAt, (await GetAsync(client, egg.Id)).ArchivedAt);
    }

    [Fact]
    public async Task An_archived_ingredient_keeps_its_name_reserved()
    {
        using var client = await NewUserAsync();
        var egg = await CreateAsync(client, Egg);
        using var archive = await client.DeleteAsync($"{Endpoint}/{egg.Id}", TestContext.Current.CancellationToken);

        using var response = await client.PostAsJsonAsync(Endpoint, Egg, TestContext.Current.CancellationToken);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "already exists");
    }

    private async Task<HttpClient> NewUserAsync()
    {
        var userId = Guid.NewGuid();
        await fixture.SignInAsync(userId);

        return await fixture.CreateClientAsync(userId);
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string detail)
    {
        Assert.Equal(status, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Contains(detail, problem?.Detail);
    }
}
