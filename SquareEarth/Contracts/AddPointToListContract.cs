using SquareEarth.Contracts.Base;
using System.ComponentModel.DataAnnotations;

namespace SquareEarth.Contracts
{
    /// <summary>
    /// Object used for adding a point to a specific list of points
    /// </summary>
    public class AddPointToListContract
    { 
        [Required(ErrorMessage = "A point is necessary to be added to the specified liest.")]
        public PointContract? Point { get; set; }
    }
}
