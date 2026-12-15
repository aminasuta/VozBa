using Market.Domain.Common;

namespace Market.Domain.Entities.Railway;

public class StationEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    // Coordinates for the interactive map
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int CityMaxLength = 100;
    }
}
