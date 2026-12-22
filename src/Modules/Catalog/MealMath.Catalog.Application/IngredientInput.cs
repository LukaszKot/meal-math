using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.Application;

internal sealed record IngredientInput(IngredientName Name, BaseUnit BaseUnit, Nutrition Per100, UnitsPerPiece? UnitsPerPiece)
{
    public static Result<IngredientInput> Parse(
        string name,
        string baseUnit,
        decimal kcal,
        decimal protein,
        decimal carbs,
        decimal fat,
        decimal? unitsPerPiece)
    {
        var parsedName = IngredientName.Create(name);
        var parsedUnit = BaseUnitCode.Parse(baseUnit);
        var parsedSize = unitsPerPiece is { } size ? UnitsPerPiece.Create(size) : null;
        var parsedPer100 = Nutrition.Create(kcal, protein, carbs, fat);

        return Result.Combine(parsedName, parsedUnit, parsedPer100, parsedSize ?? Result.Success())
            .OnSuccess(() => new IngredientInput(parsedName.Value, parsedUnit.Value, parsedPer100.Value, parsedSize?.Value));
    }
}
