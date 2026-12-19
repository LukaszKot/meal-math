using MealMath.SharedKernel.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Persistence;

public sealed class TenantIdConverter() : ValueConverter<TenantId, Guid>(id => id.Value, value => new TenantId(value));
