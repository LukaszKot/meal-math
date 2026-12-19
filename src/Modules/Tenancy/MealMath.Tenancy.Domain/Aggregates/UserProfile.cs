using MealMath.SharedKernel;

namespace MealMath.Tenancy.Domain.Aggregates;

public sealed class UserProfile(Guid id, Guid tenantId, string displayName) : ITenantOwned
{
    public Guid Id { get; private set; } = id;

    public Guid TenantId { get; private set; } = tenantId;

    public string DisplayName { get; private set; } = displayName;
}
