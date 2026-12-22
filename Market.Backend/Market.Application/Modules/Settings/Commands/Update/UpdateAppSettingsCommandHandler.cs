using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Settings.Commands.Update;

public sealed class UpdateAppSettingsCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateAppSettingsCommand, Unit>
{
    public async Task<Unit> Handle(UpdateAppSettingsCommand request, CancellationToken ct)
    {
        var settings = await ctx.AppSettings
            .FirstOrDefaultAsync(x => x.Id == AppSettingsEntity.SingletonId, ct);

        if (settings is null)
            throw new MarketNotFoundException("Postavke aplikacije nisu pronađene.");

        // The default currency must exist and be enabled
        var code = request.DefaultCurrencyCode.Trim().ToUpper();
        var currencyId = await ctx.Currencies
            .Where(c => c.Code == code && c.IsEnabled)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync(ct);

        if (currencyId is null)
            throw new MarketBusinessRuleException("settings.currency.invalid",
                $"Valuta {code} ne postoji ili nije omogućena.");

        settings.CheckInOpensHoursBeforeDeparture = request.CheckInOpensHoursBeforeDeparture;
        settings.CheckInClosesHoursBeforeDeparture = request.CheckInClosesHoursBeforeDeparture;
        settings.CancellationDeadlineHours = request.CancellationDeadlineHours;
        settings.RefundPercentage = request.RefundPercentage;
        settings.MaxTicketsPerPurchase = request.MaxTicketsPerPurchase;
        settings.DefaultCurrencyId = currencyId.Value;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}