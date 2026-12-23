namespace Market.Application.Modules.Railway.Trains.Queries.List;

public sealed class ListTrainsQueryDto
{
    public required int Id { get; init; }
    public required string Number { get; init; }
    public required string Name { get; init; }
}