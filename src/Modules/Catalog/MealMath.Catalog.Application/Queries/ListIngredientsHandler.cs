using MealMath.Catalog.Contracts;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application.Queries;

public sealed class ListIngredientsHandler(ICatalogDbContext db) : IQueryHandler<ListIngredientsQuery, IReadOnlyList<IngredientDetails>>
{
    public async ValueTask<IReadOnlyList<IngredientDetails>> Handle(ListIngredientsQuery query, CancellationToken cancellationToken)
    {
        var ingredients = db.Ingredients.AsNoTracking().Where(ingredient => ingredient.ArchivedAt == null);
        if (query.Search?.Trim() is { Length: > 0 } search)
        {
            ingredients = ingredients.Where(ingredient => ingredient.Name.Contains(search));
        }

        var page = await ingredients.OrderBy(ingredient => ingredient.Name).ToListAsync(cancellationToken);

        return [.. page.Select(ingredient => ingredient.ToDetails())];
    }
}
