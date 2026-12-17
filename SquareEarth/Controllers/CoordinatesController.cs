using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Services;
using SquareEarth.Contracts;
using SquareEarth.Mappers;

namespace SquareEarth.Controllers
{
    [ApiController]
    [Route("api/coordinates")]
    public class CoordinatesController(ICoordinatesServices _coodinatesService) : ControllerBase
    {
        [HttpPost("{listId:guid}/add-point")]
        public async Task<IActionResult> AddPoint(Guid listId, [FromBody] AddPointToListContract contract)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelStateErrors();
                return Ok(Result.Failure(error));
            }
            var dto = CoordinatesMappers.ToDTOPoint(contract.Point!);
            var result = await _coodinatesService.AddPoint(listId, dto);
            return Ok(result);
        }
        [HttpPost("add-list")]
        public async Task<IActionResult> AddList([FromBody] AddListOfPointsContract contract)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelStateErrors();
                return Ok(Result.Failure(error));
            }
            if (contract.Points!.Any(p => p is null))
                return Ok(Result.Failure("Points must not be null."));

            var dto = CoordinatesMappers.ToDTOPointsList(contract.Points!);
            var result = await _coodinatesService.AddList(dto);
            return Ok(result);
        }
        [HttpPost("{listId:guid}/remove-point")]
        public async Task<IActionResult> DeletePoint(Guid listId, [FromBody] DeletePointFromListContract contract)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelStateErrors();
                return Ok(Result.Failure(error));
            }
            var dto = CoordinatesMappers.ToDTOPoint(contract.Point!);
            var result = await _coodinatesService.DeletePoint(listId, dto);
            return Ok(result);
        }
        [HttpGet("get-list/{listId:guid}")]
        public async Task<IActionResult> GetList(Guid listId)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelStateErrors();
                return Ok(Result.Failure(error));
            } 
            var result = await _coodinatesService.GetList(listId);
            return Ok(result);
        }
        [HttpPost("add-lists")]
        public async Task<IActionResult> AddLists([FromBody] AddListsOfPointsContract contract)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelStateErrors();
                return Ok(Result.Failure(error));
            }
            if (contract.ListsOfPoints!.Any(l => l is null || l.ListOfPoints!.Any(p => p is null)))
                return Ok(Result.Failure("Lists and points must not be null."));

            var dto = CoordinatesMappers.ToDTOPointsLists(contract.ListsOfPoints!);
            var result = await _coodinatesService.AddLists(dto);
            return Ok(result);
        }
        [HttpGet("get-lists")]
        public async Task<IActionResult> GetLists()
        {
            var result = await _coodinatesService.GetLists();
            return Ok(result);
        }

        private string ModelStateErrors() => string.Join("\r\n", ModelState.Values
                                                   .SelectMany(v => v.Errors)
                                                   .Select(e => e.ErrorMessage));
    }
}