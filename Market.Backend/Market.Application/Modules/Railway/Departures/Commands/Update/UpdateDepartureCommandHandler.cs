namespace Market.Application.Modules.Railway.Departures.Commands.Update;

public sealed class UpdateDepartureCommandHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<UpdateDepartureCommand, Unit>
{
    public async Task<Unit> Handle(UpdateDepartureCommand request, CancellationToken ct)
    {
        var departure = await ctx.Departures.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (departure is null)
            throw new MarketNotFoundException("Polazak nije pronađen.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var departureAt = DateTime.SpecifyKind(request.DepartureAtUtc, DateTimeKind.Utc);
        var arrivalAt = DateTime.SpecifyKind(request.ArrivalAtUtc, DateTimeKind.Utc);

        if (departure.DepartureAtUtc <= now)
            throw new MarketBusinessRuleException("departure.already_departed", "Polazak je već prošao i ne može se mijenjati.");

        if (departureAt <= now)
            throw new MarketBusinessRuleException("departure.in_past", "Polazak mora biti u budućnosti.");

        if (!await ctx.Trains.AnyAsync(x => x.Id == request.TrainId, ct))
            throw new MarketNotFoundException("Voz nije pronađen.");

        int stationCount = await ctx.Stations
            .CountAsync(x => x.Id == request.FromStationId || x.Id == request.ToStationId, ct);
        if (stationCount != 2)
            throw new MarketNotFoundException("Stanica nije pronađena.");

        
        bool overlaps = await ctx.Departures.AnyAsync(x =>
            x.Id != request.Id &&
            x.TrainId == request.TrainId &&
            x.DepartureAtUtc < arrivalAt &&
            departureAt < x.ArrivalAtUtc, ct);
        if (overlaps)
            throw new MarketConflictException("Voz u tom periodu već ima drugi polazak.");

        departure.TrainId = request.TrainId;
        departure.FromStationId = request.FromStationId;
        departure.ToStationId = request.ToStationId;
        departure.DepartureAtUtc = departureAt;
        departure.ArrivalAtUtc = arrivalAt;
        departure.Price = request.Price;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}