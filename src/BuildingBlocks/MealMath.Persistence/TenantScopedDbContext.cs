using System.Reflection;

using MealMath.SharedKernel;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace MealMath.Persistence;

public abstract class TenantScopedDbContext(DbContextOptions options, TenantContext tenantContext) : DbContext(options), IUnitOfWork
{
    public const string TenantFilter = "Tenant";

    private static readonly MethodInfo ConfigureTenantOwnedMethod =
        typeof(TenantScopedDbContext).GetMethod(nameof(ConfigureTenantOwned), BindingFlags.NonPublic | BindingFlags.Instance)!;

    protected Guid? CurrentTenantId => tenantContext.TenantId;

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        EnsureChangesStayInCurrentTenant();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        EnsureChangesStayInCurrentTenant();

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var tenantOwnedTypes = modelBuilder.Model.GetEntityTypes()
            .Where(type => type.BaseType is null && type.ClrType.IsAssignableTo(typeof(ITenantOwned)))
            .Select(type => type.ClrType)
            .ToList();

        foreach (var type in tenantOwnedTypes)
        {
            ConfigureTenantOwnedMethod.MakeGenericMethod(type).Invoke(this, [modelBuilder]);
        }
    }

    protected virtual string? TenantKeyOf(EntityEntry entry) =>
        entry.Entity is ITenantOwned ? nameof(ITenantOwned.TenantId) : null;

    private void ConfigureTenantOwned<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantOwned =>
        modelBuilder.Entity<TEntity>().HasQueryFilter(TenantFilter, entity => entity.TenantId == CurrentTenantId);

    private void EnsureChangesStayInCurrentTenant()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted)
                || TenantKeyOf(entry) is not { } tenantKey)
            {
                continue;
            }

            var tenantId = entry.Property(tenantKey);
            if (CurrentTenantId is null
                || !Equals(tenantId.CurrentValue, CurrentTenantId)
                || (entry.State is not EntityState.Added && !Equals(tenantId.OriginalValue, CurrentTenantId)))
            {
                throw new InvalidOperationException(
                    $"{entry.Metadata.ClrType.Name} isn't in the current tenant, so it can't be {entry.State.ToString().ToLowerInvariant()}.");
            }
        }
    }
}
