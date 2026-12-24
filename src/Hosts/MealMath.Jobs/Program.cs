using MealMath.Catalog.Infrastructure;
using MealMath.Jobs;
using MealMath.SharedKernel;
using MealMath.Tenancy.Infrastructure;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

if (args is not ["migrate"])
{
    return 0;
}

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddScoped<TenantContext>();
builder.Services.AddTenancyModule(builder.Configuration);
builder.Services.AddCatalogModule(builder.Configuration);

using var host = builder.Build();

await DatabaseMigrator.MigrateAsync(host.Services);

return 0;
