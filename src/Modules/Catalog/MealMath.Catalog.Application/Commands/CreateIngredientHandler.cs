using MealMath.Catalog.Contracts;
using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Application.Commands;

public sealed class CreateIngredientHandler : ICommandHandler<CreateIngredientCommand, Result<Guid>>
{
    public ValueTask<Result<Guid>> Handle(CreateIngredientCommand command, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
