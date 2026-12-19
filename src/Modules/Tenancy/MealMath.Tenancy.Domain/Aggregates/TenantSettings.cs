using MealMath.SharedKernel;

namespace MealMath.Tenancy.Domain.Aggregates;

public sealed class TenantSettings(
    Guid tenantId,
    int lookAheadDays,
    int expiryWarningDays,
    int leftoverDefaultDays,
    TimeOnly reminderTimeOfDay) : ITenantOwned
{
    public Guid TenantId { get; private set; } = tenantId;

    public int LookAheadDays { get; private set; } = lookAheadDays;

    public int ExpiryWarningDays { get; private set; } = expiryWarningDays;

    public int LeftoverDefaultDays { get; private set; } = leftoverDefaultDays;

    public TimeOnly ReminderTimeOfDay { get; private set; } = reminderTimeOfDay;
}
