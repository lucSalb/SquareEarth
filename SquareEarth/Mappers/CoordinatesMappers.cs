using SquareEarth.Application.DTOs;
using SquareEarth.Contracts;
using SquareEarth.Contracts.Base;
using System.ComponentModel.DataAnnotations;

namespace SquareEarth.Mappers
{
    public class CoordinatesMappers
    {
        public static DTOPoint ToDTOPoint(PointContract contract) => new()
        {
            X = contract.X!.Value,
            Y = contract.Y!.Value
        };

        public static List<DTOPoint> ToDTOPointsList(List<PointContract> contract) => contract.Select(c => ToDTOPoint(c)).ToList();

        public static List<List<DTOPoint>> ToDTOPointsLists(List<ToAddListOfPoints> contract) => contract.Select(c => ToDTOPointsList(c.ListOfPoints!)).ToList();
    }
}
