using Mediator;

namespace MealMath.Tenancy.Contracts;

public sealed record EnsureTenantCommand(Guid UserId, string? Name) : ICommand;
