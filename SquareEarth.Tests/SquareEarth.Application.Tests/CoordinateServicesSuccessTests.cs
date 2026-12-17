using Moq;
using SquareEarth.Application.Services;
using SquareEarth.Application.Abstractions;
using Microsoft.Extensions.Logging.Abstractions;
using SquareEarth.Application.Models;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;

namespace SquareEarth.Tests.SquareEarth.Application.Tests
{
    public class CoordinateServicesSuccessTests
    {
        private readonly Mock<IPointsRepository> _pointsRepositoryMock = new();
        private readonly Mock<IListOfPointsRepository> _listOfPointsRepositoryMock = new();

        private readonly CoordinateServices coordinateService;
        public CoordinateServicesSuccessTests()
        {
            coordinateService = new CoordinateServices(
                _pointsRepositoryMock.Object,
                _listOfPointsRepositoryMock.Object,
                NullLogger<CoordinateServices>.Instance
            );
        }
         
        [Fact]
        public async Task AddPoint_ValidPoint_ReturnsSuccess()
        {
            //Arrange 
            Guid listId = Guid.NewGuid();
            DTOPoint point = new DTOPoint()
            {
                X = 5,
                Y = 4
            };

            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync(new PointsListModel() { Id = listId });
            _pointsRepositoryMock.Setup(p => p.GetByCoodinatesAsync(point.X, point.Y, listId)).ReturnsAsync((PointModel?)null);

            //Act
            var result = await coordinateService.AddPoint(listId, point);
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Created, result.StatusCode);
            _pointsRepositoryMock.Verify(p => p.AddAsync(It.IsAny<PointModel>()), Times.Once);
        }
        [Fact]
        public async Task AddPoint_LastFreePlaceInTheList_ReturnsSuccess()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var points = Enumerable.Range(0, 999).Select(i => new PointModel() { X = i, Y = 0, ListId = listId }).ToList();
            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync(new PointsListModel() { Id = listId, ListPoints = points });
            //Act
            var result = await coordinateService.AddPoint(listId, new DTOPoint() { X = 5, Y = 4 });
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Created, result.StatusCode);
            _pointsRepositoryMock.Verify(p => p.AddAsync(It.IsAny<PointModel>()), Times.Once);
        }
        [Fact]
        public async Task AddLists_MaximumSize_ReturnsSuccess()
        {
            //Arrange
            var lists = Enumerable.Range(0, 5).Select(_ => Enumerable.Range(0, 1000).Select(i => new DTOPoint() { X = i, Y = 0 }).ToList()).ToList();
            //Act
            var result = await coordinateService.AddLists(lists);
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Created, result.StatusCode);
            Assert.Equal(5, result.Data!.Count);
        }
        [Fact]
        public async Task AddList_MaximumSize_ReturnsSuccess()
        {
            //Arrange
            var list = Enumerable.Range(0, 1000).Select(i => new DTOPoint() { X = i, Y = 0 }).ToList();
            //Act
            var result = await coordinateService.AddList(list);
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Created, result.StatusCode);
        }
        [Fact]
        public async Task AddList_ValidList_ReturnsSuccess()
        {
            //Arrange
            var list = new List<DTOPoint>()
            {
                new() { X = 1, Y = 2 },
                new() { X = 3, Y = 5 },
                new() { X = 6, Y = 0 },
                new() { X = 3, Y = 2 }
            };
            //Act
            var result = await coordinateService.AddList(list);
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Created, result.StatusCode);
            _listOfPointsRepositoryMock.Verify(l => l.AddListAsync(It.IsAny<PointsListModel>()), Times.Once);
        }
        [Fact]
        public async Task AddListst_ValidLists_ReturnsSuccess()
        {
            //Arrange 
            var lists = new List<List<DTOPoint>>()
            {
                new()
                {
                    new()
                    {
                        X=1,
                        Y=2
                    },
                    new()
                    {
                        X=3,
                        Y=4
                    },
                },
                new()
                {
                    new()
                    {
                        X=13,
                        Y=24
                    },
                    new()
                    {
                        X=35,
                        Y=46
                    },
                }
            };
            //Act
            var result = await coordinateService.AddLists(lists);
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Created, result.StatusCode);
            Assert.IsType<List<Guid>>(result.Data);
            _listOfPointsRepositoryMock.Verify(l => l.AddListsAsync(It.IsAny<List<PointsListModel>>()), Times.Once);
        }
        [Fact]
        public async Task DeletePoint_ValidPoint_ReturnsSuccess()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var point = new DTOPoint()
            {
                X = 5,
                Y = 3
            };

            _pointsRepositoryMock.Setup(p => p.DeleteAsync(point.X, point.Y, listId)).ReturnsAsync(true);
            //Act
            var result = await coordinateService.DeletePoint(listId, point);
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Success, result.StatusCode);
            _pointsRepositoryMock.Verify(p => p.DeleteAsync(point.X, point.Y, listId), Times.Once);
        }
        [Fact]
        public async Task GetList_ValidID_ReturnsSuccess()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var model = new PointsListModel()
            {
                Id = listId,
                ListPoints = new List<PointModel>()
                {
                    new(){ X=2, Y = 1, ListId = listId},
                    new(){ X=3, Y = 3, ListId = listId},
                    new(){ X=5, Y = 2, ListId = listId},
                }
            };

            _listOfPointsRepositoryMock.Setup(l => l.GetListOfPointsAsync(listId)).ReturnsAsync(model);
            //Act
            var result = await coordinateService.GetList(listId);
            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Success, result.StatusCode);
            Assert.IsType<DTOListOfPoints>(result.Data);
            _listOfPointsRepositoryMock.Verify(p => p.GetListOfPointsAsync(listId), Times.Once);
        }
        [Fact]
        public async Task GetLists_ReturnsSuccess()
        {
            //Assert
            var models = new List<PointsListModel>
            {
                new(),
                new()
            };

            _listOfPointsRepositoryMock.Setup(l => l.GetAllListsOfPointsAsync()).ReturnsAsync(models); 
            //Arrange
            var result = await coordinateService.GetLists();
            //Act
            Assert.True(result.IsSuccess);
            Assert.Equal(StatusType.Success, result.StatusCode);
            Assert.IsType<List<DTOListOfPoints>>(result.Data);
            _listOfPointsRepositoryMock.Verify(l => l.GetAllListsOfPointsAsync(), Times.Once);
        }
    }
}
