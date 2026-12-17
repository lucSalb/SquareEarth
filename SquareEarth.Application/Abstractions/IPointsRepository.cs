using SquareEarth.Application.Models;

namespace SquareEarth.Application.Abstractions
{
    public interface IPointsRepository
    {
        public Task<PointModel?> GetByCoodinatesAsync(int x, int y, Guid listId, CancellationToken ct = default);
        public Task<List<PointModel>> GetByListIdAsync(Guid listId, CancellationToken ct = default);
        public Task AddAsync(PointModel model, CancellationToken ct = default);
        public Task<bool> DeleteAsync(int x, int y, Guid listId, CancellationToken ct = default);
    }
}
