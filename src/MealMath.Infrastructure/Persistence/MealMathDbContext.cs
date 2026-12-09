using Microsoft.EntityFrameworkCore;

namespace MealMath.Infrastructure.Persistence;

public sealed class MealMathDbContext(DbContextOptions<MealMathDbContext> options) : DbContext(options)
{
    public const string Schema = "mealmath";

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.HasDefaultSchema(Schema);
}
