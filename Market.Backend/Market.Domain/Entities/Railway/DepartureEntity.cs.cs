using Market.Domain.Common;

namespace Market.Domain.Entities.Railway;


public class DepartureEntity : BaseEntity
{
    public int TrainId { get; set; }
    public TrainEntity Train { get; set; } = null!;

    public int FromStationId { get; set; }
    public StationEntity FromStation { get; set; } = null!;

    public int ToStationId { get; set; }
    public StationEntity ToStation { get; set; } = null!;

    public DateTime DepartureAtUtc { get; set; }
    public DateTime ArrivalAtUtc { get; set; }


    public decimal Price { get; set; }

    public static class Constraints
    {
        public const int PricePrecision = 8;
        public const int PriceScale = 2;
        public const decimal MaxPrice = 1000m;
        public const int MaxTravelHours = 24;
    }
}