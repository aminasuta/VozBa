namespace Market.Application.Modules.Railway.Departures.Queries.List;

public sealed class ListDeparturesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListDeparturesQuery, PageResult<ListDeparturesQueryDto>>
{
    public async Task<PageResult<ListDeparturesQueryDto>> Handle(ListDeparturesQuery request, CancellationToken ct)
    {
        var q = ctx.Departures.AsNoTracking();

        if (request.FromStationId.HasValue)
            q = q.Where(x => x.FromStationId == request.FromStationId.Value);

        if (request.ToStationId.HasValue)
            q = q.Where(x => x.ToStationId == request.ToStationId.Value);

        if (request.DepartureFromUtc.HasValue)
            q = q.Where(x => x.DepartureAtUtc >= request.DepartureFromUtc.Value);

        if (request.DepartureToUtc.HasValue)
            q = q.Where(x => x.DepartureAtUtc < request.DepartureToUtc.Value);

        var projected = q.OrderBy(x => x.DepartureAtUtc)
            .ThenBy(x => x.Id)
            .Select(x => new ListDeparturesQueryDto
            {
                Id = x.Id,
                TrainNumber = x.Train.Number,
                FromStationName = x.FromStation.Name,
                ToStationName = x.ToStation.Name,
                DepartureAtUtc = x.DepartureAtUtc,
                ArrivalAtUtc = x.ArrivalAtUtc,
                Price = x.Price
            });

        return await PageResult<ListDeparturesQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}