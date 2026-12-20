namespace MealMath.SharedKernel.ValueObjects;

public sealed record Nutrition(decimal Kcal, decimal ProteinG, decimal CarbsG, decimal FatG)
{
    public static readonly Nutrition Zero = new(0, 0, 0, 0);

    public static Nutrition operator +(Nutrition left, Nutrition right) =>
        new(left.Kcal + right.Kcal, left.ProteinG + right.ProteinG, left.CarbsG + right.CarbsG, left.FatG + right.FatG);

    public static Nutrition operator *(Nutrition nutrition, decimal factor) =>
        new(nutrition.Kcal * factor, nutrition.ProteinG * factor, nutrition.CarbsG * factor, nutrition.FatG * factor);

    public static Nutrition operator *(decimal factor, Nutrition nutrition) => nutrition * factor;

    public static Nutrition Sum(IEnumerable<Nutrition> items) => items.Aggregate(Zero, (sum, item) => sum + item);

    public Nutrition Rounded() =>
        new(Round(Kcal, 0), Round(ProteinG, 1), Round(CarbsG, 1), Round(FatG, 1));

    private static decimal Round(decimal value, int decimals) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero);
}
