namespace Market.Application.Modules.Railway.Wagons.Queries.GetById;

public sealed class GetWagonByIdQueryDto
{
    public required int Id { get; init; }
    public required int TrainId { get; init; }
    public required int Number { get; init; }
    public required int Class { get; init; }
    public required int SeatCount { get; init; }
}