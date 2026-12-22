using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel;
using MealMath.SharedKernel.Results;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.Domain.Aggregates;

public sealed class Ingredient : ITenantOwned
{
    private Ingredient()
    {
    }

    public IngredientId Id { get; private set; }

    public TenantId TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public BaseUnit BaseUnit { get; private set; }

    public Nutrition Per100 { get; private set; } = Nutrition.Zero;

    public UnitsPerPiece? UnitsPerPiece { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    public static Result<Ingredient> Create(
        IngredientId id,
        TenantId tenantId,
        IngredientName name,
        BaseUnit baseUnit,
        Nutrition per100,
        UnitsPerPiece? unitsPerPiece)
    {
        var ingredient = new Ingredient { Id = id, TenantId = tenantId };

        return ingredient.Update(name, baseUnit, per100, unitsPerPiece).OnSuccess(() => ingredient);
    }

    public Result Update(IngredientName name, BaseUnit baseUnit, Nutrition per100, UnitsPerPiece? unitsPerPiece) =>
        Result.Combine(
            NotNegative(per100.Kcal, "Kcal"),
            NotNegative(per100.ProteinG, "Protein"),
            NotNegative(per100.CarbsG, "Carbs"),
            NotNegative(per100.FatG, "Fat"))
            .OnSuccess(() =>
            {
                Name = name.Value;
                BaseUnit = baseUnit;
                Per100 = per100;
                UnitsPerPiece = unitsPerPiece;
            });

    public void Archive(DateTimeOffset now)
    {
        ArchivedAt ??= now;
    }

    private static Result NotNegative(decimal value, string name) =>
        value < 0
            ? Error.Validation($"{name} per 100 must be 0 or more.")
            : Result.Success();
}
