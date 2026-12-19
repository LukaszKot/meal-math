using MealMath.Tenancy.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Tenancy.Infrastructure.Persistence;

internal sealed class LeftoverDefaultDaysConverter()
    : ValueConverter<LeftoverDefaultDays, int>(days => days.Value, value => LeftoverDefaultDays.Create(value).Value);
