namespace Market.Application.Modules.Railway.Trains.Commands.Delete;

public sealed class DeleteTrainCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteTrainCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTrainCommand request, CancellationToken ct)
    {
        var train = await ctx.Trains.FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (train is null)
            throw new MarketNotFoundException("Voz nije pronađen.");
        bool hasDepartures = await ctx.Departures.AnyAsync(x => x.TrainId == request.Id, ct);
        if (hasDepartures)
            throw new MarketConflictException("Voz ima polaske u redu vožnje i ne može se obrisati.");
        bool hasWagons = await ctx.Wagons.AnyAsync(x => x.TrainId == request.Id, ct);
        if (hasWagons)
            throw new MarketConflictException("Voz ima vagone. Prvo obrišite vagone.");

        ctx.Trains.Remove(train);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}