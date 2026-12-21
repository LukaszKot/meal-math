using MealMath.Catalog.Contracts;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application.Commands;

public sealed class UpdateIngredientHandler(ICatalogDbContext db) : ICommandHandler<UpdateIngredientCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateIngredientCommand command, CancellationToken cancellationToken)
    {
        var id = new IngredientId(command.Id);
        var ingredient = await db.Ingredients.SingleOrDefaultAsync(ingredient => ingredient.Id == id, cancellationToken);
        if (ingredient is null)
        {
            return Ingredients.NotFound();
        }

        var input = IngredientInput.Parse(command.Name, command.BaseUnit, command.Kcal, command.Protein, command.Carbs, command.Fat, command.UnitsPerPiece);
        if (!input.IsSuccess)
        {
            return input.Error!;
        }

        if (await db.Ingredients.IsNameTakenAsync(input.Value.Name, id, cancellationToken))
        {
            return Ingredients.NameTaken(input.Value.Name);
        }

        return ingredient.Update(input.Value.Name, input.Value.BaseUnit, input.Value.Per100, input.Value.UnitsPerPiece);
    }
}
