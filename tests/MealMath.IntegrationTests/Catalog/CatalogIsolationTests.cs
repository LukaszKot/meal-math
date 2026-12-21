using System.Net;
using System.Net.Http.Json;

using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.ValueObjects;

using Microsoft.EntityFrameworkCore;

using static MealMath.IntegrationTests.Catalog.IngredientApi;

namespace MealMath.IntegrationTests.Catalog;

public class CatalogIsolationTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task A_tenant_cannot_read_change_or_archive_another_tenants_ingredient()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        await fixture.SignInAsync(userA);
        await fixture.SignInAsync(userB);
        using var clientA = await fixture.CreateClientAsync(userA);
        using var clientB = await fixture.CreateClientAsync(userB);
        var eggOfA = await CreateAsync(clientA, Egg);
        var pathOfA = $"{Endpoint}/{eggOfA.Id}";

        using var get = await clientB.GetAsync(pathOfA, TestContext.Current.CancellationToken);
        using var put = await clientB.PutAsJsonAsync(pathOfA, Milk, TestContext.Current.CancellationToken);
        using var delete = await clientB.DeleteAsync(pathOfA, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Empty(await ListAsync(clientB));
        Assert.Equal(eggOfA, await GetAsync(clientA, eggOfA.Id));
    }

    [Fact]
    public async Task Two_tenants_can_use_the_same_name()
    {
        var eggOfA = await CreateAsync(fixture, await SignedInUserAsync(), Egg);
        var eggOfB = await CreateAsync(fixture, await SignedInUserAsync(), Egg);

        Assert.NotEqual(eggOfA.Id, eggOfB.Id);
    }

    [Fact]
    public async Task A_tenant_reads_only_its_own_ingredients()
    {
        var userA = await SignedInUserAsync();
        var userB = await SignedInUserAsync();
        await CreateAsync(fixture, userA, Egg);
        var milkOfB = await CreateAsync(fixture, userB, Milk);

        await using var db = fixture.CreateCatalogDbContext(await fixture.TenantIdOfAsync(userB));

        Assert.Equal(new IngredientId(milkOfB.Id), (await db.Ingredients.SingleAsync(TestContext.Current.CancellationToken)).Id);
    }

    [Fact]
    public async Task Without_a_tenant_no_ingredient_is_visible()
    {
        await CreateAsync(fixture, await SignedInUserAsync(), Egg);

        await using var db = fixture.CreateCatalogDbContext();

        Assert.False(await db.Ingredients.AnyAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_tenant_cannot_add_an_ingredient_to_another_tenant()
    {
        var tenantA = await fixture.SignInAsync(Guid.NewGuid());
        var tenantB = await fixture.SignInAsync(Guid.NewGuid());
        var ingredient = Ingredient.Create(
            new IngredientId(Guid.NewGuid()),
            tenantA,
            IngredientName.Create("Egg").Value,
            BaseUnit.Grams,
            Nutrition.Zero,
            null).Value;

        await using var db = fixture.CreateCatalogDbContext(tenantB);
        db.Ingredients.Add(ingredient);

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    private async Task<Guid> SignedInUserAsync()
    {
        var userId = Guid.NewGuid();
        await fixture.SignInAsync(userId);

        return userId;
    }
}
