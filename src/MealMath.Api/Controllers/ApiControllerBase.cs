using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;

namespace MealMath.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected string? UserId => User.FindFirstValue("oid");

    protected string? UserName => User.FindFirstValue("name");

    protected string? UserEmail => User.FindFirstValue("email");
}
