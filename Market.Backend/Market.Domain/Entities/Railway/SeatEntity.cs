using Market.Domain.Common;

namespace Market.Domain.Entities.Railway;

/// <summary>
/// Seat in a wagon. Reservations (issue #11) will point to a seat.
/// </summary>
public class SeatEntity : BaseEntity
{
    public int WagonId { get; set; }
    public WagonEntity Wagon { get; set; } = null!;

    /// <summary>Seat number inside the wagon (1..N).</summary>
    public int Number { get; set; }
}