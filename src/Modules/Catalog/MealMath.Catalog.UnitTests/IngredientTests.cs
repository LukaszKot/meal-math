using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.UnitTests;

public class IngredientTests
{
    private static readonly IngredientId Id = new(Guid.NewGuid());

    private static readonly TenantId Tenant = new(Guid.NewGuid());

    private static readonly IngredientName Egg = IngredientName.Create("Egg").Value;

    private static readonly Nutrition EggPer100 = new(143m, 12.6m, 0.7m, 9.5m);

    private static readonly UnitsPerPiece FiftyGrams = UnitsPerPiece.Create(50m).Value;

    public static TheoryData<Nutrition> NegativeNutrition() =>
    [
        new Nutrition(-1m, 0m, 0m, 0m),
        new Nutrition(0m, -0.1m, 0m, 0m),
        new Nutrition(0m, 0m, -0.1m, 0m),
        new Nutrition(0m, 0m, 0m, -0.1m),
    ];

    [Fact]
    public void Creating_an_ingredient_keeps_its_values()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, FiftyGrams).Value;

        Assert.Equal(Id, ingredient.Id);
        Assert.Equal(Tenant, ingredient.TenantId);
        Assert.Equal("Egg", ingredient.Name);
        Assert.Equal(BaseUnit.Grams, ingredient.BaseUnit);
        Assert.Equal(EggPer100, ingredient.Per100);
        Assert.Equal(FiftyGrams, ingredient.UnitsPerPiece);
        Assert.Null(ingredient.ArchivedAt);
    }

    [Fact]
    public void Zero_nutrition_and_no_piece_size_are_valid()
    {
        Assert.True(Ingredient.Create(Id, Tenant, Egg, BaseUnit.Milliliters, Nutrition.Zero, null).IsSuccess);
    }

    [Theory]
    [MemberData(nameof(NegativeNutrition))]
    public void A_negative_nutrition_value_is_invalid(Nutrition per100)
    {
        Assert.Equal(ErrorType.Validation, Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, per100, null).Error?.Type);
    }

    [Fact]
    public void Every_negative_nutrition_value_is_reported()
    {
        var error = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, new Nutrition(-1m, -1m, 0m, 0m), null).Error;

        Assert.Contains("Kcal", error?.Description);
        Assert.Contains("Protein", error?.Description);
    }

    [Fact]
    public void Updating_an_ingredient_replaces_its_values()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, FiftyGrams).Value;
        var milk = IngredientName.Create("Milk").Value;
        var milkPer100 = new Nutrition(64m, 3.3m, 4.8m, 3.6m);

        var result = ingredient.Update(milk, BaseUnit.Milliliters, milkPer100, null);

        Assert.True(result.IsSuccess);
        Assert.Equal("Milk", ingredient.Name);
        Assert.Equal(BaseUnit.Milliliters, ingredient.BaseUnit);
        Assert.Equal(milkPer100, ingredient.Per100);
        Assert.Null(ingredient.UnitsPerPiece);
    }

    [Theory]
    [MemberData(nameof(NegativeNutrition))]
    public void Updating_with_a_negative_nutrition_value_is_invalid_and_changes_nothing(Nutrition per100)
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, FiftyGrams).Value;

        var result = ingredient.Update(IngredientName.Create("Milk").Value, BaseUnit.Milliliters, per100, null);

        Assert.Equal(ErrorType.Validation, result.Error?.Type);
        Assert.Equal("Egg", ingredient.Name);
        Assert.Equal(EggPer100, ingredient.Per100);
    }

    [Fact]
    public void Archiving_sets_the_time()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, null).Value;
        var now = new DateTimeOffset(2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

        ingredient.Archive(now);

        Assert.Equal(now, ingredient.ArchivedAt);
    }

    [Fact]
    public void Archiving_again_keeps_the_first_time()
    {
        var ingredient = Ingredient.Create(Id, Tenant, Egg, BaseUnit.Grams, EggPer100, null).Value;
        var first = new DateTimeOffset(2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

        ingredient.Archive(first);
        ingredient.Archive(first.AddDays(1));

        Assert.Equal(first, ingredient.ArchivedAt);
    }
}
