using MealMath.SharedKernel;
using MealMath.Tenancy.Contracts;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Tenancy.Application.Commands;

public sealed class DeleteMyTenantHandler(ITenancyDbContext db, TenantContext tenantContext, IEnumerable<ITenantDataEraser> erasers)
    : ICommandHandler<DeleteMyTenantCommand>
{
    public async ValueTask<Unit> Handle(DeleteMyTenantCommand command, CancellationToken cancellationToken)
    {
        if (tenantContext.TenantId is not { } tenantId)
        {
            return Unit.Value;
        }

        foreach (var eraser in erasers)
        {
            await eraser.EraseAsync(tenantId, cancellationToken);
        }

        await db.Tenants.ExecuteDeleteAsync(cancellationToken);

        return Unit.Value;
    }
}
