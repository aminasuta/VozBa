namespace Market.Application.Modules.Railway.Departures.Commands.Delete;

public sealed class DeleteDepartureCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}