using Azure.Identity;

using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MealMath.Infrastructure.DataProtection;

public static class DataProtectionServiceCollectionExtensions
{
    private const string ApplicationName = "meal-math";

    public static IServiceCollection AddMealMathDataProtection(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var builder = services.AddDataProtection().SetApplicationName(ApplicationName);
        var blobUri = configuration["DataProtection:BlobUri"];

        if (!string.IsNullOrEmpty(blobUri))
        {
            var clientId = configuration["AZURE_CLIENT_ID"]
                ?? throw new InvalidOperationException("AZURE_CLIENT_ID is required when DataProtection:BlobUri is set.");
            builder.PersistKeysToAzureBlobStorage(
                new Uri(blobUri),
                new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedClientId(clientId)));
        }
        else if (!environment.IsDevelopment())
        {
            throw new InvalidOperationException("DataProtection:BlobUri is required outside Development.");
        }

        return services;
    }
}
