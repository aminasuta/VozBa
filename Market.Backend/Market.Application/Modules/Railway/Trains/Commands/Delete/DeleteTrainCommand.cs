namespace Market.Application.Modules.Railway.Trains.Commands.Delete;

public sealed class DeleteTrainCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}