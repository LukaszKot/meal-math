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
        throw new NotImplementedException();
    }

    public Result Update(IngredientName name, BaseUnit baseUnit, Nutrition per100, UnitsPerPiece? unitsPerPiece)
    {
        throw new NotImplementedException();
    }

    public void Archive(DateTimeOffset now)
    {
        throw new NotImplementedException();
    }
}
