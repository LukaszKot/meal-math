using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Infrastructure.Persistence;
using MealMath.SharedKernel;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MealMath.IntegrationTests.Catalog;

public class CatalogModelTests
{
    [Fact]
    public void Every_entity_is_tenant_owned_and_filtered_to_the_current_tenant()
    {
        Assert.All(Model().GetEntityTypes(), type =>
        {
            Assert.True(type.ClrType.IsAssignableTo(typeof(ITenantOwned)), $"{type.ClrType.Name} isn't ITenantOwned");
            Assert.NotEmpty(type.GetDeclaredQueryFilters());
        });
    }

    [Fact]
    public void Ingredient_names_are_unique_per_tenant_ignoring_case()
    {
        var ingredient = Model().FindEntityType(typeof(Ingredient))!;

        var index = Assert.Single(ingredient.GetIndexes(), index => index.IsUnique);
        Assert.Equal([nameof(Ingredient.TenantId), nameof(Ingredient.Name)], index.Properties.Select(property => property.Name));
        Assert.Contains("_CI_", ingredient.FindProperty(nameof(Ingredient.Name))!.GetCollation());
    }

    private static IModel Model()
    {
        using var db = new CatalogDbContext(
            new DbContextOptionsBuilder<CatalogDbContext>().UseSqlServer().Options,
            new TenantContext());

        return db.GetService<IDesignTimeModel>().Model;
    }
}
