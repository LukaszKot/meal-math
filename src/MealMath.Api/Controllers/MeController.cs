using MealMath.Infrastructure.Persistence;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MealMath.Api.Controllers;

[Route("api/v1/me")]
public class MeController(MealMathDbContext db) : ApiControllerBase
{
    [HttpGet]
    public MeResponse Get() => new(UserId, UserName, UserEmail);

    [HttpDelete]
    public async Task<NoContentResult> Delete(CancellationToken cancellationToken)
    {
        await db.Tenants.ExecuteDeleteAsync(cancellationToken);

        return NoContent();
    }
}

public record MeResponse(string? Id, string? Name, string? Email);
