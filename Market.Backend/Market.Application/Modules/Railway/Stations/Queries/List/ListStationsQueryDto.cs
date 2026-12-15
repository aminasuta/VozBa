namespace Market.Application.Modules.Railway.Stations.Queries.List;

public sealed class ListStationsQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string City { get; init; }
    public required decimal Latitude { get; init; }
    public required decimal Longitude { get; init; }
}