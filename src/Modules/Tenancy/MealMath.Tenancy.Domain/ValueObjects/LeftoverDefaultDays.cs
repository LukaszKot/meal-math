using MealMath.SharedKernel.Results;

namespace MealMath.Tenancy.Domain.ValueObjects;

public sealed record LeftoverDefaultDays
{
    public const int Min = 1;

    public const int Max = 7;

    public static readonly LeftoverDefaultDays Default = new(3);

    private LeftoverDefaultDays(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public static Result<LeftoverDefaultDays> Create(int value) =>
        value is < Min or > Max
            ? Error.Validation($"Leftovers must keep {Min} to {Max} days.")
            : new LeftoverDefaultDays(value);
}
