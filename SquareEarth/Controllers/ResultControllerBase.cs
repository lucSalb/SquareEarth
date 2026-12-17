using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;

namespace SquareEarth.Controllers
{
    public abstract class ResultControllerBase : ControllerBase
    {
        /// <summary>
        /// Converts the status of a Result to the HTTP response
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        protected IActionResult ToResponse(Result result) => result.StatusCode switch
        {
            StatusType.Success => Ok(result),
            StatusType.Created => StatusCode(StatusCodes.Status201Created, result),
            StatusType.Invalid => BadRequest(result),
            StatusType.NotFound => NotFound(result),
            StatusType.Conflict => Conflict(result),
            _ => StatusCode(StatusCodes.Status500InternalServerError, result)
        };
    }
}