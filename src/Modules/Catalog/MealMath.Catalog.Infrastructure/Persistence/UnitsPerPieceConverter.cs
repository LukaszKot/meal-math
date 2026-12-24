using MealMath.Catalog.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MealMath.Catalog.Infrastructure.Persistence;

internal sealed class UnitsPerPieceConverter()
    : ValueConverter<UnitsPerPiece, decimal>(size => size.Value, value => UnitsPerPiece.Create(value).Value);
