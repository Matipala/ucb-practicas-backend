using Microsoft.AspNetCore.Mvc;
using UCB.Practicas.Shared.Results;

namespace UCB.Practicas.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(
            title: "No se pudo completar la operación",
            detail: result.Error,
            statusCode: MapStatus(result.ErrorType));
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return NoContent();
        }

        return Problem(
            title: "No se pudo completar la operación",
            detail: result.Error,
            statusCode: MapStatus(result.ErrorType));
    }

    private static int MapStatus(ResultErrorType errorType) => errorType switch
    {
        ResultErrorType.NotFound => StatusCodes.Status404NotFound,
        ResultErrorType.Conflict => StatusCodes.Status409Conflict,
        ResultErrorType.Forbidden => StatusCodes.Status403Forbidden,
        _ => StatusCodes.Status400BadRequest,
    };
}
