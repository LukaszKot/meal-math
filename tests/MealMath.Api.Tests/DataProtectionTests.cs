using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace MealMath.Api.Tests;

public class DataProtectionTests
{
    private const string BlobUri = "https://example.blob.core.windows.net/dataprotection/keys.xml";
    private const string ClientId = "00000000-0000-0000-0000-000000000001";

    [Fact]
    public void Keys_persist_to_blob_storage_when_a_blob_uri_is_configured()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Production")
            .UseSetting("DataProtection:BlobUri", BlobUri)
            .UseSetting("AZURE_CLIENT_ID", ClientId));

        var options = factory.Services.GetRequiredService<IOptions<KeyManagementOptions>>().Value;

        Assert.Equal("AzureBlobXmlRepository", options.XmlRepository?.GetType().Name);
    }

    [Fact]
    public void Startup_fails_outside_development_when_no_blob_uri_is_configured()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Production"));

        Assert.Throws<InvalidOperationException>(() => factory.Services);
    }
}
