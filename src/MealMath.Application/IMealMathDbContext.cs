using MealMath.Domain.Tenancy;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Application;

public interface IMealMathDbContext : IUnitOfWork
{
    DbSet<Tenant> Tenants { get; }

    DbSet<UserProfile> UserProfiles { get; }

    DbSet<TenantMembership> TenantMemberships { get; }

    DbSet<TenantSettings> TenantSettings { get; }

    DbSet<MealSlot> MealSlots { get; }
}
