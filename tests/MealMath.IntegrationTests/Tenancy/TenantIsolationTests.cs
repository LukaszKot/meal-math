using System.Net.Http.Json;

using MealMath.SharedKernel.ValueObjects;
using MealMath.Tenancy.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace MealMath.IntegrationTests.Tenancy;

public class TenantIsolationTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task A_tenant_reads_only_its_own_rows()
    {
        var (tenantA, tenantB) = await TwoTenantsAsync();

        await using var db = fixture.CreateDbContext(tenantB);

        Assert.Equal(tenantB, (await db.Tenants.SingleAsync(TestContext.Current.CancellationToken)).Id);
        Assert.Equal(tenantB, (await db.UserProfiles.SingleAsync(TestContext.Current.CancellationToken)).TenantId);
        Assert.Equal(tenantB, (await db.TenantMemberships.SingleAsync(TestContext.Current.CancellationToken)).TenantId);
        Assert.Equal(tenantB, (await db.TenantSettings.SingleAsync(TestContext.Current.CancellationToken)).TenantId);
        Assert.All(await db.MealSlots.ToListAsync(TestContext.Current.CancellationToken), slot => Assert.Equal(tenantB, slot.TenantId));
        Assert.Null(await db.MealSlots.FirstOrDefaultAsync(slot => slot.TenantId == tenantA, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Without_a_tenant_nothing_is_visible()
    {
        await TwoTenantsAsync();

        await using var db = fixture.CreateDbContext();

        Assert.False(await db.Tenants.AnyAsync(TestContext.Current.CancellationToken));
        Assert.False(await db.UserProfiles.AnyAsync(TestContext.Current.CancellationToken));
        Assert.False(await db.TenantMemberships.AnyAsync(TestContext.Current.CancellationToken));
        Assert.False(await db.TenantSettings.AnyAsync(TestContext.Current.CancellationToken));
        Assert.False(await db.MealSlots.AnyAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_tenant_cannot_update_another_tenants_row()
    {
        var (tenantA, tenantB) = await TwoTenantsAsync();
        var slotOfA = await FirstSlotOfAsync(tenantA);
        var nameOfA = slotOfA.Name;

        await using var db = fixture.CreateDbContext(tenantB);
        db.Attach(slotOfA).Property(slot => slot.Name).CurrentValue = "Taken over";

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
        Assert.Equal(nameOfA, (await FirstSlotOfAsync(tenantA)).Name);
    }

    [Fact]
    public async Task A_tenant_cannot_delete_another_tenants_row()
    {
        var (tenantA, tenantB) = await TwoTenantsAsync();
        var slotOfA = await FirstSlotOfAsync(tenantA);

        await using var db = fixture.CreateDbContext(tenantB);
        db.Remove(slotOfA);

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
        Assert.Equal(slotOfA.Id, (await FirstSlotOfAsync(tenantA)).Id);
    }

    [Fact]
    public async Task A_tenant_cannot_add_rows_to_another_tenant()
    {
        var (tenantA, tenantB) = await TwoTenantsAsync();

        await using var db = fixture.CreateDbContext(tenantB);
        db.MealSlots.Add(new(new MealSlotId(Guid.NewGuid()), tenantA, "Midnight snack", 6));

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Bulk_updates_skip_another_tenants_rows()
    {
        var (tenantA, tenantB) = await TwoTenantsAsync();
        var slotOfA = await FirstSlotOfAsync(tenantA);

        await using var db = fixture.CreateDbContext(tenantB);
        var updated = await db.MealSlots
            .Where(slot => slot.Id == slotOfA.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(slot => slot.Name, "Taken over"), TestContext.Current.CancellationToken);

        Assert.Equal(0, updated);
    }

    [Fact]
    public async Task Each_user_sees_only_their_own_identity()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();

        Assert.Equal(userA.ToString(), (await GetMeAsync(userA)).Id);
        Assert.Equal(userB.ToString(), (await GetMeAsync(userB)).Id);
    }

    private async Task<(TenantId TenantA, TenantId TenantB)> TwoTenantsAsync() =>
        (await fixture.SignInAsync(Guid.NewGuid()), await fixture.SignInAsync(Guid.NewGuid()));

    private async Task<MealSlot> FirstSlotOfAsync(TenantId tenantId)
    {
        await using var db = fixture.CreateDbContext(tenantId);

        return await db.MealSlots.AsNoTracking().OrderBy(slot => slot.SortOrder).FirstAsync(TestContext.Current.CancellationToken);
    }

    private async Task<Me> GetMeAsync(Guid userId)
    {
        using var client = await fixture.CreateClientAsync(userId);

        return (await client.GetFromJsonAsync<Me>("/api/v1/me", TestContext.Current.CancellationToken))!;
    }

    private sealed record Me(string Id);
}
