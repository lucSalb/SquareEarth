using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.Services;

namespace SquareEarth.Controllers
{
    [ApiController]
    [Route("api/squares/")]
    public class SquareController(ISquareServices _squareServices) : ResultControllerBase
    {
        [HttpGet("get-from-list/{listId:guid}")]
        public async Task<IActionResult> GetFromList(Guid listId, CancellationToken ct = default)
        {
            var result = await _squareServices.FindListSquares(listId, ct); 
            return ToResponse(result);
        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll(CancellationToken ct = default)
        {
            var result = await _squareServices.FindListSquares(ct);
            return ToResponse(result);
        }
    }
}
