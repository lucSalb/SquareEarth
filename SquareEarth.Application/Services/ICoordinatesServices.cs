using Microsoft.Extensions.Logging;
using Serilog;
using SquareEarth.Application.Abstractions;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Mappers;

namespace SquareEarth.Application.Services
{
    public interface ICoordinatesServices
    {
        /// <summary>
        /// Adds a point to a the list specified by listId
        /// </summary>
        /// <param name="listId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public Task<Result> AddPoint(Guid listId, DTOPoint dto);
        /// <summary>
        /// Adds a list of points to the system
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public Task<Result<Guid>> AddList(List<DTOPoint> dto);
        /// <summary>
        /// Adds a group of list to database
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        public Task<Result<List<Guid>>> AddLists(List<List<DTOPoint>> dtos);
        /// <summary>
        /// Deletes from database a specific point which bellongs to the list identified by listId
        /// </summary>
        /// <param name="listId"></param>
        /// <param name="point"></param>
        /// <returns></returns>
        public Task<Result> DeletePoint(Guid listId, DTOPoint point);
        /// <summary>
        /// Returns the list with id listId
        /// </summary>
        /// <param name="listId"></param>
        /// <returns></returns>
        public Task<Result<DTOListOfPoints>> GetList(Guid listId);
        /// <summary>
        /// Returns all lists of points stored on database
        /// </summary>
        /// <returns></returns>
        public Task<Result<List<DTOListOfPoints>>> GetLists();
    }
    public class CoordinateServices(IPointsRepository _pointsRepository,
                                    IListOfPointsRepository _listOfPointsRepository,
                                    ILogger<CoordinateServices> _logger) : ICoordinatesServices
    {


        public async Task<Result> AddPoint(Guid listId, DTOPoint dto)
        {
            try
            {
                if (!await _listOfPointsRepository.ExistsAsync(listId))
                    return Result.Failure("List not found.");

                var found = await _pointsRepository.GetByCoodinatesAsync(dto.X, dto.Y, listId);
                if (found is not null)
                    return Result.Failure("The specified point is already added to this list.");

                var model = PointMappers.ToPointModel(dto, listId);
                await _pointsRepository.AddAsync(model);

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add a point to list {ListId}.", listId);
                return Result.Failure(ConstantStrings.GenericError);
            }
        }
        public async Task<Result<Guid>> AddList(List<DTOPoint> dto)
        {
            try
            {
                if (dto == null || dto.Count <= 0)
                    return Result<Guid>.Failure("It is not possible to add an empty list to the system.");

                var model = ListOfPointsMappers.ToPointsListModel(dto);
                await _listOfPointsRepository.AddListAsync(model);

                return Result<Guid>.Success(model.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add a list of points.");
                return Result<Guid>.Failure(ConstantStrings.GenericError);
            }
        }
        public async Task<Result<List<Guid>>> AddLists(List<List<DTOPoint>> dtos)
        {
            try
            {
                if (dtos == null || dtos.Count <= 0 || dtos.Any(l => l == null || l.Count <= 0))
                    return Result<List<Guid>>.Failure("It is not possible to add an empty list to the system.");

                var models = dtos.Select(l => ListOfPointsMappers.ToPointsListModel(l)).ToList();
                await _listOfPointsRepository.AddListsAsync(models);

                return Result<List<Guid>>.Success(models.Select(m => m.Id).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add lists of points.");
                return Result<List<Guid>>.Failure(ConstantStrings.GenericError);
            }
        }
        public async Task<Result> DeletePoint(Guid listId, DTOPoint point)
        {
            try
            {
                var deleted = await _pointsRepository.DeleteAsync(point.X, point.Y, listId);
                if (!deleted)
                    return Result.Failure("Point not found in the specified list.");

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete a point from list {listId}.");
                return Result.Failure(ConstantStrings.GenericError);
            }
        }
        public async Task<Result<DTOListOfPoints>> GetList(Guid listId)
        {
            try
            {
                var model = await _listOfPointsRepository.GetListOfPointsAsync(listId);
                if (model == null)
                    return Result<DTOListOfPoints>.Failure("List not found.");

                var dto = ListOfPointsMappers.ToDTOListOfPoints(model);
                return Result<DTOListOfPoints>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to retrieve list {listId}.");
                return Result<DTOListOfPoints>.Failure(ConstantStrings.GenericError);
            }
        }
        public async Task<Result<List<DTOListOfPoints>>> GetLists()
        {
            try
            {
                var models = await _listOfPointsRepository.GetAllListsOfPointsAsync();
                var dtos = models.Select(m => ListOfPointsMappers.ToDTOListOfPoints(m)).ToList();
                return Result<List<DTOListOfPoints>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve the lists of points.");
                return Result<List<DTOListOfPoints>>.Failure(ConstantStrings.GenericError);
            }
        }
    }
}
