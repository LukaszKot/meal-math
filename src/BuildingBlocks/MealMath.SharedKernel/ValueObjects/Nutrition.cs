using MealMath.SharedKernel.Results;

namespace MealMath.SharedKernel.ValueObjects;

public sealed record Nutrition
{
    public static readonly Nutrition Zero = new(0, 0, 0, 0);

    private Nutrition(decimal kcal, decimal proteinG, decimal carbsG, decimal fatG)
    {
        Kcal = kcal;
        ProteinG = proteinG;
        CarbsG = carbsG;
        FatG = fatG;
    }

    public decimal Kcal { get; }

    public decimal ProteinG { get; }

    public decimal CarbsG { get; }

    public decimal FatG { get; }

    public static Result<Nutrition> Create(decimal kcal, decimal proteinG, decimal carbsG, decimal fatG) =>
        new Nutrition(kcal, proteinG, carbsG, fatG);

    public static Nutrition operator +(Nutrition left, Nutrition right) =>
        new(left.Kcal + right.Kcal, left.ProteinG + right.ProteinG, left.CarbsG + right.CarbsG, left.FatG + right.FatG);

    public static Nutrition operator *(Nutrition nutrition, decimal factor) =>
        new(nutrition.Kcal * factor, nutrition.ProteinG * factor, nutrition.CarbsG * factor, nutrition.FatG * factor);

    public static Nutrition operator *(decimal factor, Nutrition nutrition) => nutrition * factor;

    public static Nutrition operator /(Nutrition nutrition, decimal divisor) =>
        new(nutrition.Kcal / divisor, nutrition.ProteinG / divisor, nutrition.CarbsG / divisor, nutrition.FatG / divisor);

    public static Nutrition Sum(IEnumerable<Nutrition> items) => items.Aggregate(Zero, (sum, item) => sum + item);

    public Nutrition Rounded() =>
        new(Round(Kcal, 0), Round(ProteinG, 1), Round(CarbsG, 1), Round(FatG, 1));

    private static decimal Round(decimal value, int decimals) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero);
}
