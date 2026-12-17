using Moq;
using SquareEarth.Application.Abstractions;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Models;
using SquareEarth.Application.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace SquareEarth.Tests.SquareEarth.Application.Tests
{
    public class CoordinateServicesFailureTests
    {
        private readonly Mock<IPointsRepository> _pointsRepositoryMock = new();
        private readonly Mock<IListOfPointsRepository> _listOfPointsRepositoryMock = new();

        private readonly CoordinateServices coordinateService;
        public CoordinateServicesFailureTests()
        {
            coordinateService = new CoordinateServices(
                _pointsRepositoryMock.Object,
                _listOfPointsRepositoryMock.Object,
                NullLogger<CoordinateServices>.Instance
            );
        }

        //AddPoint
        [Fact]
        public async Task AddPoint_ListNotFound_ReturnsFailure()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var point = new DTOPoint() { X = 5, Y = 4 };
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync((PointsListModel?)null);
            //Act
            var result = await coordinateService.AddPoint(listId, point);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("List not found.", result.ErrorMessage);
            Assert.Equal(StatusType.NotFound, result.StatusCode);
            _pointsRepositoryMock.Verify(p => p.AddAsync(It.IsAny<PointModel>()), Times.Never);
        }
        [Fact]
        public async Task AddPoint_PointAlreadyInList_ReturnsFailure()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var point = new DTOPoint() { X = 5, Y = 4 };
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync(new PointsListModel() { Id = listId });
            _pointsRepositoryMock.Setup(p => p.GetByCoodinatesAsync(point.X, point.Y, listId))
                                 .ReturnsAsync(new PointModel() { X = point.X, Y = point.Y, ListId = listId });
            //Act
            var result = await coordinateService.AddPoint(listId, point);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("The specified point is already added to this list.", result.ErrorMessage);
            Assert.Equal(StatusType.Conflict, result.StatusCode);
            _pointsRepositoryMock.Verify(p => p.AddAsync(It.IsAny<PointModel>()), Times.Never);
        }
        [Fact]
        public async Task AddPoint_ListIsFull_ReturnsFailure()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var points = Enumerable.Range(0, 1000).Select(i => new PointModel() { X = i, Y = 0, ListId = listId }).ToList();
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync(new PointsListModel() { Id = listId, ListPoints = points });
            //Act
            var result = await coordinateService.AddPoint(listId, new DTOPoint() { X = 5, Y = 4 });
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("The specified list has reached the limit of 1000 points.", result.ErrorMessage);
            Assert.Equal(StatusType.Invalid, result.StatusCode);
            _pointsRepositoryMock.Verify(p => p.AddAsync(It.IsAny<PointModel>()), Times.Never);
        }
        [Fact]
        public async Task AddPoint_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            var listId = Guid.NewGuid();
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync(new PointsListModel() { Id = listId });
            _pointsRepositoryMock.Setup(p => p.AddAsync(It.IsAny<PointModel>())).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await coordinateService.AddPoint(listId, new DTOPoint() { X = 5, Y = 4 });
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
        }

        //AddList
        [Fact]
        public async Task AddList_NullList_ReturnsFailure()
        {
            //Act
            var result = await coordinateService.AddList(null!);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("It is not possible to add an empty list to the system.", result.ErrorMessage);
            Assert.Equal(StatusType.Invalid, result.StatusCode);
            _listOfPointsRepositoryMock.Verify(l => l.AddListAsync(It.IsAny<PointsListModel>()), Times.Never);
        }
        [Fact]
        public async Task AddList_EmptyList_ReturnsFailure()
        {
            //Act
            var result = await coordinateService.AddList(new List<DTOPoint>());
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("It is not possible to add an empty list to the system.", result.ErrorMessage);
            Assert.Equal(StatusType.Invalid, result.StatusCode);
            _listOfPointsRepositoryMock.Verify(l => l.AddListAsync(It.IsAny<PointsListModel>()), Times.Never);
        }
        [Fact]
        public async Task AddList_MoreThan1000Points_ReturnsFailure()
        {
            //Act
            var result = await coordinateService.AddList(NewPoints(1001));
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("A list cannot have more than 1000 points.", result.ErrorMessage);
            Assert.Equal(StatusType.Invalid, result.StatusCode);
            _listOfPointsRepositoryMock.Verify(l => l.AddListAsync(It.IsAny<PointsListModel>()), Times.Never);
        }
        [Fact]
        public async Task AddList_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            _listOfPointsRepositoryMock.Setup(l => l.AddListAsync(It.IsAny<PointsListModel>())).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await coordinateService.AddList(new List<DTOPoint>() { new() { X = 1, Y = 2 } });
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
            Assert.Equal(Guid.Empty, result.Data);
        }

        //AddLists
        [Fact]
        public async Task AddLists_NullLists_ReturnsFailure()
        {
            //Act
            var result = await coordinateService.AddLists(null!);
            //Assert
            AssertListsRefused(result);
        }
        [Fact]
        public async Task AddLists_NoLists_ReturnsFailure()
        {
            //Act
            var result = await coordinateService.AddLists(new List<List<DTOPoint>>());
            //Assert
            AssertListsRefused(result);
        }
        [Fact]
        public async Task AddLists_OneListIsEmpty_ReturnsFailureAndSavesNothing()
        {
            //Arrange
            var lists = new List<List<DTOPoint>>()
            {
                new() { new() { X = 1, Y = 2 } },
                new()
            };
            //Act
            var result = await coordinateService.AddLists(lists);
            //Assert
            AssertListsRefused(result);
        }
        [Fact]
        public async Task AddLists_OneListIsNull_ReturnsFailureAndSavesNothing()
        {
            //Arrange
            var lists = new List<List<DTOPoint>>()
            {
                new() { new() { X = 1, Y = 2 } },
                null!
            };
            //Act
            var result = await coordinateService.AddLists(lists);
            //Assert
            AssertListsRefused(result);
        }
        [Fact]
        public async Task AddLists_MoreThan5Lists_ReturnsFailureAndSavesNothing()
        {
            //Arrange
            var lists = Enumerable.Range(0, 6).Select(_ => NewPoints(1)).ToList();
            //Act
            var result = await coordinateService.AddLists(lists);
            //Assert
            AssertListsRefused(result, "Only 5 lists can be added at once.");
        }
        [Fact]
        public async Task AddLists_OneListHasMoreThan1000Points_ReturnsFailureAndSavesNothing()
        {
            //Arrange
            var lists = new List<List<DTOPoint>>() { NewPoints(1), NewPoints(1001) };
            //Act
            var result = await coordinateService.AddLists(lists);
            //Assert
            AssertListsRefused(result, "A list cannot have more than 1000 points.");
        }
        [Fact]
        public async Task AddLists_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            _listOfPointsRepositoryMock.Setup(l => l.AddListsAsync(It.IsAny<List<PointsListModel>>())).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await coordinateService.AddLists(new List<List<DTOPoint>>() { new() { new() { X = 1, Y = 2 } } });
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
            Assert.Null(result.Data);
        }

        //DeletePoint
        [Fact]
        public async Task DeletePoint_PointNotFound_ReturnsFailure()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var point = new DTOPoint() { X = 5, Y = 3 };
            _pointsRepositoryMock.Setup(p => p.DeleteAsync(point.X, point.Y, listId)).ReturnsAsync(false);
            //Act
            var result = await coordinateService.DeletePoint(listId, point);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Point not found in the specified list.", result.ErrorMessage);
            Assert.Equal(StatusType.NotFound, result.StatusCode);
            _pointsRepositoryMock.Verify(p => p.DeleteAsync(point.X, point.Y, listId), Times.Once);
        }
        [Fact]
        public async Task DeletePoint_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var point = new DTOPoint() { X = 5, Y = 3 };
            _pointsRepositoryMock.Setup(p => p.DeleteAsync(point.X, point.Y, listId)).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await coordinateService.DeletePoint(listId, point);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
        }

        //GetList
        [Fact]
        public async Task GetList_ListNotFound_ReturnsFailure()
        {
            //Arrange
            var listId = Guid.NewGuid();
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync((PointsListModel?)null);
            //Act
            var result = await coordinateService.GetList(listId);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("List not found.", result.ErrorMessage);
            Assert.Equal(StatusType.NotFound, result.StatusCode);
            Assert.Null(result.Data);
        }
        [Fact]
        public async Task GetList_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            var listId = Guid.NewGuid();
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await coordinateService.GetList(listId);
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
            Assert.Null(result.Data);
        }

        //GetLists
        [Fact]
        public async Task GetLists_DatabaseError_ReturnsGenericError()
        {
            //Arrange
            _listOfPointsRepositoryMock.Setup(l => l.GetAllListsOfPointsAsync()).ThrowsAsync(new Exception("Database is down."));
            //Act
            var result = await coordinateService.GetLists();
            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ConstantStrings.GenericError, result.ErrorMessage);
            Assert.Equal(StatusType.Error, result.StatusCode);
            Assert.Null(result.Data);
        }

        private static List<DTOPoint> NewPoints(int total) => Enumerable.Range(0, total).Select(i => new DTOPoint() { X = i, Y = 0 }).ToList();

        private void AssertListsRefused(Result<List<Guid>> result, string errorMessage = "It is not possible to add an empty list to the system.")
        {
            Assert.False(result.IsSuccess);
            Assert.Equal(errorMessage, result.ErrorMessage);
            Assert.Equal(StatusType.Invalid, result.StatusCode);
            _listOfPointsRepositoryMock.Verify(l => l.AddListsAsync(It.IsAny<List<PointsListModel>>()), Times.Never);
        }
    }
}
