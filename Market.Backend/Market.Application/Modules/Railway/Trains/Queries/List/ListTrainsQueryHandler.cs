namespace Market.Application.Modules.Railway.Trains.Queries.List;

public sealed class ListTrainsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListTrainsQuery, PageResult<ListTrainsQueryDto>>
{
    public async Task<PageResult<ListTrainsQueryDto>> Handle(ListTrainsQuery request, CancellationToken ct)
    {
        var q = ctx.Trains.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            q = q.Where(x => x.Number.Contains(search) || x.Name.Contains(search));
        }

        var projected = q.OrderBy(x => x.Number)
            .ThenBy(x => x.Id)
            .Select(x => new ListTrainsQueryDto
            {
                Id = x.Id,
                Number = x.Number,
                Name = x.Name,
                WagonCount = x.Wagons.Count(),
                SeatCount = x.Wagons.SelectMany(w => w.Seats).Count()
            });

        return await PageResult<ListTrainsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}