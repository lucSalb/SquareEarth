using Microsoft.Extensions.Logging;
using SquareEarth.Application.Abstractions;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Mappers;
using SquareEarth.Application.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SquareEarth.Application.Services
{
    public interface ISquareServices
    {
        /// <summary>
        /// Return a list of found squares in the specified list of points
        /// </summary>
        /// <param name="listId"></param>
        /// <returns></returns>
        public Task<Result<DTOSquareList>> FindListSquares(Guid listId, CancellationToken ct = default);
        /// <summary>
        /// Returns the list of found squares in all the square lists
        /// </summary>
        /// <returns></returns>
        public Task<Result<List<DTOSquareList>>> FindListSquares(CancellationToken ct = default);

    }
    public class SquareServices(IListOfPointsRepository _listOfPointsRepository,
                                ILogger<SquareServices> _logger) : ISquareServices
    {
        public async Task<Result<DTOSquareList>> FindListSquares(Guid listId, CancellationToken ct = default)
        {
            try
            {
                var model = await _listOfPointsRepository.GetListOfPointsAsync(listId, ct);
                if (model is null)
                    return Result<DTOSquareList>.Failure("No list was found.", StatusType.NotFound);

                var dto = ListOfPointsMappers.ToDTOListOfPoints(model);

                var result = SquareHunter.HuntOnList(dto, ct);
                return Result<DTOSquareList>.Success(result);
            }
            catch(OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve the lists of squares.");
                return Result<DTOSquareList>.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
        public async Task<Result<List<DTOSquareList>>> FindListSquares(CancellationToken ct = default)
        {
            try
            {
                var models = await _listOfPointsRepository.GetAllListsOfPointsAsync(ct);
                if (models is null)
                    return Result<List<DTOSquareList>>.Failure("No lists were found.", StatusType.NotFound);

                List<DTOListOfPoints> dtos = models.Select(m => ListOfPointsMappers.ToDTOListOfPoints(m)).ToList();

                List<DTOSquareList> resultSquares = new();
                foreach (var dto in dtos)
                {
                    var result = SquareHunter.HuntOnList(dto, ct);
                    if (result.Square != null && result.Square.Count > 0)
                        resultSquares.Add(result);
                }

                return Result<List<DTOSquareList>>.Success(resultSquares);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve the lists of squares.");
                return Result<List<DTOSquareList>>.Failure(ConstantStrings.GenericError, StatusType.Error);
            }
        }
    }
}
