using SquareEarth.Application.Abstractions;
using SquareEarth.Application.DTOs;

namespace SquareEarth.Application.Services
{
    public interface ICoordinatesServices
    {
        public Task<Result> AddPoint(Guid listId, DTOPoint dto);
        public Task<Result> AddList(Guid listId, DTOListOfPoints dto);
        public Task<Result> Addlists(Guid listId, List<DTOListOfPoints> dtos);
        public Task<Result> DeletePoint(Guid listId);
        public Task<Result<DTOListOfPoints>> GetList(Guid listId);
        public Task<Result<List<DTOListOfPoints>>> GetLists();
    }
    public class CoordinateServices(IPointsRepository _pointsRepository, 
                                    IListOfPointsRepository _listOfPointsRepository) : ICoordinatesServices
    {
        public async Task<Result> AddPoint(Guid listId, DTOPoint dto)
        {
            try
            {

            }
            catch (Exception ex)
            {

            }
            return new ();
        }
        public async Task<Result> AddList(Guid listId, DTOListOfPoints dto)
        {
            try
            {

            }
            catch (Exception ex)
            {

            }
            return new();

        }
        public async Task<Result> Addlists(Guid listId, List<DTOListOfPoints> dtos)
        {
            try
            {

            }
            catch (Exception ex)
            {

            }
            return new();

        }
        public async Task<Result> DeletePoint(Guid listId)
        {
            try
            {

            }
            catch (Exception ex)
            {

            }
            return new();

        }
        public async Task<Result<DTOListOfPoints>> GetList(Guid listId)
        {
            try
            {

            }
            catch (Exception ex)
            {

            }
            return new();

        }
        public async Task<Result<List<DTOListOfPoints>>> GetLists()
        {
            try
            {

            }
            catch (Exception ex)
            {

            }
            return new();

        }
    }
}
