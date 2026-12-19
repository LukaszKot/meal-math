using MealMath.SharedKernel.Results;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.UnitTests;

public class LookAheadDaysTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(14)]
    public void Values_from_1_to_14_are_valid(int value)
    {
        Assert.Equal(value, LookAheadDays.Create(value).Value.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    public void Values_outside_1_to_14_are_invalid(int value)
    {
        Assert.Equal(ErrorType.Validation, LookAheadDays.Create(value).Error?.Type);
    }

    [Fact]
    public void The_default_is_3()
    {
        Assert.Equal(3, LookAheadDays.Default.Value);
    }

    [Fact]
    public void The_same_number_of_days_is_equal()
    {
        Assert.Equal(LookAheadDays.Create(3).Value, LookAheadDays.Create(3).Value);
    }
}
