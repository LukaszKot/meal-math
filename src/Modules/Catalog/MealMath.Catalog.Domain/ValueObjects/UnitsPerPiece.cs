using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.Domain.ValueObjects;

public sealed record UnitsPerPiece
{
    private UnitsPerPiece(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public static Result<UnitsPerPiece> Create(decimal value) =>
        value <= 0
            ? Error.Validation("A piece size must be more than zero.")
            : new UnitsPerPiece(value);
}
