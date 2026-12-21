using Mediator;

namespace MealMath.Catalog.Contracts;

public sealed record ListIngredientsQuery(string? Search) : IQuery<IReadOnlyList<IngredientDetails>>;
