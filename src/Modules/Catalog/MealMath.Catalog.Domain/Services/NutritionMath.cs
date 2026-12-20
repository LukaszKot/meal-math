using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.Domain.Services;

public static class NutritionMath
{
    public static Nutrition IngredientLine(Nutrition per100, BaseQuantity quantity) => per100 * (quantity.Value / 100m);

    public static Nutrition RecipeTotal(IEnumerable<Nutrition> lines) => Nutrition.Sum(lines);

    public static Nutrition PerServing(Nutrition total, Servings servings) => total * (1m / servings.Value);

    public static Nutrition Portion(Nutrition perServing, PortionServings portion) => perServing * portion.Value;
}
