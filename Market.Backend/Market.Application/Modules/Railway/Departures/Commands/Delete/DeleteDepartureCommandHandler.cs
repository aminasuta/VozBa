namespace Market.Application.Modules.Railway.Departures.Commands.Delete;

public sealed class DeleteDepartureCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteDepartureCommand, Unit>
{
    public async Task<Unit> Handle(DeleteDepartureCommand request, CancellationToken ct)
    {
        var departure = await ctx.Departures.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (departure is null)
            throw new MarketNotFoundException("Polazak nije pronađen.");

       
        ctx.Departures.Remove(departure); 
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}