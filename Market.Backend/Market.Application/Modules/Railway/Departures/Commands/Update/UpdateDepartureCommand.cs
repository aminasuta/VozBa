namespace Market.Application.Modules.Railway.Departures.Commands.Update;

public sealed class UpdateDepartureCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required int TrainId { get; set; }
    public required int FromStationId { get; set; }
    public required int ToStationId { get; set; }
    public required DateTime DepartureAtUtc { get; set; }
    public required DateTime ArrivalAtUtc { get; set; }
    public required decimal Price { get; set; }
}