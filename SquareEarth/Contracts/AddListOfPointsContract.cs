using SquareEarth.Contracts.Base;
using System.ComponentModel.DataAnnotations;

namespace SquareEarth.Contracts
{
    /// <summary>
    /// Object used to add a new list of points to the system
    /// </summary>
    public class AddListOfPointsContract
    {
        [Required(ErrorMessage = "List of points is a mandatory field.")]
        [MinLength(1, ErrorMessage = "A new list a points must not be empty.")]
        public List<PointContract>? Points { get; set; }
    }
}
