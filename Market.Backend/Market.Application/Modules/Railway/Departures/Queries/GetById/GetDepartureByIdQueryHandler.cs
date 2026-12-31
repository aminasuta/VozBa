namespace Market.Application.Modules.Railway.Departures.Queries.GetById;

public sealed class GetDepartureByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetDepartureByIdQuery, GetDepartureByIdQueryDto>
{
    public async Task<GetDepartureByIdQueryDto> Handle(GetDepartureByIdQuery request, CancellationToken ct)
    {
        var departure = await ctx.Departures
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetDepartureByIdQueryDto
            {
                Id = x.Id,
                TrainId = x.TrainId,
                FromStationId = x.FromStationId,
                ToStationId = x.ToStationId,
                DepartureAtUtc = x.DepartureAtUtc,
                ArrivalAtUtc = x.ArrivalAtUtc,
                Price = x.Price
            })
            .FirstOrDefaultAsync(ct);

        if (departure is null)
            throw new MarketNotFoundException("Polazak nije pronađen.");

        return departure;
    }
}