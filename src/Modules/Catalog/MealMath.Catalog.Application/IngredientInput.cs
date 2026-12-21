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
        var valid = Result.Combine(parsedName, parsedUnit, parsedSize ?? Result.Success());

        return valid.IsSuccess
            ? new IngredientInput(parsedName.Value, parsedUnit.Value, new Nutrition(kcal, protein, carbs, fat), parsedSize?.Value)
            : valid.Error!;
    }
}
