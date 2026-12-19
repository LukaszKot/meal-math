using MealMath.Tenancy.Domain.Aggregates;
using MealMath.Tenancy.Domain.Entities;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.Domain;

public sealed record ProvisionedTenant(
    Tenant Tenant,
    UserProfile User,
    TenantMembership Membership,
    TenantSettings Settings,
    IReadOnlyList<MealSlot> Slots)
{
    public const string DefaultTimeZone = "Europe/Warsaw";

    private static readonly string[] DefaultSlotNames = ["Breakfast", "Second breakfast", "Lunch", "Afternoon snack", "Dinner"];

    public static ProvisionedTenant For(Guid userId, string name, DateTimeOffset now)
    {
        var tenant = new Tenant(Guid.CreateVersion7(now), name, DefaultTimeZone, now);

        return new(
            tenant,
            new UserProfile(userId, tenant.Id, name),
            new TenantMembership(tenant.Id, userId, TenantRole.Owner),
            new TenantSettings(
                tenant.Id,
                lookAheadDays: 3,
                expiryWarningDays: 2,
                leftoverDefaultDays: 3,
                reminderTimeOfDay: new TimeOnly(12, 0)),
            [.. DefaultSlotNames.Select((slotName, index) => new MealSlot(Guid.CreateVersion7(now), tenant.Id, slotName, index + 1))]);
    }
}
