using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Tenancy.Domain.Entities;

public sealed class MealSlot(Guid id, TenantId tenantId, string name, int sortOrder) : ITenantOwned
{
    public Guid Id { get; private set; } = id;

    public TenantId TenantId { get; private set; } = tenantId;

    public string Name { get; private set; } = name;

    public int SortOrder { get; private set; } = sortOrder;
}
