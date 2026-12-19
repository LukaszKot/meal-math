using MealMath.SharedKernel;
using MealMath.SharedKernel.ValueObjects;
using MealMath.Tenancy.Contracts;
using MealMath.Tenancy.Domain;
using MealMath.Tenancy.Domain.ValueObjects;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Tenancy.Application.Commands;

public sealed class EnsureTenantHandler(ITenancyDbContext db, TenantContext tenantContext, TimeProvider timeProvider)
    : ICommandHandler<EnsureTenantCommand>
{
    public async ValueTask<Unit> Handle(EnsureTenantCommand command, CancellationToken cancellationToken)
    {
        var userId = new UserProfileId(command.UserId);
        var tenantId = await db.UserProfiles.IgnoreQueryFilters()
            .Where(user => user.Id == userId)
            .Select(user => (TenantId?)user.TenantId)
            .SingleOrDefaultAsync(cancellationToken);
        if (tenantId is not null)
        {
            tenantContext.TenantId = tenantId;
            return Unit.Value;
        }

        var provisioned = ProvisionedTenant.For(userId, command.Name ?? string.Empty, timeProvider.GetUtcNow());
        tenantContext.TenantId = provisioned.Tenant.Id;
        db.Tenants.Add(provisioned.Tenant);
        db.UserProfiles.Add(provisioned.User);
        db.TenantMemberships.Add(provisioned.Membership);
        db.TenantSettings.Add(provisioned.Settings);
        db.MealSlots.AddRange(provisioned.Slots);

        return Unit.Value;
    }
}
