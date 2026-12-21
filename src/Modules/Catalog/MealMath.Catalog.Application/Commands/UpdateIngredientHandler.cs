using MealMath.Catalog.Contracts;
using MealMath.SharedKernel.Results;

using Mediator;

namespace MealMath.Catalog.Application.Commands;

public sealed class UpdateIngredientHandler : ICommandHandler<UpdateIngredientCommand, Result>
{
    public ValueTask<Result> Handle(UpdateIngredientCommand command, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
