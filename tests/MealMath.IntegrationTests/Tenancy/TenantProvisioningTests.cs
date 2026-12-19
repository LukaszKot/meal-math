using System.Net;

using MealMath.Tenancy.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore;

namespace MealMath.IntegrationTests.Tenancy;

public class TenantProvisioningTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task The_first_request_provisions_a_tenant_with_the_defaults()
    {
        var userId = Guid.NewGuid();

        var tenantId = await fixture.SignInAsync(userId);
        await using var db = fixture.CreateDbContext(tenantId);
        var tenant = await db.Tenants.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(ApiFixture.UserName, tenant.Name);
        Assert.Equal("Europe/Warsaw", tenant.TimeZone);
        var membership = await db.TenantMemberships.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal((new UserProfileId(userId), TenantRole.Owner), (membership.UserId, membership.Role));
        var settings = await db.TenantSettings.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(
            (3, 2, 3, new TimeOnly(12, 0)),
            (settings.LookAheadDays.Value, settings.ExpiryWarningDays.Value, settings.LeftoverDefaultDays.Value, settings.ReminderTimeOfDay));
        Assert.Equal(
            ["Breakfast", "Second breakfast", "Lunch", "Afternoon snack", "Dinner"],
            await db.MealSlots.OrderBy(slot => slot.SortOrder).Select(slot => slot.Name).ToListAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Later_requests_reuse_the_tenant()
    {
        var userId = Guid.NewGuid();
        await fixture.SignInAsync(userId);
        var tenants = await AllTenantsCountAsync();

        await fixture.SignInAsync(userId);

        Assert.Equal(tenants, await AllTenantsCountAsync());
    }

    [Fact]
    public async Task Parallel_first_requests_provision_one_tenant_and_the_losers_get_409()
    {
        var userId = Guid.NewGuid();
        var tenants = await AllTenantsCountAsync();
        using var client = await fixture.CreateClientAsync(userId);

        var responses = await Task.WhenAll(Enumerable.Range(0, 10)
            .Select(_ => client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken)));

        Assert.All(responses, response => Assert.Contains(response.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }));
        Assert.Contains(responses, response => response.StatusCode == HttpStatusCode.OK);

        Assert.Equal(tenants + 1, await AllTenantsCountAsync());
        await using var db = fixture.CreateDbContext(await fixture.TenantIdOfAsync(userId));
        Assert.Equal(1, await db.TenantMemberships.CountAsync(TestContext.Current.CancellationToken));
    }

    private async Task<int> AllTenantsCountAsync()
    {
        await using var db = fixture.CreateDbContext();

        return await db.Tenants.IgnoreQueryFilters().CountAsync(TestContext.Current.CancellationToken);
    }
}
