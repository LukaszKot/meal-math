using MealMath.Catalog.Domain.Aggregates;
using MealMath.SharedKernel;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Application;

public interface ICatalogDbContext : IUnitOfWork
{
    DbSet<Ingredient> Ingredients { get; }
}
