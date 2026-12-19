using MealMath.SharedKernel;

using Mediator;

namespace MealMath.Api;

public sealed class UnitOfWorkBehavior<TMessage, TResponse>(IEnumerable<IUnitOfWork> units)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IBaseCommand
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next(message, cancellationToken);

        foreach (var unit in units)
        {
            await unit.SaveChangesAsync(cancellationToken);
        }

        return response;
    }
}
