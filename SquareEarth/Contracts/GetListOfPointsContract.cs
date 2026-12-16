using SquareEarth.Contracts.Base;

namespace SquareEarth.Contracts
{
    /// <summary>
    /// Object used for retrieving a specific list of points
    /// </summary>
    public class GetListOfPointsContract
    {
        public ListOfPointsContract ListOfPoints { get; set; } = new();
    }
}
