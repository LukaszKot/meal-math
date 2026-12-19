using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.Domain.Entities;

public sealed class TenantMembership(TenantId tenantId, UserProfileId userId, TenantRole role) : ITenantOwned
{
    public TenantId TenantId { get; private set; } = tenantId;

    public UserProfileId UserId { get; private set; } = userId;

    public TenantRole Role { get; private set; } = role;
}
