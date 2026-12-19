using MealMath.SharedKernel;
using MealMath.Tenancy.Domain;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Tenancy.Application;

public interface ITenancyDbContext : IUnitOfWork
{
    DbSet<Tenant> Tenants { get; }

    DbSet<UserProfile> UserProfiles { get; }

    DbSet<TenantMembership> TenantMemberships { get; }

    DbSet<TenantSettings> TenantSettings { get; }

    DbSet<MealSlot> MealSlots { get; }
}
