using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Infrastructure.Persistence;

internal sealed class CatalogTenantDataEraser(CatalogDbContext db) : ITenantDataEraser
{
    public async Task EraseAsync(TenantId tenantId, CancellationToken cancellationToken) =>
        await db.Ingredients.Where(ingredient => ingredient.TenantId == tenantId).ExecuteDeleteAsync(cancellationToken);
}
