using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.Domain.Aggregates;

public sealed class TenantSettings(
    TenantId tenantId,
    LookAheadDays lookAheadDays,
    ExpiryWarningDays expiryWarningDays,
    LeftoverDefaultDays leftoverDefaultDays,
    TimeOnly reminderTimeOfDay) : ITenantOwned
{
    public TenantId TenantId { get; private set; } = tenantId;

    public LookAheadDays LookAheadDays { get; private set; } = lookAheadDays;

    public ExpiryWarningDays ExpiryWarningDays { get; private set; } = expiryWarningDays;

    public LeftoverDefaultDays LeftoverDefaultDays { get; private set; } = leftoverDefaultDays;

    public TimeOnly ReminderTimeOfDay { get; private set; } = reminderTimeOfDay;
}
