using System.ComponentModel.DataAnnotations;
using SquareEarth.Contracts;
using SquareEarth.Contracts.Base;

namespace SquareEarth.Tests.SquareEarth.Presentation.Tests
{
    public class ContractsValidationTests
    {
        //Success cases
        [Fact]
        public void PointContract_ZeroCoordinates_IsValid()
        {
            Assert.Empty(Validate(new PointContract() { X = 0, Y = 0 }));
        }
        [Fact]
        public void AddListOfPointsContract_OnePoint_IsValid()
        {
            Assert.Empty(Validate(new AddListOfPointsContract() { Points = new() { new() { X = 1, Y = 2 } } }));
        }

        [Fact]
        public void AddListOfPointsContract_1000Points_IsValid()
        {
            Assert.Empty(Validate(new AddListOfPointsContract() { Points = NewPoints(1000) }));
        }
        [Fact]
        public void AddListsOfPointsContract_5Lists_IsValid()
        {
            Assert.Empty(Validate(new AddListsOfPointsContract() { ListsOfPoints = NewLists(5) }));
        }

        //Failure cases
        [Fact]
        public void AddListOfPointsContract_MoreThan1000Points_IsInvalid()
        {
            Assert.Equal("A list must not have more than 1000 points.", Assert.Single(Validate(new AddListOfPointsContract() { Points = NewPoints(1001) })));
        }
        [Fact]
        public void AddListsOfPointsContract_MoreThan5Lists_IsInvalid()
        {
            Assert.Equal("It is not possible to add more than 5 lists at once.", Assert.Single(Validate(new AddListsOfPointsContract() { ListsOfPoints = NewLists(6) })));
        }
        [Fact]
        public void ToAddListOfPoints_MoreThan1000Points_IsInvalid()
        {
            Assert.Equal("A list must not have more than 1000 points.", Assert.Single(Validate(new ToAddListOfPoints() { ListOfPoints = NewPoints(1001) })));
        }
        [Fact]
        public void PointContract_MissingX_IsInvalid()
        {
            Assert.Equal("X coordinate is a mandatory field.", Assert.Single(Validate(new PointContract() { Y = 1 })));
        }
        [Fact]
        public void PointContract_MissingY_IsInvalid()
        {
            Assert.Equal("Y coordinate is a mandatory field.", Assert.Single(Validate(new PointContract() { X = 1 })));
        }
        [Fact]
        public void AddListOfPointsContract_MissingPoints_IsInvalid()
        {
            Assert.Single(Validate(new AddListOfPointsContract()));
        }
        [Fact]
        public void AddListOfPointsContract_EmptyPoints_IsInvalid()
        {
            Assert.Single(Validate(new AddListOfPointsContract() { Points = new() }));
        }
        [Fact]
        public void AddListsOfPointsContract_MissingLists_IsInvalid()
        {
            Assert.Single(Validate(new AddListsOfPointsContract()));
        }
        [Fact]
        public void AddListsOfPointsContract_EmptyLists_IsInvalid()
        {
            Assert.Single(Validate(new AddListsOfPointsContract() { ListsOfPoints = new() }));
        }
        [Fact]
        public void ToAddListOfPoints_EmptyList_IsInvalid()
        {
            Assert.Single(Validate(new ToAddListOfPoints() { ListOfPoints = new() }));
        }
        [Fact]
        public void AddPointToListContract_MissingPoint_IsInvalid()
        {
            Assert.Single(Validate(new AddPointToListContract()));
        }
        [Fact]
        public void DeletePointFromListContract_MissingPoint_IsInvalid()
        {
            Assert.Single(Validate(new DeletePointFromListContract()));
        }

        private static List<PointContract> NewPoints(int total) => Enumerable.Range(0, total).Select(i => new PointContract() { X = i, Y = 0 }).ToList();
        private static List<ToAddListOfPoints> NewLists(int total) => Enumerable.Range(0, total).Select(_ => new ToAddListOfPoints() { ListOfPoints = NewPoints(1) }).ToList();

        private static List<string?> Validate(object contract)
        {
            var errors = new List<ValidationResult>();
            Validator.TryValidateObject(contract, new ValidationContext(contract), errors, validateAllProperties: true);
            return errors.Select(e => e.ErrorMessage).ToList();
        }
    }
}
