using MealMath.SharedKernel.ValueObjects;

namespace MealMath.SharedKernel;

public interface ITenantOwned
{
    TenantId TenantId { get; }
}
