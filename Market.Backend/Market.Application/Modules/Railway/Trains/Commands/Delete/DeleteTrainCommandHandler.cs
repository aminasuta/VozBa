namespace Market.Application.Modules.Railway.Trains.Commands.Delete;

public sealed class DeleteTrainCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteTrainCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTrainCommand request, CancellationToken ct)
    {
        var train = await ctx.Trains.FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (train is null)
            throw new MarketNotFoundException("Voz nije pronađen.");

        ctx.Trains.Remove(train);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}