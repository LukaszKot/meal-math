using MealMath.Tenancy.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Tenancy.Infrastructure.Persistence;

internal sealed class LookAheadDaysConverter()
    : ValueConverter<LookAheadDays, int>(days => days.Value, value => LookAheadDays.Create(value).Value);
