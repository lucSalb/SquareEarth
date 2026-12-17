using SquareEarth.Application.Models;

namespace SquareEarth.Application.Abstractions
{
    public interface IListOfPointsRepository
    {
        /// <summary>
        /// Adds a list of points to database
        /// </summary>
        /// <param name="model"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task AddListAsync(PointsListModel model, CancellationToken ct = default);
        /// <summary>
        /// Adds lists of points to database
        /// </summary>
        /// <param name="models"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task AddListsAsync(List<PointsListModel> models, CancellationToken ct = default);
        /// <summary>
        /// Checks if a list of points is registered in the system
        /// </summary>
        /// <param name="listId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task<bool> ExistsAsync(Guid listId, CancellationToken ct = default);
        /// <summary>
        /// Returns a list of points based on its ID
        /// </summary>
        /// <param name="listId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task<PointsListModel?> GetListOfPointsAsync(Guid listId, CancellationToken ct = default);
        /// <summary>
        /// Returns all list of points stored in the system
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public Task<List<PointsListModel>> GetAllListsOfPointsAsync(CancellationToken ct = default);
    }
}
