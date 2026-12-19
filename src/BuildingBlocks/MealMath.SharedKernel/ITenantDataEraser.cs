namespace MealMath.SharedKernel;

public interface ITenantDataEraser
{
    Task EraseAsync(Guid tenantId, CancellationToken cancellationToken);
}
