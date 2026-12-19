using MealMath.SharedKernel.Results;

namespace MealMath.Tenancy.Domain.ValueObjects;

public sealed record ExpiryWarningDays
{
    public const int Min = 0;

    public const int Max = 7;

    public static readonly ExpiryWarningDays Default = new(2);

    private ExpiryWarningDays(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public static Result<ExpiryWarningDays> Create(int value) =>
        value is < Min or > Max
            ? Error.Validation($"The expiry warning must be {Min} to {Max} days before expiry.")
            : new ExpiryWarningDays(value);
}
