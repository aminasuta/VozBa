namespace Market.Application.Modules.Railway.Wagons.Commands.Create;

public sealed class CreateWagonCommand : IRequest<int>
{
    public required int TrainId { get; set; }
    public required int Number { get; set; }
    public required int Class { get; set; }
    public required int SeatCount { get; set; }
}