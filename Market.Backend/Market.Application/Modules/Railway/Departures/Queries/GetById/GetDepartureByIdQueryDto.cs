namespace Market.Application.Modules.Railway.Departures.Queries.GetById;

public sealed class GetDepartureByIdQueryDto
{
    public required int Id { get; init; }
    public required int TrainId { get; init; }
    public required int FromStationId { get; init; }
    public required int ToStationId { get; init; }
    public required DateTime DepartureAtUtc { get; init; }
    public required DateTime ArrivalAtUtc { get; init; }
    public required decimal Price { get; init; }
}