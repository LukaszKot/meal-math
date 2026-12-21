using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.Domain.ValueObjects;

public sealed record IngredientName
{
    public const int MaxLength = 100;

    private IngredientName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<IngredientName> Create(string value)
    {
        throw new NotImplementedException();
    }
}
