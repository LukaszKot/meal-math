using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.UnitTests;

public class IngredientTests
{
    private static readonly IngredientId Id = new(Guid.NewGuid());

    private static readonly TenantId Tenant = new(Guid.NewGuid());

    private static readonly IngredientName Egg = IngredientName.Create("Egg").Value;

    private static readonly Nutrition EggPer100 = Nutrition.Create(143m, 12.6m, 0.7m, 9.5m).Value;

    private static readonly UnitsPerPiece FiftyGrams = UnitsPerPiece.Create(50m).Value;

    [Fact]
    public void Creating_an_ingredient_keeps_its_values()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, FiftyGrams);

        Assert.Equal(Id, ingredient.Id);
        Assert.Equal(Tenant, ingredient.TenantId);
        Assert.Equal("Egg", ingredient.Name);
        Assert.Equal(BaseUnit.Grams, ingredient.BaseUnit);
        Assert.Equal(EggPer100, ingredient.Per100);
        Assert.Equal(FiftyGrams, ingredient.UnitsPerPiece);
        Assert.Null(ingredient.ArchivedAt);
    }

    [Fact]
    public void Updating_an_ingredient_replaces_its_values()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, FiftyGrams);
        var milk = IngredientName.Create("Milk").Value;
        var milkPer100 = Nutrition.Create(64m, 3.3m, 4.8m, 3.6m).Value;

        ingredient.Update(milk, BaseUnit.Milliliters, milkPer100, null);

        Assert.Equal("Milk", ingredient.Name);
        Assert.Equal(BaseUnit.Milliliters, ingredient.BaseUnit);
        Assert.Equal(milkPer100, ingredient.Per100);
        Assert.Null(ingredient.UnitsPerPiece);
    }

    [Fact]
    public void Archiving_sets_the_time()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, null);
        var now = new DateTimeOffset(2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

        ingredient.Archive(now);

        Assert.Equal(now, ingredient.ArchivedAt);
    }

    [Fact]
    public void Archiving_again_keeps_the_first_time()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, null);
        var first = new DateTimeOffset(2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

        ingredient.Archive(first);
        ingredient.Archive(first.AddDays(1));

        Assert.Equal(first, ingredient.ArchivedAt);
    }
}
