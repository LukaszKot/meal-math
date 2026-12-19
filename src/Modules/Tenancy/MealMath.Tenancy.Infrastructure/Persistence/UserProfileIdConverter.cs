using MealMath.Tenancy.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Tenancy.Infrastructure.Persistence;

internal sealed class UserProfileIdConverter()
    : ValueConverter<UserProfileId, Guid>(id => id.Value, value => new UserProfileId(value));
