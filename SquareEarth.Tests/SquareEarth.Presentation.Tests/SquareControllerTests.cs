using Moq;
using Microsoft.AspNetCore.Mvc;
using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;
using SquareEarth.Application.Services;
using SquareEarth.Controllers;

namespace SquareEarth.Tests.SquareEarth.Presentation.Tests
{
    public class SquareControllerTests
    {
        private readonly Mock<ISquareServices> _squareServicesMock = new();
        private readonly SquareController controller;

        public SquareControllerTests()
        {
            controller = new SquareController(_squareServicesMock.Object);
        }

        //Success cases
        [Fact]
        public async Task GetFromList_ValidId_ReturnsServiceResult()
        {
            //Arrange
            var listId = Guid.NewGuid();
            var expected = Result<DTOSquareList>.Success(new() { ListId = listId, TotalSquares = 0, Square = new() });
            _squareServicesMock.Setup(s => s.FindListSquares(listId)).ReturnsAsync(expected);
            //Act
            var response = await controller.GetFromList(listId);
            //Assert
            var ok = Assert.IsType<OkObjectResult>(response);
            Assert.Same(expected, ok.Value);
        }
        [Fact]
        public async Task GetAll_ReturnsServiceResult()
        {
            //Arrange
            var expected = Result<List<DTOSquareList>>.Success(new());
            _squareServicesMock.Setup(s => s.FindListSquares()).ReturnsAsync(expected);
            //Act
            var response = await controller.GetAll();
            //Assert
            var ok = Assert.IsType<OkObjectResult>(response);
            Assert.Same(expected, ok.Value);
        }

        //Failure cases
        [Fact]
        public async Task GetFromList_ListNotFound_Returns404()
        {
            //Arrange
            var listId = Guid.NewGuid();
            _squareServicesMock.Setup(s => s.FindListSquares(listId)).ReturnsAsync(Result<DTOSquareList>.Failure("No list was found.", StatusType.NotFound));
            //Act
            var response = await controller.GetFromList(listId);
            //Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(response);
            var result = Assert.IsType<Result<DTOSquareList>>(notFound.Value);
            Assert.False(result.IsSuccess);
            Assert.Equal("No list was found.", result.ErrorMessage);
        }
    }
}
