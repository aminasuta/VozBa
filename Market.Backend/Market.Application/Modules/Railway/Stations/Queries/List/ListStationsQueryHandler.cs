namespace Market.Application.Modules.Railway.Stations.Queries.List;

public sealed class ListStationsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListStationsQuery, PageResult<ListStationsQueryDto>>
{
    public async Task<PageResult<ListStationsQueryDto>> Handle(
        ListStationsQuery request, CancellationToken ct)
    {
        var q = ctx.Stations.AsNoTracking();

        // Filter by station name or city
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            q = q.Where(x => x.Name.Contains(request.Search) || x.City.Contains(request.Search));
        }

        // ThenBy(Id) keeps the order stable for paging
        var projected = q.OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new ListStationsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                City = x.City,
                Latitude = x.Latitude,
                Longitude = x.Longitude
            });

        return await PageResult<ListStationsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}