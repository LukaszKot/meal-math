using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.Domain.ValueObjects;

public sealed record BaseQuantity
{
    private BaseQuantity(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public static Result<BaseQuantity> FromInput(decimal amount, QuantityUnit unit, UnitsPerPiece? unitsPerPiece) =>
        throw new NotImplementedException();
}
