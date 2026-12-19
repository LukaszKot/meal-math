using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;

namespace MealMath.IntegrationTests;

internal static class MigrateJob
{
    public static async Task<long> RunAsync(IFutureDockerImage image, INetwork network, string connectionString)
    {
        await using var migrate = new ContainerBuilder(image)
            .WithNetwork(network)
            .WithEntrypoint("dotnet", "/app/jobs/MealMath.Jobs.dll")
            .WithCommand("migrate")
            .WithEnvironment("ConnectionStrings__MealMath", connectionString)
            .Build();

        await migrate.StartAsync(TestContext.Current.CancellationToken);

        return await migrate.GetExitCodeAsync(TestContext.Current.CancellationToken);
    }
}
