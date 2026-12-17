using Microsoft.EntityFrameworkCore;
using SquareEarth.Application.Models;
using SquareEarth.Infrastructure.Implementations;

namespace SquareEarth.Tests.SquareEarth.Infrastructure.Tests
{
    public class ListOfPointsRepositoryTests : DatabaseTestBase
    {
        //Success cases
        [Fact]
        public async Task AddListAsync_ValidList_SavesListAndPoints()
        {
            //Arrange
            var model = NewList((1, 2), (-3, 4));
            //Act
            using (var context = NewContext())
                await new ListOfPointsRepository(context).AddListAsync(model);
            //Assert
            using var read = NewContext();
            var saved = await read.PointsListTable.Include(l => l.ListPoints).SingleAsync();
            Assert.Equal(model.Id, saved.Id);
            Assert.Equal(new[] { (-3d, 4d), (1d, 2d) }, saved.ListPoints.Select(p => (p.X, p.Y)).Order());
        }
        [Fact]
        public async Task AddListsAsync_ValidLists_SavesAllLists()
        {
            //Arrange
            var models = new List<PointsListModel>() { NewList((1, 2)), NewList((3, 4), (5, 6)) };
            //Act
            using (var context = NewContext())
                await new ListOfPointsRepository(context).AddListsAsync(models);
            //Assert
            using var read = NewContext();
            Assert.Equal(2, await read.PointsListTable.CountAsync());
            Assert.Equal(3, await read.PointsTable.CountAsync());
        }
        [Fact]
        public async Task GetListOfPointsAsync_SavedList_ReturnsOnlyItsPoints()
        {
            //Arrange
            var listId = await SaveList((1, 2), (3, 4));
            await SaveList((9, 9));
            using var context = NewContext();
            //Act
            var result = await new ListOfPointsRepository(context).GetListOfPointsAsync(listId);
            //Assert
            Assert.NotNull(result);
            Assert.Equal(listId, result.Id);
            Assert.Equal(new[] { (1d, 2d), (3d, 4d) }, result.ListPoints.Select(p => (p.X, p.Y)).Order());
        }
        [Fact]
        public async Task GetAllListsOfPointsAsync_SavedLists_ReturnsAllWithPoints()
        {
            //Arrange
            await SaveList((1, 2), (3, 4));
            await SaveList((9, 9));
            using var context = NewContext();
            //Act
            var result = await new ListOfPointsRepository(context).GetAllListsOfPointsAsync();
            //Assert
            Assert.Equal(new[] { 1, 2 }, result.Select(l => l.ListPoints.Count).Order());
        }

        //Failure cases
        [Fact]
        public async Task GetListOfPointsAsync_UnknownList_ReturnsNull()
        {
            //Arrange
            await SaveList((1, 2));
            using var context = NewContext();
            //Act + Assert
            Assert.Null(await new ListOfPointsRepository(context).GetListOfPointsAsync(Guid.NewGuid()));
        }
        [Fact]
        public async Task GetAllListsOfPointsAsync_EmptyDatabase_ReturnsEmptyList()
        {
            //Arrange
            using var context = NewContext();
            //Act + Assert
            Assert.Empty(await new ListOfPointsRepository(context).GetAllListsOfPointsAsync());
        }
        [Fact]
        public async Task AddListsAsync_OneListIdAlreadyExists_ThrowsAndSavesNothing()
        {
            //Arrange
            var repeated = new PointsListModel() { Id = await SaveList((1, 2)) };
            var models = new List<PointsListModel>() { NewList((3, 4)), repeated };
            //Act
            using (var context = NewContext())
                await Assert.ThrowsAsync<DbUpdateException>(() => new ListOfPointsRepository(context).AddListsAsync(models));
            //Assert
            using var read = NewContext();
            Assert.Equal(1, await read.PointsListTable.CountAsync());
            Assert.Equal(1, await read.PointsTable.CountAsync());
        }
    }
}
