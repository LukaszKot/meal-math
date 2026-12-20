using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.Domain.ValueObjects;

public sealed record Servings
{
    public const int Min = 1;

    private Servings(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public static Result<Servings> Create(int value) =>
        value < Min
            ? Error.Validation($"A recipe must make at least {Min} serving.")
            : new Servings(value);
}
