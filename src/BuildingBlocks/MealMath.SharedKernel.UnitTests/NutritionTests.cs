using MealMath.SharedKernel.ValueObjects;

namespace MealMath.SharedKernel.UnitTests;

public class NutritionTests
{
    private static readonly Nutrition Oats = new(389m, 16.9m, 66.3m, 6.9m);

    private static readonly Nutrition Milk = new(64m, 3.3m, 4.8m, 3.6m);

    [Fact]
    public void Adding_sums_each_component()
    {
        Assert.Equal(new Nutrition(453m, 20.2m, 71.1m, 10.5m), Oats + Milk);
    }

    [Fact]
    public void Multiplying_by_a_scalar_scales_each_component()
    {
        Assert.Equal(new Nutrition(583.5m, 25.35m, 99.45m, 10.35m), Oats * 1.5m);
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
        var breakfast = new Nutrition(450m, 20m, 60m, 12m);
        var lunch = new Nutrition(700m, 45m, 80m, 20m);
        var dinner = new Nutrition(600.5m, 35.25m, 50m, 25.1m);

        Assert.Equal(new Nutrition(1750.5m, 100.25m, 190m, 57.1m), Nutrition.Sum([breakfast, lunch, dinner]));
    }

    [Fact]
    public void The_same_values_are_equal()
    {
        Assert.Equal(new Nutrition(1m, 2m, 3m, 4m), new Nutrition(1m, 2m, 3m, 4m));
    }

    [Fact]
    public void Rounding_takes_kcal_to_whole_numbers_and_macros_to_a_tenth()
    {
        Assert.Equal(new Nutrition(124m, 12.3m, 4.6m, 0.1m), new Nutrition(123.6m, 12.34m, 4.56m, 0.05m).Rounded());
    }

    [Fact]
    public void Rounding_takes_midpoints_away_from_zero()
    {
        Assert.Equal(new Nutrition(13m, 2.3m, 0.2m, 1.1m), new Nutrition(12.5m, 2.25m, 0.15m, 1.05m).Rounded());
    }
}
