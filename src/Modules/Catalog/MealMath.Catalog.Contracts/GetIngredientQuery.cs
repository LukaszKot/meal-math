using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Contracts;

public sealed record GetIngredientQuery(Guid Id) : IQuery<Result<IngredientDetails>>;
