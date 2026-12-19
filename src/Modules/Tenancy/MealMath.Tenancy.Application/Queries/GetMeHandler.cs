using MealMath.Tenancy.Contracts;
using MealMath.Tenancy.Domain.ValueObjects;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Tenancy.Application.Queries;

public sealed class GetMeHandler(ITenancyDbContext db) : IQueryHandler<GetMeQuery, Me>
{
    public async ValueTask<Me> Handle(GetMeQuery query, CancellationToken cancellationToken)
    {
        var userId = new UserProfileId(query.UserId);
        var displayName = await db.UserProfiles
            .Where(user => user.Id == userId)
            .Select(user => user.DisplayName)
            .SingleAsync(cancellationToken);

        return new Me(query.UserId, displayName);
    }
}
