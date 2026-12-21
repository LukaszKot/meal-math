using MealMath.Catalog.Contracts;
using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application;

internal static class Ingredients
{
    public static Error NotFound() => Error.NotFound("This ingredient doesn't exist.");

    public static Error NameTaken(IngredientName name) => Error.Conflict($"An ingredient named '{name.Value}' already exists.");

    public static Task<bool> IsNameTakenAsync(
        this DbSet<Ingredient> ingredients,
        IngredientName name,
        IngredientId except,
        CancellationToken cancellationToken) =>
        ingredients.AnyAsync(ingredient => ingredient.Name == name.Value && ingredient.Id != except, cancellationToken);

    public static IngredientDetails ToDetails(this Ingredient ingredient) =>
        new(
            ingredient.Id.Value,
            ingredient.Name,
            BaseUnitCode.Of(ingredient.BaseUnit),
            ingredient.Per100.Kcal,
            ingredient.Per100.ProteinG,
            ingredient.Per100.CarbsG,
            ingredient.Per100.FatG,
            ingredient.UnitsPerPiece?.Value,
            ingredient.ArchivedAt);
}
