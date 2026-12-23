namespace Market.Application.Modules.Railway.Wagons.Queries.GetById;

public sealed class GetWagonByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetWagonByIdQuery, GetWagonByIdQueryDto>
{
    public async Task<GetWagonByIdQueryDto> Handle(GetWagonByIdQuery request, CancellationToken ct)
    {
        var wagon = await ctx.Wagons
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetWagonByIdQueryDto
            {
                Id = x.Id,
                TrainId = x.TrainId,
                Number = x.Number,
                Class = x.Class,
                SeatCount = x.Seats.Count()
            })
            .FirstOrDefaultAsync(ct);

        if (wagon is null)
            throw new MarketNotFoundException("Vagon nije pronađen.");

        return wagon;
    }
}