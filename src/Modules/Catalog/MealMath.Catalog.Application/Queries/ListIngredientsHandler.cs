using MealMath.Catalog.Contracts;

using Mediator;

namespace MealMath.Catalog.Application.Queries;

public sealed class ListIngredientsHandler : IQueryHandler<ListIngredientsQuery, IReadOnlyList<IngredientDetails>>
{
    public ValueTask<IReadOnlyList<IngredientDetails>> Handle(ListIngredientsQuery query, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
