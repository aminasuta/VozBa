using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Railway.Wagons.Commands.Create;

public sealed class CreateWagonCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateWagonCommand, int>
{
    public async Task<int> Handle(CreateWagonCommand request, CancellationToken ct)
    {
        bool trainExists = await ctx.Trains.AnyAsync(x => x.Id == request.TrainId, ct);
        if (!trainExists)
            throw new MarketNotFoundException("Voz nije pronađen.");

        bool numberTaken = await ctx.Wagons
            .AnyAsync(x => x.TrainId == request.TrainId && x.Number == request.Number, ct);
        if (numberTaken)
            throw new MarketConflictException($"Vagon broj {request.Number} već postoji u ovom vozu.");

        var wagon = new WagonEntity
        {
            TrainId = request.TrainId,
            Number = request.Number,
            Class = request.Class,
         
            Seats = Enumerable.Range(1, request.SeatCount)
                .Select(n => new SeatEntity { Number = n })
                .ToList()
        };

        ctx.Wagons.Add(wagon);
        await ctx.SaveChangesAsync(ct);

        return wagon.Id;
    }
}