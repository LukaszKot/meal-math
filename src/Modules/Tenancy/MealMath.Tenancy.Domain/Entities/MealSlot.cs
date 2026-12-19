using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Tenancy.Domain.Entities;

public sealed class MealSlot(MealSlotId id, TenantId tenantId, string name, int sortOrder) : ITenantOwned
{
    public MealSlotId Id { get; private set; } = id;

    public TenantId TenantId { get; private set; } = tenantId;

    public string Name { get; private set; } = name;

    public int SortOrder { get; private set; } = sortOrder;
}
