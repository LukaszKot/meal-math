using MealMath.Tenancy.Contracts;

using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Tenancy.Application.Queries;

public sealed class GetMeHandler(ITenancyDbContext db) : IQueryHandler<GetMeQuery, Me>
{
    public async ValueTask<Me> Handle(GetMeQuery query, CancellationToken cancellationToken) =>
        await db.UserProfiles
            .Where(user => user.Id == query.UserId)
            .Select(user => new Me(user.Id, user.DisplayName))
            .SingleAsync(cancellationToken);
}
