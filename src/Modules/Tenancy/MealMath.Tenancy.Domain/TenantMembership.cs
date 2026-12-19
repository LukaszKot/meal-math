using MealMath.SharedKernel;

namespace MealMath.Tenancy.Domain;

public sealed class TenantMembership(Guid tenantId, Guid userId, TenantRole role) : ITenantOwned
{
    public Guid TenantId { get; private set; } = tenantId;

    public Guid UserId { get; private set; } = userId;

    public TenantRole Role { get; private set; } = role;
}
