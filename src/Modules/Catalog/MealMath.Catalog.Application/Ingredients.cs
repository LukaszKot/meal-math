using MealMath.Catalog.Contracts;
using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application;

internal static class Ingredients
{
    public static async Task<Result<Ingredient>> SingleOrNotFoundAsync(
        this IQueryable<Ingredient> ingredients,
        Guid ingredientId,
        CancellationToken cancellationToken)
    {
        var id = new IngredientId(ingredientId);
        var ingredient = await ingredients.SingleOrDefaultAsync(ingredient => ingredient.Id == id, cancellationToken);

        return ingredient is null ? Error.NotFound("This ingredient doesn't exist.") : ingredient;
    }

    public static async Task<Result<IngredientInput>> CheckNameIsFreeAsync(
        this IQueryable<Ingredient> ingredients,
        IngredientInput input,
        IngredientId except,
        CancellationToken cancellationToken) =>
        await ingredients.AnyAsync(ingredient => ingredient.Name == input.Name.Value && ingredient.Id != except, cancellationToken)
            ? Error.Conflict($"An ingredient named '{input.Name.Value}' already exists.")
            : input;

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
