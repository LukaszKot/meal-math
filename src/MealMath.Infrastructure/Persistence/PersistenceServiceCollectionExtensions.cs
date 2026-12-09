using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace MealMath.Infrastructure.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    // In Azure the connection string uses Authentication=Active Directory
    // Managed Identity with each workload's own identity, so it holds no
    // password (ADR-0001).
    public static IServiceCollection AddPersistence(this IServiceCollection services, string? connectionString) =>
        services.AddDbContext<MealMathDbContext>(options => options.UseMealMathSqlServer(connectionString));

    internal static DbContextOptionsBuilder UseMealMathSqlServer(this DbContextOptionsBuilder options, string? connectionString) =>
        options.UseSqlServer(connectionString, sql => sql
            .MigrationsHistoryTable(HistoryRepository.DefaultTableName, MealMathDbContext.Schema)
            .EnableRetryOnFailure()); // The free-tier database pauses when idle.
}
