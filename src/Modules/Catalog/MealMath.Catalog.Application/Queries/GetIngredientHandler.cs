using MealMath.Catalog.Contracts;
using MealMath.SharedKernel.Results;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application.Queries;

public sealed class GetIngredientHandler(ICatalogDbContext db) : IQueryHandler<GetIngredientQuery, Result<IngredientDetails>>
{
    public async ValueTask<Result<IngredientDetails>> Handle(GetIngredientQuery query, CancellationToken cancellationToken)
    {
        var ingredient = await db.Ingredients.AsNoTracking().SingleOrNotFoundAsync(query.Id, cancellationToken);

        return ingredient.OnSuccess(found => found.ToDetails());
    }
}
