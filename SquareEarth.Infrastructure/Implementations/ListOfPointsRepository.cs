using Microsoft.EntityFrameworkCore;
using SquareEarth.Application.Abstractions;
using SquareEarth.Application.Models;

namespace SquareEarth.Infrastructure.Implementations
{
    public class ListOfPointsRepository(DatabaseContext _context) : IListOfPointsRepository
    {
        public async Task AddListAsync(PointsListModel model, CancellationToken ct = default)
        {
            await _context.PointsListTable.AddAsync(model);
            await _context.SaveChangesAsync(ct);
        }
        public async Task AddListsAsync(List<PointsListModel> models, CancellationToken ct = default)
        {
            await _context.PointsListTable.AddRangeAsync(models);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<bool> ExistsAsync(Guid listId, CancellationToken ct = default) => await _context
            .PointsListTable
            .AnyAsync(l => l.Id == listId, ct);
        public async Task<PointsListModel?> GetListOfPointsAsync(Guid listId, CancellationToken ct = default) => await _context
            .PointsListTable
            .Include(l => l.ListPoints)
            .SingleOrDefaultAsync(l => l.Id == listId, ct);
        public async Task<List<PointsListModel>> GetAllListsOfPointsAsync(CancellationToken ct = default) => await _context
            .PointsListTable
            .Include(l => l.ListPoints)
            .ToListAsync(ct);
    }
}
