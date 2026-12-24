using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.UnitTests;

public class IngredientNameTests
{
    [Fact]
    public void A_name_is_trimmed()
    {
        Assert.Equal("Egg", IngredientName.Create("  Egg ").Value.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_blank_name_is_invalid(string value)
    {
        Assert.Equal(ErrorType.Validation, IngredientName.Create(value).Error?.Type);
    }

    [Fact]
    public void A_name_of_the_maximum_length_is_valid()
    {
        Assert.True(IngredientName.Create(new string('a', IngredientName.MaxLength)).IsSuccess);
    }

    [Fact]
    public void A_name_longer_than_the_maximum_is_invalid()
    {
        Assert.Equal(ErrorType.Validation, IngredientName.Create(new string('a', IngredientName.MaxLength + 1)).Error?.Type);
    }
}
