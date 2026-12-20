using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.UnitTests;

public class UnitsPerPieceTests
{
    [Fact]
    public void A_positive_size_is_valid()
    {
        Assert.Equal(0.5m, UnitsPerPiece.Create(0.5m).Value.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void A_size_that_is_not_positive_is_invalid(int value)
    {
        Assert.Equal(ErrorType.Validation, UnitsPerPiece.Create(value).Error?.Type);
    }
}
