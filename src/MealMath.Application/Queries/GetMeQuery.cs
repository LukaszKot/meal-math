using Mediator;

namespace MealMath.Application.Queries;

public sealed record GetMeQuery(Guid UserId) : IQuery<Me>;
