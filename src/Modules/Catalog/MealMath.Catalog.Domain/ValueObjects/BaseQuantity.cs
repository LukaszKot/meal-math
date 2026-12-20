using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.Domain.ValueObjects;

public sealed record BaseQuantity
{
    private BaseQuantity(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public static Result<BaseQuantity> FromInput(decimal amount, QuantityUnit unit, UnitsPerPiece? unitsPerPiece)
    {
        if (amount <= 0)
        {
            return Error.Validation("A quantity must be more than zero.");
        }

        return unit switch
        {
            QuantityUnit.Base => new BaseQuantity(amount),
            QuantityUnit.Piece when unitsPerPiece is null => Error.Validation("This ingredient has no piece size."),
            QuantityUnit.Piece => new BaseQuantity(amount * unitsPerPiece.Value),
            _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null),
        };
    }
}
