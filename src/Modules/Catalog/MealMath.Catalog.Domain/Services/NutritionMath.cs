using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.Domain.Services;

public static class NutritionMath
{
    public static Nutrition IngredientLine(Nutrition per100, BaseQuantity quantity) => throw new NotImplementedException();

    public static Nutrition RecipeTotal(IEnumerable<Nutrition> lines) => throw new NotImplementedException();

    public static Nutrition PerServing(Nutrition total, Servings servings) => throw new NotImplementedException();

    public static Nutrition Portion(Nutrition perServing, PortionServings portion) => throw new NotImplementedException();
}
