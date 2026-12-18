namespace MealMath.Infrastructure.Tenancy;

public sealed class TenantProvisioner
{
    public Task<Guid> EnsureAsync(Guid userId, string? name, CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();
}
