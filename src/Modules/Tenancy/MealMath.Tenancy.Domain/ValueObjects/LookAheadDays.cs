using MealMath.SharedKernel.Results;

namespace MealMath.Tenancy.Domain.ValueObjects;

public sealed record LookAheadDays
{
    public const int Min = 1;

    public const int Max = 14;

    public static readonly LookAheadDays Default = new(3);

    private LookAheadDays(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public static Result<LookAheadDays> Create(int value) => throw new NotImplementedException();
}
