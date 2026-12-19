using MealMath.SharedKernel;
using MealMath.Tenancy.Application;
using MealMath.Tenancy.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MealMath.Tenancy.Infrastructure;

public static class TenancyModule
{
    public static IServiceCollection AddTenancyModule(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddScoped<ITenancyDbContext>(provider => provider.GetRequiredService<TenancyDbContext>())
            .AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<TenancyDbContext>())
            .AddDbContext<TenancyDbContext>(options => options.UseTenancySqlServer(configuration.GetConnectionString("MealMath")));

    internal static DbContextOptionsBuilder UseTenancySqlServer(this DbContextOptionsBuilder options, string? connectionString) =>
        options.UseSqlServer(connectionString, sql => sql
            .MigrationsHistoryTable(HistoryRepository.DefaultTableName, TenancyDbContext.Schema)
            .EnableRetryOnFailure());
}
