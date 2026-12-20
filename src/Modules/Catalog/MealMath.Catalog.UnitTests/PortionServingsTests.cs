using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.UnitTests;

public class PortionServingsTests
{
    [Theory]
    [InlineData(0.5)]
    [InlineData(1.5)]
    [InlineData(2)]
    public void A_positive_portion_is_valid(double value)
    {
        Assert.Equal((decimal)value, PortionServings.Create((decimal)value).Value.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.5)]
    public void A_portion_that_is_not_positive_is_invalid(double value)
    {
        Assert.Equal(ErrorType.Validation, PortionServings.Create((decimal)value).Error?.Type);
    }
}
