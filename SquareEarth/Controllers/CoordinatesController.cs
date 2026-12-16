using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.Services;
using SquareEarth.Contracts;

namespace SquareEarth.Controllers
{
    [ApiController]
    [Route("api/coordinates")]
    public class CoordinatesController(ICoordinatesServices _coodinatesService) : ControllerBase
    {
        [HttpPost("{listId:guid}/add-point")]
        public async Task<IActionResult> AddPoint(Guid listId, [FromBody] AddPointToListContract contract)
        {
            return Ok();
        }

        [HttpPost("add-list")]
        public async Task<IActionResult> AddList([FromBody] AddListOfPointsContract contract)
        {
            return Ok();
        }

        [HttpPost("add-lists")]
        public async Task<IActionResult> AddLists([FromBody] AddListsOfPointsContract contract)
        {
            return Ok();
        }

        [HttpPost("{listId:guid}/remove-point")]
        public async Task<IActionResult> DeletePoint(Guid listId, [FromBody] DeletePointFromListContract contract)
        {
            return Ok();
        }

        [HttpGet("get-list/{listId:guid}")]
        public async Task<IActionResult> GetList(Guid listId)
        {
            return Ok();
        }

        [HttpGet("get-lists")]
        public async Task<IActionResult> GetLists()
        {
            return Ok();
        }
    }
}