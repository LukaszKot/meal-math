using MealMath.Catalog.Contracts;
using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Application.Commands;

public sealed class ArchiveIngredientHandler : ICommandHandler<ArchiveIngredientCommand, Result>
{
    public ValueTask<Result> Handle(ArchiveIngredientCommand command, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
