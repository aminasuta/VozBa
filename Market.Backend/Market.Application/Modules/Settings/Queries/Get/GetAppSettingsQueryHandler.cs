using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Settings.Queries.Get;

public sealed class GetAppSettingsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetAppSettingsQuery, GetAppSettingsQueryDto>
{
    public async Task<GetAppSettingsQueryDto> Handle(GetAppSettingsQuery request, CancellationToken ct)
    {
        var settings = await ctx.AppSettings
            .AsNoTracking()
            .Where(x => x.Id == AppSettingsEntity.SingletonId)
            .Select(x => new GetAppSettingsQueryDto
            {
                CheckInOpensHoursBeforeDeparture = x.CheckInOpensHoursBeforeDeparture,
                CheckInClosesHoursBeforeDeparture = x.CheckInClosesHoursBeforeDeparture,
                CancellationDeadlineHours = x.CancellationDeadlineHours,
                RefundPercentage = x.RefundPercentage,
                MaxTicketsPerPurchase = x.MaxTicketsPerPurchase,
                DefaultCurrencyCode = x.DefaultCurrency.Code
            })
            .FirstOrDefaultAsync(ct);

        if (settings is null)
            throw new MarketNotFoundException("Postavke aplikacije nisu pronađene.");

        return settings;
    }
}