using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Contracts;

public sealed record ArchiveIngredientCommand(Guid Id) : ICommand<Result>;
