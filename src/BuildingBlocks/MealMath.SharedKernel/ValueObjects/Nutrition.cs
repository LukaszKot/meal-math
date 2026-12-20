namespace MealMath.SharedKernel.ValueObjects;

public sealed record Nutrition(decimal Kcal, decimal ProteinG, decimal CarbsG, decimal FatG)
{
    public static readonly Nutrition Zero = new(0, 0, 0, 0);

    public static Nutrition operator +(Nutrition left, Nutrition right) => throw new NotImplementedException();

    public static Nutrition operator *(Nutrition nutrition, decimal factor) => throw new NotImplementedException();

    public static Nutrition operator *(decimal factor, Nutrition nutrition) => throw new NotImplementedException();

    public static Nutrition Sum(IEnumerable<Nutrition> items) => throw new NotImplementedException();

    public Nutrition Rounded() => throw new NotImplementedException();
}
