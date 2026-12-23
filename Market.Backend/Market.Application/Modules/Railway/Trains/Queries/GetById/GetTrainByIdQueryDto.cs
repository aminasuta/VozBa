namespace Market.Application.Modules.Railway.Trains.Queries.GetById;

public sealed class GetTrainByIdQueryDto
{
    public required int Id { get; init; }
    public required string Number { get; init; }
    public required string Name { get; init; }
}