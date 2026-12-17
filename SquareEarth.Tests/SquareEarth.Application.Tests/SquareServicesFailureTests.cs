using Moq;
using SquareEarth.Application.Abstractions;
using SquareEarth.Application.Constants;
using SquareEarth.Application.Models;
using SquareEarth.Application.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace SquareEarth.Tests.SquareEarth.Application.Tests
{
    public class SquareServicesFailureTests
    {
        private readonly Mock<IListOfPointsRepository> _listOfPointsRepositoryMock = new();
        private readonly SquareServices squareServices;

        public SquareServicesFailureTests()
        {
            squareServices = new SquareServices(
                _listOfPointsRepositoryMock.Object,
                NullLogger<SquareServices>.Instance
            );
        }

        //One list
        [Fact]
        public async Task FindListSquares_ListNotFound_ReturnsFailure()
        {
            //Arrange
            var listId = Guid.NewGuid();
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync((PointsListModel?)null);
            //Act
            var result = await squareServices.FindListSquares(listId);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("No list was found.", result.ErrorMessage);
            Assert.Equal(StatusType.NotFound, result.StatusCode);
            Assert.Null(result.Data);
        }
        [Fact]
        public async Task FindListSquares_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            var listId = Guid.NewGuid();
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await squareServices.FindListSquares(listId);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
            Assert.Null(result.Data);
        }

        //All lists
        [Fact]
        public async Task FindListSquares_AllLists_NullFromDatabase_ReturnsFailure()
        {
            //Arrange
            _listOfPointsRepositoryMock.Setup(l => l.GetAllListsOfPointsAsync()).ReturnsAsync((List<PointsListModel>)null!);
            //Act
            var result = await squareServices.FindListSquares();
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("No lists were found.", result.ErrorMessage);
            Assert.Equal(StatusType.NotFound, result.StatusCode);
            Assert.Null(result.Data);
        }
        [Fact]
        public async Task FindListSquares_AllLists_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            _listOfPointsRepositoryMock.Setup(l => l.GetAllListsOfPointsAsync()).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await squareServices.FindListSquares();
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
            Assert.Null(result.Data);
        }
        [Fact]
        public async Task FindListSquares_AllLists_NoSquaresInAnyList_ReturnsEmptyResult()
        {
            //Arrange
            var models = new List<PointsListModel>()
            {
                new() { Id = Guid.NewGuid(), ListPoints = new() { new() { X = 2, Y = 2 }, new() { X = 4, Y = 5 } } },
                new() { Id = Guid.NewGuid() }
            };
            _listOfPointsRepositoryMock.Setup(l => l.GetAllListsOfPointsAsync()).ReturnsAsync(models);
            //Act
            var result = await squareServices.FindListSquares();
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data!);
        }
    }
}
