using Moq;
using System.Diagnostics;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Models;
using SquareEarth.Application.Services;
using SquareEarth.Application.Abstractions;
using Microsoft.Extensions.Logging.Abstractions;

namespace SquareEarth.Tests.SquareEarth.Application.Tests
{
    public class SquareServicesTests
    {
        private readonly Mock<IListOfPointsRepository> _listOfPointsRepositoryMock = new();
        private readonly SquareServices squareServices;

        public SquareServicesTests()
        {
            squareServices = new SquareServices(
                _listOfPointsRepositoryMock.Object,
                NullLogger<SquareServices>.Instance
            );
        }
        // Success cases
        [Fact]
        public async Task FindListSquares_ValidList_ReturnsSuccess()
        {
            //Arrange
            Guid listId = Guid.NewGuid();
            PointsListModel model = new PointsListModel()
            {
                Id = listId,
                ListPoints = new List<PointModel>()
                {
                    new PointModel(){ X = -1, Y = 1 },
                    new PointModel(){ X = 1, Y = 1 },
                    new PointModel(){ X = 1, Y = -1 },
                    new PointModel(){ X = -1, Y = -1 },
                    new PointModel(){ X = 13, Y = 5 },
                    new PointModel(){ X = 0, Y = 0 },
                }
            };

            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync(model);
            //Act
            var stopwatch = Stopwatch.StartNew();
            var result = await squareServices.FindListSquares(listId);
            stopwatch.Stop();
            //Assert
            Assert.True(result.IsSuccess);
            Assert.IsType<DTOSquareList>(result.Data);
            Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(4), $"Result obtained in {stopwatch.Elapsed.TotalMilliseconds:F2}ms.");
            _listOfPointsRepositoryMock.Verify(l => l.GetListOfPointsAsync(listId), Times.Once);
        }
        [Fact]
        public async Task FindListSquares_ReturnsSuccess()
        {
            //Arrange 
            List<PointsListModel> models = new List<PointsListModel>()
            {
                new PointsListModel()
                {
                    Id = Guid.NewGuid(),
                    ListPoints = new List<PointModel>()
                    {
                        new PointModel() { X = -1, Y = 1 },
                        new PointModel() { X = 1, Y = 1 },
                        new PointModel() { X = 1, Y = -1 },
                        new PointModel() { X = -1, Y = -1 },
                        new PointModel(){ X = 13, Y = 5 },
                        new PointModel(){ X = 0, Y = 0 },
                    }
                },
                new PointsListModel()
                {
                    Id = Guid.NewGuid(),
                    ListPoints = new List<PointModel>()
                    {
                        new PointModel() { X = 5, Y = 3 },
                        new PointModel() { X = 35, Y = 23 },
                        new PointModel() { X = 7, Y = 5 },
                        new PointModel() { X = 9, Y = 3 },
                        new PointModel() { X = 7, Y = 1 }
                    }
                },
                new PointsListModel()
                {
                    Id = Guid.NewGuid(),
                    ListPoints = new List<PointModel>()
                    {
                        new PointModel() { X = 2, Y = 2 },
                        new PointModel() { X = 4, Y = 5 }
                    }
                }
            };

            _listOfPointsRepositoryMock.Setup(l => l.GetAllListsOfPointsAsync()).ReturnsAsync(models);
            //Act
            var stopwatch = Stopwatch.StartNew();
            var result = await squareServices.FindListSquares();
            stopwatch.Stop();
            //Assert
            Assert.True(result.IsSuccess);
            Assert.IsType<List<DTOSquareList>>(result.Data);
            Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(15), $"Result obtained in {stopwatch.Elapsed.TotalMilliseconds:F2}ms.");
            _listOfPointsRepositoryMock.Verify(l => l.GetAllListsOfPointsAsync(), Times.Once);
        }
    }
}
