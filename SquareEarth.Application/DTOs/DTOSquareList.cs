using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Application.DTOs
{
    public class DTOSquareList
    {
        public Guid ListId { get; set; }
        public int TotalSquares { get; set; }
        public List<DTOSquare> Square { get; set; }
    }
}
