using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Application.DTOs
{
    public class DTOListOfPoints
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public List<DTOPoint> Points { get; set; } = new();
    }
}
