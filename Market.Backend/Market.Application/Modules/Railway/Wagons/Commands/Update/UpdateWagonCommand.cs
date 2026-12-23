namespace Market.Application.Modules.Railway.Wagons.Commands.Update;

public sealed class UpdateWagonCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required int Number { get; set; }
    public required int Class { get; set; }
    public required int SeatCount { get; set; }
}