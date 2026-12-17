using SquareEarth.Application.DTOs;
using SquareEarth.Application.Utils;

namespace SquareEarth.Tests.SquareEarth.Application.Tests
{
    public class SquareHunterFailureTests
    {
        //Invalid parameters
        [Fact]
        public void HuntOnList_NullList_ThrowsArgumentNullException()
        {
            //Act + Assert
            Assert.Throws<ArgumentNullException>(() => SquareHunter.HuntOnList(null!));
        }

        //Points that do not make a square
        [Fact]
        public void HuntOnList_EmptyList_FindsNoSquares()
        {
            AssertNoSquares();
        }
        [Fact]
        public void HuntOnList_ThreeCornersOfASquare_FindsNoSquares()
        {
            AssertNoSquares((0, 0), (2, 0), (2, 2));
        }
        [Fact]
        public void HuntOnList_Rectangle_FindsNoSquares()
        {
            AssertNoSquares((0, 0), (4, 0), (4, 2), (0, 2));
        }
        [Fact]
        public void HuntOnList_Rhombus_FindsNoSquares()
        {
            //All sides have the same length (5), but the angles are not 90 degrees
            AssertNoSquares((0, 0), (5, 0), (8, 4), (3, 4));
        }
        [Fact]
        public void HuntOnList_PointsInALine_FindsNoSquares()
        {
            AssertNoSquares((0, 0), (1, 0), (2, 0), (3, 0));
        }
        [Fact]
        public void HuntOnList_AlmostASquare_FindsNoSquares()
        {
            AssertNoSquares((0, 0), (1000, 0), (1000, 1000), (0, 1001));
        }
        [Fact]
        public void HuntOnList_RepeatedPoint_IsNotUsedAsTheFourthCorner()
        {
            AssertNoSquares((0, 0), (2, 0), (2, 2), (2, 2));
        }

        private static void AssertNoSquares(params (double X, double Y)[] points)
        {
            //Arrange
            var dto = new DTOListOfPoints() { Points = points.Select(p => new DTOPoint() { X = p.X, Y = p.Y }).ToList() };
            //Act
            var result = SquareHunter.HuntOnList(dto);
            //Assert
            Assert.Equal(dto.Id, result.ListId);
            Assert.Equal(0, result.TotalSquares);
            Assert.Empty(result.Square);
        }
    }
}
