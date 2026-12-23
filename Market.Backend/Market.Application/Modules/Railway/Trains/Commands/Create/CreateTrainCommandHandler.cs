using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Railway.Trains.Commands.Create;

public sealed class CreateTrainCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateTrainCommand, int>
{
    public async Task<int> Handle(CreateTrainCommand request, CancellationToken ct)
    {
        var number = request.Number.Trim();

        bool exists = await ctx.Trains
            .AnyAsync(x => x.Number.ToLower() == number.ToLower(), ct);

        if (exists)
            throw new MarketConflictException($"Voz s brojem {number} već postoji.");

        var train = new TrainEntity
        {
            Number = number,
            Name = request.Name.Trim()
        };

        ctx.Trains.Add(train);
        await ctx.SaveChangesAsync(ct);

        return train.Id;
    }
}