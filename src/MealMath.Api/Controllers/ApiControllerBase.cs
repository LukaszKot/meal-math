using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;

namespace MealMath.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid UserId => Guid.Parse(User.FindFirstValue("oid")!);

    protected string? UserEmail => User.FindFirstValue("email");
}
