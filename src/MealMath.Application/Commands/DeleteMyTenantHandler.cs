using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Application.Commands;

public sealed class DeleteMyTenantHandler(IMealMathDbContext db) : ICommandHandler<DeleteMyTenantCommand>
{
    public async ValueTask<Unit> Handle(DeleteMyTenantCommand command, CancellationToken cancellationToken)
    {
        await db.Tenants.ExecuteDeleteAsync(cancellationToken);

        return Unit.Value;
    }
}
