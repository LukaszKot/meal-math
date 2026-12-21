using MealMath.Catalog.Contracts;
using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel;
using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Application.Commands;

public sealed class CreateIngredientHandler(ICatalogDbContext db, TenantContext tenantContext)
    : ICommandHandler<CreateIngredientCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateIngredientCommand command, CancellationToken cancellationToken)
    {
        var input = IngredientInput.Parse(command.Name, command.BaseUnit, command.Kcal, command.Protein, command.Carbs, command.Fat, command.UnitsPerPiece);
        if (!input.IsSuccess)
        {
            return input.Error!;
        }

        if (await db.Ingredients.IsNameTakenAsync(input.Value.Name, default, cancellationToken))
        {
            return Ingredients.NameTaken(input.Value.Name);
        }

        var ingredient = Ingredient.Create(
            new IngredientId(Guid.CreateVersion7()),
            tenantContext.TenantId!.Value,
            input.Value.Name,
            input.Value.BaseUnit,
            input.Value.Per100,
            input.Value.UnitsPerPiece);
        if (!ingredient.IsSuccess)
        {
            return ingredient.Error!;
        }

        db.Ingredients.Add(ingredient.Value);

        return ingredient.Value.Id.Value;
    }
}
