using MealMath.Catalog.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Catalog.Infrastructure.Persistence;

internal sealed class IngredientIdConverter()
    : ValueConverter<IngredientId, Guid>(id => id.Value, value => new IngredientId(value));
