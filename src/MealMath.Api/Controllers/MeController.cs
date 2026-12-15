using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;

namespace MealMath.Api.Controllers;

[ApiController]
[Route("api/v1/me")]
public class MeController : ControllerBase
{
    [HttpGet]
    public MeResponse Get() => new(
        User.FindFirstValue("oid"),
        User.FindFirstValue("name"),
        User.FindFirstValue("email"));
}

public record MeResponse(string? Id, string? Name, string? Email);
