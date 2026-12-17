using Moq;
using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Services;
using SquareEarth.Contracts;
using SquareEarth.Contracts.Base;
using SquareEarth.Controllers;

namespace SquareEarth.Tests.SquareEarth.Presentation.Tests
{
    public class CoordinatesControllerTests
    {
        private readonly Mock<ICoordinatesServices> _coordinatesServiceMock = new();
        private readonly CoordinatesController controller;

        public CoordinatesControllerTests()
        {
            controller = new CoordinatesController(_coordinatesServiceMock.Object);
        }

        //Success cases
        [Fact]
        public async Task AddPoint_ValidPoint_ReturnsServiceResult()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var expected = Result.Success(StatusType.Created);
            var contract = new AddPointToListContract() { Point = new() { X = 5, Y = -4 } };
            _coordinatesServiceMock.Setup(s => s.AddPoint(listId, It.Is<DTOPoint>(p => p.X == 5 && p.Y == -4))).ReturnsAsync(expected);
            //Act
            var response = await controller.AddPoint(listId, contract);
            //Assert
            AssertResponse(201, expected, response);
        }
        [Fact]
        public async Task AddList_ValidList_ReturnsServiceResult()
        {
            //Arrange
            var expected = Result<Guid>.Success(Guid.NewGuid(), StatusType.Created);
            var contract = new AddListOfPointsContract() { Points = new() { new() { X = 1, Y = 2 }, new() { X = 3, Y = 4 } } };
            _coordinatesServiceMock.Setup(s => s.AddList(It.Is<List<DTOPoint>>(l => l.Count == 2 && l[0].X == 1 && l[0].Y == 2 && l[1].X == 3 && l[1].Y == 4)))
                                   .ReturnsAsync(expected);
            //Act
            var response = await controller.AddList(contract);
            //Assert
            AssertResponse(201, expected, response);
        }
        [Fact]
        public async Task AddLists_ValidLists_ReturnsServiceResult()
        {
            //Arrange
            var expected = Result<List<Guid>>.Success(new() { Guid.NewGuid(), Guid.NewGuid() }, StatusType.Created);
            var contract = new AddListsOfPointsContract()
            {
                ListsOfPoints = new()
                {
                    new() { ListOfPoints = new() { new() { X = 1, Y = 2 } } },
                    new() { ListOfPoints = new() { new() { X = 3, Y = 4 } } }
                }
            };
            _coordinatesServiceMock.Setup(s => s.AddLists(It.Is<List<List<DTOPoint>>>(l => l.Count == 2 && l[0][0].X == 1 && l[1][0].X == 3)))
                                   .ReturnsAsync(expected);
            //Act
            var response = await controller.AddLists(contract);
            //Assert
            AssertResponse(201, expected, response);
        }
        [Fact]
        public async Task DeletePoint_ValidPoint_ReturnsServiceResult()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var expected = Result.Success();
            var contract = new DeletePointFromListContract() { Point = new() { X = 5, Y = -4 } };
            _coordinatesServiceMock.Setup(s => s.DeletePoint(listId, It.Is<DTOPoint>(p => p.X == 5 && p.Y == -4))).ReturnsAsync(expected);
            //Act
            var response = await controller.DeletePoint(listId, contract);
            //Assert
            AssertResponse(200, expected, response);
        }
        [Fact]
        public async Task GetList_ValidId_ReturnsServiceResult()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var expected = Result<DTOListOfPoints>.Success(new() { Id = listId });
            _coordinatesServiceMock.Setup(s => s.GetList(listId)).ReturnsAsync(expected);
            //Act
            var response = await controller.GetList(listId);
            //Assert
            AssertResponse(200, expected, response);
        }
        [Fact]
        public async Task GetLists_ReturnsServiceResult()
        {
            //Arrange
            var expected = Result<List<DTOListOfPoints>>.Success(new() { new(), new() });
            _coordinatesServiceMock.Setup(s => s.GetLists()).ReturnsAsync(expected);
            //Act
            var response = await controller.GetLists();
            //Assert
            AssertResponse(200, expected, response);
        }

        //Failure cases
        [Theory]
        [InlineData(StatusType.Invalid, 400)]
        [InlineData(StatusType.NotFound, 404)]
        [InlineData(StatusType.Conflict, 409)]
        [InlineData(StatusType.Error, 500)]
        public async Task GetList_ServiceFails_ReturnsHttpStatusOfTheError(StatusType status, int expectedHttpStatus)
        {
            //Arrange
            var listId = Guid.NewGuid();
            var expected = Result<DTOListOfPoints>.Failure("Error message.", status);
            _coordinatesServiceMock.Setup(s => s.GetList(listId)).ReturnsAsync(expected);
            //Act
            var response = await controller.GetList(listId);
            //Assert
            AssertResponse(expectedHttpStatus, expected, response);
        }
        [Fact]
        public async Task AddList_NullPoint_ReturnsFailureAndDoesNotCallService()
        {
            //Arrange
            var contract = new AddListOfPointsContract() { Points = new() { new() { X = 1, Y = 2 }, null! } };
            //Act
            var response = await controller.AddList(contract);
            //Assert
            AssertFailure("Points must not be null.", response);
            _coordinatesServiceMock.Verify(s => s.AddList(It.IsAny<List<DTOPoint>>()), Times.Never);
        }
        [Fact]
        public async Task AddLists_NullList_ReturnsFailureAndDoesNotCallService()
        {
            //Arrange
            var contract = new AddListsOfPointsContract() { ListsOfPoints = new() { null! } };
            //Act
            var response = await controller.AddLists(contract);
            //Assert
            AssertFailure("Lists and points must not be null.", response);
            _coordinatesServiceMock.Verify(s => s.AddLists(It.IsAny<List<List<DTOPoint>>>()), Times.Never);
        }
        [Fact]
        public async Task AddLists_NullPointInsideAList_ReturnsFailureAndDoesNotCallService()
        {
            //Arrange
            var contract = new AddListsOfPointsContract()
            {
                ListsOfPoints = new() { new() { ListOfPoints = new() { new() { X = 1, Y = 2 }, null! } } }
            };
            //Act
            var response = await controller.AddLists(contract);
            //Assert
            AssertFailure("Lists and points must not be null.", response);
            _coordinatesServiceMock.Verify(s => s.AddLists(It.IsAny<List<List<DTOPoint>>>()), Times.Never);
        }

        private static void AssertResponse(int expectedHttpStatus, Result expected, IActionResult response)
        {
            var objectResult = Assert.IsAssignableFrom<ObjectResult>(response);
            Assert.Equal(expectedHttpStatus, objectResult.StatusCode);
            Assert.Same(expected, objectResult.Value);
        }
        private static void AssertFailure(string errorMessage, IActionResult response)
        {
            var badRequest = Assert.IsType<BadRequestObjectResult>(response);
            var result = Assert.IsAssignableFrom<Result>(badRequest.Value);
            Assert.False(result.IsSuccess);
            Assert.Equal(errorMessage, result.ErrorMessage);
        }
    }
}
