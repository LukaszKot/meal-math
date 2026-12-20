using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.UnitTests;

public class BaseQuantityTests
{
    private static readonly UnitsPerPiece Egg = UnitsPerPiece.Create(50m).Value;

    [Fact]
    public void A_base_unit_amount_is_kept_as_is()
    {
        Assert.Equal(250m, BaseQuantity.FromInput(250m, QuantityUnit.Base, null).Value.Value);
    }

    [Fact]
    public void A_base_unit_amount_ignores_the_piece_size()
    {
        Assert.Equal(250m, BaseQuantity.FromInput(250m, QuantityUnit.Base, Egg).Value.Value);
    }

    [Fact]
    public void Pieces_convert_through_the_piece_size()
    {
        Assert.Equal(100m, BaseQuantity.FromInput(2m, QuantityUnit.Piece, Egg).Value.Value);
    }

    [Fact]
    public void Fractional_pieces_convert_through_the_piece_size()
    {
        Assert.Equal(75m, BaseQuantity.FromInput(1.5m, QuantityUnit.Piece, Egg).Value.Value);
    }

    [Fact]
    public void A_piece_without_a_size_is_rejected()
    {
        Assert.Equal(ErrorType.Validation, BaseQuantity.FromInput(2m, QuantityUnit.Piece, null).Error?.Type);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void An_amount_that_is_not_positive_is_rejected(int amount)
    {
        Assert.Equal(ErrorType.Validation, BaseQuantity.FromInput(amount, QuantityUnit.Base, null).Error?.Type);
    }
}
