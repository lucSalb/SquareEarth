using Microsoft.EntityFrameworkCore;
using SquareEarth.Application.Abstractions;
using SquareEarth.Application.Models;

namespace SquareEarth.Infrastructure.Implementations
{
    public class PointsRepository(DatabaseContext _context) : IPointsRepository
    {
        public async Task<PointModel?> GetByCoodinatesAsync(double x, double y, Guid listId, CancellationToken ct = default) => await _context
            .PointsTable
            .SingleOrDefaultAsync(p => p.X == x && p.Y == y && p.ListId == listId, ct);
        public async Task<List<PointModel>> GetByListIdAsync(Guid listId, CancellationToken ct = default) => await _context
            .PointsTable
            .Where(p => p.ListId == listId)
            .ToListAsync(ct);
        public async Task AddAsync(PointModel model, CancellationToken ct = default)
        {
            await _context.PointsTable.AddAsync(model);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<bool> DeleteAsync(double x, double y, Guid listId, CancellationToken ct = default)
        {
            var point = await GetByCoodinatesAsync(x, y, listId, ct);
            if (point == null)
                return false;

            _context.PointsTable.Remove(point);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}
