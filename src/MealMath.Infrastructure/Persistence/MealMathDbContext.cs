using System.Reflection;

using MealMath.Domain.Tenancy;
using MealMath.Infrastructure.Tenancy;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MealMath.Infrastructure.Persistence;

public sealed class MealMathDbContext(DbContextOptions<MealMathDbContext> options, TenantContext tenantContext) : DbContext(options)
{
    public const string Schema = "mealmath";

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();

    public DbSet<TenantSettings> TenantSettings => Set<TenantSettings>();

    public DbSet<MealSlot> MealSlots => Set<MealSlot>();

    private Guid? CurrentTenantId => tenantContext.TenantId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Tenant>(tenant =>
        {
            tenant.Property(t => t.Id).ValueGeneratedNever();
            tenant.Property(t => t.Name).HasMaxLength(200);
            tenant.Property(t => t.TimeZone).HasMaxLength(64);
        });

        modelBuilder.Entity<UserProfile>(user =>
        {
            user.Property(u => u.Id).ValueGeneratedNever();
            user.Property(u => u.DisplayName).HasMaxLength(200);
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

    private void ConfigureTenantOwned<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantOwned =>
        modelBuilder.Entity<TEntity>()
            .HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(entity => entity.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
}
