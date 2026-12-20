using MealMath.SharedKernel.Results;

namespace MealMath.Catalog.Domain.ValueObjects;

public sealed record PortionServings
{
    private PortionServings(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public static Result<PortionServings> Create(decimal value) => throw new NotImplementedException();
}
