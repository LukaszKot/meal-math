using MealMath.Catalog.Domain.Services;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.UnitTests;

public class NutritionMathTests
{
    private static readonly Nutrition EggPer100 = Nutrition.Create(143m, 12.6m, 0.7m, 9.5m).Value;

    private static readonly Nutrition RicePer100 = Nutrition.Create(130m, 2.7m, 28m, 0.3m).Value;

    [Fact]
    public void An_ingredient_line_scales_the_per_100_values_by_its_quantity()
    {
        var line = NutritionMath.IngredientLine(EggPer100, Grams(150m));

        Assert.Equal(Nutrition.Create(214.5m, 18.9m, 1.05m, 14.25m).Value, line);
    }

    [Fact]
    public void An_ingredient_line_in_pieces_uses_the_converted_quantity()
    {
        var twoEggs = BaseQuantity.FromInput(2m, QuantityUnit.Piece, UnitsPerPiece.Create(50m).Value).Value;

        Assert.Equal(EggPer100, NutritionMath.IngredientLine(EggPer100, twoEggs));
    }

    [Fact]
    public void A_recipe_total_sums_its_lines()
    {
        var total = NutritionMath.RecipeTotal(
        [
            NutritionMath.IngredientLine(EggPer100, Grams(100m)),
            NutritionMath.IngredientLine(RicePer100, Grams(200m)),
        ]);

        Assert.Equal(Nutrition.Create(403m, 18m, 56.7m, 10.1m).Value, total);
    }

    [Fact]
    public void A_recipe_without_lines_has_no_nutrition()
    {
        Assert.Equal(Nutrition.Zero, NutritionMath.RecipeTotal([]));
    }

    [Fact]
    public void Per_serving_divides_the_total_by_the_servings()
    {
        var perServing = NutritionMath.PerServing(Nutrition.Create(800m, 60m, 100m, 20m).Value, Servings.Create(4).Value);

        Assert.Equal(Nutrition.Create(200m, 15m, 25m, 5m).Value, perServing);
    }

    [Fact]
    public void Per_serving_keeps_midpoints_exact_when_the_servings_do_not_divide_evenly()
    {
        var perServing = NutritionMath.PerServing(Nutrition.Create(1312.5m, 6.15m, 0.45m, 0.75m).Value, Servings.Create(3).Value);

        Assert.Equal(Nutrition.Create(438m, 2.1m, 0.2m, 0.3m).Value, perServing.Rounded());
    }

    [Fact]
    public void A_fractional_portion_scales_one_serving()
    {
        var portion = NutritionMath.Portion(Nutrition.Create(200m, 15m, 25m, 5m).Value, PortionServings.Create(1.5m).Value);

        Assert.Equal(Nutrition.Create(300m, 22.5m, 37.5m, 7.5m).Value, portion);
    }

    [Fact]
    public void A_half_portion_halves_one_serving()
    {
        var portion = NutritionMath.Portion(Nutrition.Create(200m, 15m, 25m, 5m).Value, PortionServings.Create(0.5m).Value);

        Assert.Equal(Nutrition.Create(100m, 7.5m, 12.5m, 2.5m).Value, portion);
    }

    [Fact]
    public void Thirds_of_a_recipe_add_back_up_to_the_rounded_total()
    {
        var perServing = NutritionMath.PerServing(Nutrition.Create(100m, 10m, 20m, 5m).Value, Servings.Create(3).Value);

        var eaten = NutritionMath.Portion(perServing, PortionServings.Create(3m).Value);

        Assert.Equal(Nutrition.Create(100m, 10m, 20m, 5m).Value, eaten.Rounded());
    }

    [Fact]
    public void Precision_is_kept_until_the_total_is_rounded()
    {
        var third = Nutrition.Create(100m / 3, 10m / 3, 20m / 3, 5m / 3).Value;

        var total = NutritionMath.RecipeTotal([third, third, third]);

        Assert.Equal(Nutrition.Create(100m, 10m, 20m, 5m).Value, total.Rounded());
        Assert.NotEqual(total.Rounded(), NutritionMath.RecipeTotal([third.Rounded(), third.Rounded(), third.Rounded()]));
    }

    private static BaseQuantity Grams(decimal amount) => BaseQuantity.FromInput(amount, QuantityUnit.Base, null).Value;
}
