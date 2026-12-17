using System.ComponentModel.DataAnnotations;

namespace SquareEarth.Contracts.Base
{
    public class PointContract
    {
        [Required(ErrorMessage = "X coordinate is a mandatory field.")]
        public int? X { get; set; }
        [Required(ErrorMessage = "Y coordinate is a mandatory field.")]
        public int? Y { get; set; }
    }
}
