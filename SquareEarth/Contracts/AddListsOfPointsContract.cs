using SquareEarth.Contracts.Base;
using System.ComponentModel.DataAnnotations;

namespace SquareEarth.Contracts
{
    /// <summary>
    /// Object used to add lists of points to the system
    /// </summary>
    public class AddListsOfPointsContract
    {
        [Required(ErrorMessage = "Lists of points is a mandatory field.")]
        [MinLength(1, ErrorMessage = "New lists of points must have list elements.")]
        public List<ToAddListOfPoints>? ListsOfPoints { get; set; }
    }
    public class ToAddListOfPoints
    {
        [Required(ErrorMessage = "List of points is a mandatory field.")]
        [MinLength(1, ErrorMessage = "A new list a points must not be empty.")]
        public List<PointContract>? ListOfPoints { get; set; }
    }
}
