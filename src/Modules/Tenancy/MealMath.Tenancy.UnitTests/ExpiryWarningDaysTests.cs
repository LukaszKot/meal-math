using MealMath.SharedKernel.Results;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.UnitTests;

public class ExpiryWarningDaysTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Values_from_0_to_7_are_valid(int value)
    {
        Assert.Equal(value, ExpiryWarningDays.Create(value).Value.Value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(8)]
    public void Values_outside_0_to_7_are_invalid(int value)
    {
        Assert.Equal(ErrorType.Validation, ExpiryWarningDays.Create(value).Error?.Type);
    }

    [Fact]
    public void The_default_is_2()
    {
        Assert.Equal(2, ExpiryWarningDays.Default.Value);
    }

    [Fact]
    public void The_same_number_of_days_is_equal()
    {
        Assert.Equal(ExpiryWarningDays.Create(2).Value, ExpiryWarningDays.Create(2).Value);
    }
}
