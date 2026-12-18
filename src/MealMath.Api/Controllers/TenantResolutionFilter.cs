using System.Security.Claims;

using MealMath.Infrastructure.Tenancy;

using Microsoft.AspNetCore.Mvc.Filters;

namespace MealMath.Api.Controllers;

public sealed class TenantResolutionFilter(TenantProvisioner provisioner) : IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var user = context.HttpContext.User;
        if (Guid.TryParse(user.FindFirstValue("oid"), out var userId))
        {
            await provisioner.EnsureAsync(userId, user.FindFirstValue("name"), context.HttpContext.RequestAborted);
        }

        await next();
    }
}
