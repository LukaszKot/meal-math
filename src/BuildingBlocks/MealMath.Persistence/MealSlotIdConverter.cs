using MealMath.SharedKernel.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Persistence;

public sealed class MealSlotIdConverter() : ValueConverter<MealSlotId, Guid>(id => id.Value, value => new MealSlotId(value));
