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
        return await IngredientInput.Parse(command.Name, command.BaseUnit, command.Kcal, command.Protein, command.Carbs, command.Fat, command.UnitsPerPiece)
            .OnSuccessAsync(parsed => db.Ingredients.CheckNameIsFreeAsync(parsed, default, cancellationToken))
            .OnSuccess(parsed => Ingredient.Create(
                new IngredientId(Guid.CreateVersion7()),
                tenantContext.TenantId!.Value,
                parsed.Name,
                parsed.BaseUnit,
                parsed.Per100,
                parsed.UnitsPerPiece))
            .OnSuccess(ingredient => { db.Ingredients.Add(ingredient); })
            .OnSuccess(ingredient => ingredient.Id.Value);
    }
}
