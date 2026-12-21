using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Catalog.Infrastructure.Persistence;

internal sealed class CatalogTenantDataEraser : ITenantDataEraser
{
    public Task EraseAsync(TenantId tenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
