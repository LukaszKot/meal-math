using System.Reflection;

using MealMath.Application;
using MealMath.Domain.Tenancy;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MealMath.Infrastructure.Persistence;

public sealed class MealMathDbContext(DbContextOptions<MealMathDbContext> options, TenantContext tenantContext)
    : DbContext(options), IMealMathDbContext
{
    public const string Schema = "mealmath";

    private const string TenantFilter = "Tenant";

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();

    public DbSet<TenantSettings> TenantSettings => Set<TenantSettings>();

    public DbSet<MealSlot> MealSlots => Set<MealSlot>();

    private Guid? CurrentTenantId => tenantContext.TenantId;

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
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Tenant>(tenant =>
        {
            tenant.HasQueryFilter(TenantFilter, t => t.Id == CurrentTenantId);
            tenant.Property(t => t.Id).ValueGeneratedNever();
            tenant.Property(t => t.Name).HasMaxLength(256);
            tenant.Property(t => t.TimeZone).HasMaxLength(64);
        });

        modelBuilder.Entity<UserProfile>(user =>
        {
            user.Property(u => u.Id).ValueGeneratedNever();
            user.Property(u => u.DisplayName).HasMaxLength(256);
        });

        modelBuilder.Entity<TenantMembership>(membership =>
        {
            membership.HasKey(m => new { m.TenantId, m.UserId });
            membership.Property(m => m.Role).HasConversion<string>().HasMaxLength(32);
            membership.HasOne<UserProfile>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<TenantSettings>().HasKey(settings => settings.TenantId);

        modelBuilder.Entity<MealSlot>(slot =>
        {
            slot.Property(s => s.Id).ValueGeneratedNever();
            slot.Property(s => s.Name).HasMaxLength(100);
        });

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Where(IsTenantOwned).ToList())
        {
            ConfigureTenantOwnedMethod.MakeGenericMethod(entityType.ClrType).Invoke(this, [modelBuilder]);
        }
    }

    private static readonly MethodInfo ConfigureTenantOwnedMethod =
        typeof(MealMathDbContext).GetMethod(nameof(ConfigureTenantOwned), BindingFlags.NonPublic | BindingFlags.Instance)!;

    private static bool IsTenantOwned(IMutableEntityType entityType) =>
        entityType.ClrType.IsAssignableTo(typeof(ITenantOwned));

    private static string? TenantKeyOf(EntityEntry entry) => entry.Entity switch
    {
        Tenant => nameof(Tenant.Id),
        ITenantOwned => nameof(ITenantOwned.TenantId),
        _ => null,
    };

    private void ConfigureTenantOwned<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantOwned
    {
        var entity = modelBuilder.Entity<TEntity>();
        entity.HasQueryFilter(TenantFilter, e => e.TenantId == CurrentTenantId);
        entity.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
    }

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
