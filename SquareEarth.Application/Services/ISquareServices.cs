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
        public Task<Result<DTOSquareList>> FindListSquares(Guid listId);
        /// <summary>
        /// Returns the list of found squares in all the square lists
        /// </summary>
        /// <returns></returns>
        public Task<Result<List<DTOSquareList>>> FindListSquares();

    }
    public class SquareServices(IListOfPointsRepository _listOfPointsRepository,
                                ILogger<SquareServices> _logger) : ISquareServices
    {
        public async Task<Result<DTOSquareList>> FindListSquares(Guid listId)
        {
            try
            {
                var model = await _listOfPointsRepository.GetListOfPointsAsync(listId);
                if (model is null)
                    return Result<DTOSquareList>.Failure("No list was found.");

                var dto = ListOfPointsMappers.ToDTOListOfPoints(model);

                var result = SquareHunter.HuntOnList(dto);
                return Result<DTOSquareList>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve the lists of squares.");
                return Result<DTOSquareList>.Failure(ConstantStrings.GenericError);
            }
        }
        public async Task<Result<List<DTOSquareList>>> FindListSquares()
        {
            try
            {
                var models = await _listOfPointsRepository.GetAllListsOfPointsAsync();
                if (models is null)
                    return Result<List<DTOSquareList>>.Failure("No lists were found.");

                List<DTOListOfPoints> dtos = models.Select(m => ListOfPointsMappers.ToDTOListOfPoints(m)).ToList();

                List<DTOSquareList> resultSquares = new();
                foreach (var dto in dtos)
                {
                    var result = SquareHunter.HuntOnList(dto);
                    if (result.Square != null && result.Square.Count > 0)
                        resultSquares.Add(result);
                }

                return Result<List<DTOSquareList>>.Success(resultSquares);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve the lists of squares.");
                return Result<List<DTOSquareList>>.Failure(ConstantStrings.GenericError);
            }
        }
    }
}
