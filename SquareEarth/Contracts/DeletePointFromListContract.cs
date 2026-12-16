using SquareEarth.Contracts.Base;
using System.ComponentModel.DataAnnotations;

namespace SquareEarth.Contracts
{
    public class DeletePointFromListContract
    { 
        [Required(ErrorMessage = "A point is necessary to be added to the specified liest.")]
        public PointContract? Point { get; set; }
    }
}
