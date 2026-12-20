using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.UnitTests;

public class ServingsTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    public void One_or_more_servings_are_valid(int value)
    {
        Assert.Equal(value, Servings.Create(value).Value.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Fewer_than_one_serving_is_invalid(int value)
    {
        Assert.Equal(ErrorType.Validation, Servings.Create(value).Error?.Type);
    }
}
