using MealMath.SharedKernel.Results;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.UnitTests;

public class LeftoverDefaultDaysTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    public void Values_from_1_to_7_are_valid(int value)
    {
        Assert.Equal(value, LeftoverDefaultDays.Create(value).Value.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public void Values_outside_1_to_7_are_invalid(int value)
    {
        Assert.Equal(ErrorType.Validation, LeftoverDefaultDays.Create(value).Error?.Type);
    }

    [Fact]
    public void The_default_is_3()
    {
        Assert.Equal(3, LeftoverDefaultDays.Default.Value);
    }

    [Fact]
    public void The_same_number_of_days_is_equal()
    {
        Assert.Equal(LeftoverDefaultDays.Create(3).Value, LeftoverDefaultDays.Create(3).Value);
    }
}
