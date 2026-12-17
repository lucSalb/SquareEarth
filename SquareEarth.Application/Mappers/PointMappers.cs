using SquareEarth.Application.DTOs;
using SquareEarth.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Application.Mappers
{
    public class PointMappers
    {
        public static PointModel ToPointModel(DTOPoint dto, Guid listId) => new()
        {
            ListId = listId,
            X = dto.X,
            Y = dto.Y,
        };

        public static List<PointModel> ToPointModelList(List<DTOPoint> dto, Guid listId) => dto.Select(p => new PointModel()
        {
            X = p.X,
            Y = p.Y,
            ListId = listId,
        }).ToList();

        public static DTOPoint ToDTOPoint(PointModel model) => new()
        {
            X = model.X,
            Y = model.Y
        };
    }
}
