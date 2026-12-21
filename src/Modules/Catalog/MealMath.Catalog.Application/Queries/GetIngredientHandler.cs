using MealMath.Catalog.Contracts;
using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Application.Queries;

public sealed class GetIngredientHandler : IQueryHandler<GetIngredientQuery, Result<IngredientDetails>>
{
    public ValueTask<Result<IngredientDetails>> Handle(GetIngredientQuery query, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
