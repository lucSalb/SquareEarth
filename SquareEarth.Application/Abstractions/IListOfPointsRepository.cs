using SquareEarth.Application.Models;

namespace SquareEarth.Application.Abstractions
{
    public interface IListOfPointsRepository
    {
        public Task AddListAsync(PointsListModel model, CancellationToken ct = default);
        public Task AddListsAsync(List<PointsListModel> models, CancellationToken ct = default);
        public Task<bool> ExistsAsync(Guid listId, CancellationToken ct = default);
        public Task<PointsListModel?> GetListOfPointsAsync(Guid listId, CancellationToken ct = default);
        public Task<List<PointsListModel>> GetAllListsOfPointsAsync(CancellationToken ct = default);
    }
}
