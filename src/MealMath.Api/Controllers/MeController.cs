using MealMath.Application.Commands;
using MealMath.Application.Queries;

using Mediator;

using Microsoft.AspNetCore.Mvc;

namespace MealMath.Api.Controllers;

[Route("api/v1/me")]
public class MeController(ISender sender) : ApiControllerBase
{
    [HttpGet]
    public async Task<MeResponse> Get(CancellationToken cancellationToken)
    {
        var me = await sender.Send(new GetMeQuery(UserId), cancellationToken);

        return new(me.Id.ToString(), me.Name, UserEmail);
    }

    [HttpDelete]
    public async Task<NoContentResult> Delete(CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteMyTenantCommand(), cancellationToken);

        return NoContent();
    }
}

public record MeResponse(string Id, string Name, string? Email);
