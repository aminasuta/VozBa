using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Railway.Departures.Commands.Create;

public sealed class CreateDepartureCommandHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<CreateDepartureCommand, int>
{
    public async Task<int> Handle(CreateDepartureCommand request, CancellationToken ct)
    {
        var departureAt = DateTime.SpecifyKind(request.DepartureAtUtc, DateTimeKind.Utc);
        var arrivalAt = DateTime.SpecifyKind(request.ArrivalAtUtc, DateTimeKind.Utc);

        if (departureAt <= timeProvider.GetUtcNow().UtcDateTime)
            throw new MarketBusinessRuleException("departure.in_past", "Polazak mora biti u budućnosti.");

        if (!await ctx.Trains.AnyAsync(x => x.Id == request.TrainId, ct))
            throw new MarketNotFoundException("Voz nije pronađen.");

        int stationCount = await ctx.Stations
            .CountAsync(x => x.Id == request.FromStationId || x.Id == request.ToStationId, ct);
        if (stationCount != 2)
            throw new MarketNotFoundException("Stanica nije pronađena.");

        
        bool overlaps = await ctx.Departures.AnyAsync(x =>
            x.TrainId == request.TrainId &&
            x.DepartureAtUtc < arrivalAt &&
            departureAt < x.ArrivalAtUtc, ct);
        if (overlaps)
            throw new MarketConflictException("Voz u tom periodu već ima drugi polazak.");

        var departure = new DepartureEntity
        {
            TrainId = request.TrainId,
            FromStationId = request.FromStationId,
            ToStationId = request.ToStationId,
            DepartureAtUtc = departureAt,
            ArrivalAtUtc = arrivalAt,
            Price = request.Price
        };

        ctx.Departures.Add(departure);
        await ctx.SaveChangesAsync(ct);

        return departure.Id;
    }
}