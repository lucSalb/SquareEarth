using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Application.Models
{
    public sealed class PointsListModel
    {
        public Guid Id { get; set; } = Guid.NewGuid(); 
        public List<PointModel> ListPoints { get; set; } = new();
    }
}
