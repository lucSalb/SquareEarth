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
        public Task<Result> AddPoint(Guid listId, DTOPoint dto, CancellationToken ct = default);
        /// <summary>
        /// Adds a list of points to the system
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public Task<Result<Guid>> AddList(List<DTOPoint> dto, CancellationToken ct = default);
        /// <summary>
        /// Adds a group of list to database
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        public Task<Result<List<Guid>>> AddLists(List<List<DTOPoint>> dtos, CancellationToken ct = default);
        /// <summary>
        /// Deletes from database a specific point which bellongs to the list identified by listId
        /// </summary>
        /// <param name="listId"></param>
        /// <param name="point"></param>
        /// <returns></returns>
        public Task<Result> DeletePoint(Guid listId, DTOPoint point, CancellationToken ct = default);
        /// <summary>
        /// Returns the list with id listId
        /// </summary>
        /// <param name="listId"></param>
        /// <returns></returns>
        public Task<Result<DTOListOfPoints>> GetList(Guid listId, CancellationToken ct = default);
        /// <summary>
        /// Returns all lists of points stored on database
        /// </summary>
        /// <returns></returns>
        public Task<Result<List<DTOListOfPoints>>> GetLists(CancellationToken ct = default);
    }
    public class CoordinateServices(IPointsRepository _pointsRepository,
                                    IListOfPointsRepository _listOfPointsRepository,
                                    ILogger<CoordinateServices> _logger) : ICoordinatesServices
    {


        public async Task<Result> AddPoint(Guid listId, DTOPoint dto, CancellationToken ct = default)
        {
            try
            {
                var foundList = await _listOfPointsRepository.GetListOfPointsAsync(listId, ct);
                if (foundList is null)
                    return Result.Failure("List not found.", StatusType.NotFound);

                if (foundList.ListPoints.Count >= 1000)
                    return Result.Failure("The specified list has reached the limit of 1000 points.", StatusType.Invalid);

                var found = await _pointsRepository.GetByCoodinatesAsync(dto.X, dto.Y, listId, ct);
                if (found is not null)
                    return Result.Failure("The specified point is already added to this list.", StatusType.Conflict);

                var model = PointMappers.ToPointModel(dto, listId);
                await _pointsRepository.AddAsync(model, ct);

                return Result.Success(StatusType.Created);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add a point to list {ListId}.", listId);
                return Result.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
        public async Task<Result<Guid>> AddList(List<DTOPoint> dto, CancellationToken ct = default)
        {
            try
            {
                if (dto == null || dto.Count <= 0)
                    return Result<Guid>.Failure("It is not possible to add an empty list to the system.", StatusType.Invalid);

                if (dto.Count > 1000)
                    return Result<Guid>.Failure("A list cannot have more than 1000 points.", StatusType.Invalid);

                var model = ListOfPointsMappers.ToPointsListModel(dto);
                await _listOfPointsRepository.AddListAsync(model, ct);

                return Result<Guid>.Success(model.Id, StatusType.Created);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add a list of points.");
                return Result<Guid>.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
        public async Task<Result<List<Guid>>> AddLists(List<List<DTOPoint>> dtos, CancellationToken ct = default)
        {
            try
            {
                if (dtos == null || dtos.Count <= 0 || dtos.Any(l => l == null || l.Count <= 0))
                    return Result<List<Guid>>.Failure("It is not possible to add an empty list to the system.", StatusType.Invalid);

                if (dtos.Count > 5)
                    return Result<List<Guid>>.Failure("Only 5 lists can be added at once.", StatusType.Invalid);

                if (dtos.Any(d => d.Count > 1000))
                    return Result<List<Guid>>.Failure("A list cannot have more than 1000 points.", StatusType.Invalid);

                var models = dtos.Select(l => ListOfPointsMappers.ToPointsListModel(l)).ToList();
                await _listOfPointsRepository.AddListsAsync(models, ct);

                return Result<List<Guid>>.Success(models.Select(m => m.Id).ToList(), StatusType.Created);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add lists of points.");
                return Result<List<Guid>>.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
        public async Task<Result> DeletePoint(Guid listId, DTOPoint point, CancellationToken ct = default)
        {
            try
            {
                var deleted = await _pointsRepository.DeleteAsync(point.X, point.Y, listId, ct);
                if (!deleted)
                    return Result.Failure("Point not found in the specified list.", StatusType.NotFound);

                return Result.Success();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete a point from list {listId}.");
                return Result.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
        public async Task<Result<DTOListOfPoints>> GetList(Guid listId, CancellationToken ct = default)
        {
            try
            {
                var model = await _listOfPointsRepository.GetListOfPointsAsync(listId, ct);
                if (model == null)
                    return Result<DTOListOfPoints>.Failure("List not found.", StatusType.NotFound);

                var dto = ListOfPointsMappers.ToDTOListOfPoints(model);
                return Result<DTOListOfPoints>.Success(dto);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to retrieve list {listId}.");
                return Result<DTOListOfPoints>.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
        public async Task<Result<List<DTOListOfPoints>>> GetLists(CancellationToken ct = default)
        {
            try
            {
                var models = await _listOfPointsRepository.GetAllListsOfPointsAsync(ct);
                var dtos = models.Select(m => ListOfPointsMappers.ToDTOListOfPoints(m)).ToList();
                return Result<List<DTOListOfPoints>>.Success(dtos);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve the lists of points.");
                return Result<List<DTOListOfPoints>>.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
    }
}
