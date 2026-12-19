namespace MealMath.SharedKernel;

public interface ITenantOwned
{
    Guid TenantId { get; }
}
