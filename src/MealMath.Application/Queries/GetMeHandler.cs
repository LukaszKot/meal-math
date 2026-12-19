using Mediator;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Application.Queries;

public sealed class GetMeHandler(IMealMathDbContext db) : IQueryHandler<GetMeQuery, Me>
{
    public async ValueTask<Me> Handle(GetMeQuery query, CancellationToken cancellationToken) =>
        await db.UserProfiles
            .Where(user => user.Id == query.UserId)
            .Select(user => new Me(user.Id, user.DisplayName))
            .SingleAsync(cancellationToken);
}
