namespace Market.Application.Modules.Railway.Wagons.Commands.Delete;

public sealed class DeleteWagonCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteWagonCommand, Unit>
{
    public async Task<Unit> Handle(DeleteWagonCommand request, CancellationToken ct)
    {
        var wagon = await ctx.Wagons
            .Include(x => x.Seats)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (wagon is null)
            throw new MarketNotFoundException("Vagon nije pronađen.");

        // Soft delete the seats together with the wagon
        foreach (var seat in wagon.Seats)
        {
            ctx.Seats.Remove(seat);
        }
        ctx.Wagons.Remove(wagon);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}