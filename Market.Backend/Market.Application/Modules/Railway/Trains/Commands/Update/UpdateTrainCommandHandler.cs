namespace Market.Application.Modules.Railway.Trains.Commands.Update;

public sealed class UpdateTrainCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateTrainCommand, Unit>
{
    public async Task<Unit> Handle(UpdateTrainCommand request, CancellationToken ct)
    {
        var train = await ctx.Trains.FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (train is null)
            throw new MarketNotFoundException("Voz nije pronađen.");

        var number = request.Number.Trim();

        bool exists = await ctx.Trains
            .AnyAsync(x => x.Id != request.Id && x.Number.ToLower() == number.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Voz s brojem {number} već postoji.");

        train.Number = number;
        train.Name = request.Name.Trim();

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}