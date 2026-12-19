using MealMath.SharedKernel.ValueObjects;

namespace MealMath.Tenancy.Domain.Aggregates;

public sealed class Tenant(TenantId id, string name, string timeZone, DateTimeOffset createdAt)
{
    public TenantId Id { get; private set; } = id;

    public string Name { get; private set; } = name;

    public string TimeZone { get; private set; } = timeZone;

    public DateTimeOffset CreatedAt { get; private set; } = createdAt;
}
