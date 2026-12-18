using MealMath.Infrastructure.Tenancy;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace MealMath.Infrastructure.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, string? connectionString) =>
        services
            .AddScoped<TenantContext>()
            .AddScoped<TenantProvisioner>()
            .AddDbContext<MealMathDbContext>(options => options.UseMealMathSqlServer(connectionString));

    internal static DbContextOptionsBuilder UseMealMathSqlServer(this DbContextOptionsBuilder options, string? connectionString) =>
        options.UseSqlServer(connectionString, sql => sql
            .MigrationsHistoryTable(HistoryRepository.DefaultTableName, MealMathDbContext.Schema)
            .EnableRetryOnFailure());
}
