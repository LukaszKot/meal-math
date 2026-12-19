namespace MealMath.Domain.Tenancy;

public interface ITenantOwned
{
    Guid TenantId { get; }
}
