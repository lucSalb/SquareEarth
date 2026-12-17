using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.Services;

namespace SquareEarth.Controllers
{
    [ApiController]
    [Route("api/squares/")]
    public class SquareController(ISquareServices _squareServices) : ControllerBase
    {
        [HttpGet("get-from-list/{listId:guid}")]
        public async Task<IActionResult> GetFromList(Guid listId)
        {
            var result = await _squareServices.FindListSquares(listId); 
            return Ok(result);
        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _squareServices.FindListSquares();
            return Ok(result);
        }
    }
}
