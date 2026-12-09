using MealMath.Infrastructure.Persistence;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

// The reminder and Garmin sync jobs are added by later tickets.
if (args is not ["migrate"])
{
    return 0;
}

// Runs as the meal-math-migrate Container Apps Job, which CI starts before
// each rollout (ADR-0001). An exception exits non-zero, which fails the
// execution and stops the rollout.
var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddPersistence(builder.Configuration.GetConnectionString("MealMath"));

using var host = builder.Build();

await DatabaseMigrator.MigrateAsync(host.Services);

return 0;
