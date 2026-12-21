using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Contracts;

public sealed record UpdateIngredientCommand(
    Guid Id,
    string Name,
    string BaseUnit,
    decimal Kcal,
    decimal Protein,
    decimal Carbs,
    decimal Fat,
    decimal? UnitsPerPiece) : ICommand<Result>;
