using MealMath.SharedKernel;

namespace MealMath.Tenancy.Domain.Entities;

public sealed class MealSlot(Guid id, Guid tenantId, string name, int sortOrder) : ITenantOwned
{
    public Guid Id { get; private set; } = id;

    public Guid TenantId { get; private set; } = tenantId;

    public string Name { get; private set; } = name;

    public int SortOrder { get; private set; } = sortOrder;
}
