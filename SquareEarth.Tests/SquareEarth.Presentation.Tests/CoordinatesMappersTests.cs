using SquareEarth.Contracts;
using SquareEarth.Contracts.Base;
using SquareEarth.Mappers;

namespace SquareEarth.Tests.SquareEarth.Presentation.Tests
{
    public class CoordinatesMappersTests
    {
        [Theory]
        [InlineData(5, -4)]
        [InlineData(0, 0)]
        [InlineData(int.MinValue, int.MaxValue)]
        public void ToDTOPoint_ValidPoint_KeepsCoordinates(int x, int y)
        {
            //Act
            var dto = CoordinatesMappers.ToDTOPoint(new PointContract() { X = x, Y = y });
            //Assert
            Assert.Equal(x, dto.X);
            Assert.Equal(y, dto.Y);
        }
        [Fact]
        public void ToDTOPointsLists_ValidLists_KeepsListsAndPointsInOrder()
        {
            //Arrange
            var contract = new List<ToAddListOfPoints>()
            {
                new() { ListOfPoints = new() { new() { X = 1, Y = 2 }, new() { X = 3, Y = 4 } } },
                new() { ListOfPoints = new() { new() { X = 5, Y = 6 } } }
            };
            //Act
            var dto = CoordinatesMappers.ToDTOPointsLists(contract);
            //Assert
            Assert.Equal(2, dto.Count);
            Assert.Equal(new[] { (1d, 2d), (3d, 4d) }, dto[0].Select(p => (p.X, p.Y)));
            Assert.Equal(new[] { (5d, 6d) }, dto[1].Select(p => (p.X, p.Y)));
        }
    }
}
