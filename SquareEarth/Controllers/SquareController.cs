using Microsoft.AspNetCore.Mvc;

namespace SquareEarth.Controllers
{
    [ApiController]
    [Route("api/squares/")]
    public class SquareController : ControllerBase
    {
        [HttpGet("get-from-list/{listId:guid}")]
        public async Task<IActionResult> GetFromList(Guid listId)
        {
            return Ok();
        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            return Ok();
        }
    }
}
