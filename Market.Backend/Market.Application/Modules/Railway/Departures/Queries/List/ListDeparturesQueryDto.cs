namespace Market.Application.Modules.Railway.Departures.Queries.List;

public sealed class ListDeparturesQueryDto
{
    public required int Id { get; init; }
    public required string TrainNumber { get; init; }
    public required string FromStationName { get; init; }
    public required string ToStationName { get; init; }
    public required DateTime DepartureAtUtc { get; init; }
    public required DateTime ArrivalAtUtc { get; init; }
    public required decimal Price { get; init; }
}