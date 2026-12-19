using MealMath.SharedKernel.ValueObjects;

namespace MealMath.SharedKernel;

public interface ITenantDataEraser
{
    Task EraseAsync(TenantId tenantId, CancellationToken cancellationToken);
}
