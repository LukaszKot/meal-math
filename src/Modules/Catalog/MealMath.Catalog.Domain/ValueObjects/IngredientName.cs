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
        var trimmed = value.Trim();

        return trimmed switch
        {
            "" => Error.Validation("Name is required."),
            { Length: > MaxLength } => Error.Validation($"Name must be at most {MaxLength} characters."),
            _ => new IngredientName(trimmed),
        };
    }
}
