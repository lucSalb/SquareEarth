using System.ComponentModel.DataAnnotations;

namespace SquareEarth.Contracts.Base
{
    public class ListOfPointsContract
    {
        [Required(ErrorMessage = "A list ID is a mandatory field.")]
        public Guid? Id { get; set; } 
        [Required(ErrorMessage = "List of points is a mandatory field.")]
        [MinLength(1, ErrorMessage = "A new list a points must not be empty.")]
        public List<PointContract> Points { get; set; } = new();
    }
}
