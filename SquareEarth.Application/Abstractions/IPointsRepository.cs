using SquareEarth.Application.Models;

namespace SquareEarth.Application.Abstractions
{
    public interface IPointsRepository
    {
        /// <summary>
        /// Returns a specific point in the list specified by its ID
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="listId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task<PointModel?> GetByCoodinatesAsync(double x, double y, Guid listId, CancellationToken ct = default);
        /// <summary>
        /// Returns a list of points stored in the list specified by listId
        /// </summary>
        /// <param name="listId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task<List<PointModel>> GetByListIdAsync(Guid listId, CancellationToken ct = default);
        /// <summary>
        /// Adds a point to database 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task AddAsync(PointModel model, CancellationToken ct = default);
        /// <summary>
        /// Deletes from database a point specified by its coordinates
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="listId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task<bool> DeleteAsync(double x, double y, Guid listId, CancellationToken ct = default);
    }
}
