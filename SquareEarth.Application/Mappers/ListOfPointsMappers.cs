using SquareEarth.Application.DTOs;
using SquareEarth.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Application.Mappers
{
    public static class ListOfPointsMappers
    {
        public static PointsListModel ToPointsListModel(List<DTOPoint> dto)
        {
            var id = Guid.NewGuid();
            return new PointsListModel()
            {
                Id = id,
                ListPoints = dto.DistinctBy(p => (p.X, p.Y))
                                .Select(p => PointMappers.ToPointModel(p, id))
                                .ToList()
            };
        }

        public static DTOListOfPoints ToDTOListOfPoints(PointsListModel model) => new()
        {
            Id = model.Id,
            Points = model.ListPoints.Select(p => PointMappers.ToDTOPoint(p)).ToList()
        };
    }
}
