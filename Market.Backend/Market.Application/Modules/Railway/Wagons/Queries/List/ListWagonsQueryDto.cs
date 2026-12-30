namespace Market.Application.Modules.Railway.Wagons.Queries.List;

public sealed class ListWagonsQueryDto
{
    public required int Id { get; init; }
    public required int Number { get; init; }
    public required int Class { get; init; }
    public required int SeatCount { get; init; }
}