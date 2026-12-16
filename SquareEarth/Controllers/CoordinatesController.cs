
using Microsoft.AspNetCore.Mvc;
using SquareEarth.Contracts;

namespace SquareEarth.Controllers
{
    [ApiController]
    [Route("api/coordinates")]
    public class CoordinatesController : ControllerBase
    {
        [HttpPost("{listId:guid}/points")]
        public async Task<IActionResult> AddPoint(Guid listId, [FromBody] AddPointToListContract contract)
        {
            return Ok();
        }

        [HttpPost("lists")]
        public async Task<IActionResult> AddList([FromBody] AddListOfPointsContract contract)
        {
            return Ok();
        }

        [HttpPost("lists/bulk")]
        public async Task<IActionResult> AddLists([FromBody] AddListsOfPointsContract contract)
        {
            return Ok();
        }

        [HttpDelete("{listId:guid}/points")]
        public async Task<IActionResult> DeletePoint(Guid listId, [FromBody] DeletePointFromListContract contract)
        {
            return Ok();
        }

        [HttpGet("lists/{listId:guid}")]
        public async Task<IActionResult> GetList(Guid listId)
        {
            return Ok();
        }

        [HttpGet("lists")]
        public async Task<IActionResult> GetLists()
        {
            return Ok();
        }
    }
}
