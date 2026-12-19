using MealMath.SharedKernel;
using MealMath.Tenancy.Domain.Aggregates;
using MealMath.Tenancy.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MealMath.IntegrationTests.Tenancy;

public class TenantModelTests
{
    public static TheoryData<string> TenantOwnedEntities() =>
        [.. Model().GetEntityTypes().Where(type => type.ClrType != typeof(Tenant)).Select(type => type.ClrType.Name)];

    [Fact]
    public void Every_entity_other_than_Tenant_is_tenant_owned()
    {
        Assert.All(
            Model().GetEntityTypes().Where(type => type.ClrType != typeof(Tenant)),
            type => Assert.True(type.ClrType.IsAssignableTo(typeof(ITenantOwned)), $"{type.ClrType.Name} isn't ITenantOwned"));
    }

    [Fact]
    public void Tenant_is_filtered_to_the_current_tenant()
    {
        Assert.NotEmpty(Model().FindEntityType(typeof(Tenant))!.GetDeclaredQueryFilters());
    }

    [Theory]
    [MemberData(nameof(TenantOwnedEntities))]
    public void A_tenant_owned_entity_is_filtered_to_the_current_tenant(string entity)
    {
        Assert.NotEmpty(EntityType(entity).GetDeclaredQueryFilters());
    }

    [Theory]
    [MemberData(nameof(TenantOwnedEntities))]
    public void Deleting_a_tenant_cascades_to_a_tenant_owned_entity(string entity)
    {
        var foreignKey = Assert.Single(
            EntityType(entity).GetForeignKeys(),
            key => key.PrincipalEntityType.ClrType == typeof(Tenant));

        Assert.Equal(nameof(ITenantOwned.TenantId), Assert.Single(foreignKey.Properties).Name);
        Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    private static IEntityType EntityType(string name) =>
        Model().GetEntityTypes().Single(type => type.ClrType.Name == name);

    private static IModel Model()
    {
        using var db = new TenancyDbContext(
            new DbContextOptionsBuilder<TenancyDbContext>().UseSqlServer().Options,
            new TenantContext());

        return db.Model;
    }
}
