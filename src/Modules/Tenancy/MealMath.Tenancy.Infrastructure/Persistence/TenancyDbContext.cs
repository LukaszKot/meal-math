using System.Reflection;

using MealMath.Persistence;
using MealMath.SharedKernel;
using MealMath.Tenancy.Application;
using MealMath.Tenancy.Domain.Aggregates;
using MealMath.Tenancy.Domain.Entities;
using MealMath.Tenancy.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace MealMath.Tenancy.Infrastructure.Persistence;

public sealed class TenancyDbContext(DbContextOptions<TenancyDbContext> options, TenantContext tenantContext)
    : TenantScopedDbContext(options, tenantContext), ITenancyDbContext
{
    public const string Schema = "tenancy";

    private static readonly MethodInfo CascadeFromTenantMethod =
        typeof(TenancyDbContext).GetMethod(nameof(CascadeFromTenant), BindingFlags.NonPublic | BindingFlags.Static)!;

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();

    public DbSet<TenantSettings> TenantSettings => Set<TenantSettings>();

    public DbSet<MealSlot> MealSlots => Set<MealSlot>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Properties<UserProfileId>().HaveConversion<UserProfileIdConverter>();
        configurationBuilder.Properties<LookAheadDays>().HaveConversion<LookAheadDaysConverter>();
        configurationBuilder.Properties<ExpiryWarningDays>().HaveConversion<ExpiryWarningDaysConverter>();
        configurationBuilder.Properties<LeftoverDefaultDays>().HaveConversion<LeftoverDefaultDaysConverter>();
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

        foreach (var type in modelBuilder.Model.GetEntityTypes().Select(type => type.ClrType).Where(type => type.IsAssignableTo(typeof(ITenantOwned))).ToList())
        {
            CascadeFromTenantMethod.MakeGenericMethod(type).Invoke(null, [modelBuilder]);
        }

        base.OnModelCreating(modelBuilder);
    }

    protected override string? TenantKeyOf(EntityEntry entry) =>
        entry.Entity is Tenant ? nameof(Tenant.Id) : base.TenantKeyOf(entry);

    private static void CascadeFromTenant<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantOwned =>
        modelBuilder.Entity<TEntity>()
            .HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(entity => entity.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
}
