namespace MealMath.Tenancy.Domain.Aggregates;

public sealed class Tenant(Guid id, string name, string timeZone, DateTimeOffset createdAt)
{
    public Guid Id { get; private set; } = id;

    public string Name { get; private set; } = name;

    public string TimeZone { get; private set; } = timeZone;

    public DateTimeOffset CreatedAt { get; private set; } = createdAt;
}
