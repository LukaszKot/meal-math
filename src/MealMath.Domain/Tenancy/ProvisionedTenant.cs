namespace MealMath.Domain.Tenancy;

public sealed record ProvisionedTenant(
    Tenant Tenant,
    UserProfile User,
    TenantMembership Membership,
    TenantSettings Settings,
    IReadOnlyList<MealSlot> Slots)
{
    public static ProvisionedTenant For(Guid userId, string name, DateTimeOffset now) =>
        throw new NotImplementedException();
}
