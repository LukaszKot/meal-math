using MealMath.Catalog.Application;
using MealMath.Catalog.Infrastructure.Persistence;
using MealMath.SharedKernel;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MealMath.Catalog.Infrastructure;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddScoped<ICatalogDbContext>(provider => provider.GetRequiredService<CatalogDbContext>())
            .AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<CatalogDbContext>())
            .AddScoped<ITenantDataEraser, CatalogTenantDataEraser>()
            .AddDbContext<CatalogDbContext>(options => options.UseCatalogSqlServer(configuration.GetConnectionString("MealMath")));

    internal static DbContextOptionsBuilder UseCatalogSqlServer(this DbContextOptionsBuilder options, string? connectionString) =>
        options.UseSqlServer(connectionString, sql => sql
            .MigrationsHistoryTable(HistoryRepository.DefaultTableName, CatalogDbContext.Schema)
            .EnableRetryOnFailure());
}
