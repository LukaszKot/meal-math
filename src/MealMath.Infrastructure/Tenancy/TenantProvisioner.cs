using MealMath.Domain.Tenancy;
using MealMath.Infrastructure.Persistence;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MealMath.Infrastructure.Tenancy;

public sealed class TenantProvisioner(MealMathDbContext db, TenantContext tenantContext)
{
    private const int UniqueConstraintViolation = 2627;
    private const int UniqueIndexViolation = 2601;

    public async Task<Guid> EnsureAsync(Guid userId, string? name, CancellationToken cancellationToken = default)
    {
        var tenantId = await FindTenantIdAsync(userId, cancellationToken) ?? await ProvisionAsync(userId, name, cancellationToken);
        tenantContext.TenantId = tenantId;

        return tenantId;
    }

    private Task<Guid?> FindTenantIdAsync(Guid userId, CancellationToken cancellationToken) =>
        db.UserProfiles.IgnoreQueryFilters()
            .Where(user => user.Id == userId)
            .Select(user => (Guid?)user.TenantId)
            .SingleOrDefaultAsync(cancellationToken);

    private async Task<Guid> ProvisionAsync(Guid userId, string? name, CancellationToken cancellationToken)
    {
        var provisioned = ProvisionedTenant.For(userId, name ?? string.Empty, DateTimeOffset.UtcNow);
        tenantContext.TenantId = provisioned.Tenant.Id;
        db.AddRange(provisioned.Tenant, provisioned.User, provisioned.Membership, provisioned.Settings);
        db.AddRange(provisioned.Slots);

        try
        {
            await db.SaveChangesAsync(cancellationToken);

            return provisioned.Tenant.Id;
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: UniqueConstraintViolation or UniqueIndexViolation })
        {
            db.ChangeTracker.Clear();

            return await FindTenantIdAsync(userId, cancellationToken)
                ?? throw new InvalidOperationException($"User {userId} hit a duplicate key while provisioning, but has no tenant.", exception);
        }
    }
}
