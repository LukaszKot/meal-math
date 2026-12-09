using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MealMath.Infrastructure.Persistence;

// For `dotnet ef migrations add`, which needs the model but no database.
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MealMathDbContext>
{
    public MealMathDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MealMathDbContext>();
        options.UseMealMathSqlServer(connectionString: null);

        return new MealMathDbContext(options.Options);
    }
}
