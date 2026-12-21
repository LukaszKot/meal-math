using MealMath.Catalog.Contracts;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application.Queries;

public sealed class GetIngredientHandler(ICatalogDbContext db) : IQueryHandler<GetIngredientQuery, Result<IngredientDetails>>
{
    public async ValueTask<Result<IngredientDetails>> Handle(GetIngredientQuery query, CancellationToken cancellationToken)
    {
        var id = new IngredientId(query.Id);
        var ingredient = await db.Ingredients.AsNoTracking().SingleOrDefaultAsync(ingredient => ingredient.Id == id, cancellationToken);

        return ingredient is null ? Ingredients.NotFound() : ingredient.ToDetails();
    }
}
