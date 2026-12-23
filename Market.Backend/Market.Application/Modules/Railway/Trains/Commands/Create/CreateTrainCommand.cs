namespace Market.Application.Modules.Railway.Trains.Commands.Create;

public sealed class CreateTrainCommand : IRequest<int>
{
    public required string Number { get; set; }
    public required string Name { get; set; }
}