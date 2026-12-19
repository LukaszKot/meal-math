using MealMath.Tenancy.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Tenancy.Infrastructure.Persistence;

internal sealed class ExpiryWarningDaysConverter()
    : ValueConverter<ExpiryWarningDays, int>(days => days.Value, value => ExpiryWarningDays.Create(value).Value);
