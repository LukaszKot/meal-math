using MealMath.Infrastructure.Persistence;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

if (args is not ["migrate"])
{
    return 0;
}

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddPersistence(builder.Configuration.GetConnectionString("MealMath"));

using var host = builder.Build();

await DatabaseMigrator.MigrateAsync(host.Services);

return 0;
