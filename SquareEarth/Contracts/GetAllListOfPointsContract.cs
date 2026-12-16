using SquareEarth.Contracts.Base;

namespace SquareEarth.Contracts
{
    /// <summary>
    /// Object used to retrieve the lists of points
    /// </summary>
    public class GetAllListOfPointsContract
    {
        public List<ListOfPointsContract> ListsOfPoints { get; set; } = new();
    }
}
