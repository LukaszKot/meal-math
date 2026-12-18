using MealMath.Infrastructure.Tenancy;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MealMath.Infrastructure.Persistence;

internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MealMathDbContext>
{
    public MealMathDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MealMathDbContext>();
        options.UseMealMathSqlServer(connectionString: null);

        return new MealMathDbContext(options.Options, new TenantContext());
    }
}
