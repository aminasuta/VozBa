using Market.Domain.Entities.Railway;

namespace Market.Application.Modules.Railway.Wagons.Commands.Update;

public sealed class UpdateWagonCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateWagonCommand, Unit>
{
    public async Task<Unit> Handle(UpdateWagonCommand request, CancellationToken ct)
    {
        var wagon = await ctx.Wagons
            .Include(x => x.Seats)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (wagon is null)
            throw new MarketNotFoundException("Vagon nije pronađen.");

        bool numberTaken = await ctx.Wagons.AnyAsync(x =>
            x.Id != request.Id && x.TrainId == wagon.TrainId && x.Number == request.Number, ct);
        if (numberTaken)
            throw new MarketConflictException($"Vagon broj {request.Number} već postoji u ovom vozu.");

        wagon.Number = request.Number;
        wagon.Class = request.Class;

        int current = wagon.Seats.Count;

        if (request.SeatCount > current)
        {
            
            for (int n = current + 1; n <= request.SeatCount; n++)
            {
                wagon.Seats.Add(new SeatEntity { Number = n });
            }
        }
        else if (request.SeatCount < current)
        {
            
            var toRemove = wagon.Seats
                .OrderByDescending(s => s.Number)
                .Take(current - request.SeatCount)
                .ToList();

            foreach (var seat in toRemove)
            {
                ctx.Seats.Remove(seat); 
            }
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}