using MealMath.Catalog.Contracts;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Application.Commands;

public sealed class UpdateIngredientHandler(ICatalogDbContext db) : ICommandHandler<UpdateIngredientCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateIngredientCommand command, CancellationToken cancellationToken)
    {
        var ingredient = await db.Ingredients.SingleOrNotFoundAsync(command.Id, cancellationToken);
        var input = await ingredient
            .OnSuccess(_ => IngredientInput.Parse(command.Name, command.BaseUnit, command.Kcal, command.Protein, command.Carbs, command.Fat, command.UnitsPerPiece))
            .OnSuccessAsync(parsed => db.Ingredients.CheckNameIsFreeAsync(parsed, new IngredientId(command.Id), cancellationToken));

        return input.OnSuccess(parsed => ingredient.Value.Update(parsed.Name, parsed.BaseUnit, parsed.Per100, parsed.UnitsPerPiece));
    }
}
