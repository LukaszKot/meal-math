using Microsoft.AspNetCore.Mvc;

namespace MealMath.Api.Controllers;

[Route("api/v1/me")]
public class MeController : ApiControllerBase
{
    [HttpGet]
    public MeResponse Get() => new(UserId, UserName, UserEmail);
}

public record MeResponse(string? Id, string? Name, string? Email);
