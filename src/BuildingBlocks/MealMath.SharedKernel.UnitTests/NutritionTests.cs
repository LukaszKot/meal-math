using MealMath.SharedKernel.Results;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.SharedKernel.UnitTests;

public class NutritionTests
{
    private static readonly Nutrition Oats = Nutrition.Create(389m, 16.9m, 66.3m, 6.9m).Value;

    private static readonly Nutrition Milk = Nutrition.Create(64m, 3.3m, 4.8m, 3.6m).Value;

    [Fact]
    public void Adding_sums_each_component()
    {
        Assert.Equal(Nutrition.Create(453m, 20.2m, 71.1m, 10.5m).Value, Oats + Milk);
    }

    [Fact]
    public void Multiplying_by_a_scalar_scales_each_component()
    {
        Assert.Equal(Nutrition.Create(583.5m, 25.35m, 99.45m, 10.35m).Value, Oats * 1.5m);
    }

    [Fact]
    public void Multiplying_is_the_same_from_either_side()
    {
        Assert.Equal(Oats * 0.4m, 0.4m * Oats);
    }

    [Fact]
    public void Adding_zero_changes_nothing()
    {
        Assert.Equal(Oats, Oats + Nutrition.Zero);
    }

    [Fact]
    public void The_sum_of_nothing_is_zero()
    {
        Assert.Equal(Nutrition.Zero, Nutrition.Sum([]));
    }

    [Fact]
    public void A_days_sum_adds_every_meal()
    {
        var breakfast = Nutrition.Create(450m, 20m, 60m, 12m).Value;
        var lunch = Nutrition.Create(700m, 45m, 80m, 20m).Value;
        var dinner = Nutrition.Create(600.5m, 35.25m, 50m, 25.1m).Value;

        Assert.Equal(Nutrition.Create(1750.5m, 100.25m, 190m, 57.1m).Value, Nutrition.Sum([breakfast, lunch, dinner]));
    }

    [Fact]
    public void The_same_values_are_equal()
    {
        Assert.Equal(Nutrition.Create(1m, 2m, 3m, 4m).Value, Nutrition.Create(1m, 2m, 3m, 4m).Value);
    }

    [Fact]
    public void Rounding_takes_kcal_to_whole_numbers_and_macros_to_a_tenth()
    {
        Assert.Equal(Nutrition.Create(124m, 12.3m, 4.6m, 0.1m).Value, Nutrition.Create(123.6m, 12.34m, 4.56m, 0.05m).Value.Rounded());
    }

    [Fact]
    public void Rounding_takes_midpoints_away_from_zero()
    {
        Assert.Equal(Nutrition.Create(13m, 2.3m, 0.2m, 1.1m).Value, Nutrition.Create(12.5m, 2.25m, 0.15m, 1.05m).Value.Rounded());
    }

    [Theory]
    [InlineData(-1, 0, 0, 0, "Kcal must be 0 or more.")]
    [InlineData(0, -0.1, 0, 0, "Protein must be 0 or more.")]
    [InlineData(0, 0, -0.1, 0, "Carbs must be 0 or more.")]
    [InlineData(0, 0, 0, -0.1, "Fat must be 0 or more.")]
    public void A_negative_value_is_invalid(double kcal, double protein, double carbs, double fat, string message)
    {
        var error = Nutrition.Create((decimal)kcal, (decimal)protein, (decimal)carbs, (decimal)fat).Error;

        Assert.Equal(ErrorType.Validation, error?.Type);
        Assert.Equal(message, error?.Description);
    }

    [Fact]
    public void Every_negative_value_is_reported()
    {
        var error = Nutrition.Create(-1m, -1m, 0m, 0m).Error;

        Assert.Equal("Kcal must be 0 or more. Protein must be 0 or more.", error?.Description);
    }

    [Fact]
    public void Zero_values_are_valid()
    {
        Assert.Equal(Nutrition.Zero, Nutrition.Create(0m, 0m, 0m, 0m).Value);
    }

    [Fact]
    public void Scaling_by_a_negative_number_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Oats * -1m);
        Assert.Throws<ArgumentOutOfRangeException>(() => Oats / -1m);
    }
}
