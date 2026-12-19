using System.Security.Claims;

using MealMath.Application.Commands;

using Mediator;

using Microsoft.AspNetCore.Mvc.Filters;

namespace MealMath.Api.Controllers;

public sealed class TenantResolutionFilter(ISender sender) : IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var user = context.HttpContext.User;
        if (Guid.TryParse(user.FindFirstValue("oid"), out var userId))
        {
            await sender.Send(new EnsureTenantCommand(userId, user.FindFirstValue("name")), context.HttpContext.RequestAborted);
        }

        await next();
    }
}
