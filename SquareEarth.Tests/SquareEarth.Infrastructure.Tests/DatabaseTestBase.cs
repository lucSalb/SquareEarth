using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SquareEarth.Application.Models;
using SquareEarth.Infrastructure;

namespace SquareEarth.Tests.SquareEarth.Infrastructure.Tests
{
    /// <summary>
    /// Gives each test its own empty SQLite database in memory, created with the real migrations
    /// </summary>
    public abstract class DatabaseTestBase : IDisposable
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        protected DatabaseTestBase()
        {
            // The database exists only while this connection is open
            _connection.Open();
            using var context = NewContext();
            context.Database.Migrate();
        }

        /// <summary>
        /// A new context reads from the database, and not from the objects another context has in memory
        /// </summary>
        protected DatabaseContext NewContext() => new(new DbContextOptionsBuilder<DatabaseContext>().UseSqlite(_connection).Options);

        /// <summary>
        /// Saves a list directly in the database and returns its ID
        /// </summary>
        protected async Task<Guid> SaveList(params (double X, double Y)[] points)
        {
            var model = NewList(points);
            using var context = NewContext();
            context.PointsListTable.Add(model);
            await context.SaveChangesAsync();
            return model.Id;
        }

        protected static PointsListModel NewList(params (double X, double Y)[] points)
        {
            var id = Guid.NewGuid();
            return new PointsListModel()
            {
                Id = id,
                ListPoints = points.Select(p => new PointModel() { X = p.X, Y = p.Y, ListId = id }).ToList()
            };
        }

        public void Dispose()
        {
            _connection.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
