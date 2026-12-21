using MealMath.Catalog.Contracts;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.SharedKernel.Results;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application.Commands;

public sealed class ArchiveIngredientHandler(ICatalogDbContext db, TimeProvider timeProvider)
    : ICommandHandler<ArchiveIngredientCommand, Result>
{
    public async ValueTask<Result> Handle(ArchiveIngredientCommand command, CancellationToken cancellationToken)
    {
        var id = new IngredientId(command.Id);
        var ingredient = await db.Ingredients.SingleOrDefaultAsync(ingredient => ingredient.Id == id, cancellationToken);
        if (ingredient is null)
        {
            return Ingredients.NotFound();
        }

        ingredient.Archive(timeProvider.GetUtcNow());

        return Result.Success();
    }
}
