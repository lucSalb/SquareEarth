using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SquareEarth.Application.Models
{
    public sealed class PointModel
    {
        public Guid Id { get; set; }
        public double x { get; set; }
        public double y { get; set; }

        [ForeignKey(nameof(List))]
        public Guid ListId { get; set; }
        public PointsListModel? List { get; set; }
    }
}
