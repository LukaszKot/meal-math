using MealMath.Tenancy.Domain;
using MealMath.Tenancy.Domain.ValueObjects;

namespace MealMath.Tenancy.UnitTests;

public class ProvisionedTenantTests
{
    private static readonly UserProfileId UserId = new(Guid.Parse("00000000-0000-0000-0000-0000000000a1"));
    private static readonly DateTimeOffset Now = new(2026, 12, 18, 9, 30, 0, TimeSpan.Zero);

    private readonly ProvisionedTenant provisioned = ProvisionedTenant.For(UserId, "Ada Lovelace", Now);

    [Fact]
    public void Creates_a_tenant_named_after_the_user_in_Warsaw_time()
    {
        Assert.NotEqual(Guid.Empty, provisioned.Tenant.Id.Value);
        Assert.Equal("Ada Lovelace", provisioned.Tenant.Name);
        Assert.Equal("Europe/Warsaw", provisioned.Tenant.TimeZone);
        Assert.Equal(Now, provisioned.Tenant.CreatedAt);
    }

    [Fact]
    public void Creates_the_user_profile_with_the_oid_as_its_id()
    {
        Assert.Equal(UserId, provisioned.User.Id);
        Assert.Equal(provisioned.Tenant.Id, provisioned.User.TenantId);
        Assert.Equal("Ada Lovelace", provisioned.User.DisplayName);
    }

    [Fact]
    public void Makes_the_user_the_owner_of_the_tenant()
    {
        Assert.Equal(provisioned.Tenant.Id, provisioned.Membership.TenantId);
        Assert.Equal(UserId, provisioned.Membership.UserId);
        Assert.Equal(TenantRole.Owner, provisioned.Membership.Role);
    }

    [Fact]
    public void Creates_the_default_settings()
    {
        Assert.Equal(provisioned.Tenant.Id, provisioned.Settings.TenantId);
        Assert.Equal(3, provisioned.Settings.LookAheadDays.Value);
        Assert.Equal(2, provisioned.Settings.ExpiryWarningDays.Value);
        Assert.Equal(3, provisioned.Settings.LeftoverDefaultDays.Value);
        Assert.Equal(new TimeOnly(12, 0), provisioned.Settings.ReminderTimeOfDay);
    }

    [Fact]
    public void Creates_the_five_default_slots_in_order()
    {
        Assert.Equal(
            ["Breakfast", "Second breakfast", "Lunch", "Afternoon snack", "Dinner"],
            provisioned.Slots.OrderBy(slot => slot.SortOrder).Select(slot => slot.Name));
        Assert.Equal([1, 2, 3, 4, 5], provisioned.Slots.Select(slot => slot.SortOrder).Order());
        Assert.All(provisioned.Slots, slot => Assert.Equal(provisioned.Tenant.Id, slot.TenantId));
        Assert.Equal(5, provisioned.Slots.Select(slot => slot.Id).Distinct().Count());
    }

    [Fact]
    public void Gives_each_tenant_its_own_id()
    {
        Assert.NotEqual(provisioned.Tenant.Id, ProvisionedTenant.For(UserId, "Ada Lovelace", Now).Tenant.Id);
    }
}
