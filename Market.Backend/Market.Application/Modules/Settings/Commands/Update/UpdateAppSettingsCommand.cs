namespace Market.Application.Modules.Settings.Commands.Update;

public sealed class UpdateAppSettingsCommand : IRequest<Unit>
{
    public required int CheckInOpensHoursBeforeDeparture { get; set; }
    public required int CheckInClosesHoursBeforeDeparture { get; set; }
    public required int CancellationDeadlineHours { get; set; }
    public required int RefundPercentage { get; set; }
    public required int MaxTicketsPerPurchase { get; set; }
    public required string DefaultCurrencyCode { get; set; }
}