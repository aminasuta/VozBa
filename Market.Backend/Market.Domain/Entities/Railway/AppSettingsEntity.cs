using Market.Domain.Common;
using Market.Domain.Entities.Finance;

namespace Market.Domain.Entities.Railway;


public class AppSettingsEntity : BaseEntity
{
    public const int SingletonId = 1;

    public int CheckInOpensHoursBeforeDeparture { get; set; }
    public int CheckInClosesHoursBeforeDeparture { get; set; }
    public int CancellationDeadlineHours { get; set; }
    public int RefundPercentage { get; set; }
    public int MaxTicketsPerPurchase { get; set; }

    public int DefaultCurrencyId { get; set; }
    public CurrencyEntity DefaultCurrency { get; set; } = null!;

    public static class Constraints
    {
        public const int MaxHoursBeforeDeparture = 168; // 7 days
        public const int MaxTicketsPerPurchase = 10;
    }
}