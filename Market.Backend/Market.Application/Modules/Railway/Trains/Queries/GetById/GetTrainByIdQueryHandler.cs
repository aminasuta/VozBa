namespace Market.Application.Modules.Railway.Trains.Queries.GetById;

public sealed class GetTrainByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetTrainByIdQuery, GetTrainByIdQueryDto>
{
    public async Task<GetTrainByIdQueryDto> Handle(GetTrainByIdQuery request, CancellationToken ct)
    {
        var train = await ctx.Trains
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetTrainByIdQueryDto
            {
                Id = x.Id,
                Number = x.Number,
                Name = x.Name
            })
            .FirstOrDefaultAsync(ct);

        if (train is null)
            throw new MarketNotFoundException("Voz nije pronađen.");

        return train;
    }
}