namespace Market.Application.Modules.Settings.Queries.Get;

public sealed class GetAppSettingsQueryDto
{
    public required int CheckInOpensHoursBeforeDeparture { get; init; }
    public required int CheckInClosesHoursBeforeDeparture { get; init; }
    public required int CancellationDeadlineHours { get; init; }
    public required int RefundPercentage { get; init; }
    public required int MaxTicketsPerPurchase { get; init; }
    public required string DefaultCurrencyCode { get; init; }
}