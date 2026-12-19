using Mediator;

namespace MealMath.Application.Commands;

public sealed record EnsureTenantCommand(Guid UserId, string? Name) : ICommand;
