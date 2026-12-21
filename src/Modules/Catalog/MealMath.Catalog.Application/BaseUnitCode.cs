using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.Application;

internal static class BaseUnitCode
{
    public static Result<BaseUnit> Parse(string code) => code switch
    {
        "g" => BaseUnit.Grams,
        "ml" => BaseUnit.Milliliters,
        _ => Error.Validation("Base unit must be g or ml."),
    };

    public static string Of(BaseUnit unit) => unit == BaseUnit.Grams ? "g" : "ml";
}
