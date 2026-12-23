using Market.Domain.Common;

namespace Market.Domain.Entities.Railway;

public class TrainEntity : BaseEntity
{
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int NumberMaxLength = 20;
        public const int NameMaxLength = 100;
    }
}