using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Services;
using SquareEarth.Contracts;
using SquareEarth.Mappers;

namespace SquareEarth.Controllers
{
    [ApiController]
    [Route("api/coordinates")]
    public class CoordinatesController(ICoordinatesServices _coodinatesService) : ResultControllerBase
    {
        [HttpPost("{listId:guid}/add-point")]
        public async Task<IActionResult> AddPoint(Guid listId, [FromBody] AddPointToListContract contract, CancellationToken ct = default)
        {
            var dto = CoordinatesMappers.ToDTOPoint(contract.Point!);
            var result = await _coodinatesService.AddPoint(listId, dto, ct);
            return ToResponse(result);
        }
        [HttpPost("add-list")]
        public async Task<IActionResult> AddList([FromBody] AddListOfPointsContract contract, CancellationToken ct = default)
        { 
            if (contract.Points!.Any(p => p is null))
                return ToResponse(Result.Failure("Points must not be null.", StatusType.Invalid));

            var dto = CoordinatesMappers.ToDTOPointsList(contract.Points!);
            var result = await _coodinatesService.AddList(dto, ct);
            return ToResponse(result);
        }
        [HttpPost("{listId:guid}/remove-point")]
        public async Task<IActionResult> DeletePoint(Guid listId, [FromBody] DeletePointFromListContract contract, CancellationToken ct = default)
        { 
            var dto = CoordinatesMappers.ToDTOPoint(contract.Point!);
            var result = await _coodinatesService.DeletePoint(listId, dto, ct);
            return ToResponse(result);
        }
        [HttpGet("get-list/{listId:guid}")]
        public async Task<IActionResult> GetList(Guid listId, CancellationToken ct = default)
        { 
            var result = await _coodinatesService.GetList(listId, ct);
            return ToResponse(result);
        }
        [HttpPost("add-lists")]
        public async Task<IActionResult> AddLists([FromBody] AddListsOfPointsContract contract, CancellationToken ct = default)
        { 
            if (contract.ListsOfPoints!.Any(l => l is null || l.ListOfPoints!.Any(p => p is null)))
                return ToResponse(Result.Failure("Lists and points must not be null.", StatusType.Invalid));

            var dto = CoordinatesMappers.ToDTOPointsLists(contract.ListsOfPoints!);
            var result = await _coodinatesService.AddLists(dto, ct);
            return ToResponse(result);
        }
        [HttpGet("get-lists")]
        public async Task<IActionResult> GetLists(CancellationToken ct = default)
        {
            var result = await _coodinatesService.GetLists(ct);
            return ToResponse(result);
        } 
    }
}