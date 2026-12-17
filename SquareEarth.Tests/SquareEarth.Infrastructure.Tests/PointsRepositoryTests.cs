using Microsoft.EntityFrameworkCore;
using SquareEarth.Application.Models;
using SquareEarth.Infrastructure.Implementations;

namespace SquareEarth.Tests.SquareEarth.Infrastructure.Tests
{
    public class PointsRepositoryTests : DatabaseTestBase
    {
        //Success cases
        [Fact]
        public async Task AddAsync_ValidPoint_SavesPointInTheList()
        {
            //Arrange
            var listId = await SaveList((1, 2));
            //Act
            using (var context = NewContext())
                await new PointsRepository(context).AddAsync(new PointModel() { X = -3, Y = 4, ListId = listId });
            //Assert
            Assert.Equal(new[] { (-3d, 4d), (1d, 2d) }, await ReadPoints(listId));
        }
        [Fact]
        public async Task AddAsync_SamePointInAnotherList_SavesPoint()
        {
            //Arrange
            await SaveList((1, 2));
            var listId = await SaveList((5, 5));
            //Act
            using (var context = NewContext())
                await new PointsRepository(context).AddAsync(new PointModel() { X = 1, Y = 2, ListId = listId });
            //Assert
            Assert.Equal(new[] { (1d, 2d), (5d, 5d) }, await ReadPoints(listId));
        }
        [Fact]
        public async Task GetByCoodinatesAsync_SavedPoint_ReturnsPoint()
        {
            //Arrange
            var listId = await SaveList((1, 2), (2, 1));
            using var context = NewContext();
            //Act
            var result = await new PointsRepository(context).GetByCoodinatesAsync(1, 2, listId);
            //Assert
            Assert.NotNull(result);
            Assert.Equal((1d, 2d, listId), (result.X, result.Y, result.ListId));
        }
        [Fact]
        public async Task GetByListIdAsync_SavedList_ReturnsOnlyItsPoints()
        {
            //Arrange
            var listId = await SaveList((1, 2), (3, 4));
            await SaveList((9, 9));
            using var context = NewContext();
            //Act
            var result = await new PointsRepository(context).GetByListIdAsync(listId);
            //Assert
            Assert.Equal(new[] { (1d, 2d), (3d, 4d) }, result.Select(p => (p.X, p.Y)).Order());
        }
        [Fact]
        public async Task DeleteAsync_SavedPoint_DeletesOnlyThatPoint()
        {
            //Arrange
            var listId = await SaveList((1, 2), (3, 4));
            var otherListId = await SaveList((1, 2));
            //Act
            bool deleted;
            using (var context = NewContext())
                deleted = await new PointsRepository(context).DeleteAsync(1, 2, listId);
            //Assert
            Assert.True(deleted);
            Assert.Equal(new[] { (3d, 4d) }, await ReadPoints(listId));
            Assert.Equal(new[] { (1d, 2d) }, await ReadPoints(otherListId));
        }

        //Failure cases
        [Fact]
        public async Task GetByCoodinatesAsync_PointIsInAnotherList_ReturnsNull()
        {
            //Arrange
            await SaveList((1, 2));
            var listId = await SaveList((5, 5));
            using var context = NewContext();
            //Act + Assert
            Assert.Null(await new PointsRepository(context).GetByCoodinatesAsync(1, 2, listId));
        }
        [Fact]
        public async Task DeleteAsync_UnknownPoint_ReturnsFalseAndDeletesNothing()
        {
            //Arrange
            var listId = await SaveList((1, 2));
            //Act
            bool deleted;
            using (var context = NewContext())
                deleted = await new PointsRepository(context).DeleteAsync(2, 1, listId);
            //Assert
            Assert.False(deleted);
            Assert.Equal(new[] { (1d, 2d) }, await ReadPoints(listId));
        }
        [Fact]
        public async Task AddAsync_PointAlreadyInList_ThrowsDbUpdateException()
        {
            //Arrange
            var listId = await SaveList((1, 2));
            using var context = NewContext();
            //Act + Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => new PointsRepository(context).AddAsync(new PointModel() { X = 1, Y = 2, ListId = listId }));
        }
        [Fact]
        public async Task AddAsync_UnknownList_ThrowsDbUpdateException()
        {
            //Arrange
            using var context = NewContext();
            //Act + Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => new PointsRepository(context).AddAsync(new PointModel() { X = 1, Y = 2, ListId = Guid.NewGuid() }));
        }

        private async Task<List<(double, double)>> ReadPoints(Guid listId)
        {
            using var context = NewContext();
            var points = await context.PointsTable.Where(p => p.ListId == listId).ToListAsync();
            return points.Select(p => (p.X, p.Y)).Order().ToList();
        }
    }
}
