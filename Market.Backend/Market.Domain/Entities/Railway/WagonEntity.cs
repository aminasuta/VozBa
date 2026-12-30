using Market.Domain.Common;

namespace Market.Domain.Entities.Railway;

/// <summary>
/// Wagon of a train. Its seats are created automatically from the requested number of seats.
/// </summary>
public class WagonEntity : BaseEntity
{
    public int TrainId { get; set; }
    public TrainEntity Train { get; set; } = null!;

    /// <summary>Wagon number inside the train (1, 2, 3...).</summary>
    public int Number { get; set; }

    /// <summary>1 = first class, 2 = second class.</summary>
    public int Class { get; set; }

    public ICollection<SeatEntity> Seats { get; set; } = new List<SeatEntity>();

    public static class Constraints
    {
        public const int MaxNumber = 30;
        public const int MinClass = 1;
        public const int MaxClass = 2;
        public const int MaxSeats = 120;
    }
}