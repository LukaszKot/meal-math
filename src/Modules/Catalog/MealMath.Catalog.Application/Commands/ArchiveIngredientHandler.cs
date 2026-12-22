using MealMath.Catalog.Contracts;
using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Application.Commands;

public sealed class ArchiveIngredientHandler(ICatalogDbContext db, TimeProvider timeProvider)
    : ICommandHandler<ArchiveIngredientCommand, Result>
{
    public async ValueTask<Result> Handle(ArchiveIngredientCommand command, CancellationToken cancellationToken)
    {
        var ingredient = await db.Ingredients.SingleOrNotFoundAsync(command.Id, cancellationToken);

        return ingredient.OnSuccess(found => found.Archive(timeProvider.GetUtcNow()));
    }
}
