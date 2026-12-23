namespace Market.Application.Modules.Railway.Wagons.Queries.List;

public sealed class ListWagonsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListWagonsQuery, PageResult<ListWagonsQueryDto>>
{
    public async Task<PageResult<ListWagonsQueryDto>> Handle(ListWagonsQuery request, CancellationToken ct)
    {
        var q = ctx.Wagons
            .AsNoTracking()
            .Where(x => x.TrainId == request.TrainId);

        if (request.Class.HasValue)
        {
            q = q.Where(x => x.Class == request.Class.Value);
        }

        var projected = q.OrderBy(x => x.Number)
            .Select(x => new ListWagonsQueryDto
            {
                Id = x.Id,
                Number = x.Number,
                Class = x.Class,
               
                SeatCount = x.Seats.Count()
            });

        return await PageResult<ListWagonsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}