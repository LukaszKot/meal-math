namespace MealMath.Catalog.Contracts;

public sealed record IngredientDetails(
    Guid Id,
    string Name,
    string BaseUnit,
    decimal Kcal,
    decimal Protein,
    decimal Carbs,
    decimal Fat,
    decimal? UnitsPerPiece,
    DateTimeOffset? ArchivedAt);
