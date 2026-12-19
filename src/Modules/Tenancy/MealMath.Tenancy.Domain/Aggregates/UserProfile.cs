using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.Domain.Aggregates;

public sealed class UserProfile(UserProfileId id, TenantId tenantId, string displayName) : ITenantOwned
{
    public UserProfileId Id { get; private set; } = id;

    public TenantId TenantId { get; private set; } = tenantId;

    public string DisplayName { get; private set; } = displayName;
}
