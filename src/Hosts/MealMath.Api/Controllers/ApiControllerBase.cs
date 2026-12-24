using System.Security.Claims;

using MealMath.SharedKernel.Results;

using Microsoft.AspNetCore.Mvc;

namespace MealMath.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid UserId => Guid.Parse(User.FindFirstValue("oid")!);

    protected string? UserEmail => User.FindFirstValue("email");

    protected ActionResult ToActionResult<T>(Result<T> result)
        where T : ActionResult =>
        result.IsSuccess ? result.Value : Problem(result.Error!);

    private ObjectResult Problem(Error error) =>
        Problem(detail: error.Description, statusCode: error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        });
}
