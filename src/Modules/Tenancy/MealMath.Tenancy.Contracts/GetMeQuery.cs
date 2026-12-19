using Mediator;

namespace MealMath.Tenancy.Contracts;

public sealed record GetMeQuery(Guid UserId) : IQuery<Me>;
